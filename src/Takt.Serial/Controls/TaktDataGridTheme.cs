// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktDataGridTheme.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：主题切换后立即重套 DataGrid 已实现行的底色、前景和视觉状态。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using CommunityToolkit.WinUI.UI.Controls.Primitives;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using Takt.Serial.Services;
using Windows.UI;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格主题刷新。
/// </summary>
/// <remarks>
/// DataGrid 斑马纹写在 NormalAlternatingRow 视觉状态里。
/// 主题切换后该状态不会重入，已实现的奇数行会一直停在旧主题色，直到滚动回收行。
/// </remarks>
internal static class TaktDataGridTheme
{
    /// <summary>
    /// 偶数行背景矩形使用的透明画刷。
    /// </summary>
    private static readonly SolidColorBrush TransparentBrush = new(Colors.Transparent);

    /// <summary>
    /// 按当前主题重套整张表及其已实现行。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    public static void Apply(DataGrid? grid)
    {
        if (grid is null)
            return;

        var layer = GetThemeBrush("LayerFillColorDefaultBrush", Color.FromArgb(255, 255, 255, 255), Color.FromArgb(255, 44, 44, 44));
        var alt = GetThemeBrush("TaktDataGridRowAltBrush", Color.FromArgb(255, 245, 245, 245), Color.FromArgb(255, 51, 51, 51));
        var selected = GetThemeBrush("TaktDataGridRowSelectedBrush", Color.FromArgb(255, 232, 232, 232), Color.FromArgb(255, 58, 58, 58));
        var divider = GetThemeBrush("DividerStrokeColorDefaultBrush", Color.FromArgb(255, 224, 224, 224), Color.FromArgb(255, 63, 63, 63));
        var text = TaktThemeHelper.GetTextPrimaryBrush();
        var theme = TaktThemeHelper.Current;

        grid.RequestedTheme = theme;
        grid.Background = layer;
        grid.RowBackground = layer;
        grid.AlternatingRowBackground = alt;
        grid.RowForeground = text;
        grid.AlternatingRowForeground = text;
        grid.HorizontalGridLinesBrush = divider;
        grid.VerticalGridLinesBrush = divider;

        TaktVisualTree.Walk(grid, node =>
        {
            if (node is DataGridRow row)
                ApplyRow(grid, row, layer, alt, selected, text, theme);
            else if (node is DataGridColumnHeader header)
                header.RequestedTheme = theme;
            return true;
        });

        // 主题切换后重新同步右侧操作列覆盖层，令其表头、分隔线与背景跟随新主题画刷。
        TaktDataGridFrozenPane.Apply(grid);
    }

    /// <summary>
    /// 按当前主题重套一行。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="row">
    /// 已实现的数据行。
    /// </param>
    public static void ApplyRow(DataGrid? grid, DataGridRow? row)
    {
        if (grid is null || row is null)
            return;

        var layer = GetThemeBrush("LayerFillColorDefaultBrush", Color.FromArgb(255, 255, 255, 255), Color.FromArgb(255, 44, 44, 44));
        var alt = GetThemeBrush("TaktDataGridRowAltBrush", Color.FromArgb(255, 245, 245, 245), Color.FromArgb(255, 51, 51, 51));
        var selected = GetThemeBrush("TaktDataGridRowSelectedBrush", Color.FromArgb(255, 232, 232, 232), Color.FromArgb(255, 58, 58, 58));
        ApplyRow(grid, row, layer, alt, selected, TaktThemeHelper.GetTextPrimaryBrush(), TaktThemeHelper.Current);
    }

    /// <summary>
    /// 计算一行当前应显示的行背景。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="row">
    /// 已实现的数据行。
    /// </param>
    /// <returns>
    /// 行背景画刷。
    /// </returns>
    /// <remarks>
    /// 与 ApplyRow 的口径一致：选中态优先，其次奇数行斑马纹，否则偶数行底色。
    /// 右侧操作列覆盖层用本方法取单元格背景，保证与真实内容列完全一致。
    /// </remarks>
    internal static Brush ResolveRowBackground(DataGrid grid, DataGridRow row)
    {
        var layer = GetThemeBrush("LayerFillColorDefaultBrush", Color.FromArgb(255, 255, 255, 255), Color.FromArgb(255, 44, 44, 44));
        var alt = GetThemeBrush("TaktDataGridRowAltBrush", Color.FromArgb(255, 245, 245, 245), Color.FromArgb(255, 51, 51, 51));
        var selected = GetThemeBrush("TaktDataGridRowSelectedBrush", Color.FromArgb(255, 232, 232, 232), Color.FromArgb(255, 58, 58, 58));
        var index = row.GetIndex();
        var isSelected = row.DataContext is not null && grid.SelectedItems.Contains(row.DataContext);
        return isSelected ? selected : (index % 2 == 1 ? alt : layer);
    }

