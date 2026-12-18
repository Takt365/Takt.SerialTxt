using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.Ftp;
using Takt.Models.Dtos;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;
using Takt.Wpf.Scheduling;
using Takt.Wpf.Services;

namespace Takt.Wpf.ViewModels;

public partial class TaktSerialViewModel : ObservableObject
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ITaktSerialService _serialService;
    private readonly ITaktOperLogService _operLogService;
    private readonly ITaktAppStatusService _status;
    private readonly TaktFtpClient _ftp;
    private readonly TaktSerialOptions _serialOptions;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;
    private readonly TaktUiDispatch _ui;

    public ObservableCollection<TaktSerialFileResult> Results { get; } = [];
    public ObservableCollection<string> ExecutionLogs { get; } = [];

    public string EnvironmentDbText { get; }
    public string FtpHostText { get; private set; } = string.Empty;
    public string FtpRemoteDirText { get; private set; } = string.Empty;
    public string FtpUserText { get; private set; } = string.Empty;
    public string FtpSummary { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string DownloadDirectoryText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string BackupDirectoryText { get; set; } = string.Empty;
    public Visibility MessageVisibility => string.IsNullOrWhiteSpace(Message) ? Visibility.Collapsed : Visibility.Visible;

    [ObservableProperty]
    public partial string ScheduleTimeText { get; set; } = TaktHangfireScheduler.DisplayText;

    [ObservableProperty]
    public partial string CompressScheduleTimeText { get; set; } = TaktHangfireScheduler.CompressDisplayText;

    [ObservableProperty]
    public partial string ScheduleStateText { get; set; } = "未启动";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanManualOrTest))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    [NotifyCanExecuteChangedFor(nameof(TestFtpCommand))]
    [NotifyPropertyChangedFor(nameof(CanTestFtp))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanManualOrTest))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    [NotifyCanExecuteChangedFor(nameof(TestFtpCommand))]
    [NotifyPropertyChangedFor(nameof(CanTestFtp))]
    public partial bool IsScheduleOn { get; set; }

    public bool CanManualOrTest => !IsBusy && !IsScheduleOn && !_serialService.IsRunning;

    public bool CanTestFtp => !IsBusy && !IsScheduleOn && !_serialService.IsRunning;

    public bool CanToggleSchedule => IsScheduleOn || (!IsBusy && !_serialService.IsRunning);

    public string ScheduleButtonText => IsScheduleOn ? "停止定时" : "定时";

    public string ScheduleButtonToolTip => IsScheduleOn ? "停止定时任务" : "启动定时任务";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MessageVisibility))]
    public partial string Message { get; set; } = string.Empty;

    public TaktSerialViewModel(
        ITaktSerialService serialService,
        ITaktOperLogService operLogService,
        ITaktAppStatusService status,
        TaktFtpClient ftp,
        TaktSerialOptions serial,
        TaktRuntimeSettings runtime,
        TaktHangfireScheduler scheduler,
        TaktUiDispatch ui)
    {
        _serialService = serialService;
        _operLogService = operLogService;
        _status = status;
        _ftp = ftp;
        _serialOptions = serial;
        _runtime = runtime;
        _scheduler = scheduler;
        _ui = ui;
        DownloadDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDownloadDir
            : serial.ResolveDownloadDirectory();
        BackupDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskBackupDir
            : serial.ResolveBackupDirectory();
        EnvironmentDbText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDb
            : BuildDbText(runtime.ConnectionString);
        ScheduleTimeText = TaktHangfireScheduler.DisplayText;
        CompressScheduleTimeText = TaktHangfireScheduler.CompressDisplayText;
        ScheduleStateText = "未启动";
        LoadFtpTexts();
        FtpSummary = $"{FtpHostText}  {FtpRemoteDirText}  用户 {FtpUserText}";
    }

    public void BeginScheduledCompress()
    {
        IsBusy = true;
        Results.Clear();
        ExecutionLogs.Clear();
        AppendExecutionLog("定时备份压缩开始。");
        Message = "定时压缩中…";
        _status.Set("备份压缩中");
    }

    public void ShowScheduledCompress(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("备份压缩完成", message);
        IsBusy = _serialService.IsRunning;
    }

    private void LoadFtpTexts()
    {
        if (TaktDocsScreenshotMode.Enabled)
        {
            FtpHostText = TaktDocsScreenshotMode.MaskHost;
            FtpRemoteDirText = TaktDocsScreenshotMode.MaskRemoteDir;
            FtpUserText = TaktDocsScreenshotMode.MaskFtpUser;
            return;
        }

        try
        {
            var ftp = TaktXmlConfig.LoadFtp();
            FtpHostText = $"{ftp.Host}:{ftp.Port}";
            FtpRemoteDirText = "/" + ftp.RemoteDir.Trim('/');
            FtpUserText = ftp.User;
        }
        catch (Exception ex)
        {
            FtpHostText = "未读取";
            FtpRemoteDirText = "未读取";
            FtpUserText = ex.Message;
        }
    }

    private static string BuildDbText(string connectionString)
    {
        var server = ReadConnValue(connectionString, "Server", "Data Source");
        var database = ReadConnValue(connectionString, "Database", "Initial Catalog");
        var user = ReadConnValue(connectionString, "User Id", "UserId", "Uid");
        return $"服务器 {server}  数据库 {database}  用户 {user}";
    }

    private static string ReadConnValue(string connectionString, params string[] keys)
    {
        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            var eq = part.IndexOf('=');
            if (eq <= 0)
                continue;
            var key = part[..eq].Trim();
            if (keys.Any(k => string.Equals(k, key, StringComparison.OrdinalIgnoreCase)))
                return part[(eq + 1)..].Trim();
        }

        return "-";
    }

    public void BeginScheduled()
    {
        IsBusy = true;
        Results.Clear();
        ExecutionLogs.Clear();
        AppendExecutionLog("定时内部下载并上传 FTP 开始。");
        Message = "定时处理中…";
        _status.Set("数据处理中");
    }

    public void ShowScheduled(TaktSerialRunResult result)
    {
        if (!result.Skipped)
        {
            Results.Clear();
            foreach (var file in result.Files)
                Results.Add(file);
        }

        AppendExecutionLog(result.Message);
        Message = result.Message;
        _status.Set(result.Skipped ? "处理已跳过" : "处理完成", result.Message);
        IsBusy = _serialService.IsRunning;
    }

    public void ShowScheduledSkip(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("处理已跳过", message);
        IsBusy = _serialService.IsRunning;
    }

    /// <summary>当前数据根目录（下载/备份的父目录）。</summary>
    public string? CurrentRootDirectory
    {
        get
        {
            var saved = TaktDataRootHelper.LoadSavedRootOrNull();
            if (!string.IsNullOrWhiteSpace(saved) && Directory.Exists(saved))
                return saved;
            var parent = Path.GetDirectoryName(_serialOptions.ResolveDownloadDirectory());
            return string.IsNullOrWhiteSpace(parent) ? null : parent;
        }
    }

    public bool TryApplyDataRoot(string rootPath, out string error)
    {
        if (!TaktDataRootHelper.TryApply(rootPath, out var root, out var download, out var backup, out error))
            return false;

        _serialOptions.DownloadDirectory = download;
        _serialOptions.BackupDirectory = backup;
        TaktDataRootHelper.SaveDirs(root, download, backup);
        DownloadDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDownloadDir
            : download;
        BackupDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskBackupDir
            : backup;
        Message = "已切换目录：" + root;
        AppendExecutionLog("已切换数据根目录：" + root);
        AppendExecutionLog("下载目录：" + download);
        AppendExecutionLog("备份目录：" + backup);
        return true;
    }

    public void ShowScheduleMessage(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("提示", message);
    }

    public void AppendExecutionLog(string message)
    {
        if (string.IsNullOrWhiteSpace(message))
            return;

        var masked = TaktSecretSanitizer.Mask(message.Trim());
        var line = DateTime.Now.ToString("HH:mm:ss") + "  " + masked;
        Serilog.Log.Information("执行日志：{ExecutionLog}", masked);
        _ui.Post(() => ExecutionLogs.Add(line));
    }

    public void StopSchedule()
    {
        if (!CanToggleSchedule || !IsScheduleOn)
            return;

        _scheduler.Stop();
        IsScheduleOn = false;
        ScheduleStateText = "未启动";
        Message = "定时已停止；可使用手工执行或测试 FTP。";
        AppendExecutionLog(Message);
        _status.Set("定时已停止", Message);
        _operLogService.Write(
            "schedule",
            nameof(StopSchedule),
            JsonSerializer.Serialize(new { action = "stop", time = ScheduleTimeText }, JsonOptions),
            Message,
            string.Empty,
            true,
            0,
            _runtime.ConnectionString,
            _runtime.InitDb);
    }

    public void StartSchedule()
    {
        if (!CanToggleSchedule || IsScheduleOn)
            return;

        try
        {
            ScheduleTimeText = TaktHangfireScheduler.DisplayText;
            _scheduler.Start();
            IsScheduleOn = _scheduler.IsStarted;
            if (!IsScheduleOn)
            {
                ScheduleStateText = "未启动";
                Message = "定时启动失败。";
                return;
            }

            ScheduleStateText = "已启动";
            Message = "定时已启动，处理 " + TaktHangfireScheduler.DisplayText + "；压缩 " + TaktHangfireScheduler.CompressDisplayText + "。手工执行、手工压缩与测试 FTP 已禁用，须先停止定时。";
            AppendExecutionLog(Message);
            _status.Set("定时已启动", Message);
            _operLogService.Write(
                "schedule",
                nameof(StartSchedule),
                JsonSerializer.Serialize(new
                {
                    action = "start",
                    cron = TaktHangfireScheduler.Cron,
                    times = TaktHangfireScheduler.DisplayText,
                    compressCron = TaktHangfireScheduler.CompressCron,
                    compressTimes = TaktHangfireScheduler.CompressDisplayText
                }, JsonOptions),
                Message,
                string.Empty,
                true,
                0,
                _runtime.ConnectionString,
                _runtime.InitDb);
        }
        catch (Exception ex)
        {
            IsScheduleOn = false;
            ScheduleStateText = "未启动";
            Message = "定时启动失败：" + TaktSecretSanitizer.Mask(ex.Message);
            _status.Set("定时启动失败", Message);
            _operLogService.Write(
                "schedule",
                nameof(StartSchedule),
                JsonSerializer.Serialize(new { action = "start", cron = TaktHangfireScheduler.Cron }, JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                0,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
        }
    }

    public async Task RunManualAsync(DateTime rangeStart, DateTime rangeEnd)
    {
        if (!CanManualOrTest)
            return;
        if (rangeStart > rangeEnd)
        {
            ShowScheduleMessage("开始时间不能晚于结束时间。");
            return;
        }

        IsBusy = true;
        Results.Clear();
        ExecutionLogs.Clear();
        AppendExecutionLog("手工执行开始。时段 " + rangeStart.ToString("yyyy-MM-dd HH:mm:ss") + " – " + rangeEnd.ToString("yyyy-MM-dd HH:mm:ss") + "。");
        Message = "手工内部下载并上传 FTP 中…";
        _status.Set("数据处理中");
        var watch = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => _serialService.Run(rangeStart, rangeEnd, AppendExecutionLog));
            if (result.Skipped)
            {
                _operLogService.Write(
                    "serial",
                    nameof(RunManualAsync),
                    JsonSerializer.Serialize(new { trigger = "manual", start = rangeStart.ToString("yyyyMMddHHmmss"), end = rangeEnd.ToString("yyyyMMddHHmmss"), outcome = "busy-skip" }, JsonOptions),
                    string.Empty,
                    result.Message,
                    false,
                    (int)watch.ElapsedMilliseconds,
                    _runtime.ConnectionString,
                    _runtime.InitDb);
                Message = result.Message + "（已写 OperLog）";
                AppendExecutionLog(Message);
                _status.Set("处理已跳过", Message);
                return;
            }

            Results.Clear();
            foreach (var file in result.Files)
                Results.Add(file);

            var failed = result.Files.Any(x => x.Status == "失败");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write(
                "serial",
                nameof(RunManualAsync),
                JsonSerializer.Serialize(new { trigger = "manual", start = rangeStart.ToString("yyyyMMddHHmmss"), end = rangeEnd.ToString("yyyyMMddHHmmss") }, JsonOptions),
                JsonSerializer.Serialize(summaries, JsonOptions),
                failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "失败")) : string.Empty,
                !failed,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);

            Message = result.Message + (failed
                ? "（已写 OperLog、FileLog；失败详情见日志与库表）"
                : "（已写 OperLog、FileLog）");
            AppendExecutionLog(Message);
            _status.Set(failed ? "处理失败" : "处理完成", Message);
        }
        catch (Exception ex)
        {
            _operLogService.Write(
                "serial",
                nameof(RunManualAsync),
                JsonSerializer.Serialize(new { trigger = "manual", start = rangeStart.ToString("yyyyMMddHHmmss"), end = rangeEnd.ToString("yyyyMMddHHmmss") }, JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
            Message = TaktSecretSanitizer.Mask(ex.Message) + "（已写 OperLog；完整异常见本地日志）";
            AppendExecutionLog(Message);
            _status.Set("处理失败", Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task RunCompressManualAsync(int year, int month)
    {
        if (!CanManualOrTest)
            return;

        IsBusy = true;
        Results.Clear();
        ExecutionLogs.Clear();
        var monthText = year.ToString("0000") + "-" + month.ToString("00");
        AppendExecutionLog("手工压缩开始。月份 " + monthText + "。");
        Message = "手工压缩中…";
        _status.Set("备份压缩中");
        var watch = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => _serialService.CompressMonth(year, month, AppendExecutionLog));
            if (result.Skipped)
            {
                _operLogService.Write(
                    "compress",
                    nameof(RunCompressManualAsync),
                    JsonSerializer.Serialize(new { trigger = "manual", year, month, outcome = "busy-skip" }, JsonOptions),
                    string.Empty,
                    result.Message,
                    false,
                    (int)watch.ElapsedMilliseconds,
                    _runtime.ConnectionString,
                    _runtime.InitDb);
                Message = result.Message + "（已写 OperLog）";
                AppendExecutionLog(Message);
                _status.Set("压缩已跳过", Message);
                return;
            }

            _operLogService.Write(
                "compress",
                nameof(RunCompressManualAsync),
                JsonSerializer.Serialize(new { trigger = "manual", year, month }, JsonOptions),
                JsonSerializer.Serialize(result.ZipFiles, JsonOptions),
                string.Empty,
                true,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);

            Message = result.Message + "（已写 OperLog）";
            AppendExecutionLog(Message);
            _status.Set("压缩完成", Message);
        }
        catch (Exception ex)
        {
            _operLogService.Write(
                "compress",
                nameof(RunCompressManualAsync),
                JsonSerializer.Serialize(new { trigger = "manual", year, month }, JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
            Message = TaktSecretSanitizer.Mask(ex.Message) + "（已写 OperLog；完整异常见本地日志）";
            AppendExecutionLog(Message);
            _status.Set("压缩失败", Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanTestFtp))]
    private async Task TestFtpAsync()
    {
        if (!CanTestFtp)
            return;

        IsBusy = true;
        Results.Clear();
        ExecutionLogs.Clear();
        AppendExecutionLog("开始测试 FTP 连接。");
        Message = "正在测试 FTP 连接…";
        _status.Set("测试 FTP 连接中");
        var watch = Stopwatch.StartNew();
        try
        {
            var msg = await Task.Run(() =>
            {
                var options = TaktXmlConfig.LoadFtp();
                return _ftp.TestConnection(options);
            });
            Message = msg;
            AppendExecutionLog(msg);
            _status.Set("FTP 连接成功", msg);
            _operLogService.Write(
                "ftp-test",
                nameof(TestFtpAsync),
                JsonSerializer.Serialize(new { ftp = FtpSummary }, JsonOptions),
                msg,
                string.Empty,
                true,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);
        }
        catch (Exception ex)
        {
            Message = "FTP 连接失败：" + ex.Message;
            AppendExecutionLog(Message);
            _status.Set("FTP 连接失败", Message);
            _operLogService.Write(
                "ftp-test",
                nameof(TestFtpAsync),
                JsonSerializer.Serialize(new { ftp = FtpSummary }, JsonOptions),
                string.Empty,
                ex.Message,
                false,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
