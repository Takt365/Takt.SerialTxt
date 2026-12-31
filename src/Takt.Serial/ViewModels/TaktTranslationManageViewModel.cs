// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktTranslationManageViewModel.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按翻译键维护全部语言翻译值，以及导入与导出。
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
using Takt.Serial.Services;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Serial.Localization;
using Takt.Serial.Controls;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 翻译管理。
/// </summary>
/// <remarks>
/// 默认是普通表：一行对应一条语言代码加翻译键。
/// 点转置后一行对应一个翻译键，列是翻译键加上语言代码表中的每一种语言代码。
/// 新增和编辑一次写入该键的全部语言值。
/// 导入导出仍使用长表 Excel：语言代码、翻译键、翻译值、模块、说明。
/// 翻译键必须是至少三段的全小写英文。
/// </remarks>
public partial class TaktTranslationManageViewModel : ObservableObject
{
    private static readonly string[] CsvHeaders =
    [
        "ui.text.culturecode.label",
        "ui.text.translationkey.label",
        "ui.text.translationvalue.label",
        "ui.text.module.label",
        "ui.text.description.label"
    ];

    private readonly ITaktSerialTxtTranslationService _translation;
    private readonly ITaktSerialTxtCultureService _culture;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktAppStatusService _appStatus;
    private readonly ITaktDialogService _dialogs;
    private readonly ITaktSerialTxtOperLogService _operLog;
    private List<TaktSerialTxtTranslationDto> _all = [];
    private List<TaktTranslationKeyRow> _keys = [];
    private bool _loaded;

    /// <summary>
    /// 语言列变更。
    /// </summary>
    public event EventHandler? CulturesChanged;

    /// <summary>
    /// 转置方向变更。
    /// </summary>
    public event EventHandler? LayoutChanged;

    /// <summary>
    /// 当前语言列表。
    /// </summary>
    public IReadOnlyList<TaktSerialTxtCultureDto> Cultures { get; private set; } = [];

    /// <summary>
    /// 翻译键分页。转置后作为表格行。
    /// </summary>
    public TaktPagedSource<TaktTranslationKeyRow> Rows { get; }

    /// <summary>
    /// 普通表分页。未转置时作为表格行。
    /// </summary>
    public TaktPagedSource<TaktTranslationLineRow> LineRows { get; }

    /// <summary>
    /// 语言行分页。保留给语言行布局，当前转置不再使用。
    /// </summary>
    public TaktTranslationCultureSource CultureSource { get; }

    /// <summary>
    /// 按语言代码转置后的字段行分页。当前转置不再使用。
    /// </summary>
    public TaktTranslationMatrixSource MatrixSource { get; }

    /// <summary>
    /// 当前表格分页源。
    /// </summary>
    public object ActiveSource => IsTransposed ? Rows : LineRows;

    /// <summary>
    /// 是否转置。
    /// </summary>
    /// <remarks>
    /// false 时是普通表。
    /// true 时列是翻译键和各语言代码。
    /// </remarks>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ActiveSource))]
    public partial bool IsTransposed { get; set; }

    /// <summary>
    /// 查询关键字。
    /// </summary>
    [ObservableProperty]
    public partial string QueryKeyword { get; set; } = string.Empty;