    /// <summary>
    /// 写入一行的主题、底色、前景和视觉状态。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="row">
    /// 已实现的数据行。
    /// </param>
    /// <param name="layer">
    /// 偶数行底色。
    /// </param>
    /// <param name="alt">
    /// 奇数行底色。
    /// </param>
    /// <param name="selected">
    /// 选中行底色。
    /// </param>
    /// <param name="text">
    /// 主文本色。
    /// </param>
    /// <param name="theme">
    /// 当前元素主题。
    /// </param>
    private static void ApplyRow(
        DataGrid grid,
        DataGridRow row,
        Brush layer,
        Brush alt,
        Brush selected,
        Brush text,
        ElementTheme theme)
    {
        row.RequestedTheme = theme;
        row.Background = layer;
        row.Foreground = text;

        var index = row.GetIndex();
        var isSelected = row.DataContext is not null && grid.SelectedItems.Contains(row.DataContext);
        var fill = isSelected ? selected : (index % 2 == 1 ? alt : TransparentBrush);
        var rootBackground = isSelected ? selected : (index % 2 == 1 ? alt : layer);

        VisualStateManager.GoToState(row, "Normal", false);
        if (isSelected)
            VisualStateManager.GoToState(row, "NormalSelected", false);
        else if (index % 2 == 1)
            VisualStateManager.GoToState(row, "NormalAlternatingRow", false);

        var root = TaktVisualTree.Find<Panel>(row, node => node is Panel panel && panel.Name == "RowRoot" ? panel : null);
        if (root is not null)
            root.Background = rootBackground;

        var rect = TaktVisualTree.Find<Rectangle>(row, node => node is Rectangle rectangle && rectangle.Name == "BackgroundRectangle" ? rectangle : null);
        if (rect is not null)
            rect.Fill = fill;

        TaktVisualTree.Walk(row, node =>
        {
            if (node is TextBlock textBlock)
                textBlock.Foreground = text;
            else if (node is Control control && control is not DataGridRow)
                control.RequestedTheme = theme;
            return true;
        });
    }

    /// <summary>
    /// 从当前主题字典取画刷。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <param name="lightFallback">
    /// 明亮主题找不到资源时的回退色。
    /// </param>
    /// <param name="darkFallback">
    /// 暗黑主题找不到资源时的回退色。
    /// </param>
    /// <returns>
    /// 当前主题画刷。
    /// </returns>
    private static Brush GetThemeBrush(string key, Color lightFallback, Color darkFallback)
    {
        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        var themeKey = dark ? "Dark" : "Light";
        if (Application.Current?.Resources is { } resources
            && TryFindThemeBrush(resources, themeKey, key, out var brush))
        {
            return brush;
        }

        return new SolidColorBrush(dark ? darkFallback : lightFallback);
    }

    /// <summary>
    /// 在资源字典及其合并字典中查找主题画刷。
    /// </summary>
    /// <param name="dictionary">
    /// 起始资源字典。
    /// </param>
    /// <param name="themeKey">
    /// ThemeDictionaries 键，Light 或 Dark。
    /// </param>
    /// <param name="key">
    /// 画刷资源键。
    /// </param>
    /// <param name="brush">
    /// 找到的画刷。
    /// </param>
    /// <returns>
    /// true=找到画刷。
    /// </returns>
    private static bool TryFindThemeBrush(ResourceDictionary dictionary, string themeKey, string key, out Brush brush)
    {
        if (dictionary.ThemeDictionaries.TryGetValue(themeKey, out var themeObject)
            && themeObject is ResourceDictionary themeDictionary
            && themeDictionary.TryGetValue(key, out var value)
            && value is Brush found)
        {
            brush = found;
            return true;
        }

        foreach (var merged in dictionary.MergedDictionaries)
        {
            if (TryFindThemeBrush(merged, themeKey, key, out brush))
                return true;
        }

        brush = TransparentBrush;
        return false;
    }
}
