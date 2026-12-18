using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Management;
using System.Text;
using Microsoft.Data.SqlClient;
using Serilog;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.Db;
using Takt.Infrastructure.Ftp;
using Takt.Infrastructure.Mail;
using Takt.Models.Dtos;
using Takt.Models.Entities;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 成品序号：先同步更新 DTASSET_SCANNER_UP 和 Takt_SerialTxt，再写出 DownFile\sndta.txt，最后上传 FTP。上传成功后移到 BackFile。
/// 下载/上传文件名固定为 sndta.txt。本地备份为 yyyyMMddHHmm_task_sndta.txt（定时）或 yyyyMMddHHmm_manual_sndta.txt（手工），已存在则加序号。
/// 定时时段与 Lean.Serial SerialMain 相同：08:00 之后且 13:30 之前为当天 080000–133000，其余为 133001–235959。
/// 手工执行使用所选开始、结束时间。备份压缩由定时（每月 1 日 00:00）或手工选月单独触发。
/// </summary>
public sealed class TaktSerialRunService : ITaktSerialService
{
    private const string InsertSql =
        "INSERT INTO [LeanSerial].[dbo].[DTASSET_SCANNER_UP] " +
        "([OUTS001],[OUTS002],[OUTS003],[OUTS004],[OUTS005],[OUTS006],[OUTS007],[OUTS008],[OUTSYSUID],[OUTHNAME],[OUTHIP],[OUTHMAC],[OUTUSER],[OUTDTIME],[studfchar1],[studfchar2],[studfchar3],[studfchar4],[studfint1],[studfint2],[studfint3],[studfint4]) " +
        "VALUES (@OUTS001,@OUTS002,@OUTS003,@OUTS004,@OUTS005,@OUTS006,@OUTS007,1,'OutStock',@OUTHNAME,@OUTHIP,@OUTHMAC,'USER',@OUTDTIME,'','','','',0,0,0,0)";

    private const string UpdateSql =
        "UPDATE [LeanSerial].[dbo].[DTASSET_SCANNER_UP] SET " +
        "[OUTS001]=@OUTS001,[OUTS002]=@OUTS002,[OUTS003]=@OUTS003,[OUTS004]=@OUTS004,[OUTS005]=@OUTS005,[OUTS006]=@OUTS006,[OUTS007]=@OUTS007," +
        "[OUTS008]=1,[OUTSYSUID]='OutStock',[OUTHNAME]=@OUTHNAME,[OUTHIP]=@OUTHIP,[OUTHMAC]=@OUTHMAC,[OUTUSER]='USER',[OUTDTIME]=@OUTDTIME " +
        "WHERE [ID]=@ID";

    private readonly TaktFtpClient _ftp;
    private readonly TaktMailClient _mail;
    private readonly TaktSerialOptions _serialOptions;
    private readonly TaktDbOptions _dbOptions;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;
    private int _busy;

    public bool IsRunning => Volatile.Read(ref _busy) == 1;

    public TaktSerialRunService(
        TaktFtpClient ftp,
        TaktMailClient mail,
        TaktSerialOptions serialOptions,
        TaktDbOptions dbOptions,
        TaktRuntimeSettings runtime,
        ITaktHostInfoService hostInfoService)
    {
        _ftp = ftp;
        _mail = mail;
        _serialOptions = serialOptions;
        _dbOptions = dbOptions;
        _runtime = runtime;
        _hostInfoService = hostInfoService;
    }

    public TaktSerialRunResult Run(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => RunCore(null, null, progress, cancellationToken);

    public TaktSerialRunResult Run(DateTime rangeStart, DateTime rangeEnd, Action<string>? progress = null, CancellationToken cancellationToken = default)
        => RunCore(rangeStart, rangeEnd, progress, cancellationToken);

    private TaktSerialRunResult RunCore(DateTime? rangeStart, DateTime? rangeEnd, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            Log.Information("已有成品序号处理在执行，跳过本次");
            Report(progress, "已有成品序号处理在执行，跳过本次。");
            return new TaktSerialRunResult
            {
                Skipped = true,
                Message = "已有成品序号处理在执行，跳过本次。"
            };
        }

        try
        {
            return RunUnlocked(rangeStart, rangeEnd, progress, cancellationToken);
        }
        finally
        {
            Interlocked.Exchange(ref _busy, 0);
        }
    }

