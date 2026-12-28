// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktLanguageManageViewModel.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：语言信息增删改查、导入与导出。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Diagnostics;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Wpf.Localization;
using Takt.Wpf.Controls;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 语言管理。
/// </summary>
/// <remarks>
/// 列表含停用语言。导入导出使用 Excel。内置语言不能删除。
/// 是否默认、是否内置、是否启用：1=是，0=否。
/// </remarks>
public partial class TaktLanguageManageViewModel : ObservableObject
{
    private static readonly string[] CsvHeaders =
    [
        "ui.text.languagecode.label",
        "ui.text.languagename.label",
        "ui.text.localname.label",
        "ui.text.languageicon.label",
        "ui.text.default.label",
        "ui.text.builtin.label",
        "ui.text.enabled.label"
    ];

    private readonly ITaktSerialTxtLanguageService _language;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktSerialTxtOperLogService _operLog;
    private List<TaktSerialTxtLanguageDto> _all = [];
    private bool _loaded;

    /// <summary>
    /// 语言分页。
    /// </summary>
    public TaktPagedSource<TaktSerialTxtLanguageDto> Rows { get; } = new();

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string QueryKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 当前选中语言。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCommand))]
    public partial TaktSerialTxtLanguageDto? SelectedRow { get; set; }

    /// <summary>
    /// 表格已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在至少 1 行时可用。
    /// </remarks>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCommand))]
    public partial int SelectedCount { get; set; }

    /// <summary>
    /// 语言表已选行。
    /// </summary>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedRows { get; set; } = new List<object>();

    /// <summary>
    /// 页内状态。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.text184c808.message";

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="operLog">
    /// 操作日志。
    /// </param>
    public TaktLanguageManageViewModel(
        ITaktSerialTxtLanguageService language,
        ITaktRbacService rbac,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktSerialTxtOperLogService operLog)
    {
        _language = language ?? throw new ArgumentNullException(nameof(language));
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _appStatus = appStatus ?? throw new ArgumentNullException(nameof(appStatus));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _operLog = operLog ?? throw new ArgumentNullException(nameof(operLog));
    }

    /// <summary>
    /// 首次进入时刷新。
    /// </summary>
    public void EnsureLoaded()
    {
        if (_loaded)
            return;
        ReloadCore();
    }

    /// <summary>
    /// 刷新语言列表。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private void Reload()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLanguageReload, out var deny))
        {
            StatusText = deny;
            return;
        }

        ReloadCore();
    }

    /// <summary>
    /// 加载语言列表，不校验刷新按钮权限。
    /// </summary>
    /// <remarks>
    /// 首次进入页面由菜单权限打开后加载数据；刷新按钮仍单独校验 serialtxt:language:reload。
    /// </remarks>
    private void ReloadCore()
    {
        try
        {
            _all = [.. _language.GetSerialTxtLanguageListAsync(new TaktSerialTxtLanguageQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items];
            ApplyFilter();
            _loaded = true;
            StatusText = "ui.text.text6b54c66e.success" + _all.Count + "ui.text.article.fragment";
            _appStatus.Set("ui.text.text2dc02544.label", StatusText);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.text8e9c5ac.error" + ex.Message;
        }
    }

    /// <summary>
    /// 按关键字查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQuery))]
    private void Query()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLanguageQuery, out var deny))
        {
            StatusText = deny;
            return;
        }

        ApplyFilter();
        StatusText = "ui.text.text3546fe.label" + Rows.Count + "ui.text.article.fragment";
    }

    /// <summary>
    /// 清空关键字并重新显示全部。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReset))]
    private void ResetQuery()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionLanguageReset, out var deny))
        {
            StatusText = deny;
            return;
        }

        QueryKeyword = string.Empty;
        ApplyFilter();
        StatusText = "ui.text.text4f4691fb.success";
    }

    /// <summary>
    /// 是否可查询。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQuery() => _rbac.Has(TaktPermCodes.ActionLanguageQuery);

    /// <summary>
    /// 是否可重置。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanReset() => _rbac.Has(TaktPermCodes.ActionLanguageReset);

    /// <summary>
    /// 是否可刷新。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReload() => _rbac.Has(TaktPermCodes.ActionLanguageReload);

    /// <summary>
    /// 是否可新增。
    /// </summary>
    /// <returns>
    /// 具备新增权限时为 true。
    /// </returns>
    private bool CanCreate() => _rbac.Has(TaktPermCodes.ActionLanguageCreate);

    /// <summary>
    /// 是否可编辑。
    /// </summary>
    /// <returns>
    /// 已选中且具备更新权限时为 true。
    /// </returns>
    private bool CanEdit() => SelectedRow is not null && SelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionLanguageUpdate);

    /// <summary>
    /// 是否可删除。
    /// </summary>
    /// <returns>
    /// 已选中且具备删除权限时为 true。
    /// </returns>
    private bool CanDelete() => SelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionLanguageDelete);

    /// <summary>
    /// 是否可导入。
    /// </summary>
    /// <returns>
    /// 具备导入权限时为 true。
    /// </returns>
    private bool CanImport() => _rbac.Has(TaktPermCodes.ActionLanguageImport);

    /// <summary>
    /// 是否可导出。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExport() => _rbac.Has(TaktPermCodes.ActionLanguageExport);

    /// <summary>
    /// 新增语言。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreate))]
    private async Task NewAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionLanguageCreate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.newlanguage.label",
            [
                new TaktDialogField("ui.text.languagecode.label", string.Empty, false, true),
                new TaktDialogField("ui.text.languagename.label", string.Empty, false, true),
                new TaktDialogField("ui.text.localname.label", string.Empty),
                new TaktDialogField("ui.text.languageicon.label", string.Empty),
                new TaktDialogField("ui.text.default.label", "0", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.builtin.label", "0", false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.enabled.label", "1", false, true, dict: TaktQueryDicts.FlagDict)
            ]);
        if (values is null)
            return;

        await SaveAsync("NewLanguage", values, isNew: true);
    }

    /// <summary>
    /// 编辑当前选中语言。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task EditSelectedAsync()
    {
        if (!CanEdit() || SelectedRow is null)
        {
            StatusText = "ui.text.text3e3bc54e.status";
            return;
        }

        await EditAsync(SelectedRow);
    }

    /// <summary>
    /// 删除当前选中语言。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteSelectedAsync()
    {
        var rows = TaktSelectedRows.OfType<TaktSerialTxtLanguageDto>(SelectedRows);
        if (rows.Count == 0 && SelectedRow is not null)
            rows.Add(SelectedRow);
        if (!CanDelete() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselectwhatyouwanttodeletefirst2.status";
            return;
        }

        await DeleteLanguagesAsync(rows);
    }

    /// <summary>
    /// 编辑指定语言。
    /// </summary>
    /// <param name="row">
    /// 语言行。
    /// </param>
    public async Task EditAsync(TaktSerialTxtLanguageDto row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionLanguageUpdate))
            return;

        var values = await _dialogs.PromptFieldsAsync(
            "ui.text.editlanguage.label",
            [
                new TaktDialogField("ui.text.languagecode.label", row.LanguageCode, true),
                new TaktDialogField("ui.text.languagename.label", row.LanguageName, false, true),
                new TaktDialogField("ui.text.localname.label", row.NativeName ?? string.Empty),
                new TaktDialogField("ui.text.languageicon.label", row.LanguageIcon ?? string.Empty),
                new TaktDialogField("ui.text.default.label", row.IsDefault.ToString(), false, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.builtin.label", row.IsBuiltin.ToString(), true, true, dict: TaktQueryDicts.FlagDict),
                new TaktDialogField("ui.text.enabled.label", row.IsEnabled.ToString(), false, true, dict: TaktQueryDicts.FlagDict)
            ]);
        if (values is null)
            return;

        await SaveAsync("EditLanguage", values, isNew: false);
    }

    /// <summary>
    /// 删除指定语言。
    /// </summary>
    /// <param name="row">
    /// 语言行。
    /// </param>
    public async Task DeleteAsync(TaktSerialTxtLanguageDto row)
        => await DeleteLanguagesAsync([row]);

    /// <summary>
    /// 删除已选语言并弹出确认窗。
    /// </summary>
    /// <param name="rows">
    /// 已选语言。
    /// </param>
    public async Task DeleteLanguagesAsync(IReadOnlyList<TaktSerialTxtLanguageDto> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionLanguageDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmdeletionlanguage.confirm" + rows[0].LanguageCode + " ？"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.languagerecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deletelanguage.label", confirm))
            return;

        var sw = Stopwatch.StartNew();
        try
        {
            foreach (var row in rows)
                _language.DeleteSerialTxtLanguageAsync(row.Id).GetAwaiter().GetResult();
            ReloadCore();
            TaktLanguageDictionary.Apply();
            StatusText = rows.Count == 1 ? "ui.text.text417f0273.success" + rows[0].LanguageCode : "ui.text.deletedrecords.message" + rows.Count + "ui.text.languagerecords.fragment";
            WriteLog("DeleteLanguage", string.Join(",", rows.Select(x => x.LanguageCode)), StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WriteLog("DeleteLanguage", string.Join(",", rows.Select(x => x.LanguageCode)), ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.deletelanguagefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 导入语言 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionLanguageImport))
            return;

        while (true)
        {
            var choice = await _dialogs.ShowImportAsync(
                "ui.text.importlanguage.label",
                "ui.text.pleasedownloadthetemplatefirstfillin.status");
            if (choice == TaktImportDialogChoice.DownloadTemplate)
            {
                await DownloadTemplateAsync();
                continue;
            }

            if (choice != TaktImportDialogChoice.Upload)
            {
                StatusText = "ui.text.importcanceledlanguage.success";
                return;
            }

            break;
        }

        var picker = new FileOpenPicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            ViewMode = PickerViewMode.List
        };
        picker.FileTypeFilter.Add(".xlsx");
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSingleFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.importcanceledlanguage.success";
            return;
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var rows = TaktPermTableFile.ReadXlsx(file.Path);
            RequireHeader(rows[0]);
            var summary = ImportLanguageRows(rows);
            ReloadCore();
            TaktLanguageDictionary.Apply();
            StatusText = summary.Format();
            WriteLog("ImportLanguage", file.Path, StatusText, summary.Errors == 0, (int)sw.ElapsedMilliseconds);
            await _dialogs.ShowInfoAsync("ui.text.importresults.message", StatusText);
        }
        catch (Exception ex)
        {
            WriteLog("ImportLanguage", file.Path, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.importlanguagefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 导出语言 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionLanguageExport))
            return;

        var allRows = ToCsvRows(_all);
        var currentRows = ToCsvRows(Rows.PageItems);
        if (allRows.Count == 0)
        {
            StatusText = "ui.text.pleasequerythedatafirstandthenexportit.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        var choice = await _dialogs.ShowExportAsync(
            "ui.text.export.label",
            "ui.text.pleaseselecttheexportscope.required",
            allRows.Count,
            currentRows.Count);
        if (choice == TaktExportDialogChoice.Cancel)
        {
            StatusText = "ui.text.exportcanceledlanguage.success";
            return;
        }

        var rows = choice == TaktExportDialogChoice.Current ? currentRows : allRows;
        if (rows.Count == 0)
        {
            StatusText = "ui.text.therearenoexportablerecordsforthecurrentpage.message";
            await _dialogs.ShowInfoAsync("ui.text.export.label", StatusText);
            return;
        }

        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.Stamp("ui.text.language.label"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.exportcanceledlanguage.success";
            return;
        }

        try
        {
            TaktPermTableFile.WriteXlsx(file.Path, CsvHeaders, rows);
            StatusText = "ui.text.text48f93ff1.success" + rows.Count + "ui.text.article.fragment";
            _appStatus.Set("ui.text.text2e3566fd.success", StatusText);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.exportlanguagefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 是否已选中一行。
    /// </summary>
    /// <returns>
    /// 已选中时为 true。
    /// </returns>
    private bool HasSelection() => SelectedRow is not null;

    /// <summary>
    /// 保存新增或编辑。
    /// </summary>
    /// <param name="method">
    /// 操作方法。
    /// </param>
    /// <param name="values">
    /// 录入值。
    /// </param>
    /// <param name="isNew">
    /// 是否新增。
    /// </param>
    private async Task SaveAsync(string method, IReadOnlyList<string> values, bool isNew)
    {
        var sw = Stopwatch.StartNew();
        try
        {
            _language.CreateSerialTxtLanguageAsync(new TaktSerialTxtLanguageCreateDto
            {
                LanguageCode = values[0].Trim(),
                LanguageName = values[1].Trim(),
                NativeName = values[2].Trim(),
                LanguageIcon = values[3].Trim(),
                IsDefault = ParseFlag(values[4], "ui.text.default.label"),
                IsBuiltin = isNew ? ParseFlag(values[5], "ui.text.builtin.label") : SelectedBuiltin(values[0]),
                IsEnabled = ParseFlag(values[6], "ui.text.enabled.label")
            }).GetAwaiter().GetResult();
            ReloadCore();
            TaktLanguageDictionary.Apply();
            StatusText = (isNew ? "ui.text.text38b9de2d.success" : "ui.text.text53ff5ac5.success") + values[0].Trim();
            WriteLog(method, values[0], StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WriteLog(method, values[0], ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.savelanguagefailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 读取已有语言的内置标记。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 是否内置。
    /// </returns>
    private int SelectedBuiltin(string languageCode)
        => _all.FirstOrDefault(x => string.Equals(x.LanguageCode, languageCode.Trim(), StringComparison.OrdinalIgnoreCase))?.IsBuiltin ?? 0;

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    private async Task DownloadTemplateAsync()
    {
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.TemplateStamp("ui.text.languagetemplate.message"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
            return;
        TaktPermTableFile.WriteXlsx(file.Path, CsvHeaders, []);
        StatusText = "ui.text.text57b3447c.success";
    }

    /// <summary>
    /// 按关键字过滤。
    /// </summary>
    private void ApplyFilter()
    {
        var keyword = TaktKeyword.Canonical(QueryKeyword);
        if (!string.Equals(QueryKeyword, keyword, StringComparison.Ordinal))
            QueryKeyword = keyword;
        Rows.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _all
            : _all.Where(x =>
                TaktKeyword.Contains(x.LanguageCode, keyword)
                || TaktKeyword.Contains(x.LanguageName, keyword)
                || TaktKeyword.Contains(x.NativeName, keyword)
                || TaktKeyword.Contains(x.LanguageIcon, keyword)));
    }

    /// <summary>
    /// 校验操作权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。
    /// </returns>
    private async Task<bool> TryDemandAsync(string permCode)
    {
        if (_rbac.TryDemand(permCode, out var deny))
            return true;
        await _dialogs.ShowErrorAsync("ui.text.insufficientpermissions.message", deny);
        return false;
    }

    /// <summary>
    /// 写出操作日志。
    /// </summary>
    /// <param name="method">
    /// 方法名。
    /// </param>
    /// <param name="request">
    /// 请求摘要。
    /// </param>
    /// <param name="result">
    /// 结果。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="exception">
    /// 失败异常。
    /// </param>
    private void WriteLog(string method, string request, string result, bool success, int elapsedMs, Exception? exception = null)
        => _operLog.Write("Language", method, request, result, success ? string.Empty : result, success, elapsedMs, false, true, exception);

    /// <summary>
    /// 转成 Excel 行。
    /// </summary>
    /// <param name="rows">
    /// 语言行。
    /// </param>
    /// <returns>
    /// Excel 数据行。
    /// </returns>
    private static List<IReadOnlyList<string>> ToCsvRows(IEnumerable<TaktSerialTxtLanguageDto> rows)
        => rows.Select(x => (IReadOnlyList<string>)
        [
            x.LanguageCode,
            x.LanguageName,
            x.NativeName ?? string.Empty,
            x.LanguageIcon ?? string.Empty,
            x.IsDefault.ToString(),
            x.IsBuiltin.ToString(),
            x.IsEnabled.ToString()
        ]).ToList();

    /// <summary>
    /// 逐行导入语言，统计新增、更新和错误。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 以语言代码判断新增或更新。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportLanguageRows(IReadOnlyList<string[]> rows)
    {
        var summary = new TaktImportSummary();
        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];
            try
            {
                if (row.Length < CsvHeaders.Length)
                    throw new InvalidOperationException("ui.text.text25876532.message");
                var languageCode = row[0].Trim();
                var isUpdate = _language.GetSerialTxtLanguageListAsync(new TaktSerialTxtLanguageQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items.Any(x => string.Equals(x.LanguageCode, languageCode, StringComparison.OrdinalIgnoreCase));
                _language.CreateSerialTxtLanguageAsync(new TaktSerialTxtLanguageCreateDto
                {
                    LanguageCode = languageCode,
                    LanguageName = row[1].Trim(),
                    NativeName = row[2].Trim(),
                    LanguageIcon = row[3].Trim(),
                    IsDefault = ParseFlag(row[4], "ui.text.default.label"),
                    IsBuiltin = ParseFlag(row[5], "ui.text.builtin.label"),
                    IsEnabled = ParseFlag(row[6], "ui.text.enabled.label")
                }).GetAwaiter().GetResult();
                if (isUpdate)
                    summary.AddUpdated();
                else
                    summary.AddInserted();
            }
            catch (Exception ex)
            {
                summary.AddError(i + 1, ex.Message);
            }
        }

        return summary;
    }

    /// <summary>
    /// 校验导入表头。
    /// </summary>
    /// <param name="header">
    /// 首行。
    /// </param>
    private static void RequireHeader(IReadOnlyList<string> header)
    {
        if (header.Count < CsvHeaders.Length)
            throw new InvalidOperationException("ui.text.text7c27e244.invalid");
        for (var i = 0; i < CsvHeaders.Length; i++)
        {
            if (!TaktDownloadName.Matches(header[i], CsvHeaders[i]))
                throw new InvalidOperationException("ui.text.text419be8be.invalid" + string.Join("、", CsvHeaders));
        }
    }

    /// <summary>
    /// 解析 1/0 标志。
    /// </summary>
    /// <param name="value">
    /// 录入值。
    /// </param>
    /// <param name="label">
    /// 字段名。
    /// </param>
    /// <returns>
    /// 1 或 0。
    /// </returns>
    private static int ParseFlag(string value, string label)
    {
        var text = (value ?? string.Empty).Trim();
        if (text is "1" or "是" || text.Equals("true", StringComparison.OrdinalIgnoreCase) || text.Equals("y", StringComparison.OrdinalIgnoreCase))
            return 1;
        if (text is "0" or "否" || text.Equals("false", StringComparison.OrdinalIgnoreCase) || text.Equals("n", StringComparison.OrdinalIgnoreCase))
            return 0;
        throw new InvalidOperationException(label + "ui.text.onlyorcanbeentered.message");
    }
}

