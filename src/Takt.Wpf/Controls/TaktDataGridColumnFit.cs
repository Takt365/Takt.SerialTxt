// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Controls
// 文件名称：TaktDataGridColumnFit.cs
// 创建时间：2026-12-27
// 创建人：Takt365(Cursor AI)
// 功能描述：按视口自动分配表格列宽，并处理列头与单元格溢出省略。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using CommunityToolkit.WinUI.UI.Controls;
using CommunityToolkit.WinUI.UI.Controls.Primitives;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Helpers;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Controls;

/// <summary>
/// 表格列宽与溢出处理。
/// </summary>
/// <remarks>
/// 内容列可伸缩。自动列宽按当前视口分配像素宽度。
/// 列头和单元格溢出显示省略号，完整文本写入提示。
/// </remarks>
internal static class TaktDataGridColumnFit
{
    /// <summary>
    /// 内容列默认下限。
    /// </summary>
    private const double DefaultMinWidth = 48;

    /// <summary>
    /// 列头左右内边距合计。
    /// </summary>
    private const double HeaderHorizontalPadding = 32;

    /// <summary>
    /// 单元格左右内边距合计。
    /// </summary>
    private const double CellHorizontalPadding = 24;

    /// <summary>
    /// 可排序列头预留给排序箭头的宽度。
    /// </summary>
    private const double SortGlyphWidth = 18;

    /// <summary>
    /// 列右侧网格线宽度。
    /// </summary>
    private const double ColumnGridLineWidth = 1;

    /// <summary>
    /// 自动列宽额外余量。
    /// </summary>
    private const double AutoFitSlack = 4;

    /// <summary>
    /// 按内容测算时的列宽上限。
    /// </summary>
    private const double MaxPreferredWidth = 480;

    /// <summary>
    /// 纵向滚动条预留宽度。
    /// </summary>
    private const double VerticalScrollBarWidth = 16;

    /// <summary>
    /// 给绑定列套用省略文本，并允许内容列伸缩。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    public static void ApplyColumnChrome(DataGridColumn column)
    {
        if (column is TaktSelectColumn or TaktRowNumberColumn)
            return;

        if (column is DataGridBoundColumn bound)
        {
            if (Application.Current?.Resources.TryGetValue("TaktDataGridCellTextStyle", out var resource) == true
                && resource is Style style)
                bound.ElementStyle = style;
        }

        if (column is not TaktOperationColumn)
        {
            column.CanUserResize = true;
            column.CanUserReorder = true;
        }
    }

    /// <summary>
    /// 按视口和当前行内容分配列宽。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="items">
    /// 当前可见行。
    /// </param>
    /// <param name="declaredMinWidths">
    /// 页面声明的列最小宽度。
    /// </param>
    public static void Fit(DataGrid? grid, IReadOnlyList<object> items, Dictionary<DataGridColumn, double> declaredMinWidths)
    {
        if (grid is null || grid.ActualWidth <= 0)
            return;

        var viewport = grid.ActualWidth;
        if (grid.VerticalScrollBarVisibility != ScrollBarVisibility.Disabled)
            viewport = Math.Max(0, viewport - VerticalScrollBarWidth);

        var fixedWidth = 0d;
        var flexible = new List<DataGridColumn>();
        foreach (var column in grid.Columns)
        {
            if (column.Visibility != Visibility.Visible)
                continue;

            if (!declaredMinWidths.ContainsKey(column))
                declaredMinWidths[column] = column.MinWidth;

            if (IsFixedColumn(column))
            {
                var width = column.ActualWidth > 0 ? column.ActualWidth : Math.Max(column.MinWidth, column.Width.DisplayValue);
                if (width <= 0)
                    width = Math.Max(DefaultMinWidth, declaredMinWidths[column]);
                fixedWidth += width;
                continue;
            }

            flexible.Add(column);
        }

        if (flexible.Count == 0)
            return;

        var available = Math.Max(0, viewport - fixedWidth);
        var floors = new double[flexible.Count];
        var preferred = new double[flexible.Count];
        var floorSum = 0d;
        var preferredSum = 0d;
        for (var i = 0; i < flexible.Count; i++)
        {
            var column = flexible[i];
            var declared = declaredMinWidths[column];
            floors[i] = Math.Max(DefaultMinWidth, declared > 0 ? declared : DefaultMinWidth);
            var headerNeed = MeasureHeaderNeed(column);
            var cellNeed = MeasureCellNeed(column, items);
            preferred[i] = Math.Max(floors[i], Math.Min(Math.Max(headerNeed, cellNeed), MaxPreferredWidth));
            floorSum += floors[i];
            preferredSum += preferred[i];
        }

        var widths = new double[flexible.Count];
        if (preferredSum <= available)
        {
            var extra = available - preferredSum;
            for (var i = 0; i < flexible.Count; i++)
                widths[i] = preferred[i] + extra * (preferred[i] / preferredSum);
        }
        else if (floorSum <= available)
        {
            var remain = available - floorSum;
            var overflow = preferredSum - floorSum;
            for (var i = 0; i < flexible.Count; i++)
            {
                var share = overflow <= 0 ? 0 : remain * ((preferred[i] - floors[i]) / overflow);
                widths[i] = floors[i] + share;
            }
        }
        else
        {
            for (var i = 0; i < flexible.Count; i++)
                widths[i] = floors[i];
        }

        for (var i = 0; i < flexible.Count; i++)
        {
            var column = flexible[i];
            var next = Math.Max(floors[i], Math.Floor(widths[i]));
            if (Math.Abs(column.MinWidth - floors[i]) >= 0.5)
                column.MinWidth = floors[i];
            if (column.Width.UnitType != DataGridLengthUnitType.Pixel || Math.Abs(column.Width.DisplayValue - next) >= 0.5)
                column.Width = new DataGridLength(next);
            if (!column.CanUserResize)
                column.CanUserResize = true;
        }

        ApplyHeaderChrome(grid);
    }