    private TaktSerialRunResult RunUnlocked(DateTime? rangeStart, DateTime? rangeEnd, Action<string>? progress, CancellationToken cancellationToken)
    {
        var result = new TaktSerialRunResult();
        var fileName = _serialOptions.ResolveFileName();
        var watch = Stopwatch.StartNew();
        Log.Information("成品序号开始 文件={File}", fileName);
        Report(progress, "开始同步成品序号，文件：" + fileName);

        string stime;
        string etime;
        var manual = rangeStart.HasValue && rangeEnd.HasValue;
        if (manual)
        {
            if (rangeStart > rangeEnd)
                throw new InvalidOperationException("开始时间不能晚于结束时间。");
            stime = rangeStart!.Value.ToString("yyyyMMddHHmmss");
            etime = rangeEnd!.Value.ToString("yyyyMMddHHmmss");
            Log.Information("手工时段 stime={Stime} etime={Etime}", stime, etime);
            Report(progress, "手工内部下载时段 " + stime + " – " + etime + "。");
        }
        else
        {
            var now = DateTime.Now;
            bool morning;
            (stime, etime, morning) = ResolveWindow(now);
            Log.Information("时段窗口 morning={Morning} stime={Stime} etime={Etime}", morning, stime, etime);
            Report(progress, "内部下载时段 " + stime + " – " + etime + (morning ? "（上午）" : "（下午）") + "。");
        }

        int inserted;
        int layoutInserted;
        int layoutUpdated;
        List<TaktSerialTxt> export;
        try
        {
            Report(progress, "正在同步 DTASSET_SCANNER_UP 和 Takt_SerialTxt。");
            (inserted, export, layoutInserted, layoutUpdated) = SyncBothTables(_runtime.ConnectionString, stime, etime, manual);
            Report(progress, "已同步 DTASSET_SCANNER_UP " + inserted + " 条，Takt_SerialTxt " + export.Count + " 行。");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "同步 Takt_SerialTxt 失败 stime={Stime} etime={Etime}", stime, etime);
            var message = "同步 Takt_SerialTxt 失败：" + TaktSecretSanitizer.Mask(ex.Message);
            var mailWarning = _mail.SendProcessError(fileName, message + " | " + ex, watch.Elapsed);
            result.Files.Add(Fail(fileName, message + mailWarning));
            result.Message = message + mailWarning;
            Report(progress, result.Message);
            WriteFileLog(fileName, string.Empty, string.Empty, 0, 0, (int)watch.ElapsedMilliseconds, false, result.Message);
            return result;
        }

        var downloadDir = _serialOptions.ResolveDownloadDirectory();
        var backupDir = _serialOptions.ResolveBackupDirectory();
        Directory.CreateDirectory(downloadDir);
        Directory.CreateDirectory(backupDir);
        var localPath = Path.Combine(downloadDir, fileName);

        int written;
        try
        {
            if (File.Exists(localPath))
                File.Delete(localPath);
            var tableRows = ReadSerialTxt(export);
            written = TaktSndtaFile.Save(localPath, tableRows);
            AssertFileMatchesTable(localPath, tableRows);
            Report(progress, "已从 Takt_SerialTxt 写入 " + localPath + "，行数 " + written + "。");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 sndta 失败 {Path}", localPath);
            var message = "写入本地文件失败：" + TaktSecretSanitizer.Mask(ex.Message);
            var mailWarning = _mail.SendProcessError(fileName, message + " | " + ex, watch.Elapsed);
            result.Files.Add(Fail(fileName, message + mailWarning));
            result.Message = message + mailWarning;
            Report(progress, result.Message);
            WriteFileLog(fileName, string.Empty, string.Empty, export.Count, inserted, (int)watch.ElapsedMilliseconds, false, result.Message);
            return result;
        }

        cancellationToken.ThrowIfCancellationRequested();
        TaktFtpOptions ftpOptions;
        IReadOnlyList<string> remoteFiles;
        try
        {
            ftpOptions = TaktXmlConfig.LoadFtp();
            var ftpContext =
                $"Host={ftpOptions.Host}:{ftpOptions.Port} Dir=/{ftpOptions.RemoteDir.Trim('/')} User={ftpOptions.User} Xml={TaktXmlConfig.FtpSettingPath}";
            Report(progress, "正在连接 FTP " + ftpOptions.Host + ":" + ftpOptions.Port + " …");
            remoteFiles = _ftp.ListFiles(ftpOptions);
            Log.Information("FTP 连接成功 {Ftp} 匹配={Count}", ftpContext, remoteFiles.Count);
            Report(progress, "FTP 连接成功，匹配文件 " + remoteFiles.Count + " 个。");
        }
        catch (Exception ex)
        {
            var detail = "FTP 连接失败，本地文件保留 | " + ex;
            Log.Error(ex, "FTP 连接失败，Takt_SerialTxt 与本地文件已写出 {Path}", localPath);
            Report(progress, "FTP 连接失败：" + TaktSecretSanitizer.Mask(ex.Message));
            var mailWarning = _mail.SendFtpConnectFailed(TaktSecretSanitizer.Mask(detail), watch.Elapsed);
            var message = "FTP 连接失败，Takt_SerialTxt 和本地文件已保留。" + mailWarning;
            result.Files.Add(Fail(fileName, message));
            result.Message = message;
            Report(progress, message);
            WriteFileLog(fileName, string.Empty, localPath, written, inserted, (int)watch.ElapsedMilliseconds, false, message);
            return result;
        }

