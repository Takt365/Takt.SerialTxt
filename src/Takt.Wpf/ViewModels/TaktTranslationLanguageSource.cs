// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktTranslationLanguageSource.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译表未转置时的语言行分页源，按翻译键页刷新列值。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using Takt.Wpf.Controls;

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 翻译表语言行分页源。
/// </summary>
/// <remarks>
/// 表格行固定为语言代码表全部语言。
/// 分页按翻译键页切换当前页翻译键列。
/// </remarks>
public sealed class TaktTranslationLanguageSource : TaktPager, ITaktPagedObjectSource
{
    private readonly TaktPagedSource<TaktTranslationKeyRow> _keys;
    private IReadOnlyList<string> _languages = [];
    private bool _syncing;

    /// <summary>
    /// 当前页翻译键变化。
    /// </summary>
    public event EventHandler? PageKeysChanged;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="keys">
    /// 翻译键分页源。
    /// </param>
    public TaktTranslationLanguageSource(TaktPagedSource<TaktTranslationKeyRow> keys)
    {
        _keys = keys ?? throw new ArgumentNullException(nameof(keys));
        _keys.PropertyChanged += OnKeysPropertyChanged;
        _keys.PageItems.CollectionChanged += OnKeyPageChanged;
        SyncFromKeys();
    }

    /// <summary>
    /// 当前语言行。行数等于语言代码表条数。
    /// </summary>
    public ObservableCollection<TaktTranslationLanguageRow> PageItems { get; } = [];

    /// <summary>
    /// 当前页翻译键。
    /// </summary>
    public IReadOnlyList<TaktTranslationKeyRow> PageKeys => [.. _keys.PageItems];

    /// <summary>
    /// 以对象列表返回语言行。
    /// </summary>
    /// <returns>
    /// 全部语言行。
    /// </returns>
    public IReadOnlyList<object> GetItems() => [.. PageItems.Cast<object>()];

    /// <summary>
    /// 语言行不按对象列表替换。
    /// </summary>
    /// <param name="items">
    /// 忽略。
    /// </param>
    public void SetObjects(IEnumerable<object> items)
    {
    }

    /// <summary>
    /// 按语言代码表和当前翻译键页重建语言行。
    /// </summary>
    /// <param name="languageCodes">
    /// 语言代码表中的语言代码，顺序即行顺序。
    /// </param>
    public void Reload(IReadOnlyList<string> languageCodes)
    {
        _languages = languageCodes ?? [];
        SyncFromKeys();
    }

    /// <summary>
    /// 按当前页刷新可见语言行。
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
    /// 当前页翻译键集合变化后重建语言行。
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
    /// 从翻译键分页源同步页码、条数和语言行。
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
    /// 按当前页翻译键重建语言行。
    /// </summary>
    private void RebuildRows()
    {
        PageItems.Clear();
        foreach (var languageCode in _languages)
        {
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var key in _keys.PageItems)
                values[key.TransKey] = key.GetValue(languageCode);
            PageItems.Add(new TaktTranslationLanguageRow(languageCode, values));
        }

        PageKeysChanged?.Invoke(this, EventArgs.Empty);
    }
}
