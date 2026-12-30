// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktDataGridFrozenPane.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：冻结选择列、行号列和操作列的表头与单元格，只让中间列横向滚动。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using CommunityToolkit.WinUI.UI.Controls;
using CommunityToolkit.WinUI.UI.Controls.Primitives;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Takt.Serial.Localization;
using Takt.Serial.Services;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格冻结列。
/// </summary>
/// <remarks>
/// 左侧冻结选择列、行号列和展开列，右侧按当前视口冻结操作列。表头与单元格一起冻结。
/// 中间内容列横向滚动，并裁切到左右冻结列内侧，避免盖住行号或操作列。
/// CommunityToolkit DataGrid 会把滚出视口的单元格收起，操作列因此改由视口右侧覆盖层显示。
/// </remarks>
internal static class TaktDataGridFrozenPane
{
    /// <summary>
    /// 读取列头可视元素。
    /// </summary>
    private static readonly PropertyInfo? HeaderCellProperty =
        typeof(DataGridColumn).GetProperty("HeaderCell", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    /// <summary>
    /// 读取表格内部横向偏移。
    /// </summary>
    private static readonly PropertyInfo? HorizontalOffsetProperty =
        typeof(DataGrid).GetProperty("HorizontalOffset", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

    /// <summary>
    /// 右侧操作列覆盖层标记。
    /// </summary>
    private const string OverlayTag = "TaktOperationFreezeOverlay";

    /// <summary>
    /// 左侧冻结列表头层级。
    /// </summary>
    private const int LeftFrozenZIndex = 20;

    /// <summary>
    /// 右侧操作列覆盖层层级。
    /// </summary>
    private const int RightFrozenZIndex = 30;

    /// <summary>
    /// 纵向滚动条宽度未知时的预留值。
    /// </summary>
    /// <remarks>
    /// 与 TaktDataGridColumnFit 的 VerticalScrollBarWidth 一致，供覆盖层与视口在滚动条未测量时按同一宽度预留。
    /// </remarks>
    private const double VerticalScrollBarReserve = 16;

    /// <summary>
    /// 正在同步覆盖层，避免布局回调重入。
    /// </summary>
    private static bool _syncingOverlay;

    /// <summary>
    /// 已排队等待布局结束后同步覆盖层的表格。
    /// </summary>
    private static readonly HashSet<DataGrid> PendingOverlayGrids = [];

    /// <summary>
    /// 套用冻结列的表头、单元格、裁切和右侧操作列覆盖层。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    public static void Apply(DataGrid? grid)
    {
        if (grid is null || grid.ActualWidth <= 0)
            return;

        var columns = VisibleColumns(grid);
        if (columns.Count == 0)
            return;

        var leftFrozenCount = CountLeftFrozenColumns(columns);
        if (grid.FrozenColumnCount != leftFrozenCount)
            grid.FrozenColumnCount = leftFrozenCount;

        var operation = columns.OfType<TaktOperationColumn>().LastOrDefault();
        var viewport = ReadViewportWidth(grid);
        var operationWidth = operation is null ? 0 : ColumnWidth(operation);
        var leftFrozenWidth = 0d;
        for (var i = 0; i < leftFrozenCount; i++)
            leftFrozenWidth += ColumnWidth(columns[i]);
        var pinOperation = operation is not null && operationWidth > 0 && viewport > leftFrozenWidth + 0.5;
        var rightFrozenLeft = pinOperation ? Math.Max(leftFrozenWidth, viewport - operationWidth) : double.PositiveInfinity;
        var offset = ReadHorizontalOffset(grid);

        foreach (var column in columns)
        {
            var header = ReadHeader(column);
            if (header is null)
                continue;

            ApplyElement(
                header,
                column,
                columns,
                operation,
                pinOperation,
                leftFrozenWidth,
                rightFrozenLeft,
                offset);
        }

        TaktVisualTree.Walk(grid, node =>
        {
            if (node is not DataGridRow row)
                return true;

            foreach (var column in columns)
            {
                var cell = FindCell(column, row);
                if (cell is null)
                    continue;

                ApplyElement(
                    cell,
                    column,
                    columns,
                    operation,
                    pinOperation,
                    leftFrozenWidth,
                    rightFrozenLeft,
                    offset);
            }

            return true;
        });

        QueueOperationOverlay(grid);
    }

    /// <summary>
    /// 布局完成后再同步右侧操作列覆盖层，避免在 LayoutUpdated 中改子元素引发布局循环。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    private static void QueueOperationOverlay(DataGrid grid)
    {
        if (!PendingOverlayGrids.Add(grid))
            return;

        if (!grid.DispatcherQueue.TryEnqueue(() =>
            {
                PendingOverlayGrids.Remove(grid);
                SyncOperationOverlay(grid);
            }))
        {
            PendingOverlayGrids.Remove(grid);
            SyncOperationOverlay(grid);
        }
    }

    /// <summary>
    /// 读取表格横向滚动偏移。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 横向偏移像素。
    /// </returns>
    public static double ReadHorizontalOffset(DataGrid? grid)
    {
        if (grid is null)
            return 0;
        if (HorizontalOffsetProperty?.GetValue(grid) is double offset)
            return offset;

        var bar = FindHorizontalBar(grid);
        return bar?.Value ?? 0;
    }

    /// <summary>
    /// 查找表格内部横向滚动条。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 横向滚动条；尚未生成时为 null。
    /// </returns>
    public static ScrollBar? FindHorizontalBar(DataGrid? grid)
    {
        if (grid is null)
            return null;

        return TaktVisualTree.Find<ScrollBar>(
            grid,
            node => node is ScrollBar bar && bar.Orientation == Orientation.Horizontal ? bar : null);
    }

    /// <summary>
    /// 按冻结列规则处理一个表头或单元格。
    /// </summary>
    /// <param name="element">
    /// 表头或单元格。
    /// </param>
    /// <param name="column">
    /// 所属列。
    /// </param>
    /// <param name="columns">
    /// 当前可见列。
    /// </param>
    /// <param name="operation">
    /// 操作列。
    /// </param>
    /// <param name="pinOperation">
    /// 是否把操作列钉在右侧。
    /// </param>
    /// <param name="leftFrozenWidth">
    /// 左侧冻结列总宽。
    /// </param>
    /// <param name="rightFrozenLeft">
    /// 右侧冻结列左边缘。
    /// </param>
    /// <param name="offset">
    /// 当前横向滚动偏移。
    /// </param>
    private static void ApplyElement(
        FrameworkElement element,
        DataGridColumn column,
        IReadOnlyList<DataGridColumn> columns,
        TaktOperationColumn? operation,
        bool pinOperation,
        double leftFrozenWidth,
        double rightFrozenLeft,
        double offset)
    {
        if (IsLeftFrozenColumn(column))
        {
            ResetShift(element);
            element.Clip = null;
            element.Opacity = 1;
            element.IsHitTestVisible = true;
            Canvas.SetZIndex(element, LeftFrozenZIndex);
            return;
        }

        if (pinOperation && ReferenceEquals(column, operation))
        {
            ResetShift(element);
            element.Clip = null;
            element.Opacity = 0;
            element.IsHitTestVisible = false;
            Canvas.SetZIndex(element, 0);
            return;
        }

        ResetShift(element);
        element.Opacity = 1;
        element.IsHitTestVisible = true;
        Canvas.SetZIndex(element, 0);
        ClipMiddle(element, columns, column, leftFrozenWidth, rightFrozenLeft, offset);
    }

    /// <summary>
    /// 把中间列裁切到左右冻结列之间。
    /// </summary>
    /// <param name="element">
    /// 表头或单元格。
    /// </param>
    /// <param name="columns">
    /// 当前可见列。
    /// </param>
    /// <param name="column">
    /// 所属列。
    /// </param>
    /// <param name="leftFrozenWidth">
    /// 左侧冻结列总宽。
    /// </param>
    /// <param name="rightFrozenLeft">
    /// 右侧冻结列左边缘。
    /// </param>
    /// <param name="offset">
    /// 当前横向滚动偏移。
    /// </param>
    private static void ClipMiddle(
        FrameworkElement element,
        IReadOnlyList<DataGridColumn> columns,
        DataGridColumn column,
        double leftFrozenWidth,
        double rightFrozenLeft,
        double offset)
    {
        var width = element.ActualWidth > 0 ? element.ActualWidth : ColumnWidth(column);
        var height = element.ActualHeight;
        if (width <= 0 || height <= 0)
            return;

        var layoutLeft = ReadColumnLayoutLeft(columns, column, offset);
        var clipLeft = Math.Max(0, leftFrozenWidth - layoutLeft);
        var clipRight = width;
        if (!double.IsPositiveInfinity(rightFrozenLeft))
            clipRight = Math.Min(clipRight, rightFrozenLeft - layoutLeft);

        if (clipLeft <= 0.5 && clipRight >= width - 0.5)
        {
            element.Clip = null;
            return;
        }

        element.Clip = new RectangleGeometry
        {
            Rect = new Windows.Foundation.Rect(
                clipLeft,
                0,
                Math.Max(0, clipRight - clipLeft),
                height)
        };
    }

    /// <summary>
    /// 按当前视口在表格右侧同步操作列覆盖层。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    private static void SyncOperationOverlay(DataGrid grid)
    {
        if (_syncingOverlay || grid.ActualWidth <= 0)
            return;

        var host = VisualTreeHelper.GetParent(grid) as Panel;
        if (host is null)
            return;

        var columns = VisibleColumns(grid);
        var operation = columns.OfType<TaktOperationColumn>().LastOrDefault();
        var viewport = ReadViewportWidth(grid);
        var operationWidth = operation is null ? 0 : ColumnWidth(operation);
        var leftFrozenCount = CountLeftFrozenColumns(columns);
        var leftFrozenWidth = 0d;
        for (var i = 0; i < leftFrozenCount; i++)
            leftFrozenWidth += ColumnWidth(columns[i]);
        var pinOperation = operation is not null && operationWidth > 0 && viewport > leftFrozenWidth + 0.5;

        _syncingOverlay = true;
        try
        {
            var overlay = FindOverlay(host);
            if (!pinOperation || operation is null)
            {
                if (overlay is not null && overlay.Visibility != Visibility.Collapsed)
                    overlay.Visibility = Visibility.Collapsed;
                return;
            }

            overlay ??= CreateOverlay(host, grid);
            if (overlay.Visibility != Visibility.Visible)
                overlay.Visibility = Visibility.Visible;
            if (double.IsNaN(overlay.Width) || Math.Abs(overlay.Width - operationWidth) >= 0.5)
                overlay.Width = operationWidth;
            var margin = new Thickness(0, 0, ReadVerticalScrollBarReserve(grid), ReadHorizontalScrollBarHeight(grid));
            if (overlay.Margin != margin)
                overlay.Margin = margin;
            var overlayHeight = Math.Max(0, grid.ActualHeight - overlay.Margin.Bottom);
            if (double.IsNaN(overlay.Height) || Math.Abs(overlay.Height - overlayHeight) >= 0.5)
                overlay.Height = overlayHeight;
            Canvas.SetZIndex(overlay, RightFrozenZIndex);

            var layerBrush = grid.Background;
            if (layerBrush is not null && !ReferenceEquals(overlay.Background, layerBrush))
                overlay.Background = layerBrush;

            if (overlay.Child is not Grid body || body.Children.Count < 2)
                return;

            var headerHeight = ReadHeaderHeight(grid);
            if (body.RowDefinitions.Count > 0
                && (double.IsNaN(body.RowDefinitions[0].Height.Value) || Math.Abs(body.RowDefinitions[0].Height.Value - headerHeight) >= 0.5))
                body.RowDefinitions[0].Height = new GridLength(headerHeight);

            var headerBrush = ReadHeaderBrush();
            var dividerBrush = ReadDividerBrush();

            if (body.Children[0] is Border header)
            {
                if (double.IsNaN(header.Height) || Math.Abs(header.Height - headerHeight) >= 0.5)
                    header.Height = headerHeight;
                if (!ReferenceEquals(header.Background, headerBrush))
                    header.Background = headerBrush;
                if (!ReferenceEquals(header.BorderBrush, dividerBrush))
                    header.BorderBrush = dividerBrush;
                if (header.Child is TextBlock title)
                {
                    var operationTitle = TaktLocalizer.T("ui.text.operation.message");
                    if (!string.Equals(title.Text, operationTitle, StringComparison.Ordinal))
                        title.Text = operationTitle;
                    var titleBrush = TaktThemeHelper.GetTextPrimaryBrush();
                    if (!ReferenceEquals(title.Foreground, titleBrush))
                        title.Foreground = titleBrush;
                }
            }

            if (body.Children[1] is not Canvas canvas)
                return;

            var rows = new List<DataGridRow>();
            TaktVisualTree.Walk(grid, node =>
            {
                if (node is DataGridRow row && row.Visibility == Visibility.Visible && row.ActualHeight > 0)
                    rows.Add(row);
                return true;
            });

            while (canvas.Children.Count > rows.Count)
                canvas.Children.RemoveAt(canvas.Children.Count - 1);

            for (var i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                var origin = ReadOrigin(row, grid);
                var top = origin.Y - headerHeight;
                Border cell;
                if (i < canvas.Children.Count && canvas.Children[i] is Border existing)
                    cell = existing;
                else
                {
                    cell = new Border
                    {
                        BorderBrush = ReadDividerBrush(),
                        BorderThickness = new Thickness(1, 0, 0, 1),
                        Child = new TaktOperationCell()
                    };
                    canvas.Children.Add(cell);
                }

                if (double.IsNaN(cell.Width) || Math.Abs(cell.Width - operationWidth) >= 0.5)
                    cell.Width = operationWidth;
                if (double.IsNaN(cell.Height) || Math.Abs(cell.Height - row.ActualHeight) >= 0.5)
                    cell.Height = row.ActualHeight;
                if (!ReferenceEquals(cell.BorderBrush, dividerBrush))
                    cell.BorderBrush = dividerBrush;
                var background = TaktDataGridTheme.ResolveRowBackground(grid, row);
                if (!ReferenceEquals(cell.Background, background))
                    cell.Background = background;
                var visibility = top + row.ActualHeight < 0 || origin.Y > grid.ActualHeight
                    ? Visibility.Collapsed
                    : Visibility.Visible;
                if (cell.Visibility != visibility)
                    cell.Visibility = visibility;
                if (cell.Child is TaktOperationCell operationCell)
                {
                    if (!ReferenceEquals(operationCell.DataContext, row.DataContext))
                        operationCell.DataContext = row.DataContext;
                    operationCell.RefreshChrome();
                }

                Canvas.SetLeft(cell, 0);
                if (double.IsNaN(Canvas.GetTop(cell)) || Math.Abs(Canvas.GetTop(cell) - top) >= 0.5)
                    Canvas.SetTop(cell, top);
            }
        }
        finally
        {
            _syncingOverlay = false;
        }
    }

    /// <summary>
    /// 在表格宿主中创建右侧操作列覆盖层。
    /// </summary>
    /// <param name="host">
    /// 表格宿主。
    /// </param>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 覆盖层。
    /// </returns>
    private static Border CreateOverlay(Panel host, DataGrid grid)
    {
        var header = new Border
        {
            Background = ReadHeaderBrush(),
            BorderBrush = ReadDividerBrush(),
            BorderThickness = new Thickness(1, 0, 0, 1),
            Child = new TextBlock
            {
                Text = TaktLocalizer.T("ui.text.operation.message"),
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                Foreground = TaktThemeHelper.GetTextPrimaryBrush(),
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis
            }
        };
        var canvas = new Canvas
        {
            HorizontalAlignment = HorizontalAlignment.Stretch,
            VerticalAlignment = VerticalAlignment.Stretch
        };
        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(header, 0);
        Grid.SetRow(canvas, 1);
        body.Children.Add(header);
        body.Children.Add(canvas);

        var overlay = new Border
        {
            Tag = OverlayTag,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Top,
            Background = grid.Background,
            Child = body
        };
        if (host is Grid)
            Grid.SetRow(overlay, Grid.GetRow(grid));

        var insertAt = host.Children.Count;
        for (var i = 0; i < host.Children.Count; i++)
        {
            if (host.Children[i] is TaktWaitOverlay)
            {
                insertAt = i;
                break;
            }
        }

        host.Children.Insert(insertAt, overlay);
        return overlay;
    }

    /// <summary>
    /// 查找已经放入宿主的操作列覆盖层。
    /// </summary>
    /// <param name="host">
    /// 表格宿主。
    /// </param>
    /// <returns>
    /// 覆盖层；尚未创建时为 null。
    /// </returns>
    private static Border? FindOverlay(Panel host)
    {
        foreach (var child in host.Children)
        {
            if (child is Border border && Equals(border.Tag, OverlayTag))
                return border;
        }

        return null;
    }

    /// <summary>
    /// 套用合计行冻结：左侧选择列和行号列、右侧操作列固定，中间列随横向滚动。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <param name="summary">
    /// 合计行面板。
    /// </param>
    /// <param name="summaryBar">
    /// 合计行宿主。
    /// </param>
    /// <param name="panelShift">
    /// 旧的整行平移，冻结后保持为 0。
    /// </param>
    public static void ApplySummary(DataGrid? grid, Panel? summary, FrameworkElement? summaryBar, TranslateTransform? panelShift)
    {
        if (panelShift is not null)
            panelShift.X = 0;
        if (grid is null || summary is null || summaryBar is null || summaryBar.ActualWidth <= 0)
            return;

        var columns = VisibleColumns(grid);
        var operation = columns.OfType<TaktOperationColumn>().LastOrDefault();
        var viewport = summaryBar.ActualWidth - ReadVerticalScrollBarReserve(grid);
        var operationWidth = operation is null ? 0 : ColumnWidth(operation);
        var leftFrozenCount = CountLeftFrozenColumns(columns);
        var leftFrozenWidth = 0d;
        for (var i = 0; i < leftFrozenCount; i++)
            leftFrozenWidth += ColumnWidth(columns[i]);
        var pinOperation = operation is not null && operationWidth > 0 && viewport > leftFrozenWidth + 0.5;
        var rightFrozenLeft = pinOperation ? Math.Max(leftFrozenWidth, viewport - operationWidth) : double.PositiveInfinity;
        var offset = ReadHorizontalOffset(grid);
        var layoutLeft = 0d;

        foreach (var child in summary.Children.OfType<FrameworkElement>())
        {
            if (child.Tag is not DataGridColumn column)
                continue;

            var width = child.Width > 0 ? child.Width : ColumnWidth(column);
            if (IsLeftFrozenColumn(column))
            {
                ResetShift(child);
                child.Clip = null;
                child.Opacity = 1;
                Canvas.SetZIndex(child, LeftFrozenZIndex);
                layoutLeft += width;
                continue;
            }

            if (pinOperation && ReferenceEquals(column, operation))
            {
                ResetShift(child);
                var shift = rightFrozenLeft - layoutLeft;
                if (Math.Abs(shift) >= 0.5)
                    child.RenderTransform = new TranslateTransform { X = shift };
                child.Clip = null;
                child.Opacity = 1;
                Canvas.SetZIndex(child, RightFrozenZIndex);
                layoutLeft += width;
                continue;
            }

            child.RenderTransform = new TranslateTransform { X = -offset };
            child.Opacity = 1;
            Canvas.SetZIndex(child, 0);
            var visualLeft = layoutLeft - offset;
            var clipLeft = Math.Max(0, leftFrozenWidth - visualLeft);
            var clipRight = width;
            if (!double.IsPositiveInfinity(rightFrozenLeft))
                clipRight = Math.Min(clipRight, rightFrozenLeft - visualLeft);
            if (clipLeft <= 0.5 && clipRight >= width - 0.5)
                child.Clip = null;
            else
            {
                child.Clip = new RectangleGeometry
                {
                    Rect = new Windows.Foundation.Rect(
                        clipLeft,
                        0,
                        Math.Max(0, clipRight - clipLeft),
                        child.ActualHeight > 0 ? child.ActualHeight : 36)
                };
            }

            layoutLeft += width;
        }
    }

    /// <summary>
    /// 清除横向位移。
    /// </summary>
    /// <param name="element">
    /// 表头或单元格。
    /// </param>
    private static void ResetShift(FrameworkElement element)
    {
        if (element.RenderTransform is TranslateTransform transform && Math.Abs(transform.X) >= 0.5)
            transform.X = 0;
        else if (element.RenderTransform is TranslateTransform)
            return;
        else if (element.RenderTransform is not null)
            element.RenderTransform = null;
    }

    /// <summary>
    /// 读取元素相对坐标原点的位置。
    /// </summary>
    /// <param name="element">
    /// 行或单元格。
    /// </param>
    /// <param name="coordinateRoot">
    /// 坐标原点。
    /// </param>
    /// <returns>
    /// 相对坐标。
    /// </returns>
    private static Windows.Foundation.Point ReadOrigin(FrameworkElement element, DependencyObject coordinateRoot)
    {
        if (coordinateRoot is not UIElement root)
            return new Windows.Foundation.Point(0, 0);

        try
        {
            return element.TransformToVisual(root).TransformPoint(new Windows.Foundation.Point(0, 0));
        }
        catch (ArgumentException)
        {
            return new Windows.Foundation.Point(0, 0);
        }
    }

    /// <summary>
    /// 读取当前可见列，按显示顺序排列。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 可见列。
    /// </returns>
    private static List<DataGridColumn> VisibleColumns(DataGrid grid)
        => grid.Columns
            .Where(column => column.Visibility == Visibility.Visible)
            .OrderBy(column => column.DisplayIndex)
            .ToList();

    /// <summary>
    /// 统计从左起连续冻结的选择列、行号列和展开列。
    /// </summary>
    /// <param name="columns">
    /// 当前可见列。
    /// </param>
    /// <returns>
    /// 左侧冻结列数。
    /// </returns>
    private static int CountLeftFrozenColumns(IReadOnlyList<DataGridColumn> columns)
    {
        var count = 0;
        foreach (var column in columns)
        {
            if (!IsLeftFrozenColumn(column))
                break;
            count++;
        }

        return count;
    }

    /// <summary>
    /// 判断列是否固定在左侧。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 选择列、行号列或展开列为 true。
    /// </returns>
    private static bool IsLeftFrozenColumn(DataGridColumn column)
    {
        if (column is TaktSelectColumn or TaktRowNumberColumn)
            return true;
        if (column is TaktOperationColumn)
            return false;
        return column is DataGridTemplateColumn
            && !column.CanUserReorder
            && string.IsNullOrWhiteSpace(column.Header?.ToString());
    }

    /// <summary>
    /// 按列宽和横向偏移计算列的布局左边缘。
    /// </summary>
    /// <param name="columns">
    /// 当前可见列。
    /// </param>
    /// <param name="column">
    /// 目标列。
    /// </param>
    /// <param name="offset">
    /// 当前横向滚动偏移。
    /// </param>
    /// <returns>
    /// 相对列区域左侧的像素位置。
    /// </returns>
    /// <remarks>
    /// 与 DataGrid 列头和单元格 Arrange 一致：冻结列从 0 起排，滚动列从 -offset 起排，且每列宽度都累加到滚动起点。
    /// </remarks>
    private static double ReadColumnLayoutLeft(IReadOnlyList<DataGridColumn> columns, DataGridColumn column, double offset)
    {
        var frozenLeft = 0d;
        var scrollingLeft = -offset;
        foreach (var current in columns)
        {
            var left = IsLeftFrozenColumn(current) ? frozenLeft : scrollingLeft;
            if (ReferenceEquals(current, column))
                return left;

            var width = ColumnWidth(current);
            if (IsLeftFrozenColumn(current))
                frozenLeft += width;
            scrollingLeft += width;
        }

        return scrollingLeft;
    }

    /// <summary>
    /// 读取列头可视元素。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 列头；尚未生成时为 null。
    /// </returns>
    private static DataGridColumnHeader? ReadHeader(DataGridColumn column)
        => HeaderCellProperty?.GetValue(column) as DataGridColumnHeader;

    /// <summary>
    /// 查找一行中指定列的单元格。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <returns>
    /// 单元格；尚未生成时为 null。
    /// </returns>
    internal static DataGridCell? FindCell(DataGridColumn column, DataGridRow row)
    {
        if (column.GetCellContent(row) is not DependencyObject content)
            return null;

        DependencyObject? current = content;
        while (current is not null)
        {
            if (current is DataGridCell cell)
                return cell;
            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }

    /// <summary>
    /// 读取列宽。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 像素宽度。
    /// </returns>
    /// <remarks>
    /// 像素列优先用 Width 设定值，避免 ApplyWidth 后 ActualWidth 尚未随布局更新而读到旧宽，导致操作列覆盖层过窄。
    /// 非像素列回退到 ActualWidth。
    /// </remarks>
    internal static double ColumnWidth(DataGridColumn column)
    {
        if (column.Width.UnitType == DataGridLengthUnitType.Pixel && column.Width.DisplayValue > 0)
            return column.Width.DisplayValue;
        if (column.ActualWidth > 0)
            return column.ActualWidth;
        if (column.Width.DisplayValue > 0)
            return column.Width.DisplayValue;
        return Math.Max(0, column.MinWidth);
    }

    /// <summary>
    /// 读取列区域可视宽度。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 不含纵向滚动条的列区域宽度。
    /// </returns>
    /// <remarks>
    /// 与 TaktDataGridColumnFit.Fit 的视口口径一致：表格实际宽度减去纵向滚动条预留宽度，避免对列头区域二次扣减。
    /// </remarks>
    private static double ReadViewportWidth(DataGrid grid)
        => Math.Max(0, grid.ActualWidth - ReadVerticalScrollBarReserve(grid));

    /// <summary>
    /// 读取列头高度。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 列头像素高度。
    /// </returns>
    private static double ReadHeaderHeight(DataGrid grid)
    {
        var presenter = TaktVisualTree.Find<DataGridColumnHeadersPresenter>(grid, node => node as DataGridColumnHeadersPresenter);
        if (presenter is not null && presenter.ActualHeight > 0)
            return presenter.ActualHeight;
        if (!double.IsNaN(grid.ColumnHeaderHeight) && grid.ColumnHeaderHeight > 0)
            return grid.ColumnHeaderHeight;
        return 32;
    }

    /// <summary>
    /// 读取纵向滚动条宽度。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 可见时的滚动条宽度，否则为 0。
    /// </returns>
    internal static double ReadVerticalScrollBarWidth(DataGrid grid)
    {
        double width = 0;
        TaktVisualTree.Walk(grid, node =>
        {
            if (node is ScrollBar bar && bar.Orientation == Orientation.Vertical && bar.Visibility == Visibility.Visible && bar.ActualWidth > 0)
                width = Math.Max(width, bar.ActualWidth);
            return true;
        });
        return width;
    }

    /// <summary>
    /// 读取纵向滚动条应预留的宽度。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 滚动条禁用时为 0；可见但尚未测量时按 16 预留；否则返回实际宽度。
    /// </returns>
    /// <remarks>
    /// 覆盖层右缩进、视口宽度与列宽分配统一使用本值，保证三处对同一滚动条宽度口径一致。
    /// </remarks>
    internal static double ReadVerticalScrollBarReserve(DataGrid grid)
    {
        if (grid.VerticalScrollBarVisibility == ScrollBarVisibility.Disabled)
            return 0;
        var scrollbar = ReadVerticalScrollBarWidth(grid);
        return scrollbar > 0 ? scrollbar : VerticalScrollBarReserve;
    }

    /// <summary>
    /// 读取横向滚动条高度。
    /// </summary>
    /// <param name="grid">
    /// 内部表格。
    /// </param>
    /// <returns>
    /// 可见时的滚动条高度，否则为 0。
    /// </returns>
    private static double ReadHorizontalScrollBarHeight(DataGrid grid)
    {
        var bar = FindHorizontalBar(grid);
        if (bar is null || bar.Visibility != Visibility.Visible)
            return 0;
        return bar.ActualHeight;
    }

    /// <summary>
    /// 读取列头背景画刷。
    /// </summary>
    /// <returns>
    /// 主题画刷；找不到时为透明。
    /// </returns>
    private static Brush ReadHeaderBrush()
        => ReadThemeBrush("CardBackgroundFillColorDefaultBrush");

    /// <summary>
    /// 读取网格线画刷。
    /// </summary>
    /// <returns>
    /// 主题画刷；找不到时为透明。
    /// </returns>
    private static Brush ReadDividerBrush()
        => ReadThemeBrush("DividerStrokeColorDefaultBrush");

    /// <summary>
    /// 按资源键读取当前主题画刷。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <returns>
    /// 当前主题画刷；找不到时为透明。
    /// </returns>
    /// <remarks>
    /// 列头与分隔线画刷定义在 ThemeDictionaries 的 Light / Dark 两套字典里，
    /// 顶层资源直接按键查找会落空。这里按当前主题键精确取画刷，
    /// 与 TaktDataGridTheme 的口径一致，保证主题切换后覆盖层重新取到新主题画刷。
    /// </remarks>
    private static Brush ReadThemeBrush(string key)
    {
        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        var themeKey = dark ? "Dark" : "Light";
        if (Application.Current?.Resources is { } resources
            && TryFindThemeBrush(resources, themeKey, key, out var brush))
        {
            return brush;
        }

        return new SolidColorBrush(Microsoft.UI.Colors.Transparent);
    }

    /// <summary>
    /// 在资源字典及其合并字典中查找指定主题的画刷。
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

        brush = new SolidColorBrush(Microsoft.UI.Colors.Transparent);
        return false;
    }
}
