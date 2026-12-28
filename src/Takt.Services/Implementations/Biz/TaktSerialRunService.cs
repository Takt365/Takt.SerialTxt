// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSerialRunService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号同步、写出 sndta.txt、上传 FTP 与备份压缩。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO.Compression;
using System.Management;
using System.Text;
using Serilog;
using SqlSugar;
using Takt.Services.Validators;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Repositories;

using Takt.Models.Common;

using Takt.Models.Ports;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 成品序号：先同步更新 DTASSET_SCANNER_UP 和 Takt_Wpf_SerialTxt，再写出 DownFile\sndta.txt，最后上传 FTP。上传成功后移到 BackFile。
/// 下载/上传文件名固定为 sndta.txt。本地备份为 yyyyMMddHHmm_task_sndta.txt（定时）或 yyyyMMddHHmm_manual_sndta.txt（手工），已存在则加序号。
/// 定时时段与 Lean.Serial SerialMain 相同：08:00 之后且 13:30 之前为当天 080000–133000，其余为 133001–235959。
/// 手工执行使用所选开始、结束时间。备份压缩由定时（每月 1 日 00:00）或手工选月单独触发。
/// </summary>
public sealed class TaktSerialRunService : ITaktSerialService
{
    /// <summary>
    /// DTASSET_SCANNER_UP 新增语句。
    /// </summary>
    private const string InsertSql =
        "INSERT INTO [LeanSerial].[dbo].[DTASSET_SCANNER_UP] " +
        "([OUTS001],[OUTS002],[OUTS003],[OUTS004],[OUTS005],[OUTS006],[OUTS007],[OUTS008],[OUTSYSUID],[OUTHNAME],[OUTHIP],[OUTHMAC],[OUTUSER],[OUTDTIME],[studfchar1],[studfchar2],[studfchar3],[studfchar4],[studfint1],[studfint2],[studfint3],[studfint4]) " +
        "VALUES (@OUTS001,@OUTS002,@OUTS003,@OUTS004,@OUTS005,@OUTS006,@OUTS007,1,'OutStock',@OUTHNAME,@OUTHIP,@OUTHMAC,'USER',@OUTDTIME,'','','','',0,0,0,0)";

    /// <summary>
    /// DTASSET_SCANNER_UP 按 ID 更新语句。
    /// </summary>
    private const string UpdateSql =
        "UPDATE [LeanSerial].[dbo].[DTASSET_SCANNER_UP] SET " +
        "[OUTS001]=@OUTS001,[OUTS002]=@OUTS002,[OUTS003]=@OUTS003,[OUTS004]=@OUTS004,[OUTS005]=@OUTS005,[OUTS006]=@OUTS006,[OUTS007]=@OUTS007," +
        "[OUTS008]=1,[OUTSYSUID]='OutStock',[OUTHNAME]=@OUTHNAME,[OUTHIP]=@OUTHIP,[OUTHMAC]=@OUTHMAC,[OUTUSER]='USER',[OUTDTIME]=@OUTDTIME " +
        "WHERE [ID]=@ID";

    /// <summary>
    /// SqlServer 沿用原 INSERT；其它库按当前方言引用表名和列名。
    /// </summary>
    /// <returns>
    /// INSERT SQL。
    /// </returns>
    private string BuildInsertSql()
    {
        if (_serialTxtRepository.DatabaseType == SqlSugar.DbType.SqlServer)
            return InsertSql;

        var q = (string name) => _serialTxtRepository.QuoteIdentifier(name);
        return "INSERT INTO " + q("DTASSET_SCANNER_UP") + " ("
            + q("OUTS001") + "," + q("OUTS002") + "," + q("OUTS003") + "," + q("OUTS004") + ","
            + q("OUTS005") + "," + q("OUTS006") + "," + q("OUTS007") + "," + q("OUTS008") + ","
            + q("OUTSYSUID") + "," + q("OUTHNAME") + "," + q("OUTHIP") + "," + q("OUTHMAC") + ","
            + q("OUTUSER") + "," + q("OUTDTIME") + "," + q("studfchar1") + "," + q("studfchar2") + ","
            + q("studfchar3") + "," + q("studfchar4") + "," + q("studfint1") + "," + q("studfint2") + ","
            + q("studfint3") + "," + q("studfint4") + ") VALUES ("
            + "@OUTS001,@OUTS002,@OUTS003,@OUTS004,@OUTS005,@OUTS006,@OUTS007,1,'OutStock',"
            + "@OUTHNAME,@OUTHIP,@OUTHMAC,'USER',@OUTDTIME,'','','','',0,0,0,0)";
    }

    /// <summary>
    /// SqlServer 沿用原 UPDATE；其它库按当前方言引用表名和列名。
    /// </summary>
    /// <returns>
    /// UPDATE SQL。
    /// </returns>
    private string BuildUpdateSql()
    {
        if (_serialTxtRepository.DatabaseType == SqlSugar.DbType.SqlServer)
            return UpdateSql;

        var q = (string name) => _serialTxtRepository.QuoteIdentifier(name);
        return "UPDATE " + q("DTASSET_SCANNER_UP") + " SET "
            + q("OUTS001") + "=@OUTS001," + q("OUTS002") + "=@OUTS002," + q("OUTS003") + "=@OUTS003,"
            + q("OUTS004") + "=@OUTS004," + q("OUTS005") + "=@OUTS005," + q("OUTS006") + "=@OUTS006,"
            + q("OUTS007") + "=@OUTS007," + q("OUTS008") + "=1," + q("OUTSYSUID") + "='OutStock',"
            + q("OUTHNAME") + "=@OUTHNAME," + q("OUTHIP") + "=@OUTHIP," + q("OUTHMAC") + "=@OUTHMAC,"
            + q("OUTUSER") + "='USER'," + q("OUTDTIME") + "=@OUTDTIME WHERE " + q("ID") + "=@ID";
    }

