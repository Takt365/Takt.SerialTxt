// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktPagedSource.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：全量数据的内存分页源（表格绑定 PageItems）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace Takt.Serial.Controls;

/// <summary>
/// 可按对象读写的分页源。
/// </summary>
public interface ITaktPagedObjectSource
{
    /// <summary>
    /// 以对象列表返回全量行。
    /// </summary>
    /// <returns>
    /// 当前全量行。
    /// </returns>
    IReadOnlyList<object> GetItems();

    /// <summary>
    /// 用对象列表替换全量行。
    /// </summary>
    /// <param name="items">
    /// 新的全量行。
    /// </param>
    void SetObjects(IEnumerable<object> items);
}

/// <summary>
/// 可调整当前页行顺序的分页源。
/// </summary>
public interface ITaktReorderablePagedSource
{
    /// <summary>
    /// 把当前页一行移动到新位置，并同步全量顺序。
    /// </summary>
    /// <param name="fromIndex">
    /// 当前页原位置，从 0 起。
    /// </param>
    /// <param name="toIndex">
    /// 当前页新位置，从 0 起。
    /// </param>
    void MovePageItem(int fromIndex, int toIndex);
}

/// <summary>
/// 内存分页数据源。
/// </summary>
/// <typeparam name="T">行类型。</typeparam>
public sealed class TaktPagedSource<T> : TaktPager, ITaktSortablePagedSource, ITaktPagedObjectSource, ITaktReorderablePagedSource
{
    private List<T> _all = [];

    /// <summary>
    /// 当前页行。
    /// </summary>
    public ObservableCollection<T> PageItems { get; } = new TaktResettablePageItems<T>();

    /// <summary>
    /// 全量行（导出用）。
    /// </summary>
    public IReadOnlyList<T> AllItems => _all;

    /// <summary>
    /// 全量条数。
    /// </summary>
    public int Count => _all.Count;

    /// <summary>
    /// 全量快照。
    /// </summary>
    public List<T> ToList() => [.. _all];

    /// <summary>
    /// 以对象列表返回全量行。
    /// </summary>
    /// <returns>
    /// 当前全量行。
    /// </returns>
    public IReadOnlyList<object> GetItems() => [.. _all.Cast<object>()];

    /// <summary>
    /// 用对象列表替换全量行。
    /// </summary>
    /// <param name="items">
    /// 新的全量行。
    /// </param>
    public void SetObjects(IEnumerable<object> items)
        => SetItems(items.Cast<T>());

    /// <summary>
    /// 替换全量数据并回到第 1 页。
    /// </summary>
    public void SetItems(IEnumerable<T> items)
    {
        _all = items as List<T> ?? [.. items];
        TotalCount = _all.Count;
        ResetToFirstPage();
    }

    /// <summary>
    /// 清空全量数据。
    /// </summary>
    public void Clear()
    {
        _all.Clear();
        TotalCount = 0;
        ResetToFirstPage();
    }

    /// <summary>
    /// 追加一行；当前在末页时刷新可见行，否则跳到末页。
    /// </summary>
    /// <param name="item">
    /// 新行。
    /// </param>
    /// <remarks>
    /// 末页未满时只追加当前页一行，避免整页 Reset 让 DataGrid 行索引失效。
    /// </remarks>
    public void Add(T item)
    {
        _all.Add(item);
        TotalCount = _all.Count;
        var size = PageSize <= 0 ? 50 : PageSize;
        if (PageIndex != PageCount)
            PageIndex = PageCount;
        else if (PageItems.Count < size)
            PageItems.Add(item);
        else
            ApplyPage();

        OnPropertyChanged(nameof(PageCount));
        OnPropertyChanged(nameof(SelectedPageOffset));
        OnPropertyChanged(nameof(PagerSuffixText));
        OnPropertyChanged(nameof(TotalText));
    }

    /// <summary>
    /// 按属性排序并刷新当前页。
    /// </summary>
    /// <param name="propertyName">
    /// 排序属性名。
    /// </param>
    /// <param name="ascending">
    /// true=升序，false=降序。
    /// </param>
    /// <remarks>
    /// 索引器属性需要参数，不能直接 GetValue，遇到时不排序。
    /// </remarks>
    public void SortBy(string propertyName, bool ascending)
    {
        var prop = typeof(T).GetProperty(propertyName);
        if (prop is null || prop.GetIndexParameters().Length > 0)
            return;

        _all = ascending
            ? [.. _all.OrderBy(x => prop.GetValue(x))]
            : [.. _all.OrderByDescending(x => prop.GetValue(x))];
        ApplyPage();
    }

    /// <summary>
    /// 把当前页一行移动到新位置，并同步全量顺序。
    /// </summary>
    /// <param name="fromIndex">
    /// 当前页原位置，从 0 起。
    /// </param>
    /// <param name="toIndex">
    /// 当前页新位置，从 0 起。
    /// </param>
    /// <remarks>
    /// 只改当前页对应的全量切片。翻页后仍保持本次顺序。列头排序会按属性重排。
    /// </remarks>
    public void MovePageItem(int fromIndex, int toIndex)
    {
        if (fromIndex == toIndex)
            return;

        var size = PageSize <= 0 ? 50 : PageSize;
        var skip = (Math.Max(1, PageIndex) - 1) * size;
        var from = skip + fromIndex;
        var to = skip + toIndex;
        if (from < 0 || to < 0 || from >= _all.Count || to >= _all.Count)
            return;

        var item = _all[from];
        _all.RemoveAt(from);
        _all.Insert(to, item);
        ApplyPage();
    }

    /// <summary>
    /// 按当前页刷新可见行。
    /// </summary>
    protected override void ApplyPage()
    {
        var size = PageSize <= 0 ? 50 : PageSize;
        var skip = (Math.Max(1, PageIndex) - 1) * size;
        var page = _all.Skip(skip).Take(size);
        if (PageItems is TaktResettablePageItems<T> resettable)
            resettable.ReplaceAll(page);
        else
        {
            PageItems.Clear();
            foreach (var item in page)
                PageItems.Add(item);
        }
    }
}

/// <summary>
/// 当前页集合。整页替换时只发出一次 Reset。
/// </summary>
/// <typeparam name="T">
/// 行类型。
/// </typeparam>

/// <remarks>
/// ApplyPage 用一次 Reset 替换当前页，避免 Clear 后再逐条 Add 让表格反复重建行。
/// </remarks>
internal sealed class TaktResettablePageItems<T> : ObservableCollection<T>
{
    /// <summary>
    /// 用新的当前页整体替换现有行。
    /// </summary>
    /// <param name="items">
    /// 新的当前页行。
    /// </param>
    public void ReplaceAll(IEnumerable<T> items)
    {
        CheckReentrancy();
        Items.Clear();
        foreach (var item in items)
            Items.Add(item);

        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnPropertyChanged(new PropertyChangedEventArgs("Item[]"));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}