    /// <summary>
    /// 当前选中翻译键。
    /// </summary>
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditSelectedCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteSelectedCommand))]
    public partial TaktTranslationKeyRow? SelectedRow { get; set; }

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
    /// 翻译表已选行。
    /// </summary>
    /// <remarks>
    /// 普通表为 TaktTranslationLineRow，转置后为 TaktTranslationKeyRow。
    /// </remarks>
    [ObservableProperty]
    public partial IReadOnlyList<object> SelectedRows { get; set; } = new List<object>();

    /// <summary>
    /// 页内状态。
    /// </summary>
    [ObservableProperty]
    public partial string StatusText { get; set; } = "ui.text.loadtranslationsafterlogin.message";

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="translation">
    /// 翻译服务。
    /// </param>
    /// <param name="culture">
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
    public TaktTranslationManageViewModel(
        ITaktSerialTxtTranslationService translation,
        ITaktSerialTxtCultureService culture,
        ITaktRbacService rbac,
        ITaktAppStatusService appStatus,
        ITaktDialogService dialogs,
        ITaktSerialTxtOperLogService operLog)
    {
        _translation = translation ?? throw new ArgumentNullException(nameof(translation));
        _culture = culture ?? throw new ArgumentNullException(nameof(culture));
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _appStatus = appStatus ?? throw new ArgumentNullException(nameof(appStatus));
        _dialogs = dialogs ?? throw new ArgumentNullException(nameof(dialogs));
        _operLog = operLog ?? throw new ArgumentNullException(nameof(operLog));
        Rows = new TaktPagedSource<TaktTranslationKeyRow>();
        LineRows = new TaktPagedSource<TaktTranslationLineRow>();
        CultureSource = new TaktTranslationCultureSource(Rows);
        MatrixSource = new TaktTranslationMatrixSource(Rows);
        IsTransposed = false;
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
    /// 刷新翻译列表。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReload))]
    private void Reload()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionTranslationReload, out var deny))
        {
            StatusText = deny;
            return;
        }

        ReloadCore();
    }

    /// <summary>
    /// 加载翻译列表，不校验刷新按钮权限。
    /// </summary>
    /// <remarks>
    /// 首次进入页面由菜单权限打开后加载数据；刷新按钮仍单独校验 serialtxt:translation:reload。
    /// </remarks>
    private void ReloadCore()
    {
        try
        {
            LoadCultures();
            _all = [.. _translation.GetSerialTxtTranslationListAsync(new TaktSerialTxtTranslationQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items];
            RebuildKeys();
            ApplyFilter();
            _loaded = true;
            StatusText = "ui.text.translationkeysloaded.success" + _keys.Count + "ui.text.article.fragment";
            _appStatus.Set("ui.text.translationsrefreshed.label", StatusText);
            CulturesChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.failedtoloadtranslations.error" + ex.Message;
        }
    }

    /// <summary>
    /// 重新读取语言列，并在已加载时刷新翻译键。
    /// </summary>
    public void SyncCultures()
    {
        if (!_loaded)
        {
            EnsureLoaded();
            return;
        }

        try
        {
            LoadCultures();
            RebuildKeys();
            ApplyFilter();
            CulturesChanged?.Invoke(this, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            StatusText = "ui.text.failedtoloadtranslations.error" + ex.Message;
        }
    }

    /// <summary>
    /// 按关键字查询。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanQuery))]
    private void Query()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionTranslationQuery, out var deny))
        {
            StatusText = deny;
            return;
        }

        ApplyFilter();
        StatusText = "ui.text.translationkeysfound.label" + Rows.Count + "ui.text.article.fragment";
    }

    /// <summary>
    /// 清空关键字并重新显示全部。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanReset))]
    private void ResetQuery()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionTranslationReset, out var deny))
        {
            StatusText = deny;
            return;
        }

        QueryKeyword = string.Empty;
        ApplyFilter();
        StatusText = "ui.text.translationqueryreset.success";
    }

    /// <summary>
    /// 是否可查询。
    /// </summary>
    /// <returns>
    /// 具备查询权限时为 true。
    /// </returns>
    private bool CanQuery() => _rbac.Has(TaktPermCodes.ActionTranslationQuery);

    /// <summary>
    /// 是否可重置。
    /// </summary>
    /// <returns>
    /// 具备重置权限时为 true。
    /// </returns>
    private bool CanReset() => _rbac.Has(TaktPermCodes.ActionTranslationReset);

    /// <summary>
    /// 是否可刷新。
    /// </summary>
    /// <returns>
    /// 具备刷新权限时为 true。
    /// </returns>
    private bool CanReload() => _rbac.Has(TaktPermCodes.ActionTranslationReload);

    /// <summary>
    /// 是否可新增。
    /// </summary>
    /// <returns>
    /// 具备新增权限时为 true。
    /// </returns>
    private bool CanCreate() => _rbac.Has(TaktPermCodes.ActionTranslationCreate);

    /// <summary>
    /// 是否可编辑。
    /// </summary>
    /// <returns>
    /// 已选中且具备更新权限时为 true。
    /// </returns>
    private bool CanEdit() => SelectedRow is not null && SelectedCount == 1 && _rbac.Has(TaktPermCodes.ActionTranslationUpdate);

    /// <summary>
    /// 是否可删除。
    /// </summary>
    /// <returns>
    /// 已选中且具备删除权限时为 true。
    /// </returns>
    private bool CanDelete() => SelectedCount >= 1 && _rbac.Has(TaktPermCodes.ActionTranslationDelete);

    /// <summary>
    /// 是否可导入。
    /// </summary>
    /// <returns>
    /// 具备导入权限时为 true。
    /// </returns>
    private bool CanImport() => _rbac.Has(TaktPermCodes.ActionTranslationImport);

    /// <summary>
    /// 是否可导出。
    /// </summary>
    /// <returns>
    /// 具备导出权限时为 true。
    /// </returns>
    private bool CanExport() => _rbac.Has(TaktPermCodes.ActionTranslationExport);

    /// <summary>
    /// 切换翻译表转置方向。
    /// </summary>
    /// <remarks>
    /// 默认普通表。点转置后列是翻译键和各语言代码。
    /// </remarks>
    [RelayCommand]
    private void Transpose()
    {
        IsTransposed = !IsTransposed;
        LayoutChanged?.Invoke(this, EventArgs.Empty);
        StatusText = IsTransposed
            ? "ui.text.transposedtotranslationkeyrowsandculture.message" + Cultures.Count + "ui.text.article.fragment"
            : "ui.text.restoredtoanormaltable.message";
        _appStatus.Set("ui.text.translationstransposed.label", StatusText);
    }

    /// <summary>
    /// 新增翻译键及全部语言翻译值。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanCreate))]
    private async Task NewAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionTranslationCreate))
            return;
        if (!EnsureCulturesReady())
            return;

        var fields = new List<TaktDialogField>
        {
            new("ui.text.translationkey.label", string.Empty, false, true)
        };
        foreach (var culture in Cultures)
            fields.Add(new TaktDialogField(CultureLabel(culture), string.Empty, false, true, pattern: TaktRegexHelper.TransValuePattern));
        fields.Add(new TaktDialogField("ui.text.module.label", TaktTransModuleDict.Frontend, false, true, dict: TaktQueryDicts.TransModuleDict));
        fields.Add(new TaktDialogField("ui.text.description.label", string.Empty));
        fields.Add(new TaktDialogField("ui.text.sequencenumber.label", "0", pattern: TaktSortOrder.Pattern));
        fields.Add(new TaktDialogField("ui.text.extfield.label", string.Empty));
        fields.Add(new TaktDialogField("ui.text.remark.label", string.Empty));

        var values = await _dialogs.PromptFieldsAsync("ui.text.newtranslation.label", fields);
        if (values is null)
            return;

        await SaveAsync("NewTranslation", values, isNew: true);
    }

    /// <summary>
    /// 编辑当前选中翻译键。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanEdit))]
    private async Task EditSelectedAsync()
    {
        if (!CanEdit() || SelectedRow is null)
        {
            StatusText = "ui.text.selectthetranslationtoeditfirst.status";
            return;
        }

        await EditAsync(SelectedRow);
    }

    /// <summary>
    /// 删除当前选中翻译键。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanDelete))]
    private async Task DeleteSelectedAsync()
    {
        var rows = CollectSelectedKeys();
        if (rows.Count == 0 && SelectedRow is not null)
            rows.Add(SelectedRow);
        if (!CanDelete() || rows.Count == 0)
        {
            StatusText = "ui.text.pleaseselectwhatyouwanttodeletefirst.status";
            return;
        }

        await DeleteTranslationsAsync(rows);
    }

    /// <summary>
    /// 编辑指定翻译键的全部语言值。
    /// </summary>
    /// <param name="row">
    /// 翻译键汇总行。
    /// </param>
    public async Task EditAsync(TaktTranslationKeyRow row)
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionTranslationUpdate))
            return;
        if (!EnsureCulturesReady())
            return;

        var fields = new List<TaktDialogField>
        {
            new("ui.text.translationkey.label", row.TransKey, true, true)
        };
        foreach (var culture in Cultures)
            fields.Add(new TaktDialogField(CultureLabel(culture), row.GetValue(culture.CultureCode), false, true, pattern: TaktRegexHelper.TransValuePattern));
        fields.Add(new TaktDialogField("ui.text.module.label", row.Module, false, true, dict: TaktQueryDicts.TransModuleDict));
        fields.Add(new TaktDialogField("ui.text.description.label", row.Description ?? string.Empty));
        var first = FindFirstTranslation(row.TransKey);
        fields.Add(new TaktDialogField("ui.text.sequencenumber.label", row.SortOrder.ToString(), pattern: TaktSortOrder.Pattern));
        fields.Add(new TaktDialogField("ui.text.extfield.label", first?.ExtField ?? string.Empty));
        fields.Add(new TaktDialogField("ui.text.remark.label", first?.Remark ?? string.Empty));

        var values = await _dialogs.PromptFieldsAsync("ui.text.edittranslation.label", fields);
        if (values is null)
            return;

        await SaveAsync("Edit Translation", values, isNew: false);
    }

    /// <summary>
    /// 删除指定翻译键的全部语言行。
    /// </summary>
    /// <param name="row">
    /// 翻译键汇总行。
    /// </param>
    public async Task DeleteAsync(TaktTranslationKeyRow row)
        => await DeleteTranslationsAsync([row]);

    /// <summary>
    /// 删除已选翻译键及其全部语言翻译值。
    /// </summary>
    /// <param name="rows">
    /// 已选翻译键。
    /// </param>
    public async Task DeleteTranslationsAsync(IReadOnlyList<TaktTranslationKeyRow> rows)
    {
        if (rows.Count == 0)
            return;
        if (!await TryDemandAsync(TaktPermCodes.ActionTranslationDelete))
            return;

        var confirm = rows.Count == 1
            ? "ui.text.confirmdeletiontranslationkey.confirm" + rows[0].TransKey + "ui.text.translationvaluesforallcultures.confirm"
            : "ui.text.confirmdeleteselected.confirm" + rows.Count + "ui.text.translationrecordsirreversible.fragment";
        if (!await _dialogs.ConfirmAsync("ui.text.deletetranslation.label", confirm))
            return;

        var sw = Stopwatch.StartNew();
        try
        {
            foreach (var row in rows)
            {
                foreach (var item in _all.Where(x => string.Equals(x.TransKey, row.TransKey, StringComparison.OrdinalIgnoreCase)).ToList())
                    _translation.DeleteSerialTxtTranslationAsync(item.Id).GetAwaiter().GetResult();
            }

            ReloadCore();
            TaktCultureDictionary.Apply();
            StatusText = rows.Count == 1 ? "ui.text.translationkeydeleted.success" + rows[0].TransKey : "ui.text.deletedrecords.message" + rows.Count + "ui.text.translationrecords.fragment";
            WriteLog("DeleteTranslation", string.Join(",", rows.Select(x => x.TransKey)), StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WriteLog("DeleteTranslation", string.Join(",", rows.Select(x => x.TransKey)), ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.deletetranslationfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 从已选行收集不重复的翻译键。
    /// </summary>
    /// <returns>
    /// 已选翻译键汇总行。
    /// </returns>
    private List<TaktTranslationKeyRow> CollectSelectedKeys()
    {
        var keys = new List<TaktTranslationKeyRow>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var item in SelectedRows)
        {
            string? transKey = item switch
            {
                TaktTranslationKeyRow keyRow => keyRow.TransKey,
                TaktTranslationLineRow lineRow => lineRow.TransKey,
                _ => null
            };
            if (TaktStringHelper.IsNullOrWhiteSpace(transKey) || !seen.Add(transKey))
                continue;

            var row = _keys.FirstOrDefault(x => string.Equals(x.TransKey, transKey, StringComparison.OrdinalIgnoreCase));
            if (row is not null)
                keys.Add(row);
        }

        return keys;
    }

    /// <summary>
    /// 导入翻译 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanImport))]
    private async Task ImportAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionTranslationImport))
            return;

        while (true)
        {
            var choice = await _dialogs.ShowImportAsync(
                "ui.text.importtranslation.label",
                "ui.text.msgimportstepdownload.message\nui.text.msgimportstepfill.message");
            if (choice == TaktImportDialogChoice.DownloadTemplate)
            {
                await DownloadTemplateAsync();
                continue;
            }

            if (choice != TaktImportDialogChoice.Upload)
            {
                StatusText = "ui.text.importcanceledtranslation.success";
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
            StatusText = "ui.text.importcanceledtranslation.success";
            return;
        }

        var sw = Stopwatch.StartNew();
        try
        {
            var rows = TaktPermTableFile.ReadXlsx(file.Path);
            RequireHeader(rows[0]);
            var summary = ImportTranslationRows(rows);
            ReloadCore();
            TaktCultureDictionary.Apply();
            StatusText = summary.Format();
            WriteLog("ImportTranslation", file.Path, StatusText, summary.Errors == 0, (int)sw.ElapsedMilliseconds);
            await summary.ShowAsync(_dialogs);
        }
        catch (Exception ex)
        {
            WriteLog("ImportTranslation", file.Path, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.importtranslationfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 导出翻译 Excel。
    /// </summary>
    [RelayCommand(CanExecute = nameof(CanExport))]
    private async Task ExportAsync()
    {
        if (!await TryDemandAsync(TaktPermCodes.ActionTranslationExport))
            return;

        var allRows = ToCsvRows(_keys);
        var currentRows = IsTransposed
            ? ToCsvRows(Rows.PageItems)
            : ToLineExportRows(LineRows.PageItems);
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
            StatusText = "ui.text.exportcanceledtranslation.success";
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
            SuggestedFileName = TaktDownloadName.Stamp("ui.text.translation.title"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
        {
            StatusText = "ui.text.exportcanceledtranslation.success";
            return;
        }

        try
        {
            TaktPermTableFile.WriteXlsx(file.Path, CsvHeaders, rows);
            StatusText = "ui.text.translationsexported2.success" + rows.Count + "ui.text.article.fragment";
            _appStatus.Set("ui.text.translationsexported.success", StatusText);
        }
        catch (Exception ex)
        {
            await _dialogs.ShowErrorAsync("ui.text.exporttranslationfailed.error", ex.Message);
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
    /// 取翻译键下排序最前的一条记录。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 排序最前的记录；不存在时为 null。
    /// </returns>
    /// <remarks>
    /// 编辑窗体用这条记录显示各语言共用的排序号、扩展字段与备注。未改动时各语言保留各自原值。
    /// </remarks>
    private TaktSerialTxtTranslationDto? FindFirstTranslation(string key)
        => _all.Where(x => string.Equals(x.TransKey, key, StringComparison.OrdinalIgnoreCase))
            .OrderBy(x => x.SortOrder)
            .FirstOrDefault();

    /// <summary>
    /// 保存新增或编辑的全部语言值。
    /// </summary>
    /// <param name="method">
    /// 操作方法。
    /// </param>
    /// <param name="values">
    /// 录入值：翻译键、各语言值、模块、说明。
    /// </param>
    /// <param name="isNew">
    /// 是否新增。
    /// </param>
    private async Task SaveAsync(string method, IReadOnlyList<string> values, bool isNew)
    {
        var key = values[0].Trim();
        var sw = Stopwatch.StartNew();
        try
        {
            if (Cultures.Count == 0)
                throw new InvalidOperationException("ui.text.maintainculturesfirst.status");
            if (isNew && _keys.Any(x => string.Equals(x.TransKey, key, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("ui.text.translationkeyalreadyexists.message" + key);

            var module = values[1 + Cultures.Count].Trim();
            var description = values[2 + Cultures.Count].Trim();
            var sortOrder = TaktSortOrder.Parse(values[3 + Cultures.Count]);
            string? extField = values[4 + Cultures.Count];
            string? remark = values[5 + Cultures.Count];
            var first = isNew ? null : FindFirstTranslation(key);
            if (first is not null)
            {
                if (sortOrder == first.SortOrder)
                    sortOrder = 0;
                if (string.Equals(extField, (first.ExtField ?? string.Empty).Trim(), StringComparison.Ordinal))
                    extField = null;
                if (string.Equals(remark, (first.Remark ?? string.Empty).Trim(), StringComparison.Ordinal))
                    remark = null;
            }

            for (var i = 0; i < Cultures.Count; i++)
            {
                var transValue = values[1 + i];
                if (TaktStringHelper.IsNullOrWhiteSpace(transValue))
                    throw new InvalidOperationException(CultureLabel(Cultures[i]) + "ui.text.translationvaluecannotbeempty.required");
                _translation.CreateSerialTxtTranslationAsync(new TaktSerialTxtTranslationCreateDto
                {
                    CultureCode = Cultures[i].CultureCode,
                    TransKey = key,
                    TransValue = transValue,
                    Module = module,
                    Description = description,
                    SortOrder = sortOrder,
                    ExtField = extField,
                    Remark = remark
                }).GetAwaiter().GetResult();
            }

            ReloadCore();
            TaktCultureDictionary.Apply();
            StatusText = (isNew ? "ui.text.translationkeyadded.success" : "ui.text.translationkeyupdated.success") + key;
            WriteLog(method, key, StatusText, true, (int)sw.ElapsedMilliseconds);
        }
        catch (Exception ex)
        {
            WriteLog(method, key, ex.Message, false, (int)sw.ElapsedMilliseconds, ex);
            await _dialogs.ShowErrorAsync("ui.text.savetranslationfailed.error", ex.Message);
        }
    }

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    private async Task DownloadTemplateAsync()
    {
        var picker = new FileSavePicker
        {
            SuggestedStartLocation = PickerLocationId.DocumentsLibrary,
            SuggestedFileName = TaktDownloadName.TemplateStamp("ui.text.translationtemplate.message"),
            DefaultFileExtension = ".xlsx"
        };
        picker.FileTypeChoices.Add(TaktDownloadName.ExcelWorkbook(), [".xlsx"]);
        InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
        var file = await picker.PickSaveFileAsync();
        if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
            return;
        TaktPermTableFile.WriteXlsx(file.Path, CsvHeaders, []);
        StatusText = "ui.text.translationimporttemplatedownloaded.success";
    }

    /// <summary>
    /// 读取未删除语言，按排序号排列。
    /// </summary>
    private void LoadCultures()
    {
        Cultures = [.. _culture.GetSerialTxtCultureListAsync(new TaktSerialTxtCultureQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.CultureCode, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>
    /// 按翻译键汇总全部语言值。
    /// </summary>
    private void RebuildKeys()
    {
        _keys = [.. _all
            .GroupBy(x => x.TransKey, StringComparer.OrdinalIgnoreCase)
            .Select(group =>
            {
                var first = group.OrderBy(x => x.SortOrder).First();
                var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var item in group)
                    values[item.CultureCode] = item.TransValue ?? string.Empty;
                return new TaktTranslationKeyRow(
                    first.Id,
                    first.TransKey,
                    first.Module,
                    first.Description,
                    first.SortOrder,
                    values);
            })
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.TransKey, StringComparer.OrdinalIgnoreCase)];
    }

    /// <summary>
    /// 按关键字过滤翻译键。
    /// </summary>
    private void ApplyFilter()
    {
        var keyword = TaktKeyword.Canonical(QueryKeyword);
        if (!string.Equals(QueryKeyword, keyword, StringComparison.Ordinal))
            QueryKeyword = keyword;
        Rows.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? _keys
            : _keys.Where(x =>
                TaktKeyword.Contains(x.TransKey, keyword)
                || TaktKeyword.Contains(x.Module, keyword)
                || TaktKeyword.Contains(x.Description, keyword)
                || Cultures.Any(culture => TaktKeyword.Contains(x.GetValue(culture.CultureCode), keyword))));
        LineRows.SetItems(TaktStringHelper.IsNullOrWhiteSpace(keyword)
            ? BuildLineRows(_all)
            : BuildLineRows(_all.Where(x =>
                TaktKeyword.Contains(x.CultureCode, keyword)
                || TaktKeyword.Contains(x.TransKey, keyword)
                || TaktKeyword.Contains(x.TransValue, keyword)
                || TaktKeyword.Contains(x.Module, keyword)
                || TaktKeyword.Contains(x.Description, keyword))));
        var cultureCodes = Cultures.Select(item => item.CultureCode).ToList();
        CultureSource.Reload(cultureCodes);
        MatrixSource.Reload(cultureCodes);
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
        await _dialogs.ShowErrorAsync("ui.text.insufficientperms.message", deny);
        return false;
    }

    /// <summary>
    /// 确认已有语言可录入。
    /// </summary>
    /// <returns>
    /// 已有语言时为 true。
    /// </returns>
    private bool EnsureCulturesReady()
    {
        if (Cultures.Count == 0)
            LoadCultures();
        if (Cultures.Count > 0)
            return true;
        StatusText = "ui.text.maintainculturesfirst.status";
        return false;
    }

    /// <summary>
    /// 语言列标题。
    /// </summary>
    /// <param name="culture">
    /// 语言行。
    /// </param>
    /// <returns>
    /// 本地名称、语言名称或语言代码。
    /// </returns>
    private static string CultureLabel(TaktSerialTxtCultureDto culture)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(culture.NativeName))
            return culture.NativeName.Trim();
        if (!TaktStringHelper.IsNullOrWhiteSpace(culture.CultureName))
            return culture.CultureName.Trim();
        return culture.CultureCode;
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
        => _operLog.Write("Translation", method, request, result, success ? string.Empty : result, success, elapsedMs, false, true, exception);

    /// <summary>
    /// 把普通表行转成 Excel 行。
    /// </summary>
    /// <param name="rows">
    /// 普通表行。
    /// </param>
    /// <returns>
    /// Excel 数据行。
    /// </returns>
    private static List<IReadOnlyList<string>> ToLineExportRows(IEnumerable<TaktTranslationLineRow> rows)
        => [.. rows.Select(row => (IReadOnlyList<string>)
        [
            row.CultureCode,
            row.TransKey,
            row.TransValue,
            row.Module,
            row.Description ?? string.Empty
        ])];

    /// <summary>
    /// 把翻译记录转成普通表行。
    /// </summary>
    /// <param name="items">
    /// 翻译记录。
    /// </param>
    /// <returns>
    /// 普通表行。
    /// </returns>
    private static List<TaktTranslationLineRow> BuildLineRows(IEnumerable<TaktSerialTxtTranslationDto> items)
        => [.. items
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.TransKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.CultureCode, StringComparer.OrdinalIgnoreCase)
            .Select(x => new TaktTranslationLineRow(
                x.Id,
                x.CultureCode,
                x.TransKey,
                x.TransValue ?? string.Empty,
                x.Module,
                x.Description,
                x.SortOrder))];

    /// <summary>
    /// 把翻译键展开成长表 Excel 行。
    /// </summary>
    /// <param name="rows">
    /// 翻译键汇总行。
    /// </param>
    /// <returns>
    /// Excel 数据行。
    /// </returns>
    private List<IReadOnlyList<string>> ToCsvRows(IEnumerable<TaktTranslationKeyRow> rows)
    {
        var result = new List<IReadOnlyList<string>>();
        foreach (var row in rows)
        {
            foreach (var culture in Cultures)
            {
                result.Add(
                [
                    culture.CultureCode,
                    row.TransKey,
                    row.GetValue(culture.CultureCode),
                    row.Module,
                    row.Description ?? string.Empty
                ]);
            }
        }

        return result;
    }

    /// <summary>
    /// 逐行导入翻译，统计新增、更新和错误。
    /// </summary>
    /// <param name="rows">
    /// 含表头的 Excel 行。
    /// </param>
    /// <returns>
    /// 导入汇总。
    /// </returns>
    /// <remarks>
    /// 以语言代码加翻译键判断新增或更新。单行失败计入错误并继续。
    /// </remarks>
    private TaktImportSummary ImportTranslationRows(IReadOnlyList<string[]> rows)
    {
        var summary = new TaktImportSummary();
        var existing = _translation.GetSerialTxtTranslationListAsync(new TaktSerialTxtTranslationQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items
            .Select(x => x.CultureCode + "\n" + x.TransKey)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        for (var i = 1; i < rows.Count; i++)
        {
            var row = rows[i];
            try
            {
                if (row.Length < CsvHeaders.Length)
                    throw new InvalidOperationException("ui.text.importfiledoesnothaveenoughrowsorcolumns.message");
                var cultureCode = row[0].Trim();
                var transKey = row[1].Trim();
                var key = cultureCode + "\n" + transKey;
                var isUpdate = existing.Contains(key);
                _translation.CreateSerialTxtTranslationAsync(new TaktSerialTxtTranslationCreateDto
                {
                    CultureCode = cultureCode,
                    TransKey = transKey,
                    TransValue = row[2],
                    Module = row[3].Trim(),
                    Description = row[4].Trim()
                }).GetAwaiter().GetResult();
                if (isUpdate)
                    summary.AddUpdated();
                else
                {
                    summary.AddInserted();
                    existing.Add(key);
                }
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
            throw new InvalidOperationException("ui.text.importfileheaderisincorrect.invalid");
        for (var i = 0; i < CsvHeaders.Length; i++)
        {
            if (!TaktDownloadName.Matches(header[i], CsvHeaders[i]))
                throw new InvalidOperationException("ui.text.importfileheaderisincorrectexpected.invalid" + string.Join("、", CsvHeaders));
        }
    }
}