    /// <summary>
    /// 列头文本溢出时省略，并写入完整列名提示。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    public static void ApplyHeaderChrome(DataGrid? grid)
    {
        if (grid is null)
            return;

        TaktVisualTree.Walk(grid, node =>
        {
            if (node is not DataGridColumnHeader header)
                return true;

            ClipToBounds(header);
            TaktVisualTree.Walk(header, child =>
            {
                if (child is TextBlock textBlock)
                    ApplyTextOverflow(textBlock);
                return true;
            });
            return true;
        });
    }

    /// <summary>
    /// 单元格文本溢出时省略，并写入完整内容提示。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    public static void ApplyRowOverflow(DependencyObject row)
    {
        TaktVisualTree.Walk(row, current =>
        {
            if (current is DataGridCell cell)
                ClipToBounds(cell);

            if (current is not TextBlock textBlock || ReferenceEquals(current, row))
                return true;

            ApplyTextOverflow(textBlock);
            return true;
        });
    }

    /// <summary>
    /// 按系统信息行数设置表格高度。
    /// </summary>
    /// <param name="grid">
    /// 系统信息表格。
    /// </param>
    /// <param name="rowCount">
    /// 当前行数。
    /// </param>
    public static void ApplyCompactHeight(DataGrid grid, int rowCount)
    {
        var rows = Math.Max(rowCount, 1);
        var height = 40 + rows * 36 + 2;
        if (double.IsNaN(grid.Height) || Math.Abs(grid.Height - height) >= 0.5)
            grid.Height = height;
        var visibility = rowCount <= 0 ? Visibility.Collapsed : Visibility.Visible;
        if (grid.Visibility != visibility)
            grid.Visibility = visibility;
    }

    /// <summary>
    /// 选择列、行号列、操作列和不可伸缩列保持固定宽度。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 固定列时为 true。
    /// </returns>
    private static bool IsFixedColumn(DataGridColumn column)
        => column is TaktSelectColumn or TaktRowNumberColumn or TaktOperationColumn
            || !column.CanUserResize;

    /// <summary>
    /// 把元素裁切在自身宽高内，避免文字画到相邻列。
    /// </summary>
    /// <param name="element">
    /// 列头或单元格。
    /// </param>
    private static void ClipToBounds(FrameworkElement element)
    {
        if (element.ActualWidth <= 0 || element.ActualHeight <= 0)
            return;

        if (element.Clip is RectangleGeometry existing
            && Math.Abs(existing.Rect.Width - element.ActualWidth) < 0.5
            && Math.Abs(existing.Rect.Height - element.ActualHeight) < 0.5)
            return;

        element.Clip = new RectangleGeometry
        {
            Rect = new Windows.Foundation.Rect(0, 0, element.ActualWidth, element.ActualHeight)
        };
    }

    /// <summary>
    /// 单行文本溢出时显示省略号。
    /// </summary>
    /// <param name="textBlock">
    /// 文本块。
    /// </param>
    private static void ApplyTextOverflow(TextBlock textBlock)
    {
        if (textBlock.TextTrimming != TextTrimming.CharacterEllipsis)
            textBlock.TextTrimming = TextTrimming.CharacterEllipsis;
        if (textBlock.TextWrapping != TextWrapping.NoWrap)
            textBlock.TextWrapping = TextWrapping.NoWrap;
        var overflow = textBlock.IsTextTrimmed && !TaktStringHelper.IsNullOrWhiteSpace(textBlock.Text);
        var tip = overflow ? textBlock.Text : null;
        if (!Equals(ToolTipService.GetToolTip(textBlock), tip))
            ToolTipService.SetToolTip(textBlock, tip);
    }

