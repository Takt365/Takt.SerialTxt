// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktSerialReportViewModel.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表按日期和处理时段查询、分页与下载。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mapster;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Helpers;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Controls;
using Takt.Serial.Localization;
using Takt.Serial.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 序号报表。
/// </summary>
/// <remarks>
/// 查询时段与处理时段相同：上午 080000–133000，下午 133001–235959。
/// PeriodIndex：0=上午，1=下午。
/// </remarks>
public partial class TaktSerialReportViewModel : ObservableObject
{
    /// <summary>
    /// 序号报表服务。
    /// </summary>
    private readonly ITaktSerialReportService _report;

    /// <summary>
    /// 主窗状态栏。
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
    /// 报表分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtDto> Rows { get; } = new();

    /// <summary>
    /// 查询日期。
    /// </summary>
    [ObservableProperty]
    public partial DateTimeOffset? ReportDate { get; set; } = DateTimeOffset.Now;

    /// <summary>
    /// 查询时段。
    /// </summary>
    /// <remarks>
    /// 0=上午，1=下午。
    /// </remarks>
    [ObservableProperty]
    public partial int PeriodIndex { get; set; }

    /// <summary>
    /// 页内状态文字。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.pleaseselectadate.required";

    /// <summary>
    /// 查询或下载进行中。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(QueryCommand))]
    [NotifyCanExecuteChangedFor(nameof(ResetCommand))]
    [NotifyCanExecuteChangedFor(nameof(ReloadCommand))]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 创建序号报表视图模型。
    /// </summary>
    /// <param name="report">
    /// 序号报表服务。
    /// </param>
    /// <param name="appStatus">
    /// 主窗状态栏。
    /// </param>
    /// <param name="dialogs">
    /// 对话框服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public TaktSerialReportViewModel(
        ITaktSerialReportService report,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktRbacService rbac)
    {
        _report = report;
        _appStatus = appStatus;
        _dialogs = dialogs;
        _rbac = rbac;
        ApplyCurrentPeriod();
    }

    /// <summary>
    /// 按当前日期和时段查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQuery))]
    private void Query()
        => QueryCore(demandQuery: true);

    /// <summary>
    /// 恢复当天与当前处理时段并重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReset))]
    private void Reset()
    {
        if (!TryDemand(TaktPermCodes.ActionReportReset))
            return;
        ReportDate = DateTimeOffset.Now;
        ApplyCurrentPeriod();
        QueryCore(demandQuery: false);
    }

    /// <summary>
    /// 按当前条件重新查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private void Reload()
    {
        if (!TryDemand(TaktPermCodes.ActionReportReload))
            return;
        QueryCore(demandQuery: false);
    }

    /// <summary>
    /// 下载当前查询结果。
    /// </summary>
    /// <returns>
    /// 下载任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanDownload))]
    private async Task DownloadAsync()
    {
        if (IsBusy || Rows.Count == 0)
        {
            StatusText = "ui.text.pleasequerythedatafirstandthendownloadit.message";
            await _dialogs.ShowInfoAsync("ui.text.download.label", StatusText);
            return;
        }

        if (!TryDemand(TaktPermCodes.ActionReportDownload))
            return;

        var choice = await _dialogs.ShowExportAsync(
            "ui.text.download.label",
            "ui.text.pleaseselectthedownloadscope.required",
            Rows.Count,
            Rows.PageItems.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            StatusText = "ui.text.downloadcanceled.message";
            return;
        }

        IReadOnlyList<TaktSerialTxtDto> source = choice == TaktExportDialogChoice.Current
            ? Rows.PageItems.ToList()
            : Rows.AllItems;
        if (source.Count == 0)
        {
            StatusText = "ui.text.therearenodownloadablerecordsforthecurrentpage.message";
            await _dialogs.ShowInfoAsync("ui.text.download.label", StatusText);
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Stamp("ui.text.serialnumberreport.title"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);

        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.downloadcanceled.message";
            return;
        }

        IsBusy = true;
        try
        {
            var exportRows = source.Adapt<List<TaktSerialTxtReportExportDto>>();
            var content = TaktExcelHelper.BuildExport(
                exportRows,
                TaktDownloadName.Text("ui.text.serialnumberreport.title"),
                null).fileContent;
            await File.WriteAllBytesAsync(file.Path, content);
            StatusText = TaktLocalizer.T("ui.text.downloadsuccessful.success") + exportRows.Count + " " + file.Path;
            _appStatus.Set("ui.text.serialnumberreportdownloadcompleted.success", StatusText);
            await _dialogs.ShowInfoAsync("ui.text.downloadresults.message", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = TaktLocalizer.T("ui.text.serialnumberreportdownloadfailed.error") + ex.Message;
            _appStatus.Set("ui.text.serialnumberreportdownloadfailed.error", StatusText);
            await _dialogs.ShowErrorAsync("ui.text.downloadfailed.error", ex.Message);
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// 是否可查询。
    /// </summary>
    /// <returns>
    /// 空闲且具备查询权限时为 true。
    /// </returns>
    private bool CanQuery() => !IsBusy && _rbac.Has(TaktPermCodes.ActionReportQuery);

    /// <summary>
    /// 是否可重置。
    /// </summary>
    /// <returns>
    /// 空闲且具备重置权限时为 true。
    /// </returns>
    private bool CanReset() => !IsBusy && _rbac.Has(TaktPermCodes.ActionReportReset);

    /// <summary>
    /// 是否可刷新。
    /// </summary>
    /// <returns>
    /// 空闲且具备刷新权限时为 true。
    /// </returns>
    private bool CanReload() => !IsBusy && _rbac.Has(TaktPermCodes.ActionReportReload);

    /// <summary>
    /// 是否可下载。
    /// </summary>
    /// <returns>
    /// 空闲且具备下载权限时为 true。
    /// </returns>
    private bool CanDownload() => !IsBusy && _rbac.Has(TaktPermCodes.ActionReportDownload);

    /// <summary>
    /// 把日期和时段恢复为当前处理窗口。
    /// </summary>
    private void ApplyCurrentPeriod()
        => PeriodIndex = _report.IsMorningWindow(DateTime.Now) ? 0 : 1;

    /// <summary>
    /// 校验权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。
    /// </returns>
    private bool TryDemand(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        StatusText = deny;
        _appStatus.Set("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 按日期和时段查询已处理序号。
    /// </summary>
    /// <param name="demandQuery">
    /// 为 true 时校验查询权限。
    /// </param>
    private void QueryCore(bool demandQuery)
    {
        if (IsBusy)
            return;
        if (ReportDate is null)
        {
            StatusText = "ui.text.pleaseselectadate.required";
            _appStatus.Set("ui.text.pleaseselectadate.required");
            return;
        }

        if (PeriodIndex is not (0 or 1))
        {
            StatusText = "ui.text.pleaseselectatimeperiod.required";
            _appStatus.Set("ui.text.pleaseselectatimeperiod.required");
            return;
        }

        if (demandQuery && !TryDemand(TaktPermCodes.ActionReportQuery))
            return;

        IsBusy = true;
        try
        {
            var morning = PeriodIndex == 0;
            var rows = _report.Query(ReportDate.Value.DateTime, morning);
            Rows.SetItems(rows);
            var periodKey = morning ? "ui.text.morningperiod.label" : "ui.text.afternoonperiod.label";
            StatusText = TaktLocalizer.Fill(
                "ui.text.serialnumberreportqueried.success",
                ("date", TaktDateHelper.FormatDate(ReportDate.Value)),
                ("period", TaktLocalizer.T(periodKey)),
                ("count", Rows.Count.ToString()));
            _appStatus.Set("ui.text.serialnumberreportcompleted.success", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = TaktLocalizer.T("ui.text.serialnumberreportfailed.error") + ex.Message;
            _appStatus.Set("ui.text.serialnumberreportfailed.error", StatusText);
        }
        finally
        {
            IsBusy = false;
        }
    }
}
