// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktFormLayout.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：新增、编辑窗体排版：一行两列，超过 10 行时用选择器栏分页。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 新增、编辑窗体的字段排版。
/// </summary>
/// <remarks>
/// 每行两个字段，宽字段独占一行。总行数超过 10 行时平均分成多页，每页不超过 10 行，顶部用 SelectorBar 切换。
/// 各页字段始终保留，切换页签不丢失已录入的值。
/// </remarks>
internal sealed class TaktFormLayout
{
    /// <summary>
    /// 每行字段数。
    /// </summary>
    private const int Columns = 2;

    /// <summary>
    /// 每页最多行数。
    /// </summary>
    private const int MaxRowsPerPage = 10;

    /// <summary>
    /// 窗体内容宽度。
    /// </summary>
    private const double FormWidth = 800;

    /// <summary>
    /// 对话框左右内边距与边框合计。
    /// </summary>
    private const double DialogChromeWidth = 50;

    /// <summary>
    /// 对话框标题、按钮栏与上下留白合计高度。
    /// </summary>
    private const double DialogChromeHeight = 220;

    /// <summary>
    /// 选择器栏占用高度。
    /// </summary>
    private const double SelectorHeight = 52;

    private readonly List<(FrameworkElement Cell, bool IsWide)> _cells = [];
    private readonly List<Grid> _pages = [];
    private readonly List<int> _cellPages = [];
    private SelectorBar? _selector;
    private ScrollViewer? _scroller;
    private int _selectedPage;

    /// <summary>
    /// 按顺序加入一个字段。
    /// </summary>
    /// <param name="cell">
    /// 标签、输入控件与错误提示组成的字段块。
    /// </param>
    /// <param name="isWide">
    /// 是否独占一行，用于头像与多行文本。
    /// </param>
    public void Add(FrameworkElement cell, bool isWide)
    {
        ArgumentNullException.ThrowIfNull(cell);
        _cells.Add((cell, isWide));
    }

    /// <summary>
    /// 生成窗体内容并设置对话框宽度。
    /// </summary>
    /// <param name="dialog">
    /// 承载窗体的对话框。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 可滚动的字段区；超过 10 行时顶部带选择器栏。
    /// </returns>
    public UIElement Build(ContentDialog dialog, XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        ArgumentNullException.ThrowIfNull(xamlRoot);
        var rows = ArrangeRows();
        var pageCount = Math.Max(1, (rows.Count + MaxRowsPerPage - 1) / MaxRowsPerPage);
        var rowsPerPage = Math.Max(1, (rows.Count + pageCount - 1) / pageCount);

        var rootWidth = xamlRoot.Size.Width;
        var rootHeight = xamlRoot.Size.Height;
        var width = rootWidth > 0 ? Math.Min(FormWidth, Math.Max(470, rootWidth - 96 - DialogChromeWidth)) : FormWidth;
        dialog.Resources["ContentDialogMaxWidth"] = width + DialogChromeWidth;

        var host = new Grid();
        _cellPages.AddRange(new int[_cells.Count]);
        for (var page = 0; page < pageCount; page++)
        {
            var grid = CreatePage(rows.Skip(page * rowsPerPage).Take(rowsPerPage).ToList(), page);
            grid.Visibility = page == 0 ? Visibility.Visible : Visibility.Collapsed;
            _pages.Add(grid);
            host.Children.Add(grid);
        }

        var reserved = DialogChromeHeight + (pageCount > 1 ? SelectorHeight : 0);
        var maxHeight = rootHeight > 0 ? Math.Clamp(rootHeight - reserved, 240, 756 - 120 - (pageCount > 1 ? SelectorHeight : 0)) : 560;
        _scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            MaxHeight = maxHeight,
            Content = host
        };
        host.SizeChanged += (_, _) =>
            host.Padding = new Thickness(0, 0, host.ActualHeight > maxHeight ? 12 : 0, 0);

        var root = new Grid { Name = "grdForm", Width = width };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(_scroller, 1);
        root.Children.Add(_scroller);
        if (pageCount == 1)
            return root;

        _selector = new SelectorBar { Name = "selFormPages", HorizontalAlignment = HorizontalAlignment.Left };
        for (var page = 0; page < pageCount; page++)
        {
            var number = (page + 1).ToString();
            var item = new SelectorBarItem { Text = TaktLocalizer.Format("ui.text.formpage.label", "page", number) };
            AutomationProperties.SetAutomationId(item, "selFormPage" + number);
            ToolTipService.SetToolTip(item, TaktLocalizer.Format("ui.text.formpage.hint", "page", number));
            _selector.Items.Add(item);
        }