        var remoteListed = remoteFiles.Any(x => x.Equals(fileName, StringComparison.OrdinalIgnoreCase));
        if (remoteListed)
        {
            Log.Information("FTP 列目录已发现同名文件，将先删除再上传 File={File}", fileName);
            Report(progress, "远程已存在 " + fileName + "，将先删除再上传。");
        }

        string backupName = string.Empty;
        string backupPath = string.Empty;
        var remoteOverwritten = false;
        try
        {
            if (written != 0)
            {
                Report(progress, "正在上传 " + fileName + " …");
                remoteOverwritten = _ftp.Upload(ftpOptions, localPath);
                if (remoteOverwritten)
                {
                    Log.Information("FTP 已先删除远程同名文件并重新上传 File={File}", fileName);
                    Report(progress, "远程已存在 " + fileName + "，已先删除再上传（强制覆盖）。");
                }
                else
                {
                    Log.Information("FTP 上传完成（远程原先不存在同名文件） File={File}", fileName);
                }

                (backupName, backupPath) = UniqueBackup(backupDir, BuildBackupBaseName(fileName, manual));
                File.Move(localPath, backupPath);
                Report(progress, "上传完成，已移到备份 " + backupPath + "。");
            }
            else
            {
                Report(progress, "定长行为 0，不上传 FTP。");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "FTP 上传或备份失败 {File}", fileName);
            var message = "上传 FTP 失败，文件留在下载目录：" + TaktSecretSanitizer.Mask(ex.Message);
            var mailWarning = _mail.SendProcessError(fileName, message + " | " + ex, watch.Elapsed);
            result.Files.Add(new TaktSerialFileResult
            {
                FileName = fileName,
                Status = "失败",
                RowCount = written,
                Inserted = inserted,
                Message = message + mailWarning
            });
            result.Message = message + mailWarning;
            Report(progress, result.Message);
            WriteFileLog(fileName, string.Empty, localPath, written, inserted, (int)watch.ElapsedMilliseconds, false, result.Message);
            return result;
        }

        var mailResult = _mail.SendCompletion(
            fileName,
            written,
            layoutInserted,
            layoutUpdated,
            watch.Elapsed,
            ftpUploaded: written != 0,
            remoteOverwritten: remoteOverwritten);
        if (!string.IsNullOrWhiteSpace(mailResult))
            Report(progress, mailResult);
        else
            Report(progress, "通知邮件已发送。");

