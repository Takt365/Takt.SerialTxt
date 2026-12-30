// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktDataGridPagerSort.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：分页表格按全量数据排序后再切当前页。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml.Data;

namespace Takt.Serial.Controls;

/// <summary>
/// 可按属性名排序的分页源。
/// </summary>
public interface ITaktSortablePagedSource
{
    /// <summary>
    /// 按属性排序并刷新当前页。
    /// </summary>
    void SortBy(string propertyName, bool ascending);
}

/// <summary>
/// DataGrid 列头排序：对分页全量数据排序。
/// </summary>
public static class TaktDataGridPagerSort
{
    /// <summary>
    /// 处理列头排序。
    /// </summary>
    public static void Handle(object sender, DataGridColumnEventArgs e)
    {
        if (sender is not DataGrid grid)
            return;
        if (grid.Tag is not ITaktSortablePagedSource source)
            return;
        if (e.Column is not DataGridBoundColumn bound)
            return;
        if (bound.Binding is not Binding binding || TaktStringHelper.IsNullOrWhiteSpace(binding.Path?.Path))
            return;

        var ascending = e.Column.SortDirection != DataGridSortDirection.Ascending;
        foreach (var column in grid.Columns)
            column.SortDirection = null;

        e.Column.SortDirection = ascending
            ? DataGridSortDirection.Ascending
            : DataGridSortDirection.Descending;
        source.SortBy(binding.Path.Path, ascending);
    }
}