        _selector.Items[0].IsSelected = true;
        _selector.SelectionChanged += OnPageChanged;
        _pages[0].SizeChanged += OnFirstPageSizeChanged;
        root.Children.Add(new ScrollViewer
        {
            Content = _selector,
            Margin = new Thickness(0, 0, 0, 12),
            HorizontalScrollMode = ScrollMode.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Auto,
            VerticalScrollMode = ScrollMode.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Disabled
        });
        return root;
    }

    /// <summary>
    /// 校验失败时切到有错误的页，并把错误字段滚入可见区域。
    /// </summary>
    /// <param name="invalidCells">
    /// 校验失败的字段序号，按字段顺序排列。
    /// </param>
    /// <remarks>
    /// 当前页有错误时留在当前页，否则切到第一个有错误的页。
    /// </remarks>
    public void RevealInvalid(IReadOnlyList<int> invalidCells)
    {
        if (invalidCells.Count == 0)
            return;

        var target = invalidCells[0];
        if (_selector is not null)
        {
            var current = invalidCells.Where(index => _cellPages[index] == _selectedPage).ToList();
            if (current.Count > 0)
            {
                target = current[0];
            }
            else
            {
                var page = _cellPages[target];
                _selector.SelectedItem = _selector.Items[page];
                ShowPage(page);
            }
        }

        var cell = _cells[target].Cell;
        _scroller?.UpdateLayout();
        cell.StartBringIntoView(new BringIntoViewOptions { AnimationDesired = false });
    }

    /// <summary>
    /// 把字段按顺序排成行。
    /// </summary>
    /// <returns>
    /// 每行包含的字段序号。
    /// </returns>
    /// <remarks>
    /// 宽字段前一行只排了一个字段时，宽字段顺延到该行排满之后，避免留下空位。
    /// </remarks>
    private List<List<int>> ArrangeRows()
    {
        var rows = new List<List<int>>();
        var pending = new List<int>();
        List<int>? open = null;
        for (var index = 0; index < _cells.Count; index++)
        {
            if (_cells[index].IsWide)
            {
                if (open is null)
                    rows.Add([index]);
                else
                    pending.Add(index);
                continue;
            }

            if (open is null)
            {
                open = [];
                rows.Add(open);
            }

            open.Add(index);
            if (open.Count < Columns)
                continue;

            open = null;
            rows.AddRange(pending.Select(wide => new List<int> { wide }));
            pending.Clear();
        }

        rows.AddRange(pending.Select(wide => new List<int> { wide }));
        return rows;
    }

    /// <summary>
    /// 生成一页两列网格。
    /// </summary>
    /// <param name="rows">
    /// 本页各行的字段序号。
    /// </param>
    /// <param name="page">
    /// 页序号。
    /// </param>
    /// <returns>
    /// 本页网格。
    /// </returns>
    private Grid CreatePage(List<List<int>> rows, int page)
    {
        var grid = new Grid { ColumnSpacing = 24, RowSpacing = 8, VerticalAlignment = VerticalAlignment.Top };
        for (var column = 0; column < Columns; column++)
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        for (var row = 0; row < rows.Count; row++)
        {
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (var column = 0; column < rows[row].Count; column++)
            {
                var (cell, isWide) = _cells[rows[row][column]];
                Grid.SetRow(cell, row);
                Grid.SetColumn(cell, column);
                if (isWide)
                    Grid.SetColumnSpan(cell, Columns);
                grid.Children.Add(cell);
                _cellPages[rows[row][column]] = page;
            }
        }

        return grid;
    }

    /// <summary>
    /// 选择器栏切换后显示对应页。
    /// </summary>
    /// <param name="sender">
    /// 选择器栏。
    /// </param>
    /// <param name="args">
    /// 选择变更。
    /// </param>
    private void OnPageChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        if (sender.SelectedItem is null)
            return;
        var page = sender.Items.IndexOf(sender.SelectedItem);
        if (page >= 0)
            ShowPage(page);
    }

    /// <summary>
    /// 首页排版后固定最小高度，避免切页时窗体跳动。
    /// </summary>
    /// <param name="sender">
    /// 首页网格。
    /// </param>
    /// <param name="e">
    /// 尺寸参数。
    /// </param>
    private void OnFirstPageSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (_scroller is null || e.NewSize.Height <= 0)
            return;
        _pages[0].SizeChanged -= OnFirstPageSizeChanged;
        _scroller.MinHeight = Math.Min(e.NewSize.Height, _scroller.MaxHeight);
    }

    /// <summary>
    /// 只显示指定页并回到顶部。
    /// </summary>
    /// <param name="page">
    /// 页序号。
    /// </param>
    private void ShowPage(int page)
    {
        if (page == _selectedPage)
            return;
        _selectedPage = page;
        for (var i = 0; i < _pages.Count; i++)
            _pages[i].Visibility = i == page ? Visibility.Visible : Visibility.Collapsed;
        _scroller?.ChangeView(null, 0, null, true);
    }
}