        var overwriteNote = remoteOverwritten
            ? "远程已存在同名文件，已先删除再上传（强制覆盖）。"
            : string.Empty;
        var done = written == 0
            ? "内部下载完成，出荷数量 0 件，未上传 FTP。" + mailResult
            : "内部下载并上传 FTP 完成，行 " + written + "，展开 " + inserted + "。"
              + overwriteNote
              + mailResult;
        result.Files.Add(new TaktSerialFileResult
        {
            FileName = fileName,
            Status = "成功",
            RowCount = written,
            Inserted = inserted,
            BackupPath = backupPath,
            Message = done
        });
        result.Message = done;
        Log.Information(
            "成品序号结束 Overwrite={Overwrite} Message={Message}",
            remoteOverwritten,
            done);
        Report(progress, done);
        WriteFileLog(fileName, backupName, backupPath, written, inserted, (int)watch.ElapsedMilliseconds, true, done);
        return result;
    }

    /// <summary>08:00 之后且 13:30 之前为上午窗口，边界时刻归下午。与 Lean.Serial getTimeSpan 一致。</summary>
    public static (string Start, string End, bool Morning) ResolveWindow(DateTime now)
    {
        var day = now.ToString("yyyyMMdd");
        var morning = now.TimeOfDay > TimeSpan.FromHours(8) && now.TimeOfDay < new TimeSpan(13, 30, 0);
        if (morning)
            return (day + "080000", day + "133000", true);
        return (day + "133001", day + "235959", false);
    }

    /// <summary>把 yyyyMMddHHmmss 转成界面默认的开始、结束时间。</summary>
    public static (DateTime Start, DateTime End) CurrentWindow(DateTime now)
    {
        var (start, end, _) = ResolveWindow(now);
        return (
            DateTime.ParseExact(start, "yyyyMMddHHmmss", null),
            DateTime.ParseExact(end, "yyyyMMddHHmmss", null));
    }

    private static (int Inserted, List<TaktSerialTxt> Export) DownloadInternal(string connectionString, string stime, string etime, bool manual)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        var source = new DataTable();
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            using var select = new SqlCommand(
                "SELECT [OUTSERIAL], [OUTINVOICE],[OUTDESC],[OUTDATE],[OUTQTY],[OGION] FROM [LeanSerial].[dbo].[DTASSET_SCANNER_ALL] WHERE [OUTDTIME]>= @stime AND [OUTDTIME]<= @etime",
                connection);
            select.CommandTimeout = 0;
            select.Parameters.Add("@stime", SqlDbType.NVarChar, 20).Value = stime;
            select.Parameters.Add("@etime", SqlDbType.NVarChar, 20).Value = etime;
            using var adapter = new SqlDataAdapter(select);
            adapter.Fill(source);
        }

        Log.Information("内部源表 DTASSET_SCANNER_ALL 行数={Rows}", source.Rows.Count);
        if (source.Rows.Count < 1)
            return (0, []);

        var host = CaptureHost();
        var inserted = 0;
        var updated = 0;
        string? writtenFrom = null;
        string? writtenTo = null;
        using (var connection = new SqlConnection(connectionString))
        {
            connection.Open();
            var existing = LoadUpKeys(connection);
            foreach (DataRow row in source.Rows)
            {
                var serial = Convert.ToString(row[0]) ?? string.Empty;
                if (serial.Length == 0)
                    continue;

                var expanded = TaktSerialExpander.Expand(serial);
                foreach (var item in expanded)
                {
                    var stamp = DateTime.Now.ToString("yyyyMMddHHmmss");
                    var outs001 = Convert.ToString(row[3]) ?? string.Empty;
                    var outs002 = Convert.ToString(row[1]) ?? string.Empty;
                    var outs003 = Convert.ToString(row[5]) ?? string.Empty;
                    var outs005 = serial.Substring(0, 10);
                    var outs007 = Convert.ToString(row[2]) ?? string.Empty;
                    var key = UpKey(outs001, outs002, outs003, serial, outs005, item, outs007, "1");
                    var exists = existing.TryGetValue(key, out var id);
                    using var command = new SqlCommand(exists ? UpdateSql : InsertSql, connection);
                    command.CommandTimeout = 0;
                    command.Parameters.Add("@OUTS001", SqlDbType.NVarChar, 50).Value = outs001;
                    command.Parameters.Add("@OUTS002", SqlDbType.NVarChar, 50).Value = outs002;
                    command.Parameters.Add("@OUTS003", SqlDbType.NVarChar, 50).Value = outs003;
                    command.Parameters.Add("@OUTS004", SqlDbType.NVarChar, 100).Value = serial;
                    command.Parameters.Add("@OUTS005", SqlDbType.NVarChar, 50).Value = outs005;
                    command.Parameters.Add("@OUTS006", SqlDbType.NVarChar, 50).Value = item;
                    command.Parameters.Add("@OUTS007", SqlDbType.NVarChar, 200).Value = outs007;
                    command.Parameters.Add("@OUTHNAME", SqlDbType.NVarChar, 100).Value = host.Name;
                    command.Parameters.Add("@OUTHIP", SqlDbType.NVarChar, 100).Value = host.Ip;
                    command.Parameters.Add("@OUTHMAC", SqlDbType.NVarChar, 100).Value = host.Mac;
                    command.Parameters.Add("@OUTDTIME", SqlDbType.NVarChar, 20).Value = stamp;
                    if (exists)
                    {
                        command.Parameters.Add("@ID", SqlDbType.Int).Value = id;
                        command.ExecuteNonQuery();
                        updated++;
                    }
                    else
                    {
                        command.ExecuteNonQuery();
                        existing[key] = 0;
                        inserted++;
                    }

                    writtenFrom ??= stamp;
                    writtenTo = stamp;
                }
            }
        }

        var written = inserted + updated;
        Log.Information("DTASSET_SCANNER_UP 已按全表比对写入 新增={Inserted} 更新={Updated}", inserted, updated);
        inserted = written;
        if (manual)
        {
            if (inserted == 0 || writtenFrom is null || writtenTo is null)
                return (inserted, []);
            Log.Information("手工导出按本次写入时间 stime={Stime} etime={Etime}", writtenFrom, writtenTo);
            return (inserted, TaktSndtaFile.Query(connectionString, writtenFrom, writtenTo));
        }

        var export = TaktSndtaFile.Query(connectionString, stime, etime);
        return (inserted, export);
    }

    /// <summary>
    /// 更新 DTASSET_SCANNER_UP 后，立刻用 layout SQL 覆盖写入 Takt_SerialTxt 并读回。
    /// </summary>
    private (int Inserted, List<TaktSerialTxt> Export, int LayoutInserted, int LayoutUpdated) SyncBothTables(
        string connectionString,
        string stime,
        string etime,
        bool manual)
    {
        var (inserted, queried) = DownloadInternal(connectionString, stime, etime, manual);
        var (saved, layoutInserted, layoutUpdated) = SaveLayout(queried);
        Log.Information(
            "两表已同步 UP写入={Inserted} Takt_SerialTxt={Rows} 新增={LayoutInserted} 更新={LayoutUpdated}",
            inserted,
            saved.Count,
            layoutInserted,
            layoutUpdated);
        return (inserted, saved, layoutInserted, layoutUpdated);
    }

    /// <summary>
    /// 全量读取 Takt_SerialTxt，已存在则更新，不存在则新增，再读回本次行。表不存在时由初始化创建。
    /// </summary>
    private (List<TaktSerialTxt> Rows, int Inserted, int Updated) SaveLayout(IReadOnlyList<TaktSerialTxt> rows)
    {
        if (string.IsNullOrWhiteSpace(_runtime.ConnectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        using var db = new TaktDbContext(_runtime.ConnectionString);
        db.InitDb(_dbOptions.InitDb);
        db.EnsureLogTables();
        if (rows.Count == 0)
        {
            Log.Information("Takt_SerialTxt 本次无定长行，不写入");
            return ([], 0, 0);
        }

        var existing = db.Client.Queryable<TaktSerialTxt>().ToList();
        var byKey = new Dictionary<string, TaktSerialTxt>(StringComparer.Ordinal);
        foreach (var row in existing)
            byKey[SerialKey(row)] = row;

        var inserted = 0;
        var updated = 0;
        foreach (var row in rows)
        {
            var key = SerialKey(row);
            if (byKey.TryGetValue(key, out var current))
            {
                row.Id = current.Id;
                db.Client.Updateable(row).ExecuteCommand();
                updated++;
            }
            else
            {
                db.Client.Insertable(row).ExecuteCommand();
                byKey[key] = row;
                inserted++;
            }
        }

        var keys = rows.Select(SerialKey).ToHashSet(StringComparer.Ordinal);
        var saved = db.Client.Queryable<TaktSerialTxt>()
            .OrderBy(x => x.OutboundDate)
            .OrderBy(x => x.Id)
            .ToList()
            .Where(x => keys.Contains(SerialKey(x)))
            .ToList();
        if (saved.Count != rows.Count)
            throw new InvalidOperationException("Takt_SerialTxt 读回行数是 " + saved.Count + "，写入行数是 " + rows.Count + "。");

        foreach (var row in saved)
            FitLayout(row);

        Log.Information("Takt_SerialTxt 已按全表比对写入 新增={Inserted} 更新={Updated}", inserted, updated);
        return (saved, inserted, updated);
    }

    private static Dictionary<string, int> LoadUpKeys(SqlConnection connection)
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        using var command = new SqlCommand(
            "SELECT [ID],[OUTS001],[OUTS002],[OUTS003],[OUTS004],[OUTS005],[OUTS006],[OUTS007],[OUTS008] FROM [LeanSerial].[dbo].[DTASSET_SCANNER_UP]",
            connection);
        command.CommandTimeout = 0;
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var id = reader.GetInt32(0);
            var key = UpKey(
                ReadText(reader, 1),
                ReadText(reader, 2),
                ReadText(reader, 3),
                ReadText(reader, 4),
                ReadText(reader, 5),
                ReadText(reader, 6),
                ReadText(reader, 7),
                ReadText(reader, 8));
            if (!map.TryGetValue(key, out var current) || id > current)
                map[key] = id;
        }

        Log.Information("DTASSET_SCANNER_UP 全量键数={Count}", map.Count);
        return map;
    }

    private static string UpKey(
        string outs001,
        string outs002,
        string outs003,
        string outs004,
        string outs005,
        string outs006,
        string outs007,
        string outs008)
        => string.Join('\u001f',
            outs001.Trim(),
            outs002.Trim(),
            outs003.Trim(),
            outs004.Trim(),
            outs005.Trim(),
            outs006.Trim(),
            outs007.Trim(),
            outs008.Trim());

    private static string SerialKey(TaktSerialTxt row)
        => string.Join('\u001f',
            row.OutboundDate.Trim(),
            row.DeliveryNo.Trim(),
            row.LineNumber.Trim(),
            row.MaterialCode.Trim(),
            row.TotalQuantity.Trim(),
            row.SerialCode.Trim(),
            row.PackingQuantity.Trim(),
            row.TransportMode.Trim(),
            row.MaterialDescription.Trim());

    private static string ReadText(SqlDataReader reader, int ordinal)
        => reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader.GetValue(ordinal)) ?? string.Empty;

    /// <summary>按已写入的出库日期从 Takt_SerialTxt 读出，作为 txt 的唯一来源。</summary>
    private List<TaktSerialTxt> ReadSerialTxt(IReadOnlyList<TaktSerialTxt> saved)
    {
        if (saved.Count == 0)
            return [];

        var keys = saved.Select(SerialKey).ToHashSet(StringComparer.Ordinal);
        using var db = new TaktDbContext(_runtime.ConnectionString);
        var rows = db.Client.Queryable<TaktSerialTxt>()
            .OrderBy(x => x.OutboundDate)
            .OrderBy(x => x.Id)
            .ToList()
            .Where(x => keys.Contains(SerialKey(x)))
            .ToList();
        if (rows.Count != saved.Count)
            throw new InvalidOperationException("从 Takt_SerialTxt 读出 " + rows.Count + " 行，已写入 " + saved.Count + " 行。");

        foreach (var row in rows)
            FitLayout(row);
        return rows;
    }

    /// <summary>本地 txt 每一行必须等于 Takt_SerialTxt 对应行的 layout 拼接。</summary>
    private static void AssertFileMatchesTable(string localPath, IReadOnlyList<TaktSerialTxt> rows)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var lines = File.ReadAllLines(localPath, Encoding.GetEncoding("GB2312"));
        if (lines.Length != rows.Count)
            throw new InvalidOperationException("本地文件行数是 " + lines.Length + "，Takt_SerialTxt 行数是 " + rows.Count + "。");

        for (var i = 0; i < rows.Count; i++)
        {
            var expected = rows[i].ToLine();
            if (!string.Equals(lines[i], expected, StringComparison.Ordinal))
                throw new InvalidOperationException("第 " + (i + 1) + " 行与 Takt_SerialTxt 不一致。");
        }
    }

    /// <summary>nchar 读回可能去掉尾部空格。按 layout 宽度补回空格，零填充字段保持原值。</summary>
    private static void FitLayout(TaktSerialTxt row)
    {
        row.OutboundDate = FitSpace(row.OutboundDate, 8);
        row.DeliveryNo = FitSpace(row.DeliveryNo, 9);
        row.MaterialCode = FitSpace(row.MaterialCode, 10);
        row.TransportMode = FitSpace(row.TransportMode, 20);
        row.MaterialDescription = FitSpace(row.MaterialDescription, 40);
    }

    private static string FitSpace(string? value, int width)
    {
        var text = value ?? string.Empty;
        return text.Length >= width ? text : text.PadRight(width);
    }

    private static (string Name, string Ip, string Mac) CaptureHost()
    {
        var name = Environment.MachineName;
        var ip = "unknow";
        var mac = "unknow";
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT IPAddress, MACAddress FROM Win32_NetworkAdapterConfiguration WHERE IPEnabled = True");
            foreach (ManagementObject adapter in searcher.Get())
            {
                if (adapter["MACAddress"] is string macText && macText.Length > 0)
                    mac = macText;
                if (adapter["IPAddress"] is string[] addresses && addresses.Length > 0 && !string.IsNullOrWhiteSpace(addresses[0]))
                    ip = addresses[0];
                break;
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取网卡地址失败，使用 unknow");
        }

        return (name, ip, mac);
    }

    /// <summary>
    /// 备份基名：定时 yyyyMMddHHmm_task_sndta.txt；手工 yyyyMMddHHmm_manual_sndta.txt。
    /// 下载/上传仍用固定 sndta.txt。
    /// </summary>
    private static string BuildBackupBaseName(string fileName, bool manual)
    {
        var stamp = DateTime.Now.ToString("yyyyMMddHHmm", CultureInfo.InvariantCulture);
        var tag = manual ? "manual" : "task";
        return stamp + "_" + tag + "_" + fileName;
    }

    private static (string Name, string Path) UniqueBackup(string backupDir, string baseName)
    {
        var name = baseName;
        var path = Path.Combine(backupDir, name);
        if (!File.Exists(path))
            return (name, path);

        var stem = Path.GetFileNameWithoutExtension(baseName);
        var ext = Path.GetExtension(baseName);
        for (var seq = 1; seq < int.MaxValue; seq++)
        {
            name = stem + "_" + seq + ext;
            path = Path.Combine(backupDir, name);
            if (!File.Exists(path))
                return (name, path);
        }

        throw new IOException("备份目录中无法生成不重复的文件名：" + baseName);
    }

    public TaktBackupCompressResult CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => CompressCore(monthFilter: null, zipTag: "task", progress, cancellationToken);

    public TaktBackupCompressResult CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            var invalid = "手工压缩月份无效：" + year.ToString("0000", CultureInfo.InvariantCulture) + "-" + month.ToString("00", CultureInfo.InvariantCulture) + "。";
            Report(progress, invalid);
            return new TaktBackupCompressResult { Message = invalid };
        }

        var filter = year.ToString("0000", CultureInfo.InvariantCulture) + month.ToString("00", CultureInfo.InvariantCulture);
        return CompressCore(filter, zipTag: "manual", progress, cancellationToken);
    }

    private TaktBackupCompressResult CompressCore(string? monthFilter, string zipTag, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            const string skip = "已有成品序号处理在执行，跳过本次压缩。";
            Log.Information(skip);
            Report(progress, skip);
            return new TaktBackupCompressResult { Skipped = true, Message = skip };
        }

        var watch = Stopwatch.StartNew();
        var triggerLabel = monthFilter is null ? "定时" : "手工";
        var backupDir = string.Empty;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            backupDir = _serialOptions.ResolveBackupDirectory();
            var trigger = monthFilter is null ? "scheduled" : "manual";
            Report(progress, monthFilter is null
                ? "定时压缩开始：压缩早于当月的散备份。"
                : "手工压缩开始：月份 " + monthFilter + "。");
            var zipped = CompressBackups(backupDir, DateTime.Now, monthFilter, zipTag);
            var message = zipped.Count == 0
                ? (monthFilter is null ? "定时压缩完成：无待处理散文件。" : "手工压缩完成：该月无散文件。")
                : "压缩完成：" + string.Join("、", zipped) + "。";
            Report(progress, message);
            Log.Information("BackFile 压缩结果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]", trigger, zipTag, monthFilter ?? "(before-current)", string.Join(", ", zipped));

            var mailResult = _mail.SendCompressSuccess(triggerLabel, backupDir, zipped, watch.Elapsed);
            if (!string.IsNullOrWhiteSpace(mailResult))
            {
                Report(progress, mailResult);
                message += mailResult;
            }
            else
            {
                Report(progress, "压缩通知邮件已发送。");
            }

            var result = new TaktBackupCompressResult { Message = message };
            result.ZipFiles.AddRange(zipped);
            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BackFile 压缩失败 Trigger={Trigger}", triggerLabel);
            var detail = TaktSecretSanitizer.Mask(ex.Message) + " | " + ex;
            var mailResult = _mail.SendCompressFailure(triggerLabel, backupDir, detail, watch.Elapsed);
            if (!string.IsNullOrWhiteSpace(mailResult))
                Report(progress, mailResult);
            else
                Report(progress, "压缩失败通知邮件已发送。");
            throw;
        }
        finally
        {
            Volatile.Write(ref _busy, 0);
        }
    }

    /// <summary>
    /// 把 BackFile 散备份打进 zip，成功后删除散文件。
    /// 定时：yyyyMM_task.zip；手工：yyyyMM_manual.zip。已存在则加序号，不覆盖。
    /// monthFilter 为空：定时模式，只压早于 asOf 当月；非空：手工模式，只压该 yyyyMM。
    /// </summary>
    private static IReadOnlyList<string> CompressBackups(string backupDir, DateTime asOf, string? monthFilter, string zipTag)
    {
        if (string.IsNullOrWhiteSpace(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：备份目录为空");
            return [];
        }

        if (!Directory.Exists(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：目录不存在 Dir={Dir}", backupDir);
            return [];
        }

        var currentMonth = asOf.ToString("yyyyMM", CultureInfo.InvariantCulture);
        Log.Information(
            "BackFile 按月压缩开始 Dir={Dir} CurrentMonth={Month} Mode={Mode} Filter={Filter} Tag={Tag}",
            backupDir,
            currentMonth,
            monthFilter is null ? "ScheduledBeforeCurrent" : "ManualMonth",
            monthFilter ?? string.Empty,
            zipTag);

        var groups = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var scanned = 0;
        var skippedZip = 0;
        var skippedName = 0;
        var skippedFilter = 0;
        foreach (var path in Directory.EnumerateFiles(backupDir))
        {
            scanned++;
            var name = Path.GetFileName(path);
            if (name.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
            {
                skippedZip++;
                continue;
            }

            if (!TryGetBackupMonth(name, out var month))
            {
                skippedName++;
                continue;
            }

            if (monthFilter is null)
            {
                if (string.CompareOrdinal(month, currentMonth) >= 0)
                {
                    skippedFilter++;
                    continue;
                }
            }
            else if (!string.Equals(month, monthFilter, StringComparison.Ordinal))
            {
                skippedFilter++;
                continue;
            }

            if (!groups.TryGetValue(month, out var list))
            {
                list = [];
                groups[month] = list;
            }

            list.Add(path);
        }

        Log.Information(
            "BackFile 按月压缩扫描完成 Scanned={Scanned} Months={Months} SkipZip={SkipZip} SkipName={SkipName} SkipFilter={SkipFilter}",
            scanned,
            groups.Count,
            skippedZip,
            skippedName,
            skippedFilter);

        if (groups.Count == 0)
        {
            Log.Information("BackFile 按月压缩无待处理散文件 Dir={Dir}", backupDir);
            return [];
        }

        var created = new List<string>();
        foreach (var (month, files) in groups.OrderBy(x => x.Key, StringComparer.Ordinal))
        {
            var (zipName, zipPath) = UniqueBackup(backupDir, month + "_" + zipTag + ".zip");
            var ordered = files.OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            var totalBytes = ordered.Sum(f => new FileInfo(f).Length);
            Log.Information(
                "BackFile 按月压缩处理 Month={Month} Zip={Zip} Tag={Tag} Mode=Create Files={Count} Bytes={Bytes} List=[{List}]",
                month,
                zipPath,
                zipTag,
                ordered.Count,
                totalBytes,
                string.Join(", ", ordered.Select(Path.GetFileName)));

            var packed = new List<string>();
            var usedEntries = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var zip = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (var file in ordered)
                {
                    var entryName = Path.GetFileName(file);
                    var fileBytes = new FileInfo(file).Length;
                    if (!usedEntries.Add(entryName))
                    {
                        Log.Warning("BackFile 按月压缩跳过重复条目（不覆盖） Entry={Entry} File={File}", entryName, file);
                        continue;
                    }

                    Log.Information("BackFile 按月压缩写入条目 Entry={Entry} File={File} Bytes={Bytes}", entryName, file, fileBytes);
                    zip.CreateEntryFromFile(file, entryName, CompressionLevel.Optimal);
                    packed.Add(file);
                }
            }

            if (packed.Count == 0)
            {
                try
                {
                    File.Delete(zipPath);
                    Log.Warning("BackFile 按月压缩无有效条目，已删除空 Zip={Zip}", zipPath);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "BackFile 按月压缩删除空 Zip 失败 Zip={Zip}", zipPath);
                }

                continue;
            }

            var zipBytes = new FileInfo(zipPath).Length;
            Log.Information("BackFile 按月压缩归档完成 Zip={Zip} ZipBytes={ZipBytes} Entries={Count}", zipPath, zipBytes, packed.Count);

            var deleted = 0;
            foreach (var file in packed)
            {
                try
                {
                    File.Delete(file);
                    deleted++;
                    Log.Information("BackFile 按月压缩后删除散文件 File={File}", file);
                }
                catch (Exception ex)
                {
                    Log.Warning(ex, "BackFile 按月压缩后删除散文件失败 File={File}", file);
                }
            }

            created.Add(zipName);
            Log.Information(
                "BackFile 按月压缩完成 Zip={Zip} Packed={Packed} Deleted={Deleted}",
                zipName,
                packed.Count,
                deleted);
        }

        Log.Information("BackFile 按月压缩结束 Zips=[{Zips}]", string.Join(", ", created));
        return created;
    }

    /// <summary>
    /// 从备份名取年月。格式：yyyyMMddHHmm_task_sndta.txt / yyyyMMddHHmm_manual_sndta.txt。
    /// </summary>
    private static bool TryGetBackupMonth(string fileName, out string yyyyMM)
    {
        yyyyMM = string.Empty;
        if (string.IsNullOrEmpty(fileName) || fileName.Length < 13 || fileName[12] != '_')
            return false;

        var stamp = fileName.AsSpan(0, 12);
        for (var i = 0; i < 12; i++)
        {
            if (!char.IsDigit(stamp[i]))
                return false;
        }

        if (!DateTime.TryParseExact(
                stamp,
                "yyyyMMddHHmm",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            return false;

        yyyyMM = stamp[..6].ToString();
        return true;
    }

    private static TaktSerialFileResult Fail(string fileName, string message)
        => new()
        {
            FileName = fileName,
            Status = "失败",
            Message = message
        };

    private static void Report(Action<string>? progress, string message)
    {
        if (progress is null || string.IsNullOrWhiteSpace(message))
            return;
        progress(TaktSecretSanitizer.Mask(message.Trim()));
    }

    private void WriteFileLog(
        string remoteFileName,
        string backupName,
        string backupPath,
        int rows,
        int inserted,
        int elapsedMs,
        bool success,
        string message)
    {
        if (string.IsNullOrWhiteSpace(_runtime.ConnectionString))
            return;

        try
        {
            var host = _hostInfoService.GetCurrent();
            using var db = new TaktDbContext(_runtime.ConnectionString);
            db.InitDb(_dbOptions.InitDb);
            db.EnsureLogTables();
            db.Client.Insertable(new TaktSerialFileLog
            {
                RemoteFileName = remoteFileName,
                BackupFileName = backupName,
                BackupPath = backupPath,
                TargetTable = "DTASSET_SCANNER_UP",
                RowCount = rows,
                Inserted = inserted,
                Updated = 0,
                ElapsedMs = elapsedMs,
                OperStatus = success ? 1 : 0,
                Message = TaktSecretSanitizer.Mask(message),
                CreatedBy = host.UserDisplayName,
                CreatedIpAddr = host.LocalIpv4Addresses,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            }).ExecuteCommand();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_SerialTxt_FileLog 失败");
        }
    }
}