    /// <summary>
    /// 读取 DTASSET_SCANNER_ALL 出库窗口行。
    /// </summary>
    /// <returns>
    /// SELECT SQL。
    /// </returns>
    private string SelectScannerAllSql()
    {
        if (_serialTxtRepository.DatabaseType == SqlSugar.DbType.SqlServer)
        {
            return "SELECT [OUTSERIAL], [OUTINVOICE],[OUTDESC],[OUTDATE],[OUTQTY],[OGION] FROM [LeanSerial].[dbo].[DTASSET_SCANNER_ALL] WHERE [OUTDTIME]>= @stime AND [OUTDTIME]<= @etime";
        }

        var q = (string name) => _serialTxtRepository.QuoteIdentifier(name);
        return "SELECT " + q("OUTSERIAL") + ", " + q("OUTINVOICE") + "," + q("OUTDESC") + ","
            + q("OUTDATE") + "," + q("OUTQTY") + "," + q("OGION") + " FROM " + q("DTASSET_SCANNER_ALL")
            + " WHERE " + q("OUTDTIME") + ">= @stime AND " + q("OUTDTIME") + "<= @etime";
    }

    /// <summary>
    /// 全量读取 DTASSET_SCANNER_UP 业务键列。
    /// </summary>
    /// <returns>
    /// SELECT SQL。
    /// </returns>
    private string SelectScannerUpSql()
    {
        if (_serialTxtRepository.DatabaseType == SqlSugar.DbType.SqlServer)
        {
            return "SELECT [ID],[OUTS001],[OUTS002],[OUTS003],[OUTS004],[OUTS005],[OUTS006],[OUTS007],[OUTS008] FROM [LeanSerial].[dbo].[DTASSET_SCANNER_UP]";
        }

        var q = (string name) => _serialTxtRepository.QuoteIdentifier(name);
        return "SELECT " + q("ID") + "," + q("OUTS001") + "," + q("OUTS002") + "," + q("OUTS003") + ","
            + q("OUTS004") + "," + q("OUTS005") + "," + q("OUTS006") + "," + q("OUTS007") + ","
            + q("OUTS008") + " FROM " + q("DTASSET_SCANNER_UP");
    }

    private readonly ITaktFtpClient _ftp;
    private readonly ITaktXmlConfig _config;
    private readonly ITaktMailClient _mail;
    private readonly TaktSerialOptions _serialOptions;
    private readonly TaktDbOptions _dbOptions;
    private readonly ITaktDbContext _dbContext;
    private readonly ITaktRepository<TaktSerialTxt> _serialTxtRepository;
    private readonly ITaktRepository<TaktSerialTxtFileLog> _fileLogRepository;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktHostInfoService _hostInfoService;

    /// <summary>
    /// 互斥标记。
    /// </summary>
    /// <remarks>
    /// 0=空闲，1=处理中。
    /// </remarks>
    private int _busy = 0;

    /// <summary>
    /// 是否已有成品序号处理或压缩在执行。
    /// </summary>
    public bool IsRunning => Volatile.Read(ref _busy) == 1;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="ftp">
    /// FTP 客户端。
    /// </param>
    /// <param name="mail">
    /// 邮件客户端。
    /// </param>
    /// <param name="serialOptions">
    /// 成品序号目录与文件名配置。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库选项。
    /// </param>
    /// <param name="dbContext">
    /// 全局唯一数据上下文。
    /// </param>
    /// <param name="runtime">
    /// 运行时连接。
    /// </param>
    /// <param name="hostInfoService">
    /// 本机信息服务。
    /// </param>
    /// <param name="config">
    /// XML 配置。
    /// </param>
    /// <param name="serialTxtRepository">
    /// 成品序号仓储。
    /// </param>
    /// <param name="fileLogRepository">
    /// 文件日志仓储。
    /// </param>
    public TaktSerialRunService(
        ITaktFtpClient ftp,
        ITaktMailClient mail,
        TaktSerialOptions serialOptions,
        TaktDbOptions dbOptions, ITaktDbContext dbContext,
        TaktRuntimeSettings runtime,
        ITaktHostInfoService hostInfoService,
        ITaktXmlConfig config,
        ITaktRepository<TaktSerialTxt> serialTxtRepository,
        ITaktRepository<TaktSerialTxtFileLog> fileLogRepository)
    {
        _serialTxtRepository = serialTxtRepository ?? throw new ArgumentNullException(nameof(serialTxtRepository));
        _fileLogRepository = fileLogRepository ?? throw new ArgumentNullException(nameof(fileLogRepository));
        _config = config;
        _ftp = ftp;
        _mail = mail;
        _serialOptions = serialOptions;
        _dbOptions = dbOptions;
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _runtime = runtime;
        _hostInfoService = hostInfoService;
    }