    /// <summary>
    /// 计算完整显示列头所需宽度。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 含内边距、排序箭头和网格线的列头宽度。
    /// </returns>
    private static double MeasureHeaderNeed(DataGridColumn column)
    {
        var text = ResolveHeaderText(column);
        var textWidth = MeasureTextWidth(text, 14, Microsoft.UI.Text.FontWeights.SemiBold);
        var sort = column.CanUserSort ? SortGlyphWidth : 0;
        return Math.Ceiling(textWidth + HeaderHorizontalPadding + sort + ColumnGridLineWidth + AutoFitSlack);
    }

    /// <summary>
    /// 计算当前行单元格完整显示所需宽度。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <param name="items">
    /// 当前行。
    /// </param>
    /// <returns>
    /// 含内边距和网格线的单元格宽度；没有可测文本时为 0。
    /// </returns>
    private static double MeasureCellNeed(DataGridColumn column, IReadOnlyList<object> items)
    {
        double max = 0;
        foreach (var item in items)
        {
            var text = ReadColumnDisplayText(item, column);
            if (TaktStringHelper.IsNullOrWhiteSpace(text))
                continue;
            max = Math.Max(max, MeasureTextWidth(text, 14, Microsoft.UI.Text.FontWeights.Normal));
        }

        return max <= 0 ? 0 : Math.Ceiling(max + CellHorizontalPadding + ColumnGridLineWidth + AutoFitSlack);
    }

    /// <summary>
    /// 读取已翻译的列头文本。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 当前语言列头。
    /// </returns>
    private static string ResolveHeaderText(DataGridColumn column)
    {
        var header = column.Header?.ToString();
        if (TaktStringHelper.IsNullOrWhiteSpace(header))
            return TaktLocalizer.T("ui.text.column.label");
        if (header.StartsWith("ui.text.", StringComparison.Ordinal))
            return TaktLocalizer.T(header);
        return header;
    }

    /// <summary>
    /// 测量单行文本宽度。
    /// </summary>
    /// <param name="text">
    /// 待测文本。
    /// </param>
    /// <param name="fontSize">
    /// 字号。
    /// </param>
    /// <param name="fontWeight">
    /// 字重。
    /// </param>
    /// <returns>
    /// 文本理想宽度。
    /// </returns>
    private static double MeasureTextWidth(string text, double fontSize, Windows.UI.Text.FontWeight fontWeight)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return 0;

        var probe = new TextBlock
        {
            Text = text,
            FontSize = fontSize,
            FontWeight = fontWeight,
            TextWrapping = TextWrapping.NoWrap
        };
        probe.Measure(new Windows.Foundation.Size(double.PositiveInfinity, double.PositiveInfinity));
        return probe.DesiredSize.Width;
    }

    /// <summary>
    /// 读取一行在指定列上的显示文本。
    /// </summary>
    /// <param name="item">
    /// 当前行。
    /// </param>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 单元格文本。
    /// </returns>
    private static string ReadColumnDisplayText(object item, DataGridColumn column)
    {
        if (column is not DataGridBoundColumn bound || bound.Binding is not Binding binding)
            return string.Empty;

        object? value = item;
        var path = binding.Path?.Path;
        if (!TaktStringHelper.IsNullOrWhiteSpace(path))
            value = ReadPropertyValue(item, path);

        if (binding.Converter is not null)
            value = binding.Converter.Convert(value ?? item, typeof(string), binding.ConverterParameter, string.Empty);

        return TaktStringHelper.FormatValue(value);
    }

    /// <summary>
    /// 按属性路径读取值。
    /// </summary>
    /// <param name="item">
    /// 当前行。
    /// </param>
    /// <param name="path">
    /// 属性路径。
    /// </param>
    /// <returns>
    /// 属性值。
    /// </returns>
    private static object? ReadPropertyValue(object item, string path)
    {
        object? current = item;
        foreach (var part in path.Split('.'))
        {
            if (current is null)
                return null;
            var property = current.GetType().GetProperty(part, BindingFlags.Public | BindingFlags.Instance);
            if (property is null || property.GetIndexParameters().Length > 0)
                return null;
            current = property.GetValue(current);
        }

        return current;
    }
}
