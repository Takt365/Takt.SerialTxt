// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktSystemLogViewModel.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：系统日志页：多标签查询登录日志、操作日志、文件日志、执行日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Services;
using Takt.Serial.Controls;
using Takt.Serial.Localization;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 系统日志 ViewModel。
/// </summary>
public partial class TaktSystemLogViewModel : ObservableObject
{
    /// <summary>
    /// 操作日志服务。
    /// </summary>
    private readonly ITaktSerialTxtOperLogService _operLogs;

    /// <summary>
    /// 文件日志服务。
    /// </summary>
    private readonly ITaktSerialTxtFileLogService _fileLogs;

    /// <summary>
    /// 登录日志服务。
    /// </summary>
    private readonly ITaktSerialTxtLoginLogService _loginLogs;

    /// <summary>
    /// 执行日志服务。
    /// </summary>
    private readonly ITaktSerialTxtRunLogService _runLogs;

    /// <summary>
    /// 状态栏服务。
    /// </summary>
    private readonly ITaktAppStatusService _appStatus;

    /// <summary>
    /// 对话框服务。
    /// </summary>
    private readonly ITaktDialogService _dialogs;

    /// <summary>
    /// 权限服务。
    /// </summary>
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 日志维护服务。
    /// </summary>
    private readonly ITaktLogMaintenanceService _logMaintenance;

    /// <summary>
    /// 启动时解析出的运行时连接。
    /// </summary>
    private readonly TaktRuntimeSettings _runtime;

    /// <summary>
    /// 是否已首次加载。
    /// </summary>
    private bool _loaded;

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string Keyword { get; set; } = string.Empty;

    /// <summary>
    /// 忙碌。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchOperCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetOperCommand))]
    [NotifyCanExecuteChangedFor(nameof(SearchRunCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetRunCommand))]
    [NotifyCanExecuteChangedFor(nameof(SearchFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(SearchLoginCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetLoginCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadLoginCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportLoginCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportOperCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportRunCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteLoginCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteRunCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteOperCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteFileCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 登录日志列表。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtLoginLogDto> LoginLogs { get; } = new();

    /// <summary>
    /// 操作日志分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtOperLogDto> OperLogs { get; } = new();

    /// <summary>
    /// 文件日志分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtFileLogDto> FileLogs { get; } = new();

    /// <summary>
    /// 执行日志分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtRunLogDto> RunLogs { get; } = new();

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="operLogs">
    /// 操作日志服务。
    /// </param>
    /// <param name="fileLogs">
    /// 文件日志服务。
    /// </param>
    /// <param name="loginLogs">
    /// 登录日志服务。
    /// </param>
    /// <param name="runLogs">
    /// 执行日志服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
    /// </param>
    /// <param name="logMaintenance">
    /// 日志维护服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="runtime">
    /// 运行时连接串。
    /// </param>
    public TaktSystemLogViewModel(
        ITaktSerialTxtOperLogService operLogs,
        ITaktSerialTxtFileLogService fileLogs,
        ITaktSerialTxtLoginLogService loginLogs,
        ITaktSerialTxtRunLogService runLogs,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktLogMaintenanceService logMaintenance,
        ITaktRbacService rbac,
        TaktRuntimeSettings runtime)
    {
        _operLogs = operLogs;
        _fileLogs = fileLogs;
        _loginLogs = loginLogs;
        _runLogs = runLogs;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
        _logMaintenance = logMaintenance;
        _runtime = runtime;
        TaktLocalizer.Changed += OnLogCultureChanged;
    }

    /// <summary>
    /// 首次进入时加载各标签。
    /// </summary>
    public async Task EnsureLoadedAsync()
    {
        if (_loaded)
            return;
        _loaded = true;
        await SearchAllAsync(demandQuery: false);
    }

    /// <summary>
    /// 查询全部标签。
    /// </summary>
    /// <param name="demandQuery">
    /// 为 true 时校验系统日志查询权限；首次进入页面传入 false。
    /// </param>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task SearchAllAsync(bool demandQuery = true)
    {
        if (demandQuery && !HasAnyLogQuery())
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", "ui.text.insufficientperms.message");
            return;
        }

        string connectionString;
        try
        {
            connectionString = _runtime.ConnectionString;
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.connectionfailed.error", ex.Message);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.queryinglogs.status");
            LoginLogs.SetItems(await LoadLoginLogsAsync());
            OperLogs.SetItems(await LoadOperLogsAsync());

            FileLogs.SetItems(await LoadFileLogsAsync());
            RunLogs.SetItems(await LoadRunLogsAsync());
            SetStatus(
                "ui.text.systemlogquerycompleted.success",
                TaktLocalizer.Fill(
                    "ui.text.logqueryallcompleted.status",
                    ("login", LoginLogs.Count.ToString()),
                    ("oper", OperLogs.Count.ToString()),
                    ("file", FileLogs.Count.ToString()),
                    ("run", RunLogs.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.systemlogqueryfailed.error", ex.Message);
            SetStatus("ui.text.systemlogqueryfailed.error", "ui.text.logsqueryfailed.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 查询操作日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryOper))]
    private async Task SearchOperAsync()
        => await QueryOperAsync();

    /// <summary>
    /// 重置操作日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetOper))]
    private async Task ResetOperAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogOperReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryOperAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新操作日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadOper))]
    private async Task ReloadOperAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogOperReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        await QueryOperAsync(demandQuery: false);
    }

    /// <summary>
    /// 查询执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryRun))]
    private async Task SearchRunAsync()
        => await QueryRunAsync();

    /// <summary>
    /// 重置执行日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetRun))]
    private async Task ResetRunAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogRunReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryRunAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadRun))]
    private async Task ReloadRunAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogRunReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        await QueryRunAsync(demandQuery: false);
    }

