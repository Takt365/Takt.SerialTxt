// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktSystemLogViewModel.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：系统日志页：多标签查询操作日志与运行日志、文件日志。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.Controls;
using Takt.Wpf.Localization;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Takt.Wpf.ViewModels;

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
    /// 运行日志服务。
    /// </summary>
    private readonly ITaktRuntimeLogService _runtimeLogs;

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
    [NotifyCanExecuteChangedFor(nameof(SearchRuntimeCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetRuntimeCommand))]
    [NotifyCanExecuteChangedFor(nameof(SearchFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportOperCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportFileCommand))]
    [NotifyCanExecuteChangedFor(nameof(ExportRuntimeCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 操作日志分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtOperLogDto> OperLogs { get; } = new();

    /// <summary>
    /// 文件日志分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtFileLogDto> FileLogs { get; } = new();

    /// <summary>
    /// 运行日志分页。
    /// </summary>
    public TaktPagedSource<TaktRuntimeLogDto> RuntimeLogs { get; } = new();

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="operLogs">
    /// 操作日志服务。
    /// </param>
    /// <param name="fileLogs">
    /// 文件日志服务。
    /// </param>
    /// <param name="runtimeLogs">
    /// 运行日志服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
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
        ITaktRuntimeLogService runtimeLogs,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac,
        TaktRuntimeSettings runtime)
    {
        _operLogs = operLogs;
        _fileLogs = fileLogs;
        _runtimeLogs = runtimeLogs;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
        _runtime = runtime;
        TaktLocalizer.Changed += OnLogLanguageChanged;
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
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", "ui.text.insufficientpermissions.message");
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
            OperLogs.SetItems(await LoadOperLogsAsync());

            FileLogs.SetItems(await LoadFileLogsAsync());
            RuntimeLogs.SetItems(await LoadRuntimeLogsAsync());
            SetStatus(
                "ui.text.systemlogquerycompleted.success",
                "ui.text.logsquerycompletedoperationlogs.status" + OperLogs.Count + "ui.text.text259aa572.label" + "ui.text.filelogs.label" + FileLogs.Count + "ui.text.text259aa572.label" + "ui.text.runtimelogs.label" + RuntimeLogs.Count + "ui.text.ok.fragment");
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
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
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
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        await QueryOperAsync(demandQuery: false);
    }

    /// <summary>
    /// 查询运行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryRun))]
    private async Task SearchRuntimeAsync()
        => await QueryRuntimeAsync();

    /// <summary>
    /// 重置运行日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetRun))]
    private async Task ResetRuntimeAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogRunReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryRuntimeAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新运行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadRun))]
    private async Task ReloadRuntimeAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogRunReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        await QueryRuntimeAsync(demandQuery: false);
    }

    /// <summary>
    /// 查询文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQueryProcess))]
    private async Task SearchFileAsync()
        => await QueryExtraAsync();

    /// <summary>
    /// 重置文件日志关键字并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanResetProcess))]
    private async Task ResetFileAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogProcessReset, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        Keyword = string.Empty;
        await QueryExtraAsync(demandQuery: false);
    }

    /// <summary>
    /// 刷新文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReloadProcess))]
    private async Task ReloadFileAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLogProcessReload, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        await QueryExtraAsync(demandQuery: false);
    }

    /// <summary>
    /// 按当前关键字加载文件日志。
    /// </summary>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task QueryExtraAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogProcessQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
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
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.queryingfilelogs.status");
            var rows = await LoadFileLogsAsync();
            FileLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", "ui.text.logsquerycompletedfilelogs.status" + rows.Count + "ui.text.ok.fragment");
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
    /// 是否允许查询处理日志。
    /// </summary>
    /// <returns>
    /// 具备处理日志查询权限时为 true。
    /// </returns>
    private bool CanQueryProcess() => _rbac.Has(TaktPermCodes.ActionLogProcessQuery);

    /// <summary>
    /// 是否允许查询运行日志。
    /// </summary>
    /// <returns>
    /// 具备运行日志查询权限时为 true。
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
    /// 是否允许重置处理日志。
    /// </summary>
    /// <returns>
    /// 具备处理日志重置权限时为 true。
    /// </returns>
    private bool CanResetProcess() => _rbac.Has(TaktPermCodes.ActionLogProcessReset);

    /// <summary>
    /// 是否允许重置运行日志。
    /// </summary>
    /// <returns>
    /// 具备运行日志重置权限时为 true。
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
    /// 是否允许刷新处理日志。
    /// </summary>
    /// <returns>
    /// 具备处理日志刷新权限时为 true。
    /// </returns>
    private bool CanReloadProcess() => _rbac.Has(TaktPermCodes.ActionLogProcessReload);

    /// <summary>
    /// 是否允许刷新运行日志。
    /// </summary>
    /// <returns>
    /// 具备运行日志刷新权限时为 true。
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
    /// 是否允许导出处理日志。
    /// </summary>
    /// <returns>
    /// 空闲且具备处理日志导出权限时为 true。
    /// </returns>
    private bool CanExportProcess() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogProcessExport);

    /// <summary>
    /// 是否允许导出运行日志。
    /// </summary>
    /// <returns>
    /// 空闲且具备运行日志导出权限时为 true。
    /// </returns>
    private bool CanExportRun() => !IsBusy && _rbac.Has(TaktPermCodes.ActionLogRunExport);

    /// <summary>
    /// 是否具备任一日志查询权限。
    /// </summary>
    /// <returns>
    /// 任一日志页签可查询时为 true。
    /// </returns>
    private bool HasAnyLogQuery()
        => CanQueryOper() || CanQueryProcess() || CanQueryRun();

    /// <summary>
    /// 导出操作日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportOper))]
    private async Task ExportOperAsync()
        => await ExportLogAsync(
            "ui.text.operationlog.title",
            OperLogs,
            async () => (await _operLogs.GetSerialTxtOperLogListAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _operLogs.ExportSerialTxtOperLogAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword }, "ui.text.operationlog.title"),
            MapOperExport);

    /// <summary>
    /// 导出文件日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportProcess))]
    private async Task ExportFileAsync()
        => await ExportLogAsync(
            "ui.text.filelog.title",
            FileLogs,
            async () => (await _fileLogs.GetSerialTxtFileLogListAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _fileLogs.ExportSerialTxtFileLogAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword }, "ui.text.filelog.title"),
            MapFileExport);

    /// <summary>
    /// 导出运行日志。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExportRun))]
    private async Task ExportRuntimeAsync()
        => await ExportLogAsync(
            "ui.text.runtimelog.title",
            RuntimeLogs,
            async () => (await _runtimeLogs.GetRuntimeLogListAsync(new TaktRuntimeLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 1 })).TotalCount,
            () => _runtimeLogs.ExportRuntimeLogAsync(new TaktRuntimeLogQueryDto { Keyword = Keyword }, "ui.text.runtimelog.title"),
            MapRuntimeExport);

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
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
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
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.queryingoperationlogs.status");
            var rows = await LoadOperLogsAsync();
            OperLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", "ui.text.logsquerycompletedoperationlogs.status" + rows.Count + "ui.text.ok.fragment");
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
    /// 按当前关键字加载运行日志。
    /// </summary>
    /// <returns>
    /// 查询任务。
    /// </returns>
    private async Task QueryRuntimeAsync(bool demandQuery = true)
    {
        if (demandQuery && !_rbac.TryDemand(TaktPermCodes.ActionLogRunQuery, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
            return;
        }

        try
        {
            IsBusy = true;
            var normalized = TaktKeyword.Canonical(Keyword);
            if (!string.Equals(Keyword, normalized, StringComparison.Ordinal))
                Keyword = normalized;
            SetStatus("ui.text.queryingsystemlog.status", "ui.text.queryingruntimelogs.status");
            var rows = await LoadRuntimeLogsAsync();
            RuntimeLogs.SetItems(rows);
            SetStatus("ui.text.systemlogquerycompleted.success", "ui.text.logsquerycompletedruntimelogs.status" + rows.Count + "ui.text.ok.fragment");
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
        var items = (await _operLogs.GetSerialTxtOperLogListAsync(new TaktSerialTxtOperLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
        foreach (var row in items)
            TranslateOperLog(row);
        return items;
    }

    /// <summary>
    /// 读取文件日志。
    /// </summary>
    /// <returns>
    /// 最近的文件日志。
    /// </returns>
    private async Task<IReadOnlyList<TaktSerialTxtFileLogDto>> LoadFileLogsAsync()
    {
        var items = (await _fileLogs.GetSerialTxtFileLogListAsync(new TaktSerialTxtFileLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
        foreach (var row in items)
            TranslateFileLog(row);
        return items;
    }

    /// <summary>
    /// 读取运行日志。
    /// </summary>
    /// <returns>
    /// 最近的运行日志。
    /// </returns>
    private async Task<IReadOnlyList<TaktRuntimeLogDto>> LoadRuntimeLogsAsync()
    {
        var items = (await _runtimeLogs.GetRuntimeLogListAsync(new TaktRuntimeLogQueryDto { Keyword = Keyword, PageIndex = 1, PageSize = 200 })).Items;
        foreach (var row in items)
            row.Message = TaktLocalizer.T(row.Message);
        return items;
    }

    /// <summary>
    /// 把操作日志中的翻译键展开为当前语言。
    /// </summary>
    /// <param name="row">
    /// 操作日志行。
    /// </param>
    private static void TranslateOperLog(TaktSerialTxtOperLogDto row)
    {
        row.OperStatusText = TaktLocalizer.T(row.OperStatusText);
        row.ErrorMsg = TaktLocalizer.T(row.ErrorMsg);
        row.RequestParam = TaktLocalizer.T(row.RequestParam);
        row.JsonResult = TaktLocalizer.T(row.JsonResult);
    }

    /// <summary>
    /// 把文件日志中的翻译键展开为当前语言。
    /// </summary>
    /// <param name="row">
    /// 文件日志行。
    /// </param>
    private static void TranslateFileLog(TaktSerialTxtFileLogDto row)
    {
        row.OperStatusText = TaktLocalizer.T(row.OperStatusText);
        row.Message = TaktLocalizer.T(row.Message);
    }

    /// <summary>
    /// 语言切换后重新查询日志，使列表显示当前语言。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private async void OnLogLanguageChanged(object? sender, EventArgs e)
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
            "ui.text.operationlog.title" => TaktPermCodes.ActionLogOperExport,
            "ui.text.filelog.title" => TaktPermCodes.ActionLogProcessExport,
            _ => TaktPermCodes.ActionLogRunExport
        };
        if (!_rbac.TryDemand(exportPerm, out var deny))
        {
            await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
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
            SetStatus(label + "ui.text.text23760116.success", message);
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
    /// 把运行日志映射为导出行。
    /// </summary>
    /// <param name="rows">
    /// 列表行。
    /// </param>
    /// <returns>
    /// 导出行。
    /// </returns>
    private static List<TaktRuntimeLogExportDto> MapRuntimeExport(IReadOnlyList<TaktRuntimeLogDto> rows)
        => rows.Select(row => new TaktRuntimeLogExportDto
        {
            FileName = row.FileName,
            LineNo = row.LineNo,
            LoggedAt = row.LoggedAt,
            Level = row.Level,
            Message = TaktLocalizer.T(row.Message)
        }).ToList();
}

