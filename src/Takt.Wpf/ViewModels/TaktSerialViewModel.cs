// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktSerialViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialTxt 定时任务、手工执行、压缩、FTP 测试与执行日志。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Diagnostics;
using Newtonsoft.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Scheduling;
using Takt.Wpf.Services;

using Takt.Models.Ports;
using Takt.Wpf.Controls;
using Takt.Models.Helpers;
using Takt.Wpf.Localization;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Takt.Wpf.ViewModels;

public partial class TaktSerialViewModel : ObservableObject
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktSerialService _serialService;
    private readonly ITaktSerialTxtOperLogService _operLogService;
    private readonly ITaktAppStatusService _status;
    private readonly ITaktFtpClient _ftp;
    private readonly ITaktXmlConfig _config;
    private readonly TaktSerialOptions _serialOptions;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;
    private readonly TaktUiDispatch _ui;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktDialogService _dialogs;

    public ObservableCollection<TaktSerialFileRunDto> Results { get; } = [];
    public TaktPagedSource<string> ExecutionLogs { get; } = new();
    private readonly List<string> _executionLogsAll = [];

    [ObservableProperty]
    public partial string LogKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 共享数据库连接。
    /// </summary>
    public TaktDbConnectionViewModel Connection { get; }

    /// <summary>
    /// 当前内部库摘要。
    /// </summary>
    public string EnvironmentDbText { get; }
    public string FtpHostText { get; private set; } = string.Empty;
    public string FtpRemoteDirText { get; private set; } = string.Empty;
    public string FtpUserText { get; private set; } = string.Empty;
    public string FtpSummary { get; private set; } = string.Empty;

    [ObservableProperty]
    public partial string DownloadDirectoryText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string BackupDirectoryText { get; set; } = string.Empty;
    public Visibility MessageVisibility => TaktStringHelper.IsNullOrWhiteSpace(Message) ? Visibility.Collapsed : Visibility.Visible;

    [ObservableProperty]
    public partial string ScheduleTimeText { get; set; } = TaktLocalizer.T(TaktHangfireScheduler.DisplayText);

    [ObservableProperty]
    public partial string CompressScheduleTimeText { get; set; } = TaktLocalizer.T(TaktHangfireScheduler.CompressDisplayText);

    [ObservableProperty]
    public partial string ScheduleStateText { get; set; } = TaktLocalizer.T("ui.text.notstarted.message");

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanManualOrTest))]
    [NotifyPropertyChangedFor(nameof(CanRunManual))]
    [NotifyPropertyChangedFor(nameof(CanCompress))]
    [NotifyPropertyChangedFor(nameof(CanSwitchDirectory))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    [NotifyCanExecuteChangedFor(nameof(TestFtpCommand))]
    [NotifyPropertyChangedFor(nameof(CanTestFtp))]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanManualOrTest))]
    [NotifyPropertyChangedFor(nameof(CanRunManual))]
    [NotifyPropertyChangedFor(nameof(CanCompress))]
    [NotifyPropertyChangedFor(nameof(CanSwitchDirectory))]
    [NotifyPropertyChangedFor(nameof(CanToggleSchedule))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonText))]
    [NotifyPropertyChangedFor(nameof(ScheduleButtonToolTip))]
    [NotifyCanExecuteChangedFor(nameof(TestFtpCommand))]
    [NotifyPropertyChangedFor(nameof(CanTestFtp))]
    public partial bool IsScheduleOn { get; set; }

    public bool CanManualOrTest => !IsBusy && !IsScheduleOn && !_serialService.IsRunning;

    /// <summary>
    /// 空闲且具备手工执行权限。
    /// </summary>
    /// <returns>
    /// 可手工执行时为 true。
    /// </returns>
    public bool CanRunManual => CanManualOrTest && _rbac.Has(TaktPermCodes.ActionScheduleRun);

    /// <summary>
    /// 空闲且具备手工压缩权限。
    /// </summary>
    /// <returns>
    /// 可手工压缩时为 true。
    /// </returns>
    public bool CanCompress => CanManualOrTest && _rbac.Has(TaktPermCodes.ActionScheduleCompress);

    /// <summary>
    /// 空闲且具备切换工作目录权限。
    /// </summary>
    /// <returns>
    /// 可切换工作目录时为 true。
    /// </returns>
    public bool CanSwitchDirectory => CanManualOrTest && _rbac.Has(TaktPermCodes.ActionDirsSwitch);

    public bool CanTestFtp => !IsBusy && !IsScheduleOn && !_serialService.IsRunning && _rbac.Has(TaktPermCodes.ActionFtpTest);

    public bool CanToggleSchedule => (IsScheduleOn || (!IsBusy && !_serialService.IsRunning)) && _rbac.Has(TaktPermCodes.ActionScheduleToggle);

    /// <summary>
    /// 定时按钮文字。
    /// </summary>
    /// <remarks>
    /// 已开启时为停止定时，未开启时为定时。
    /// </remarks>
    public string ScheduleButtonText => TaktLocalizer.T(IsScheduleOn ? "ui.text.stoptiming.message" : "ui.text.timing.message");

    /// <summary>
    /// 定时按钮提示。
    /// </summary>
    /// <remarks>
    /// 已开启时为停止定时任务，未开启时为启动定时任务。
    /// </remarks>
    public string ScheduleButtonToolTip => TaktLocalizer.T(IsScheduleOn ? "ui.text.stopscheduledtasks.message" : "ui.text.startascheduledtask.message");

    /// <summary>
    /// 状态栏文案。
    /// </summary>

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MessageVisibility))]
    [NotifyPropertyChangedFor(nameof(MessageText))]
    public partial string Message { get; set; } = string.Empty;

    /// <summary>
    /// 当前语言下的状态说明。
    /// </summary>
    /// <remarks>
    /// Message 保存翻译键或拼接键；界面绑定本属性，避免折叠页首次布局后露出键名。
    /// </remarks>
    public string MessageText => TaktLocalizer.T(Message);

    public TaktSerialViewModel(
        ITaktSerialService serialService,
        ITaktSerialTxtOperLogService operLogService,
        ITaktAppStatusService status,
        ITaktFtpClient ftp,
        TaktSerialOptions serial,
        TaktRuntimeSettings runtime,
        TaktHangfireScheduler scheduler,
        TaktUiDispatch ui,
        ITaktRbacService rbac,
        ITaktXmlConfig config,
        ITaktDialogService dialogs,
        TaktDbConnectionViewModel connection)
    {
        _config = config;
        _serialService = serialService;
        _operLogService = operLogService;
        _status = status;
        _ftp = ftp;
        _serialOptions = serial;
        _runtime = runtime;
        _scheduler = scheduler;
        _ui = ui;
        _rbac = rbac;
        _dialogs = dialogs;
        Connection = connection;
        TaktLocalizer.Changed += OnScheduleLanguageChanged;
        DownloadDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDownloadDir
            : serial.ResolveDownloadDirectory();
        BackupDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskBackupDir
            : serial.ResolveBackupDirectory();
        EnvironmentDbText = TaktDocsScreenshotMode.Enabled
            ? TaktLocalizer.T(TaktDocsScreenshotMode.MaskDb)
            : BuildDbText(runtime.ConnectionString);
        ScheduleTimeText = TaktLocalizer.T(TaktHangfireScheduler.DisplayText);
        CompressScheduleTimeText = TaktLocalizer.T(TaktHangfireScheduler.CompressDisplayText);
        ScheduleStateText = TaktLocalizer.T("ui.text.notstarted.message");
        LoadFtpTexts();
        FtpSummary = TaktLocalizer.Fill(
            "ui.text.ftphosttextftpremotedirtextuserftpusertext.message",
            ("FtpHostText", FtpHostText),
            ("FtpRemoteDirText", FtpRemoteDirText),
            ("FtpUserText", FtpUserText));
    }

    public void BeginScheduledCompress()
    {
        IsBusy = true;
        Results.Clear();
        ClearExecutionLogs();
        AppendExecutionLog("ui.text.scheduledbackupcompressionstarts.message");
        Message = "ui.text.timingcompression.message";
        _status.Set("ui.text.backupcompressing.message");
    }

    public void ShowScheduledCompress(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("ui.text.backupcompressioncompleted.success", message);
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
            var ftp = _config.LoadFtp();
            FtpHostText = $"{ftp.Host}:{ftp.Port}";
            FtpRemoteDirText = "/" + ftp.RemoteDir.Trim('/');
            FtpUserText = ftp.User;
        }
        catch (Exception ex)
        {
            FtpHostText = TaktLocalizer.T("ui.text.notread.message");
            FtpRemoteDirText = TaktLocalizer.T("ui.text.notread.message");
            FtpUserText = ex.Message;
        }
    }

    private static string BuildDbText(string connectionString)
    {
        var server = ReadConnValue(connectionString, "Server", "Host", "Data Source");
        var database = ReadConnValue(connectionString, "Database", "Initial Catalog");
        var user = ReadConnValue(connectionString, "User Id", "UserId", "Uid", "Username", "User Name");
        return TaktLocalizer.Fill(
            "ui.text.serverserverdatabasedatabaseuseruser.message",
            ("server", server),
            ("database", database),
            ("user", user));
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
        ClearExecutionLogs();
        AppendExecutionLog("ui.text.scheduledinternaldownloadanduploadftpstarts.message");
        Message = "ui.text.processingonschedule.message";
        _status.Set("ui.text.dataprocessing.message");
    }

    public void ShowScheduled(TaktSerialRunDto result)
    {
        if (!result.Skipped)
        {
            Results.Clear();
            foreach (var file in result.Files)
                Results.Add(file);
        }

        AppendExecutionLog(result.Message);
        Message = result.Message;
        _status.Set(result.Skipped ? "ui.text.processingskipped.message" : "ui.text.processingcompleted.success", result.Message);
        IsBusy = _serialService.IsRunning;
    }

    public void ShowScheduledSkip(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("ui.text.processingskipped.message", message);
        IsBusy = _serialService.IsRunning;
    }

    /// <summary>
    /// 当前数据根目录（下载/备份的父目录）。
    /// </summary>
    public string? CurrentRootDirectory
    {
        get
        {
            var saved = TaktDataRootHelper.LoadSavedRootOrNull(_config);
            if (!TaktStringHelper.IsNullOrWhiteSpace(saved) && Directory.Exists(saved))
                return saved;
            var parent = Path.GetDirectoryName(_serialOptions.ResolveDownloadDirectory());
            return TaktStringHelper.IsNullOrWhiteSpace(parent) ? null : parent;
        }
    }

    public bool TryApplyDataRoot(string rootPath, out string error)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionDirsSwitch, out error))
            return false;
        if (!TaktDataRootHelper.TryApply(rootPath, out var root, out var download, out var backup, out error))
            return false;

        _serialOptions.DownloadDirectory = download;
        _serialOptions.BackupDirectory = backup;
        TaktDataRootHelper.SaveDirs(_config, root, download, backup);
        DownloadDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskDownloadDir
            : download;
        BackupDirectoryText = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskBackupDir
            : backup;
        Message = "ui.text.directorychanged.message" + root;
        AppendExecutionLog("ui.text.datarootdirectoryhasbeenswitched.message" + root);
        AppendExecutionLog("ui.text.downloaddirectory.message" + download);
        AppendExecutionLog("ui.text.backupdirectory.message" + backup);
        return true;
    }

    public void ShowScheduleMessage(string message)
    {
        AppendExecutionLog(message);
        Message = message;
        _status.Set("ui.text.tips.message", message);
    }

    public void AppendExecutionLog(string message)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(message))
            return;

        var source = message.Trim();
        var stamp = DateTime.Now.ToString("HH:mm:ss");
        Serilog.Log.Information("执行日志：{ExecutionLog}", TaktSecretSanitizer.Mask(source));
        _ui.Post(() =>
        {
            var masked = TaktSecretSanitizer.Mask(TaktLocalizer.T(source));
            AddExecutionLogLine(stamp + "  " + masked);
        });
    }

    /// <summary>
    /// 校验手工执行所需的执行、下载、上传与发送权限。
    /// </summary>
    /// <param name="message">
    /// 拒绝说明；允许时为空。
    /// </param>
    /// <returns>
    /// 四项权限都具备时为 true。
    /// </returns>
    private bool TryDemandRunPipeline(out string message)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleRun, out message))
            return false;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleDownload, out message))
            return false;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleUpload, out message))
            return false;
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleSend, out message))
            return false;
        message = string.Empty;
        return true;
    }

    /// <summary>
    /// 按关键字查询执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryLogs))]
    private void QueryLogs()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleQuery, out var denyQuery))
        {
            ShowScheduleMessage(denyQuery);
            return;
        }

        ApplyLogFilter();
    }

    /// <summary>
    /// 清空日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetLogs))]
    private void ResetLogs()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleReset, out var denyReset))
        {
            ShowScheduleMessage(denyReset);
            return;
        }

        LogKeyword = string.Empty;
        ApplyLogFilter();
    }

    /// <summary>
    /// 刷新执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadLogs))]
    private void ReloadLogs()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleReload, out var denyReload))
        {
            ShowScheduleMessage(denyReload);
            return;
        }

        ApplyLogFilter();
    }

    /// <summary>
    /// 是否允许查询执行日志。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQueryLogs() => _rbac.Has(TaktPermCodes.ActionScheduleQuery);

    /// <summary>
    /// 是否允许重置执行日志查询。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanResetLogs() => _rbac.Has(TaktPermCodes.ActionScheduleReset);

    /// <summary>
    /// 是否允许刷新执行日志。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReloadLogs() => _rbac.Has(TaktPermCodes.ActionScheduleReload);

    /// <summary>
    /// 导出执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportLogs))]
    private async Task ExportLogsAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        var allLines = _executionLogsAll.Where(MatchesLog).ToList();
        var currentLines = ExecutionLogs.PageItems.ToList();
        if (allLines.Count == 0)
        {
            await _dialogs.ShowInfoAsync("ui.text.export.label", "ui.text.pleasequerythedatafirstandthenexportit.message");
            return;
        }

        var choice = await _dialogs.ShowExportAsync("ui.text.export.label", "ui.text.pleaseselecttheexportscope.required", allLines.Count, currentLines.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            _status.Set("ui.text.exportcanceledexecutionlog.success", "ui.text.exportcanceledexecutionlog2.success");
            return;
        }

        var lines = choice == TaktExportDialogChoice.Current ? currentLines : allLines;
        if (lines.Count == 0)
        {
            await _dialogs.ShowInfoAsync("ui.text.export.label", "ui.text.therearenoexportablerecordsforthecurrentpage.message");
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Stamp("ui.text.executionlog.placeholder"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            _status.Set("ui.text.exportcanceledexecutionlog.success", "ui.text.exportcanceledexecutionlog2.success");
            return;
        }

        try
        {
            var rows = lines.Select(line => (IReadOnlyList<string>)[line]).ToList();
            TaktPermTableFile.WriteXlsx(file.Path, ["ui.text.log.label"], rows);
            var message = "ui.text.exportsuccessful.success" + lines.Count + "ui.text.records.fragment" + file.Path;
            _status.Set("ui.text.text3616b827.success", message);
            await _dialogs.ShowInfoAsync("ui.text.exportresults.message", message);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", ex.Message);
            _status.Set("ui.text.exportexecutionlogfailed.error", "ui.text.exportexecutionlogfailure.error" + ex.Message);
        }
    }

    /// <summary>
    /// 是否允许导出执行日志。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanExportLogs() => _rbac.Has(TaktPermCodes.ActionScheduleQuery);

    private void ClearExecutionLogs()
    {
        _executionLogsAll.Clear();
        ExecutionLogs.Clear();
    }

    private void AddExecutionLogLine(string line)
    {
        var display = TranslateExecutionLogLine(line);
        _executionLogsAll.Add(display);
        if (MatchesLog(display))
            ExecutionLogs.Add(display);
    }

    /// <summary>
    /// 语言切换后重译已显示的执行日志。
    /// </summary>
    private void RetranslateExecutionLogs()
    {
        for (var i = 0; i < _executionLogsAll.Count; i++)
            _executionLogsAll[i] = TranslateExecutionLogLine(_executionLogsAll[i]);
        ApplyLogFilter();
    }

    /// <summary>
    /// 把执行日志中的翻译键展开为当前语言。
    /// </summary>
    /// <param name="line">
    /// 原始日志行。
    /// </param>
    /// <returns>
    /// 当前语言日志行。
    /// </returns>
    private static string TranslateExecutionLogLine(string line)
        => TaktLocalizer.T(line);

    /// <summary>
    /// 按关键字过滤执行日志。
    /// </summary>
    /// <remarks>
    /// 查询前转半角并自动转换大小写，匹配时忽略大小写。
    /// </remarks>
    private void ApplyLogFilter()
    {
        var keyword = TaktKeyword.Canonical(LogKeyword);
        if (!string.Equals(LogKeyword, keyword, StringComparison.Ordinal))
            LogKeyword = keyword;
        ExecutionLogs.SetItems(_executionLogsAll.Where(MatchesLog));
    }

    /// <summary>
    /// 判断日志行是否命中当前关键字。
    /// </summary>
    /// <param name="line">
    /// 日志行。
    /// </param>
    /// <returns>
    /// 命中时为 true。
    /// </returns>
    /// <remarks>
    /// 比较前转半角，并忽略大小写。
    /// </remarks>
    private bool MatchesLog(string line)
        => TaktKeyword.Contains(line, LogKeyword);

    public void StopSchedule()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleToggle, out var denyStop))
        {
            ShowScheduleMessage(denyStop);
            return;
        }

        if (!CanToggleSchedule || !IsScheduleOn)
            return;

        _scheduler.Stop();
        IsScheduleOn = false;
        ScheduleStateText = TaktLocalizer.T("ui.text.notstarted.message");
        Message = "ui.text.timinghasstoppedmanualexecutionortestftpd62e0c.message";
        AppendExecutionLog(Message);
        _status.Set("ui.text.timerhasstopped.message", Message);
        _operLogService.Write("schedule", nameof(StopSchedule), JsonConvert.SerializeObject(new { action = "stop", time = ScheduleTimeText }, JsonOptions), Message, string.Empty, true, 0, true, _runtime.InitDb);
    }

    public void StartSchedule()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleToggle, out var denyStart))
        {
            ShowScheduleMessage(denyStart);
            return;
        }

        if (!CanToggleSchedule || IsScheduleOn)
            return;

        try
        {
            ScheduleTimeText = TaktLocalizer.T(TaktHangfireScheduler.DisplayText);
            _scheduler.Start();
            IsScheduleOn = _scheduler.IsStarted;
            if (!IsScheduleOn)
            {
                ScheduleStateText = TaktLocalizer.T("ui.text.notstarted.message");
                Message = "ui.text.scheduledstartfailed2.error";
                return;
            }

            ScheduleStateText = TaktLocalizer.T("ui.text.started.message");
            Message = "ui.text.timinghasbeenstartedprocessing.message" + TaktHangfireScheduler.DisplayText + "ui.text.compression.message" + TaktHangfireScheduler.CompressDisplayText + "ui.text.manualexecutionmanualcompressionandtestib9b362.fragment";
            AppendExecutionLog(Message);
            _status.Set("ui.text.timerhasbeenstarted.message", Message);
            _operLogService.Write("schedule", nameof(StartSchedule), JsonConvert.SerializeObject(new { action = "start", cron = TaktHangfireScheduler.Cron, times = TaktHangfireScheduler.DisplayText, compressCron = TaktHangfireScheduler.CompressCron, compressTimes = TaktHangfireScheduler.CompressDisplayText }, JsonOptions), Message, string.Empty, true, 0, true, _runtime.InitDb);
        }
        catch (Exception ex)
        {
            try
            {
                if (_scheduler.IsStarted)
                    _scheduler.Stop();
            }
            catch (Exception stopEx)
            {
                Serilog.Log.Warning(stopEx, "定时启动失败后停止调度失败");
            }

            IsScheduleOn = false;
            ScheduleStateText = TaktLocalizer.T("ui.text.notstarted.message");
            Message = "ui.text.scheduledstartfailed3.error" + TaktSecretSanitizer.Mask(ex.Message);
            _status.Set("ui.text.scheduledstartfailed.error", Message);
            _operLogService.Write("schedule", nameof(StartSchedule), JsonConvert.SerializeObject(new { action = "start", cron = TaktHangfireScheduler.Cron }, JsonOptions), string.Empty, ex.ToString(), false, 0, true, _runtime.InitDb, ex);
        }
    }

    public async Task RunManualAsync(DateTime rangeStart, DateTime rangeEnd)
    {
        if (!TryDemandRunPipeline(out var denyRun))
        {
            ShowScheduleMessage(denyRun);
            return;
        }

        if (!CanRunManual)
            return;
        if (rangeStart > rangeEnd)
        {
            ShowScheduleMessage("ui.text.thestarttimecannotbelaterthantheendtime.message");
            return;
        }

        IsBusy = true;
        Results.Clear();
        ClearExecutionLogs();
        AppendExecutionLog("ui.text.manualexecutionbeginstimeperiod.message" + TaktDateHelper.FormatDateTime(rangeStart) + " – " + TaktDateHelper.FormatDateTime(rangeEnd) + "。");
        Message = "ui.text.manualinternaldownloadanduploadtoftp.message";
        _status.Set("ui.text.dataprocessing.message");
        var watch = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => _serialService.Run(rangeStart, rangeEnd, AppendExecutionLog));
            if (result.Skipped)
            {
                _operLogService.Write("serial", nameof(RunManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", start = TaktDateHelper.FormatStamp(rangeStart), end = TaktDateHelper.FormatStamp(rangeEnd), outcome = "busy-skip" }, JsonOptions), string.Empty, result.Message, false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);
                Message = result.Message + "ui.text.operloghasbeenwritten.message";
                AppendExecutionLog(Message);
                _status.Set("ui.text.processingskipped.message", Message);
                return;
            }

            Results.Clear();
            foreach (var file in result.Files)
                Results.Add(file);

            var failed = result.Files.Any(x => x.Status == "ui.text.failed.error");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write("serial", nameof(RunManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", start = TaktDateHelper.FormatStamp(rangeStart), end = TaktDateHelper.FormatStamp(rangeEnd) }, JsonOptions), JsonConvert.SerializeObject(summaries, JsonOptions), failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "ui.text.failed.error")) : string.Empty, !failed, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);

            Message = result.Message + (failed
                ? "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error"
                : "ui.text.operlogandfileloghavebeenwritten.message");
            AppendExecutionLog(Message);
            _status.Set(failed ? "ui.text.processingfailed.error" : "ui.text.processingcompleted.success", Message);
        }
        catch (Exception ex)
        {
            _operLogService.Write("serial", nameof(RunManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", start = TaktDateHelper.FormatStamp(rangeStart), end = TaktDateHelper.FormatStamp(rangeEnd) }, JsonOptions), string.Empty, ex.ToString(), false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
            Message = TaktSecretSanitizer.Mask(ex.Message) + "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message";
            AppendExecutionLog(Message);
            _status.Set("ui.text.processingfailed.error", Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async Task RunCompressManualAsync(int year, int month)
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleCompress, out var denyCompress))
        {
            ShowScheduleMessage(denyCompress);
            return;
        }

        if (!_rbac.TryDemand(TaktPermCodes.ActionScheduleSend, out var denySend))
        {
            ShowScheduleMessage(denySend);
            return;
        }

        if (!CanCompress)
            return;

        IsBusy = true;
        Results.Clear();
        ClearExecutionLogs();
        var monthText = year.ToString("0000") + "-" + month.ToString("00");
        AppendExecutionLog("ui.text.manualcompressionbeginsmonth.message" + monthText + "。");
        Message = "ui.text.manualcompressioninprogress.message";
        _status.Set("ui.text.backupcompressing.message");
        var watch = Stopwatch.StartNew();
        try
        {
            var result = await Task.Run(() => _serialService.CompressMonth(year, month, AppendExecutionLog));
            if (result.Skipped)
            {
                _operLogService.Write("compress", nameof(RunCompressManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", year, month, outcome = "busy-skip" }, JsonOptions), string.Empty, result.Message, false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);
                Message = result.Message + "ui.text.operloghasbeenwritten.message";
                AppendExecutionLog(Message);
                _status.Set("ui.text.compressionskipped.message", Message);
                return;
            }

            _operLogService.Write("compress", nameof(RunCompressManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", year, month }, JsonOptions), JsonConvert.SerializeObject(result.ZipFiles, JsonOptions), string.Empty, true, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);

            Message = result.Message + "ui.text.operloghasbeenwritten.message";
            AppendExecutionLog(Message);
            _status.Set("ui.text.compressioncompleted.success", Message);
        }
        catch (Exception ex)
        {
            _operLogService.Write("compress", nameof(RunCompressManualAsync), JsonConvert.SerializeObject(new { trigger = "manual", year, month }, JsonOptions), string.Empty, ex.ToString(), false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
            Message = TaktSecretSanitizer.Mask(ex.Message) + "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message";
            AppendExecutionLog(Message);
            _status.Set("ui.text.compressionfailed.error", Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand(CanExecute = nameof(CanTestFtp))]
    private async Task TestFtpAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionFtpTest, out var denyFtp))
        {
            ShowScheduleMessage(denyFtp);
            return;
        }

        if (!CanTestFtp)
            return;

        IsBusy = true;
        Results.Clear();
        ClearExecutionLogs();
        AppendExecutionLog("ui.text.starttestingtheftpconnection.message");
        Message = "ui.text.testingftpconnection2.status";
        _status.Set("ui.text.testingftpconnection.message");
        var watch = Stopwatch.StartNew();
        try
        {
            var msg = await Task.Run(() =>
            {
                var options = _config.LoadFtp();
                return _ftp.TestConnection(options);
            });
            Message = msg;
            AppendExecutionLog(msg);
            _status.Set("ui.text.ftpconnectionsuccessful.success", msg);
            _operLogService.Write("ftp-test", nameof(TestFtpAsync), JsonConvert.SerializeObject(new { ftp = FtpSummary }, JsonOptions), msg, string.Empty, true, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);
        }
        catch (Exception ex)
        {
            Message = "ui.text.ftpconnectionfailed3.error" + ex.Message;
            AppendExecutionLog(Message);
            _status.Set("ui.text.ftpconnectionfailed2.error", Message);
            _operLogService.Write("ftp-test", nameof(TestFtpAsync), JsonConvert.SerializeObject(new { ftp = FtpSummary }, JsonOptions), string.Empty, ex.Message, false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 语言切换后刷新定时按钮、提示与状态文案。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnScheduleLanguageChanged(object? sender, EventArgs e)
    {
        OnPropertyChanged(nameof(ScheduleButtonText));
        OnPropertyChanged(nameof(ScheduleButtonToolTip));
        OnPropertyChanged(nameof(MessageText));
        RetranslateExecutionLogs();
        ScheduleTimeText = TaktLocalizer.T(TaktHangfireScheduler.DisplayText);
        CompressScheduleTimeText = TaktLocalizer.T(TaktHangfireScheduler.CompressDisplayText);
        ScheduleStateText = TaktLocalizer.T(IsScheduleOn ? "ui.text.started.message" : "ui.text.notstarted.message");
        LoadFtpTexts();
    }
}