    /// <summary>
    /// 定时执行。时段仍按当前时刻取当天上午或下午窗口。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次处理汇总。
    /// </returns>
    public TaktSerialRunDto Run(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => RunCore(null, null, progress, cancellationToken);

    /// <summary>
    /// 手工执行。按所选开始、结束时间取源数据。
    /// </summary>
    /// <param name="rangeStart">
    /// 开始时间。
    /// </param>
    /// <param name="rangeEnd">
    /// 结束时间。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次处理汇总。
    /// </returns>
    public TaktSerialRunDto Run(DateTime rangeStart, DateTime rangeEnd, Action<string>? progress = null, CancellationToken cancellationToken = default)
        => RunCore(rangeStart, rangeEnd, progress, cancellationToken);

    /// <summary>
    /// 互斥进入后执行同步、写出、上传。
    /// </summary>
    /// <param name="rangeStart">
    /// 手工开始时间；定时为空。
    /// </param>
    /// <param name="rangeEnd">
    /// 手工结束时间；定时为空。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次处理汇总。
    /// </returns>
    private TaktSerialRunDto RunCore(DateTime? rangeStart, DateTime? rangeEnd, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            Log.Information("已有成品序号处理在执行，跳过本次");
            Report(progress, "ui.text.finishedproductserialnumberprocessingisa2f7ce5.message");
            return new TaktSerialRunDto
            {
                Skipped = true,
                Message = "ui.text.finishedproductserialnumberprocessingisa2f7ce5.message"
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

    /// <summary>
    /// 已取得互斥后执行同步、写出、上传。
    /// </summary>
    /// <param name="rangeStart">
    /// 手工开始时间；定时为空。
    /// </param>
    /// <param name="rangeEnd">
    /// 手工结束时间；定时为空。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 本次处理汇总。
    /// </returns>
    private TaktSerialRunDto RunUnlocked(DateTime? rangeStart, DateTime? rangeEnd, Action<string>? progress, CancellationToken cancellationToken)
    {
        var result = new TaktSerialRunDto();
        var fileName = _serialOptions.ResolveFileName();
        var watch = Stopwatch.StartNew();
        Log.Information("成品序号开始 文件={File}", fileName);
        Report(progress, "ui.text.startsynchronizingthefinishedproductseriea26d7.message" + fileName);

        string stime;
        string etime;
        var manual = rangeStart.HasValue && rangeEnd.HasValue;
        if (manual)
        {
            if (rangeStart > rangeEnd)
                throw new InvalidOperationException("ui.text.thestarttimecannotbelaterthantheendtime.message");
            stime = TaktDateHelper.FormatStamp(rangeStart!.Value);
            etime = TaktDateHelper.FormatStamp(rangeEnd!.Value);
            Log.Information("手工时段 stime={Stime} etime={Etime}", stime, etime);
            Report(progress, "ui.text.manualinternaldownloadwindow.message" + stime + " – " + etime + "。");
        }
        else
        {
            var now = DateTime.Now;
            bool morning;
            (stime, etime, morning) = ResolveWindow(now);
            Log.Information("时段窗口 morning={Morning} stime={Stime} etime={Etime}", morning, stime, etime);
            Report(progress, "ui.text.internaldownloadperiod.message" + stime + " – " + etime + (morning ? "ui.text.morning.message" : "ui.text.afternoon.message") + "。");
        }

        int inserted;
        int layoutInserted;
        int layoutUpdated;
        List<TaktSerialTxt> export;
        try
        {
            Report(progress, "ui.text.synchronizingdtassetscannerupandtaktwpfserialtxt.status");
            (inserted, export, layoutInserted, layoutUpdated) = SyncBothTables(stime, etime, manual);
            Report(progress, "ui.text.dtassetscannerupsynchronized.message" + inserted + "ui.text.striptaktwpfserialtxt.fragment" + export.Count + "ui.text.ok.fragment");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "同步 Takt_Wpf_SerialTxt 失败 stime={Stime} etime={Etime}", stime, etime);
            var message = "ui.text.synchronizationoftaktwpfserialtxtfailed.error" + TaktSecretSanitizer.Mask(ex.Message);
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
        var localPath = Takt.Models.Security.TaktPathGuard.CombineInside(downloadDir, Takt.Models.Security.TaktPathGuard.RequireFileName(fileName));

        int written;
        try
        {
            if (File.Exists(localPath))
                File.Delete(localPath);
            var tableRows = ReadSerialTxt(export);
            written = TaktSndtaFile.Save(localPath, tableRows);
            AssertFileMatchesTable(localPath, tableRows);
            Report(progress, "ui.text.writtenfromtaktwpfserialtxt.message" + localPath + "ui.text.numberofrows.fragment" + written + "。");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 sndta 失败 {Path}", localPath);
            var message = "ui.text.writingtolocalfilefailed.error" + TaktSecretSanitizer.Mask(ex.Message);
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
            ftpOptions = _config.LoadFtp();
            var ftpContext =
                $"Host={ftpOptions.Host}:{ftpOptions.Port} Dir=/{ftpOptions.RemoteDir.Trim('/')} User={ftpOptions.User} Xml={_config.FtpSettingPath}";
            Report(progress, "ui.text.connectingftp.status" + ftpOptions.Host + ":" + ftpOptions.Port + " …");
            remoteFiles = _ftp.ListFiles(ftpOptions);
            Log.Information("FTP 连接成功 {Ftp} 匹配={Count}", ftpContext, remoteFiles.Count);
            Report(progress, "ui.text.ftpconnectionsuccessfulmatchingfiles.success" + remoteFiles.Count + "ui.text.text3471069a.fragment");
        }
        catch (Exception ex)
        {
            var detail = "ui.text.ftpconnectionfailedlocalfilesretained.error" + ex;
            Log.Error(ex, "FTP 连接失败，Takt_Wpf_SerialTxt 与本地文件已写出 {Path}", localPath);
            Report(progress, "ui.text.ftpconnectionfailed3.error" + TaktSecretSanitizer.Mask(ex.Message));
            var mailWarning = _mail.SendFtpConnectFailed(TaktSecretSanitizer.Mask(detail), watch.Elapsed);
            var message = "ui.text.ftpconnectionfailedtaktwpfserialtxtandlo82beaa.error" + mailWarning;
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
            Report(progress, "ui.text.remotealreadyexists.message" + fileName + "ui.text.willbedeletedfirstandthenuploaded.fragment");
        }

        string backupName = string.Empty;
        string backupPath = string.Empty;
        var remoteOverwritten = false;
        try
        {
            if (written != 0)
            {
                Report(progress, "ui.text.uploading.status" + fileName + " …");
                remoteOverwritten = _ftp.Upload(ftpOptions, localPath);
                if (remoteOverwritten)
                {
                    Log.Information("FTP 已先删除远程同名文件并重新上传 File={File}", fileName);
                    Report(progress, "ui.text.remotealreadyexists.message" + fileName + "ui.text.hasbeendeletedfirstandthenuploadedforced7e8f20.fragment");
                }
                else
                {
                    Log.Information("FTP 上传完成（远程原先不存在同名文件） File={File}", fileName);
                }

                (backupName, backupPath) = UniqueBackup(backupDir, BuildBackupBaseName(fileName, manual));
                File.Move(localPath, backupPath);
                Report(progress, "ui.text.uploadcompletedmovedtobackup.success" + backupPath + "。");
            }
            else
            {
                Report(progress, "ui.text.fixedlengthbehaviornoftpupload.message");
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "FTP 上传或备份失败 {File}", fileName);
            var message = "ui.text.ftpuploadfailedfileleftindownloaddirectory.error" + TaktSecretSanitizer.Mask(ex.Message);
            var mailWarning = _mail.SendProcessError(fileName, message + " | " + ex, watch.Elapsed);
            result.Files.Add(new TaktSerialFileRunDto
            {
                FileName = fileName,
                Status = "ui.text.failed.error",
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
        if (!TaktStringHelper.IsNullOrWhiteSpace(mailResult))
            Report(progress, mailResult);
        else
            Report(progress, "ui.text.notificationemailhasbeensent.message");

        var overwriteNote = remoteOverwritten
            ? "ui.text.afilewiththesamenamealreadyexistsremotelda8447.message"
            : string.Empty;
        var done = written == 0
            ? "ui.text.theinternaldownloadiscompletedtheshipmenf3ffac.success" + mailResult
            : "ui.text.internaldownloadanduploadftpcompletedok.success" + written + "ui.text.expand.fragment" + inserted + "。"
              + overwriteNote
              + mailResult;
        result.Files.Add(new TaktSerialFileRunDto
        {
            FileName = fileName,
            Status = "ui.text.success.success",
            RowCount = written,
            Inserted = inserted,
            BackupPath = backupPath,
            Message = done
        });
        result.Message = done;
        Log.Information(
            "ui.text.endoffinishedproductserialnumberoverwrit92cf7d.message",
            remoteOverwritten,
            done);
        Report(progress, done);
        WriteFileLog(fileName, backupName, backupPath, written, inserted, (int)watch.ElapsedMilliseconds, true, done);
        return result;
    }

    /// <summary>
    /// 08:00 之后且 13:30 之前为上午窗口，边界时刻归下午。与 Lean.Serial getTimeSpan 一致。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 开始、结束的 yyyyMMddHHmmss，以及是否上午窗口。
    /// </returns>
    public static (string Start, string End, bool Morning) ResolveWindow(DateTime now)
    {
        var day = TaktDateHelper.FormatCompactDate(now);
        var morning = now.TimeOfDay > TimeSpan.FromHours(8) && now.TimeOfDay < new TimeSpan(13, 30, 0);
        if (morning)
            return (day + "080000", day + "133000", true);
        return (day + "133001", day + "235959", false);
    }

    /// <summary>
    /// 按日期和上午或下午取出与处理相同的时段窗口。
    /// </summary>
    /// <param name="date">
    /// 查询日期。
    /// </param>
    /// <param name="morning">
    /// true=上午 080000–133000；false=下午 133001–235959。
    /// </param>
    /// <returns>
    /// 开始、结束的 yyyyMMddHHmmss。
    /// </returns>
    public static (string Start, string End) WindowForDate(DateTime date, bool morning)
    {
        var day = TaktDateHelper.FormatCompactDate(date);
        return morning ? (day + "080000", day + "133000") : (day + "133001", day + "235959");
    }

    /// <summary>
    /// 把 yyyyMMddHHmmss 转成界面默认的开始、结束时间。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 当前窗口的开始、结束时间。
    /// </returns>
    public static (DateTime Start, DateTime End) CurrentWindow(DateTime now)
    {
        var (start, end, _) = ResolveWindow(now);
        return (
            TaktDateHelper.Parse(start, TaktDateHelper.StampPattern),
            TaktDateHelper.Parse(end, TaktDateHelper.StampPattern));
    }

    /// <summary>
    /// 从 DTASSET_SCANNER_ALL 展开并写入 DTASSET_SCANNER_UP。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型，来自 Database:DbType。
    /// </param>
    /// <param name="stime">
    /// 开始时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="etime">
    /// 结束时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="manual">
    /// 是否手工时段。
    /// </param>
    /// <returns>
    /// 写入条数与导出用 layout 行。
    /// </returns>
    private (int Inserted, List<TaktSerialTxt> Export) DownloadInternal(SqlSugar.DbType dbType, string stime, string etime, bool manual)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

        var source = _serialTxtRepository.QueryDataTableAsync(SelectScannerAllSql(), new { stime, etime }).GetAwaiter().GetResult();

        Log.Information("内部源表 DTASSET_SCANNER_ALL 行数={Rows}", source.Rows.Count);
        if (source.Rows.Count < 1)
            return (0, []);

        var host = CaptureHost();
        var inserted = 0;
        var updated = 0;
        string? writtenFrom = null;
        string? writtenTo = null;
        var existing = LoadUpKeys();
        foreach (DataRow row in source.Rows)
        {
            var serial = Convert.ToString(row[0]) ?? string.Empty;
            if (serial.Length == 0)
                continue;

            var expanded = TaktSerialExpander.Expand(serial);
            foreach (var item in expanded)
            {
                var stamp = TaktDateHelper.FormatStamp(DateTime.Now);
                var outs001 = Convert.ToString(row[3]) ?? string.Empty;
                var outs002 = Convert.ToString(row[1]) ?? string.Empty;
                var outs003 = Convert.ToString(row[5]) ?? string.Empty;
                var outs005 = TaktStringHelper.Left(serial, 10);
                var outs007 = Convert.ToString(row[2]) ?? string.Empty;
                var key = UpKey(outs001, outs002, outs003, serial, outs005, item, outs007, "1");
                var exists = existing.TryGetValue(key, out var id);
                var scannerUp = new TaktDtassetScannerUp
                {
                    Id = exists ? id : 0,
                    Outs001 = outs001,
                    Outs002 = outs002,
                    Outs003 = outs003,
                    Outs004 = serial,
                    Outs005 = outs005,
                    Outs006 = item,
                    Outs007 = outs007,
                    Outs008 = 1,
                    OutSysUid = "OutStock",
                    OutHostName = host.Name,
                    OutHostIp = host.Ip,
                    OutHostMac = host.Mac,
                    OutUser = "USER",
                    OutDateTime = stamp
                };
                TaktDtoValidator.EnsureEntityValid<TaktDtassetScannerUpCreateDto>(scannerUp);
                if (exists)
                {
                    _serialTxtRepository.ExecuteSqlAsync(BuildUpdateSql(), new
                    {
                        OUTS001 = outs001,
                        OUTS002 = outs002,
                        OUTS003 = outs003,
                        OUTS004 = serial,
                        OUTS005 = outs005,
                        OUTS006 = item,
                        OUTS007 = outs007,
                        OUTHNAME = host.Name,
                        OUTHIP = host.Ip,
                        OUTHMAC = host.Mac,
                        OUTDTIME = stamp,
                        ID = id
                    }).GetAwaiter().GetResult();
                    updated++;
                }
                else
                {
                    _serialTxtRepository.ExecuteSqlAsync(BuildInsertSql(), new
                    {
                        OUTS001 = outs001,
                        OUTS002 = outs002,
                        OUTS003 = outs003,
                        OUTS004 = serial,
                        OUTS005 = outs005,
                        OUTS006 = item,
                        OUTS007 = outs007,
                        OUTHNAME = host.Name,
                        OUTHIP = host.Ip,
                        OUTHMAC = host.Mac,
                        OUTDTIME = stamp
                    }).GetAwaiter().GetResult();
                    existing[key] = 0;
                    inserted++;
                }

                writtenFrom ??= stamp;
                writtenTo = stamp;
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
            return (inserted, TaktSndtaFile.Query(_serialTxtRepository, dbType, writtenFrom, writtenTo));
        }

        var export = TaktSndtaFile.Query(_serialTxtRepository, dbType, stime, etime);
        return (inserted, export);
    }

    /// <summary>
    /// 更新 DTASSET_SCANNER_UP 后，立刻用 layout SQL 覆盖写入 Takt_Wpf_SerialTxt 并读回。
    /// </summary>
    /// <param name="stime">
    /// 开始时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="etime">
    /// 结束时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="manual">
    /// 是否手工时段。
    /// </param>
    /// <returns>
    /// UP 写入条数、layout 行、layout 新增与更新。
    /// </returns>
    private (int Inserted, List<TaktSerialTxt> Export, int LayoutInserted, int LayoutUpdated) SyncBothTables(
        string stime,
        string etime,
        bool manual)
    {
        var (inserted, queried) = DownloadInternal(_dbOptions.DbType, stime, etime, manual);
        var (saved, layoutInserted, layoutUpdated) = SaveLayout(queried);
        Log.Information(
            "ui.text.thetwotableshavebeensynchronizedupwritei04a39a.message",
            inserted,
            saved.Count,
            layoutInserted,
            layoutUpdated);
        return (inserted, saved, layoutInserted, layoutUpdated);
    }

    /// <summary>
    /// 全量读取 Takt_Wpf_SerialTxt，已存在则更新，不存在则新增，再读回本次行。表不存在时由初始化创建。
    /// </summary>
    /// <param name="rows">
    /// 待写入的 layout 行。
    /// </param>
    /// <returns>
    /// 读回行、新增数、更新数。
    /// </returns>
    private (List<TaktSerialTxt> Rows, int Inserted, int Updated) SaveLayout(IReadOnlyList<TaktSerialTxt> rows)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

        var db = _dbContext;
        db.InitDb(_dbOptions.InitDb);
        db.EnsureLogTables();
        if (rows.Count == 0)
        {
            Log.Information("Takt_Wpf_SerialTxt 本次无定长行，不写入");
            return ([], 0, 0);
        }

        var existing = _serialTxtRepository.GetListAsync(x => true, true).GetAwaiter().GetResult();
        var byKey = new Dictionary<string, TaktSerialTxt>(StringComparer.Ordinal);
        foreach (var row in existing)
            byKey[SerialKey(row)] = row;

        var inserted = 0;
        var updated = 0;
        foreach (var row in rows)
        {
            TaktDtoValidator.EnsureEntityValid<TaktSerialTxtImportDto>(row);
            var key = SerialKey(row);
            if (byKey.TryGetValue(key, out var current))
            {
                row.Id = current.Id;
                _serialTxtRepository.UpdateAsync(row).GetAwaiter().GetResult();
                updated++;
            }
            else
            {
                _serialTxtRepository.CreateAsync(row).GetAwaiter().GetResult();
                byKey[key] = row;
                inserted++;
            }
        }

        var keys = rows.Select(SerialKey).ToHashSet(StringComparer.Ordinal);
        var saved = _serialTxtRepository.GetListAsync(x => true, true).GetAwaiter().GetResult()
            .OrderBy(x => x.OutboundDate)
            .ThenBy(x => x.Id)
            .ToList()
            .Where(x => keys.Contains(SerialKey(x)))
            .ToList();
        if (saved.Count != rows.Count)
            throw new InvalidOperationException("ui.text.thenumberoflinesreadbackbytaktwpfserialtxtis.message" + saved.Count + "ui.text.thenumberoflineswrittenis.fragment" + rows.Count + "。");

        foreach (var row in saved)
            FitLayout(row);

        Log.Information("Takt_Wpf_SerialTxt 已按全表比对写入 新增={Inserted} 更新={Updated}", inserted, updated);
        return (saved, inserted, updated);
    }

    /// <summary>
    /// 全量读取 DTASSET_SCANNER_UP 业务键到最大 ID。
    /// </summary>
    /// <returns>
    /// 业务键到 ID 的映射。
    /// </returns>
    private Dictionary<string, int> LoadUpKeys()
    {
        var map = new Dictionary<string, int>(StringComparer.Ordinal);
        var table = _serialTxtRepository.QueryDataTableAsync(SelectScannerUpSql()).GetAwaiter().GetResult();
        foreach (DataRow row in table.Rows)
        {
            var id = Convert.ToInt32(row[0]);
            var key = UpKey(
                ReadText(row, 1),
                ReadText(row, 2),
                ReadText(row, 3),
                ReadText(row, 4),
                ReadText(row, 5),
                ReadText(row, 6),
                ReadText(row, 7),
                ReadText(row, 8));
            if (!map.TryGetValue(key, out var current) || id > current)
                map[key] = id;
        }

        Log.Information("DTASSET_SCANNER_UP 全量键数={Count}", map.Count);
        return map;
    }

    /// <summary>
    /// 拼 DTASSET_SCANNER_UP 业务键。
    /// </summary>
    /// <param name="outs001">
    /// 出库日期。
    /// </param>
    /// <param name="outs002">
    /// 出货单号。
    /// </param>
    /// <param name="outs003">
    /// 仕向/明细相关字段。
    /// </param>
    /// <param name="outs004">
    /// 原始序号串。
    /// </param>
    /// <param name="outs005">
    /// 品号。
    /// </param>
    /// <param name="outs006">
    /// 展开后序号。
    /// </param>
    /// <param name="outs007">
    /// 品名。
    /// </param>
    /// <param name="outs008">
    /// 固定为 1。
    /// </param>
    /// <returns>
    /// 用单元分隔符拼接的业务键。
    /// </returns>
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

    /// <summary>
    /// 拼 Takt_Wpf_SerialTxt 业务键。
    /// </summary>
    /// <param name="row">
    /// layout 行。
    /// </param>
    /// <returns>
    /// 用单元分隔符拼接的九个字段。
    /// </returns>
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

    /// <summary>
    /// 读取可空文本列。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <param name="ordinal">
    /// 列序号。
    /// </param>
    /// <returns>
    /// 文本；空值为空串。
    /// </returns>
    private static string ReadText(DataRow row, int ordinal)
        => row.IsNull(ordinal) ? string.Empty : Convert.ToString(row[ordinal]) ?? string.Empty;

    /// <summary>
    /// 按已写入的出库日期从 Takt_Wpf_SerialTxt 读出，作为 txt 的唯一来源。
    /// </summary>
    /// <param name="saved">
    /// 本次写入行。
    /// </param>
    /// <returns>
    /// 与本次写入对应的读回行。
    /// </returns>
    private List<TaktSerialTxt> ReadSerialTxt(IReadOnlyList<TaktSerialTxt> saved)
    {
        if (saved.Count == 0)
            return [];

        var keys = saved.Select(SerialKey).ToHashSet(StringComparer.Ordinal);
        var rows = _serialTxtRepository.GetListAsync(x => true, true).GetAwaiter().GetResult()
            .OrderBy(x => x.OutboundDate)
            .ThenBy(x => x.Id)
            .ToList()
            .Where(x => keys.Contains(SerialKey(x)))
            .ToList();
        if (rows.Count != saved.Count)
            throw new InvalidOperationException("ui.text.readfromtaktwpfserialtxt.message" + rows.Count + "ui.text.rowwritten.fragment" + saved.Count + "ui.text.ok.fragment");

        foreach (var row in rows)
            FitLayout(row);
        return rows;
    }

    /// <summary>
    /// 本地 txt 每一行必须等于 Takt_Wpf_SerialTxt 对应行的 layout 拼接。
    /// </summary>
    /// <param name="localPath">
    /// 本地 txt 路径。
    /// </param>
    /// <param name="rows">
    /// 对应表行。
    /// </param>
    private static void AssertFileMatchesTable(string localPath, IReadOnlyList<TaktSerialTxt> rows)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("GB2312");
        var index = 0;
        foreach (var line in File.ReadLines(localPath, encoding))
        {
            if (index >= rows.Count)
                throw new InvalidOperationException("ui.text.taktwpfserialtxt.message" + rows.Count + "。");

            var expected = rows[index].ToLine();
            if (!string.Equals(line, expected, StringComparison.Ordinal))
                throw new InvalidOperationException("ui.text.no.message" + (index + 1) + "ui.text.lineinconsistentwithtaktwpfserialtxt.fragment");
            index++;
        }

        if (index != rows.Count)
            throw new InvalidOperationException("ui.text.thenumberoflocalfilelinesis.message" + index + "ui.text.thenumberoflinesintaktwpfserialtxtis.fragment" + rows.Count + "。");
    }

    /// <summary>
    /// nchar 读回可能去掉尾部空格。按 layout 宽度补回空格，零填充字段保持原值。
    /// </summary>
    /// <param name="row">
    /// 待补宽的行。
    /// </param>
    private static void FitLayout(TaktSerialTxt row)
    {
        row.OutboundDate = FitSpace(row.OutboundDate, 8);
        row.DeliveryNo = FitSpace(row.DeliveryNo, 9);
        row.MaterialCode = FitSpace(row.MaterialCode, 10);
        row.TransportMode = FitSpace(row.TransportMode, 20);
        row.MaterialDescription = FitSpace(row.MaterialDescription, 40);
    }

    /// <summary>
    /// 右侧补空格到指定宽度。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="width">
    /// layout 宽度。
    /// </param>
    /// <returns>
    /// 补齐后的文本。
    /// </returns>
    private static string FitSpace(string? value, int width)
    {
        return TaktStringHelper.PadRight(value, width);
    }

    /// <summary>
    /// 读取本机名、IP、MAC，失败时 IP/MAC 为 unknow。
    /// </summary>
    /// <returns>
    /// 主机名、IP、MAC。
    /// </returns>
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
                if (adapter["IPAddress"] is string[] addresses && addresses.Length > 0 && !TaktStringHelper.IsNullOrWhiteSpace(addresses[0]))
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
    /// <summary>
    /// 备份基名：定时 yyyyMMddHHmm_task_sndta.txt；手工 yyyyMMddHHmm_manual_sndta.txt。
    /// 下载/上传仍用固定 sndta.txt。
    /// </summary>
    /// <param name="fileName">
    /// 源文件名。
    /// </param>
    /// <param name="manual">
    /// 是否手工执行。
    /// </param>
    /// <returns>
    /// 备份基名。
    /// </returns>
    private static string BuildBackupBaseName(string fileName, bool manual)
    {
        var stamp = TaktDateHelper.FormatStampMinute(DateTime.Now, CultureInfo.InvariantCulture);
        var tag = manual ? "manual" : "task";
        return stamp + "_" + tag + "_" + fileName;
    }

    /// <summary>
    /// 备份目录中生成不重复的文件名。
    /// </summary>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="baseName">
    /// 期望文件名。
    /// </param>
    /// <returns>
    /// 实际文件名与完整路径。
    /// </returns>
    private static (string Name, string Path) UniqueBackup(string backupDir, string baseName)
    {
        var name = baseName;
        var path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
        if (!File.Exists(path))
            return (name, path);

        var stem = Path.GetFileNameWithoutExtension(baseName);
        var ext = Path.GetExtension(baseName);
        for (var seq = 1; seq < int.MaxValue; seq++)
        {
            name = stem + "_" + seq + ext;
            path = Takt.Models.Security.TaktPathGuard.CombineInside(backupDir, Takt.Models.Security.TaktPathGuard.RequireFileName(name));
            if (!File.Exists(path))
                return (name, path);
        }

        throw new IOException("ui.text.unabletogenerateuniquefilenamesintheback43f21c.message" + baseName);
    }

    /// <summary>
    /// 定时压缩：把 BackFile 中早于当月的散备份打进 yyyyMM.zip。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    public TaktBackupCompressDto CompressScheduled(Action<string>? progress = null, CancellationToken cancellationToken = default)
        => CompressCore(monthFilter: null, zipTag: "task", progress, cancellationToken);

    /// <summary>
    /// 手工压缩：只压缩所选年月的散备份。
    /// </summary>
    /// <param name="year">
    /// 年。
    /// </param>
    /// <param name="month">
    /// 月。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    public TaktBackupCompressDto CompressMonth(int year, int month, Action<string>? progress = null, CancellationToken cancellationToken = default)
    {
        if (year < 2000 || year > 2100 || month < 1 || month > 12)
        {
            var invalid = "ui.text.manualcompressionofmonthsisinvalid.invalid" + year.ToString("0000", CultureInfo.InvariantCulture) + "-" + month.ToString("00", CultureInfo.InvariantCulture) + "。";
            Report(progress, invalid);
            return new TaktBackupCompressDto { Message = invalid };
        }

        var filter = year.ToString("0000", CultureInfo.InvariantCulture) + month.ToString("00", CultureInfo.InvariantCulture);
        return CompressCore(filter, zipTag: "manual", progress, cancellationToken);
    }

    /// <summary>
    /// 互斥后压缩 BackFile。
    /// </summary>
    /// <param name="monthFilter">
    /// 空为定时模式；非空为手工 yyyyMM。
    /// </param>
    /// <param name="zipTag">
    /// task 或 manual。
    /// </param>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="cancellationToken">
    /// 取消标记。
    /// </param>
    /// <returns>
    /// 压缩结果。
    /// </returns>
    private TaktBackupCompressDto CompressCore(string? monthFilter, string zipTag, Action<string>? progress, CancellationToken cancellationToken)
    {
        if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
        {
            const string skip = "ui.text.thefinishedproductserialnumberprocessingdbda5a.message";
            Log.Information(skip);
            Report(progress, skip);
            return new TaktBackupCompressDto { Skipped = true, Message = skip };
        }

        var watch = Stopwatch.StartNew();
        var triggerLabel = monthFilter is null ? "ui.text.timing.message" : "ui.text.handmade.message";
        var backupDir = string.Empty;
        try
        {
            cancellationToken.ThrowIfCancellationRequested();
            backupDir = _serialOptions.ResolveBackupDirectory();
            var trigger = monthFilter is null ? "scheduled" : "manual";
            Report(progress, monthFilter is null
                ? "ui.text.scheduledcompressionstartscompactingbulk04b6df.message"
                : "ui.text.manualcompressionstartsmonth.message" + monthFilter + "。");
            var zipped = CompressBackups(backupDir, DateTime.Now, monthFilter, zipTag);
            var message = zipped.Count == 0
                ? (monthFilter is null ? "ui.text.scheduledcompressioncompletednobulkfilescee620.success" : "ui.text.manualcompressioncompletednoloosefilesthismonth.success")
                : "ui.text.compressioncompleted2.success" + string.Join("、", zipped) + "。";
            Report(progress, message);
            Log.Information("BackFile 压缩结果 Trigger={Trigger} Tag={Tag} Month={Month} Zips=[{Zips}]", trigger, zipTag, monthFilter ?? "(before-current)", string.Join(", ", zipped));

            var mailResult = _mail.SendCompressSuccess(triggerLabel, backupDir, zipped, watch.Elapsed);
            if (!TaktStringHelper.IsNullOrWhiteSpace(mailResult))
            {
                Report(progress, mailResult);
                message += mailResult;
            }
            else
            {
                Report(progress, "ui.text.acompressednotificationemailhasbeensent.message");
            }

            var result = new TaktBackupCompressDto { Message = message };
            result.ZipFiles.AddRange(zipped);
            return result;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BackFile 压缩失败 Trigger={Trigger}", triggerLabel);
            var detail = TaktSecretSanitizer.Mask(ex.Message) + " | " + ex;
            var mailResult = _mail.SendCompressFailure(triggerLabel, backupDir, detail, watch.Elapsed);
            if (!TaktStringHelper.IsNullOrWhiteSpace(mailResult))
                Report(progress, mailResult);
            else
                Report(progress, "ui.text.compressionfailurenotificationemailhasbeensent.error");
            throw;
        }
        finally
        {
            Volatile.Write(ref _busy, 0);
        }
    }

    /// <summary>
    /// 把 BackFile 散备份打进 zip，成功后删除散文件。
    /// </summary>
    /// <remarks>
    /// 定时：yyyyMM_task.zip；手工：yyyyMM_manual.zip。已存在则加序号，不覆盖。
    /// monthFilter 为空：定时模式，只压早于 asOf 当月；非空：手工模式，只压该 yyyyMM。
    /// </remarks>
    /// <param name="backupDir">
    /// 备份目录。
    /// </param>
    /// <param name="asOf">
    /// 作为当月基准的时间。
    /// </param>
    /// <param name="monthFilter">
    /// 手工月份；定时为空。
    /// </param>
    /// <param name="zipTag">
    /// zip 名后缀。
    /// </param>
    /// <returns>
    /// 新建 zip 文件名。
    /// </returns>
    private static IReadOnlyList<string> CompressBackups(string backupDir, DateTime asOf, string? monthFilter, string zipTag)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：备份目录为空");
            return [];
        }

        if (!Directory.Exists(backupDir))
        {
            Log.Information("BackFile 按月压缩跳过：目录不存在 Dir={Dir}", backupDir);
            return [];
        }

        var currentMonth = TaktDateHelper.FormatCompactMonth(asOf, CultureInfo.InvariantCulture);
        Log.Information(
            "ui.text.backfilemonthlycompressionstartsdirdircu6742cf.message",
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
            "ui.text.backfilemonthlycompressionscancompleteds22b947.success",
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
                "ui.text.backfileiscompressedbymonthmonthmonthzip3be507.message",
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
                "ui.text.backfilecompressioncompletedonamonthlyba2442c9.success",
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
    /// <param name="fileName">
    /// 备份文件名。
    /// </param>
    /// <param name="yyyyMM">
    /// 解析出的年月。
    /// </param>
    /// <returns>
    /// 能解析时为 true。
    /// </returns>
    private static bool TryGetBackupMonth(string fileName, out string yyyyMM)
    {
        yyyyMM = string.Empty;
        if (TaktStringHelper.IsNullOrEmpty(fileName) || fileName.Length < 13 || fileName[12] != '_')
            return false;

        var stamp = fileName.AsSpan(0, 12);
        for (var i = 0; i < 12; i++)
        {
            if (!char.IsDigit(stamp[i]))
                return false;
        }

        if (!TaktDateHelper.TryParse(
                stamp,
                TaktDateHelper.StampMinutePattern,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out _))
            return false;

        yyyyMM = TaktStringHelper.Left(stamp, 6);
        return true;
    }

    /// <summary>
    /// 构造失败结果。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="message">
    /// 失败说明。
    /// </param>
    /// <returns>
    /// Status 为失败的结果。
    /// </returns>
    private static TaktSerialFileRunDto Fail(string fileName, string message)
        => new()
        {
            FileName = fileName,
            Status = "ui.text.failed.error",
            Message = message
        };

    /// <summary>
    /// 向进度回调输出已脱敏文本。
    /// </summary>
    /// <param name="progress">
    /// 进度回调。
    /// </param>
    /// <param name="message">
    /// 进度文本。
    /// </param>
    private static void Report(Action<string>? progress, string message)
    {
        if (progress is null || TaktStringHelper.IsNullOrWhiteSpace(message))
            return;
        progress(TaktSecretSanitizer.Mask(message.Trim()));
    }

    /// <summary>
    /// 写入 Takt_Wpf_SerialTxt_FileLog。
    /// </summary>
    /// <param name="remoteFileName">
    /// 远程文件名。
    /// </param>
    /// <param name="backupName">
    /// 备份文件名。
    /// </param>
    /// <param name="backupPath">
    /// 备份路径。
    /// </param>
    /// <param name="rows">
    /// 行数。
    /// </param>
    /// <param name="inserted">
    /// 新增数。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="message">
    /// 结果说明。
    /// </param>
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
        if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
            return;

        try
        {
            var host = _hostInfoService.GetCurrent();
            var db = _dbContext;
            db.InitDb(_dbOptions.InitDb);
            db.EnsureLogTables();
            _fileLogRepository.CreateAsync(new TaktSerialTxtFileLog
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
                CreatedBy = TaktActor.Current,
                CreatedIpAddr = host.LocalIpv4Addresses,
                CreatedAt = DateTime.Now,
                IsDeleted = 0
            }).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_Wpf_SerialTxt_FileLog 失败");
        }
    }
}