    /// <summary>
    /// 查询文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryFile))]
    private async Task SearchFileAsync()
        => await QueryFileAsync();

    /// <summary>
    /// 重置文件日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetFile))]
    private async Task ResetFileAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogFileReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryFileAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadFile))]
    private async Task ReloadFileAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogFileReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        await QueryFileAsync(demandQuery: false);
    }

    /// <summary>
    /// 按当前关键字加载文件日志。
    /// </summary>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task QueryFileAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogFileQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        string connectionString;
        try
        {
            connectionString = _runtime.ConnectionString;
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.connectionfailed.error", ex.Message);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.filelogquerying.status");
            var rows = await LoadFileLogsAsync();
            FileLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", TaktLocalizer.Fill("ui.text.logquerycompleted.status", ("name", "ui.text.filelog.title"), ("count", rows.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.systemlogqueryfailed.error", ex.Message);
            SetStatus("ui.text.systemlogqueryfailed.error", "ui.text.logsqueryfailed.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 是否允许查询操作日志。
    /// </summary>
    /// <returns>
    /// 具备操作日志查询权限时为 true。
    /// </returns>
    private bool CanQueryOper() => _rbac.Has(TaktPermCodes.ActionLogOperQuery);

    /// <summary>
    /// 是否允许查询文件日志。
    /// </summary>
    /// <returns>
    /// 具备文件日志查询权限时为 true。
    /// </returns>
    private bool CanQueryFile() => _rbac.Has(TaktPermCodes.ActionLogFileQuery);

    /// <summary>
    /// 是否允许查询执行日志。
    /// </summary>
    /// <returns>
    /// 具备执行日志查询权限时为 true。
    /// </returns>
    private bool CanQueryRun() => _rbac.Has(TaktPermCodes.ActionLogRunQuery);

    /// <summary>
    /// 是否允许重置操作日志。
    /// </summary>
    /// <returns>
    /// 具备操作日志重置权限时为 true。
    /// </returns>
    private bool CanResetOper() => _rbac.Has(TaktPermCodes.ActionLogOperReset);

    /// <summary>
    /// 是否允许重置文件日志。
    /// </summary>
    /// <returns>
    /// 具备文件日志重置权限时为 true。
    /// </returns>
    private bool CanResetFile() => _rbac.Has(TaktPermCodes.ActionLogFileReset);

    /// <summary>
    /// 是否允许重置执行日志。
    /// </summary>
    /// <returns>
    /// 具备执行日志重置权限时为 true。
    /// </returns>
    private bool CanResetRun() => _rbac.Has(TaktPermCodes.ActionLogRunReset);

    /// <summary>
    /// 是否允许刷新操作日志。
    /// </summary>
    /// <returns>
    /// 具备操作日志刷新权限时为 true。
    /// </returns>
    private bool CanReloadOper() => _rbac.Has(TaktPermCodes.ActionLogOperReload);

    /// <summary>
    /// 是否允许刷新文件日志。
    /// </summary>
    /// <returns>
    /// 具备文件日志刷新权限时为 true。
    /// </returns>
    private bool CanReloadFile() => _rbac.Has(TaktPermCodes.ActionLogFileReload);

    /// <summary>
    /// 是否允许刷新执行日志。
    /// </summary>
    /// <returns>
    /// 具备执行日志刷新权限时为 true。
    /// </returns>
    private bool CanReloadRun() => _rbac.Has(TaktPermCodes.ActionLogRunReload);

    /// <summary>
    /// 是否允许导出操作日志。
    /// </summary>
    /// <returns>
    /// 空闲且具备操作日志导出权限时为 true。
    /// </returns>
    private bool CanExportOper() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogOperExport);

    /// <summary>
    /// 是否允许导出文件日志。
    /// </summary>
    /// <returns>
    /// 空闲且具备文件日志导出权限时为 true。
    /// </returns>
    private bool CanExportFile() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogFileExport);

    /// <summary>
    /// 是否允许导出执行日志。
    /// </summary>
    /// <returns>
    /// 空闲且具备执行日志导出权限时为 true。
    /// </returns>
    private bool CanExportRun() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogRunExport);

    /// <summary>
    /// 是否具备任一日志查询权限。
    /// </summary>
    /// <returns>
    /// 任一日志页签可查询时为 true。
    /// </returns>
    private bool HasAnyLogQuery()
        => CanQueryLogin() || CanQueryOper() || CanQueryFile() || CanQueryRun();

    /// <summary>
    /// 导出操作日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportOper))]
    private async Task ExportOperAsync()
        => await ExportLogAsync(
            "ui.text.operlog.title",
            OperLogs,
            async () => (await _operLogs.GetSerialTxtOperLogListAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _operLogs.ExportSerialTxtOperLogAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword }, "ui.text.operlog.title"),
            MapOperExport);

    /// <summary>
    /// 导出文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportFile))]
    private async Task ExportFileAsync()
        => await ExportLogAsync(
            "ui.text.filelog.title",
            FileLogs,
            async () => (await _fileLogs.GetSerialTxtFileLogListAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _fileLogs.ExportSerialTxtFileLogAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword }, "ui.text.filelog.title"),
            MapFileExport);

    /// <summary>
    /// 导出执行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportRun))]
    private async Task ExportRunAsync()
        => await ExportLogAsync(
            "ui.text.runlog.title",
            RunLogs,
            async () => (await _runLogs.GetSerialTxtRunLogListAsync(new TaktSerialTxtRunLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _runLogs.ExportSerialTxtRunLogAsync(new TaktSerialTxtRunLogQueryDto { Keyword = Keyword }, "ui.text.runlog.title"),
            MapRunExport);

    /// <summary>
    /// 按当前关键字加载操作日志。
    /// </summary>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task QueryOperAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogOperQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        string connectionString;
        try
        {
            connectionString = _runtime.ConnectionString;
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.connectionfailed.error", ex.Message);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.operlogquerying.status");
            var rows = await LoadOperLogsAsync();
            OperLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", TaktLocalizer.Fill("ui.text.logquerycompleted.status", ("name", "ui.text.operlog.title"), ("count", rows.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.systemlogqueryfailed.error", ex.Message);
            SetStatus("ui.text.systemlogqueryfailed.error", "ui.text.logsqueryfailed.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 按当前关键字加载执行日志。
    /// </summary>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task QueryRunAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogRunQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.runlogquerying.status");
            var rows = await LoadRunLogsAsync();
            RunLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", TaktLocalizer.Fill("ui.text.logquerycompleted.status", ("name", "ui.text.runlog.title"), ("count", rows.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.systemlogqueryfailed.error", ex.Message);
            SetStatus("ui.text.systemlogqueryfailed.error", "ui.text.logsqueryfailed.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 读取操作日志。
    /// </summary>
    /// <returns>
    /// 最近的操作日志。
    /// </returns>
    private async Task<IReadOnlyList<TaktSerialTxtOperLogDto>> LoadOperLogsAsync()
    {
        return (await _operLogs.GetSerialTxtOperLogListAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
    }

    /// <summary>
    /// 读取文件日志。
    /// </summary>
    /// <returns>
    /// 最近的文件日志。
    /// </returns>
    private async Task<IReadOnlyList<TaktSerialTxtFileLogDto>> LoadFileLogsAsync()
    {
        return (await _fileLogs.GetSerialTxtFileLogListAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
    }

    /// <summary>
    /// 读取执行日志。
    /// </summary>
    /// <returns>
    /// 最近的执行日志。
    /// </returns>
    private async Task<IReadOnlyList<TaktSerialTxtRunLogDto>> LoadRunLogsAsync()
    {
        return (await _runLogs.GetSerialTxtRunLogListAsync(new TaktSerialTxtRunLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
    }

    /// <summary>
    /// 语言切换后重新查询日志。表格单元格保持库中原文。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private async void OnLogCultureChanged(object? sender, EventArgs e)
    {
        if (!_loaded)
            return;
        await SearchAllAsync(demandQuery: false);
    }

    /// <summary>
    /// 写入状态栏。
    /// </summary>
    /// <param name="status">
    /// 短文案。
    /// </param>
    /// <param name="detail">
    /// 完整说明。
    /// </param>
    private void SetStatus(string status, string? detail = null)
    {
        _appStatus.Set(status, TaktStringHelper.IsNullOrWhiteSpace(detail) ? status : detail);
    }

    /// <summary>
    /// 查询登录日志。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanQueryLogin))]
    private async Task SearchLoginAsync()
        => await QueryLoginAsync();

    /// <summary>
    /// 重置条件并查询登录日志。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanResetLogin))]
    private async Task ResetLoginAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogLoginReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryLoginAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新登录日志。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanReloadLogin))]
    private async Task ReloadLoginAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogLoginReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        await QueryLoginAsync(demandQuery: false);
    }

    /// <summary>
    /// 导出登录日志。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanExportLogin))]
    private async Task ExportLoginAsync()
        => await ExportLogAsync(
            "ui.text.loginlog.title",
            LoginLogs,
            async () => (await _loginLogs.GetSerialTxtLoginLogListAsync(new TaktSerialTxtLoginLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _loginLogs.ExportSerialTxtLoginLogAsync(new TaktSerialTxtLoginLogQueryDto { Keyword = Keyword }, "ui.text.loginlog.title"),
            MapLoginExport);

    /// <summary>
    /// 是否允许查询登录日志。
    /// </summary>
    /// <returns>
    /// 允许为 true。
    /// </returns>
    private bool CanQueryLogin() => _rbac.Has(TaktPermCodes.ActionLogLoginQuery);

    /// <summary>
    /// 是否允许重置登录日志。
    /// </summary>
    /// <returns>
    /// 允许为 true。
    /// </returns>
    private bool CanResetLogin() => _rbac.Has(TaktPermCodes.ActionLogLoginReset);

    /// <summary>
    /// 是否允许刷新登录日志。
    /// </summary>
    /// <returns>
    /// 允许为 true。
    /// </returns>
    private bool CanReloadLogin() => _rbac.Has(TaktPermCodes.ActionLogLoginReload);

    /// <summary>
    /// 是否允许导出登录日志。
    /// </summary>
    /// <returns>
    /// 允许为 true。
    /// </returns>
    private bool CanExportLogin() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogLoginExport);

    /// <summary>
    /// 执行登录日志查询。
    /// </summary>
    /// <param name="demandQuery">
    /// 是否校验查询权限。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private async Task QueryLoginAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogLoginQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.loginlogquerying.status");
            var rows = await LoadLoginLogsAsync();
            LoginLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", TaktLocalizer.Fill("ui.text.logquerycompleted.status", ("name", "ui.text.loginlog.title"), ("count", rows.Count.ToString())));
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.systemlogqueryfailed.error", ex.Message);
            SetStatus("ui.text.systemlogqueryfailed.error", "ui.text.logsqueryfailed.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 读取最近 200 条登录日志。
    /// </summary>
    /// <returns>
    /// 登录日志列表。
    /// </returns>
    private async Task<IReadOnlyList<TaktSerialTxtLoginLogDto>> LoadLoginLogsAsync()
    {
        return (await _loginLogs.GetSerialTxtLoginLogListAsync(new TaktSerialTxtLoginLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
    }

    /// <summary>
    /// 映射当前页登录日志导出行。
    /// </summary>
    /// <param name="rows">
    /// 当前页记录。
    /// </param>
    /// <returns>
    /// 导出行。
    /// </returns>
    private static List<TaktSerialTxtLoginLogExportDto> MapLoginExport(IReadOnlyList<TaktSerialTxtLoginLogDto> rows)
        => rows.Select(row => new TaktSerialTxtLoginLogExportDto
        {
            Id = row.Id,
            LoginAt = row.LoginAt,
            UserCode = row.UserCode,
            LoginType = row.LoginType,
            LoginStatusText = row.LoginStatusText,
            LoginMessage = row.LoginMessage,
            LoginIp = row.LoginIp,
            LogoutAt = row.LogoutAt,
            ElapsedMs = row.ElapsedMs,
            SystemUser = row.SystemUser,
            MachineName = row.MachineName,
            HostName = row.HostName,
            MacAddr = row.MacAddr,
            SystemInfo = row.SystemInfo,
            OsUiCulture = row.OsUiCulture,
            CpuId = row.CpuId,
            Framework = row.Framework,
            AppVersion = row.AppVersion,
            SessionId = row.SessionId
        }).ToList();

    /// <summary>
    /// 导出日志 Excel。
    /// </summary>
    /// <typeparam name="TDto">
    /// 列表传输对象。
    /// </typeparam>
    /// <typeparam name="TExport">
    /// 导出传输对象。
    /// </typeparam>
    /// <param name="label">
    /// 日志名称。
    /// </param>
    /// <param name="source">
    /// 当前分页源。
    /// </param>
    /// <param name="loadAllCountAsync">
    /// 读取全部行数。
    /// </param>
    /// <param name="exportAllAsync">
    /// 导出全部匹配行。
    /// </param>
    /// <param name="mapCurrent">
    /// 把当前页映射为导出行。
    /// </param>
    private async Task ExportLogAsync<TDto, TExport>(
        string label,
        TaktPagedSource<TDto> source,
        Func<Task<int>> loadAllCountAsync,
        Func<Task<(string fileName, byte[] fileContent)>> exportAllAsync,
        Func<IReadOnlyList<TDto>, IReadOnlyList<TExport>> mapCurrent)
    {
        var exportPerm = label switch
        {
            "ui.text.loginlog.title" => TaktPermCodes.ActionLogLoginExport,
            "ui.text.operlog.title" => TaktPermCodes.ActionLogOperExport,
            "ui.text.filelog.title" => TaktPermCodes.ActionLogFileExport,
            _ => TaktPermCodes.ActionLogRunExport
        };
        if (!_rbac.TryDemand(exportPerm, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        var currentRows = mapCurrent(source.PageItems.ToList());
        var allCount = await loadAllCountAsync();
        if (allCount == 0)
        {
            await _dialogs.ShowInfoAsync("ui.text.export.label", "ui.text.pleasequerythedatafirstandthenexportit.message");
            return;
        }

        var choice = await _dialogs.ShowExportAsync("ui.text.export.label", "ui.text.pleaseselecttheexportscope.required", allCount, currentRows.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            SetStatus("ui.text.exportcanceled.message" + label, "ui.text.exportcanceled.message" + label + "。");
            return;
        }

        if (choice == TaktExportDialogChoice.Current && currentRows.Count == 0)
        {
            await _dialogs.ShowInfoAsync("ui.text.export.label", "ui.text.therearenoexportablerecordsforthecurrentpage.message");
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Stamp(label),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            SetStatus("ui.text.exportcanceled.message" + label, "ui.text.exportcanceled.message" + label + "。");
            return;
        }

        try
        {
            IsBusy = true;
            byte[] content;
            int count;
            if (choice == TaktExportDialogChoice.Current)
            {
                content = TaktExcelHelper.BuildExport(currentRows, label, null).fileContent;
                count = currentRows.Count;
            }
            else
            {
                content = (await exportAllAsync()).fileContent;
                count = allCount;
            }

            await File.WriteAllBytesAsync(file.Path, content);
            var message = "ui.text.exportsuccessful.success" + count + "ui.text.records.fragment" + file.Path;
            SetStatus(label + "ui.text.exported.success", message);
            await _dialogs.ShowInfoAsync("ui.text.exportresults.message", message);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.exportfailed.error", ex.Message);
            SetStatus("ui.text.export.label" + label + "ui.text.failed.error", "ui.text.export.label" + label + "ui.text.failure.error" + ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 把操作日志映射为导出行。
    /// </summary>
    /// <param name="rows">
    /// 列表行。
    /// </param>
    /// <returns>
    /// 导出行。
    /// </returns>
    private static List<TaktSerialTxtOperLogExportDto> MapOperExport(IReadOnlyList<TaktSerialTxtOperLogDto> rows)
        => rows.Select(row => new TaktSerialTxtOperLogExportDto
        {
            Id = row.Id,
            CreatedAt = row.CreatedAt,
            OperModule = row.OperModule,
            OperUser = row.OperUser,
            OperIp = row.OperIp,
            OperTime = row.OperTime,
            OperType = row.OperType,
            OperMethod = row.OperMethod,
            OperStatusText = TaktLocalizer.T(row.OperStatusText),
            ElapsedMs = row.ElapsedMs,
            CreatedBy = row.CreatedBy,
            MachineName = row.MachineName,
            ErrorMsg = TaktLocalizer.T(row.ErrorMsg),
            RequestParam = TaktLocalizer.T(row.RequestParam),
            JsonResult = TaktLocalizer.T(row.JsonResult),
            ExtField = row.ExtField,
            Remark = row.Remark
        }).ToList();

    /// <summary>
    /// 把文件日志映射为导出行。
    /// </summary>
    /// <param name="rows">
    /// 列表行。
    /// </param>
    /// <returns>
    /// 导出行。
    /// </returns>
    private static List<TaktSerialTxtFileLogExportDto> MapFileExport(IReadOnlyList<TaktSerialTxtFileLogDto> rows)
        => rows.Select(row => new TaktSerialTxtFileLogExportDto
        {
            Id = row.Id,
            CreatedAt = row.CreatedAt,
            RemoteFileName = row.RemoteFileName,
            BackupFileName = row.BackupFileName,
            TargetTable = row.TargetTable,
            RowCount = row.RowCount,
            Inserted = row.Inserted,
            Updated = row.Updated,
            ElapsedMs = row.ElapsedMs,
            OperStatusText = TaktLocalizer.T(row.OperStatusText),
            CreatedBy = row.CreatedBy,
            Message = TaktLocalizer.T(row.Message),
            ExtField = row.ExtField,
            Remark = row.Remark
        }).ToList();

    /// <summary>
    /// 把执行日志映射为导出行。
    /// </summary>
    /// <param name="rows">
    /// 列表行。
    /// </param>
    /// <returns>
    /// 导出行。
    /// </returns>
    private static List<TaktSerialTxtRunLogExportDto> MapRunExport(IReadOnlyList<TaktSerialTxtRunLogDto> rows)
        => rows.Select(row => new TaktSerialTxtRunLogExportDto
        {
            Id = row.Id,
            LoggedAt = row.LoggedAt,
            LogLevel = row.LogLevel,
            LogSource = row.LogSource,
            LogMessage = TaktLocalizer.T(row.LogMessage),
            ExceptionText = row.ExceptionText,
            UserCode = row.UserCode,
            MachineName = row.MachineName,
            LogIp = row.LogIp,
            ProcessId = row.ProcessId,
            ThreadId = row.ThreadId,
            AppVersion = row.AppVersion,
            SessionId = row.SessionId
        }).ToList();

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <param name="days">
    /// 保留天数；0 表示全部删除。
    /// </param>
    /// <returns>
    /// 删除任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDeleteLogin))]
    private async Task DeleteLoginAsync(string days)
        => await DeleteLogsAsync(TaktLogKind.Login, TaktPermCodes.ActionLogLoginDelete, "ui.text.loginlog.title", days, null, () => QueryLoginAsync(demandQuery: false));

    /// <summary>
    /// 是否允许删除登录日志。
    /// </summary>
    /// <returns>
    /// 空闲且有删除权限时为 true。
    /// </returns>
    private bool CanDeleteLogin(string? days) => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogLoginDelete);

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <param name="days">
    /// 保留天数；0 表示全部删除。
    /// </param>
    /// <returns>
    /// 删除任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDeleteRun))]
    private async Task DeleteRunAsync(string days)
        => await DeleteLogsAsync(TaktLogKind.Run, TaktPermCodes.ActionLogRunDelete, "ui.text.runlog.title", days, null, () => QueryRunAsync(demandQuery: false));

    /// <summary>
    /// 是否允许删除执行日志。
    /// </summary>
    /// <returns>
    /// 空闲且有删除权限时为 true。
    /// </returns>
    private bool CanDeleteRun(string? days) => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogRunDelete);

    /// <summary>
    /// 删除操作日志。
    /// </summary>
    /// <param name="days">
    /// 保留天数；0 表示全部删除。
    /// </param>
    /// <returns>
    /// 删除任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDeleteOper))]
    private async Task DeleteOperAsync(string days)
        => await DeleteLogsAsync(TaktLogKind.Oper, TaktPermCodes.ActionLogOperDelete, "ui.text.operlog.title", days, null, () => QueryOperAsync(demandQuery: false));

    /// <summary>
    /// 是否允许删除操作日志。
    /// </summary>
    /// <returns>
    /// 空闲且有删除权限时为 true。
    /// </returns>
    private bool CanDeleteOper(string? days) => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogOperDelete);

    /// <summary>
    /// 删除文件日志。
    /// </summary>
    /// <param name="days">
    /// 保留天数；0 表示全部删除。
    /// </param>
    /// <returns>
    /// 删除任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDeleteFile))]
    private async Task DeleteFileAsync(string days)
        => await DeleteLogsAsync(TaktLogKind.File, TaktPermCodes.ActionLogFileDelete, "ui.text.filelog.title", days, null, () => QueryFileAsync(demandQuery: false));

    /// <summary>
    /// 是否允许删除文件日志。
    /// </summary>
    /// <returns>
    /// 空闲且有删除权限时为 true。
    /// </returns>
    private bool CanDeleteFile(string? days) => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogFileDelete);

    /// <summary>
    /// 确认后删除指定范围的日志并刷新列表。
    /// </summary>
    /// <param name="kind">
    /// 日志类别。
    /// </param>
    /// <param name="permission">
    /// 删除权限编码。
    /// </param>
    /// <param name="title">
    /// 日志名称翻译键。
    /// </param>
    /// <param name="days">
    /// 保留天数；0 表示全部删除。
    /// </param>
    /// <param name="note">
    /// 确认框注意事项；为空时使用默认提示。
    /// </param>
    /// <param name="reloadAsync">
    /// 刷新当前日志列表。
    /// </param>
    /// <returns>
    /// 删除任务。
    /// </returns>
    /// <remarks>
    /// 删除范围为整张日志表，不受查询关键字影响。
    /// </remarks>
    private async Task DeleteLogsAsync(TaktLogKind kind, string permission, string title, string days, string? note, Func<Task> reloadAsync)
    {
        if (!_rbac.TryDemand(permission, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
            return;
        }

        try
        {
            IsBusy = true;
            var keepDays = int.Parse(days, System.Globalization.CultureInfo.InvariantCulture);
            DateTime? cutoff = keepDays > 0 ? DateTime.Now.AddDays(-keepDays) : null;
            var count = await _logMaintenance.CountLogsAsync(kind, cutoff);
            if (count == 0)
            {
                await _dialogs.ShowInfoAsync("ui.text.delete.label", "ui.text.deletelog.empty");
                return;
            }

            var confirm = TaktLocalizer.Fill(
                cutoff is null ? "ui.text.deletelogall.confirm" : "ui.text.deletelogbefore.confirm",
                ("name", title),
                ("days", days),
                ("count", count.ToString()));
            if (!await _dialogs.ConfirmAsync("ui.text.delete.label", confirm, note: note))
                return;

            var deleted = await _logMaintenance.DeleteLogsAsync(kind, cutoff);
            await reloadAsync();
            var message = TaktLocalizer.Fill("ui.text.deletelog.success", ("count", deleted.ToString()));
            SetStatus(message);
            await _dialogs.ShowInfoAsync("ui.text.delete.label", message);
        }
        catch (Exception ex)
        {
            SetStatus("ui.text.deletelog.error", ex.Message);
            await _dialogs.ShowErrorAsync("ui.text.deletelog.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }
}

