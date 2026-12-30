// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktTranslationMatrixSource.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译表按语言代码转置后的字段行分页源。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Takt.Serial.Localization;
using Takt.Serial.Controls;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 翻译表按语言代码转置的分页源。
/// </summary>
/// <remarks>
/// 分页仍按翻译键翻页。
    /// 当前显示一个翻译键，展开为语言代码、翻译键、翻译值、模块、说明五行。
    /// 列对应语言代码表中的每一种语言。
/// </remarks>
public sealed class TaktTranslationMatrixSource : TaktPager, ITaktPagedObjectSource
{
    private readonly TaktPagedSource<TaktTranslationKeyRow> _keys;
    private IReadOnlyList<string> _cultures = [];
    private string? _focusKey;
    private bool _syncing;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="keys">
    /// 翻译键分页源。
    /// </param>
    public TaktTranslationMatrixSource(TaktPagedSource<TaktTranslationKeyRow> keys)
    {
        _keys = keys ?? throw new ArgumentNullException(nameof(keys));
        _keys.PropertyChanged += OnKeysPropertyChanged;
        _keys.PageItems.CollectionChanged += OnKeyPageChanged;
        SyncFromKeys();
    }

    /// <summary>
    /// 当前页转置字段行。
    /// </summary>
    public ObservableCollection<TaktTranslationMatrixRow> PageItems { get; } = [];

    /// <summary>
    /// 以对象列表返回当前页字段行。
    /// </summary>
    /// <returns>
    /// 当前页字段行。
    /// </returns>
    public IReadOnlyList<object> GetItems() => [.. PageItems.Cast<object>()];

    /// <summary>
    /// 转置字段行不按对象列表替换。
    /// </summary>
    /// <param name="items">
    /// 忽略。
    /// </param>
    public void SetObjects(IEnumerable<object> items)
    {
    }

    /// <summary>
    /// 按语言代码表重建转置行。
    /// </summary>
    /// <param name="cultureCodes">
    /// 语言代码表中的语言代码。
    /// </param>
    public void Reload(IReadOnlyList<string> cultureCodes)
    {
        _cultures = cultureCodes ?? [];
        SyncFromKeys();
    }

    /// <summary>
    /// 指定当前转置显示的翻译键。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键；空则使用当前页第一条。
    /// </param>
    public void FocusKey(string? transKey)
    {
        _focusKey = transKey;
        SyncFromKeys();
    }

    /// <summary>
    /// 按当前页刷新转置行。
    /// </summary>
    protected override void ApplyPage()
    {
        if (_syncing)
            return;

        _syncing = true;
        try
        {
            if (_keys.PageSize != PageSize)
                _keys.PageSize = PageSize;
            if (_keys.PageIndex != PageIndex)
                _keys.PageIndex = PageIndex;
            RebuildRows();
        }
        finally
        {
            _syncing = false;
        }
    }

    /// <summary>
    /// 翻译键分页变化后同步本分页器。
    /// </summary>
    /// <param name="sender">
    /// 翻译键分页源。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private void OnKeysPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(TaktPager.PageIndex) or nameof(TaktPager.PageSize) or nameof(TaktPager.TotalCount) or null)
            SyncFromKeys();
    }

    /// <summary>
    /// 当前页翻译键变化后重建转置行。
    /// </summary>
    /// <param name="sender">
    /// 当前页翻译键。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    private void OnKeyPageChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => SyncFromKeys();

    /// <summary>
    /// 从翻译键分页源同步页码、条数和转置行。
    /// </summary>
    private void SyncFromKeys()
    {
        if (_syncing)
            return;

        _syncing = true;
        try
        {
            PageSize = _keys.PageSize;
            TotalCount = _keys.TotalCount;
            if (PageIndex != _keys.PageIndex)
                PageIndex = _keys.PageIndex;
            RebuildRows();
        }
        finally
        {
            _syncing = false;
        }
    }

    /// <summary>
    /// 把当前页每个翻译键展开为五个字段行。
    /// </summary>
    private void RebuildRows()
    {
        PageItems.Clear();
        var key = ResolveFocusKey();
        if (key is null)
            return;

        var cultureTitle = TaktLocalizer.T("ui.text.culturecode.label");
        var keyTitle = TaktLocalizer.T("ui.text.translationkey.label");
        var valueTitle = TaktLocalizer.T("ui.text.translationvalue.label");
        var moduleTitle = TaktLocalizer.T("ui.text.module.label");
        var descriptionTitle = TaktLocalizer.T("ui.text.description.label");
        PageItems.Add(CreateRow(key, cultureTitle, code => code));
        PageItems.Add(CreateRow(key, keyTitle, _ => key.TransKey));
        PageItems.Add(CreateRow(key, valueTitle, key.GetValue));
        PageItems.Add(CreateRow(key, moduleTitle, _ => key.Module));
        PageItems.Add(CreateRow(key, descriptionTitle, _ => key.Description ?? string.Empty));
    }

    /// <summary>
    /// 解析当前要转置显示的翻译键。
    /// </summary>
    /// <returns>
    /// 选中键或当前页第一条；没有则为空。
    /// </returns>
    private TaktTranslationKeyRow? ResolveFocusKey()
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(_focusKey))
        {
            var selected = _keys.PageItems.FirstOrDefault(item =>
                string.Equals(item.TransKey, _focusKey, StringComparison.OrdinalIgnoreCase));
            if (selected is not null)
                return selected;
        }

        return _keys.PageItems.FirstOrDefault();
    }

    /// <summary>
    /// 生成一行字段在各语言下的文本。
    /// </summary>
    /// <param name="key">
    /// 翻译键行。
    /// </param>
    /// <param name="fieldName">
    /// 字段标题。
    /// </param>
    /// <param name="read">
    /// 按语言代码读取文本。
    /// </param>
    /// <returns>
    /// 转置字段行。
    /// </returns>
    private TaktTranslationMatrixRow CreateRow(TaktTranslationKeyRow key, string fieldName, Func<string, string> read)
    {
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var cultureCode in _cultures)
            values[cultureCode] = read(cultureCode);
        return new TaktTranslationMatrixRow(key.TransKey, fieldName, values);
    }
}
