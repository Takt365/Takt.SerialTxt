// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktDataTable.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：通用表格组件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Reflection;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI.UI.Controls;
using CommunityToolkit.WinUI.UI.Controls.Primitives;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Windows.ApplicationModel.DataTransfer;
using Takt.Serial.Services;
using Takt.Serial.Localization;
using Takt.Serial.ViewModels;
using Takt.Serial.Converters;
using Takt.Models.Helpers;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用表格。页面只提供列、分页源和命令，查询栏、工具栏、操作列、分页由本组件提供。
/// </summary>
/// <remarks>
/// Columns 为内容属性。PagedSource 需提供 PageItems。
/// ShowEdit/ShowDelete/ShowPick/ShowView 控制操作列按钮。
/// 选择列和行号列表头与单元格固定在左侧，操作列表头与单元格固定在右侧，只有中间列横向滚动。行点击为单选。列头选择框执行全选或反选。
/// 当前页直接绑定 PageItems。表尾只在存在可合计数量列时显示，并对当前查询全量求和。
/// 内容列可拖动换位、拖动列边改宽。数据行可拖到另一行以调整当前页顺序。
/// 行号列和操作列以外，默认按视口显示 5 个内容字段，主键列默认隐藏，其余由用户选择显隐并持久化。
/// ShowTranspose 默认 false。为 true 时工具栏可把当前页行列对调。
/// </remarks>
[ContentProperty(Name = nameof(Columns))]
public sealed partial class TaktDataTable : UserControl, ITaktOperationHost
{
    /// <summary>
    /// 通用操作列实例。
    /// </summary>
    private TaktOperationColumn? _operationColumn;

    /// <summary>
    /// 最前选择列。
    /// </summary>
    private TaktSelectColumn? _selectColumn;

    /// <summary>
    /// 行号列。
    /// </summary>
    private TaktRowNumberColumn? _rowNumberColumn;

    /// <summary>
    /// 正在改写选择集合。
    /// </summary>
    /// <remarks>
    /// true 时忽略 SelectionChanged 中的重复同步。
    /// </remarks>
    private bool _updatingSelection;

    /// <summary>
    /// 正在把选择列、行号列、操作列 DisplayIndex 固定。
    /// </summary>
    /// <remarks>
    /// true 时忽略 ColumnDisplayIndexChanged，避免重入。
    /// </remarks>
    private bool _fixingOperationDisplayIndex;

    /// <summary>
    /// 列显示顺序校正是否已排队。
    /// </summary>
    /// <remarks>
    /// true 时不再重复排队。列增删过程中立刻改 DisplayIndex 会越界。
    /// </remarks>
    private bool _columnDisplayFixQueued;

    /// <summary>
    /// 页面列已加入，允许插入操作列。
    /// </summary>
    /// <remarks>
    /// Loaded 之后为 true。Loaded 之前 ShowEdit 等属性不得插入操作列。
    /// </remarks>
    private bool _operationColumnReady;

    /// <summary>
    /// 正在把内部表格限制到宿主尺寸。
    /// </summary>
    /// <remarks>
    /// true 时忽略重复的 ApplyGridBounds，避免尺寸回写造成布局循环。
    /// </remarks>
    private bool _applyingGridBounds;

    /// <summary>
    /// 正在按视口分配列宽。
    /// </summary>
    /// <remarks>
    /// true 时忽略重复的 AutoFitColumnWidths，避免列宽回写造成布局循环。
    /// </remarks>
    private bool _fittingColumns;

    /// <summary>
    /// 最近一次按视口分配列宽时的表格宽度。
    /// </summary>
    /// <remarks>
    /// 表格实际宽度变化后重新分配列宽，避免初次载入时读到布局尚未完成的旧宽度，导致内容列偏窄、操作列与数据之间留空。
    /// </remarks>
    private double _lastFitWidth;

    /// <summary>
    /// 正在监视的当前页集合。
    /// </summary>
    private INotifyCollectionChanged? _pageItemsNotify;

    /// <summary>
    /// 当前页变更是否已排队等待刷新。
    /// </summary>
    /// <remarks>
    /// true 时忽略同一轮里后续的 PageItems 变更，等当前页替换完成后再载入一次。
    /// </remarks>
    private bool _pageReloadQueued;

    /// <summary>
    /// 是否已挂钩主题变更。
    /// </summary>
    /// <remarks>
    /// true 时 Loaded 不再重复订阅 ThemeChanged。
    /// </remarks>
    private bool _themeHooked;

    /// <summary>
    /// 是否已挂钩语言变更。
    /// </summary>
    /// <remarks>
    /// true 时 Loaded 不再重复订阅 TaktLocalizer.Changed。
    /// </remarks>
    private bool _cultureHooked;

    /// <summary>
    /// 页面声明的列最小宽度。
    /// </summary>
    /// <remarks>
    /// 自动列宽只抬高 MinWidth，不改写页面原来的下限。
    /// </remarks>
    private readonly Dictionary<DataGridColumn, double> _declaredMinWidths = [];

    /// <summary>
    /// 列头左右内边距合计。
    /// </summary>
    /// <remarks>
    /// 对应 TaktDataGridColumnHeaderStyle 的 Padding 16,8。
    /// </remarks>
    private const double HeaderHorizontalPadding = 32;

    /// <summary>
    /// 单元格左右内边距合计。
    /// </summary>
    /// <remarks>
    /// 对应 TaktDataGridCellStyle 的 Padding 12,0。
    /// </remarks>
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
    /// 按单元格内容自动加宽时的上限。
    /// </summary>
    /// <remarks>
    /// 列头所需宽度不受此上限限制。超长 JSON 等内容仍可横向滚动查看。
    /// </remarks>
    private const double MaxAutoColumnWidth = 480;

    /// <summary>
    /// 表格内部纵向滚动容器。
    /// </summary>
    private ScrollViewer? _gridScrollViewer;

    /// <summary>
    /// 表格内部横向滚动条。
    /// </summary>
    private ScrollBar? _gridHorizontalBar;

    /// <summary>
    /// 上次合计行使用的列宽快照。
    /// </summary>
    private string _summaryLayoutKey = string.Empty;

    /// <summary>
    /// 正在拖动的行数据。
    /// </summary>
    private object? _rowDragItem;

    /// <summary>
    /// 列头全选框已绑定 Click。
    /// </summary>
    /// <remarks>
    /// 列头 CheckBox 由 ContentTemplate 延迟生成，只能绑定一次。
    /// </remarks>
    private bool _headerClickWired;

    /// <summary>
    /// 转置列标记前缀。
    /// </summary>
    /// <remarks>
    /// 字段列 Tag 为 transpose:field。数据列 Tag 为 transpose:c0、transpose:c1。
    /// </remarks>
    private const string TransposeTagPrefix = "transpose:";

    /// <summary>
    /// 转置后的字段列标记。
    /// </summary>
    private const string TransposeFieldTag = "transpose:field";

    /// <summary>
    /// 转置单元格转换器。
    /// </summary>
    private readonly TaktTransposeValueConverter _transposeConverter = new();

    /// <summary>
    /// 转置后的当前页行。
    /// </summary>
    private readonly ObservableCollection<TaktTransposeRow> _transposeRows = [];

    /// <summary>
    /// 转置前被收起的内容列及其原可见性。
    /// </summary>
    private readonly Dictionary<DataGridColumn, Visibility> _transposeHiddenColumns = [];

    /// <summary>
    /// 表格当前是否处于转置显示。
    /// </summary>
    private bool _transposed;

    /// <summary>
    /// 正在重建转置列和转置行。
    /// </summary>
    /// <remarks>
    /// true 时忽略布局回调里的再次重建。
    /// </remarks>
    private bool _applyingTranspose;

    /// <summary>
    /// 正在同步表格选中行与 SelectedItem。
    /// </summary>
    private bool _syncingSelectedItem;

    /// <summary>
    /// 查询标签。
    /// </summary>
    public static readonly DependencyProperty QueryLabelProperty =
        DependencyProperty.Register(nameof(QueryLabel), typeof(string), typeof(TaktDataTable), new PropertyMetadata("ui.text.keywords.message"));

    /// <summary>
    /// 关键字。
    /// </summary>
    public static readonly DependencyProperty KeywordProperty =
        DependencyProperty.Register(nameof(Keyword), typeof(string), typeof(TaktDataTable), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 关键字占位文本。
    /// </summary>
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(TaktDataTable), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 查询命令。
    /// </summary>
    public static readonly DependencyProperty QueryCommandProperty =
        DependencyProperty.Register(nameof(QueryCommand), typeof(ICommand), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 重置命令。
    /// </summary>
    public static readonly DependencyProperty ResetCommandProperty =
        DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 刷新命令。
    /// </summary>
    public static readonly DependencyProperty RefreshCommandProperty =
        DependencyProperty.Register(nameof(RefreshCommand), typeof(ICommand), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 是否显示转置按钮。
    /// </summary>
    /// <remarks>
    /// 默认 false。需要转置的页面设为 true。
    /// </remarks>
    public static readonly DependencyProperty ShowTransposeProperty =
        DependencyProperty.Register(nameof(ShowTranspose), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false));

    /// <summary>
    /// 转置命令。
    /// </summary>
    public static readonly DependencyProperty TransposeCommandProperty =
        DependencyProperty.Register(nameof(TransposeCommand), typeof(ICommand), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 自定义查询字段。
    /// </summary>
    public static readonly DependencyProperty QueryFieldsProperty =
        DependencyProperty.Register(nameof(QueryFields), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 自定义查询按钮。
    /// </summary>
    public static readonly DependencyProperty QueryActionsProperty =
        DependencyProperty.Register(nameof(QueryActions), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 左侧工具栏内容。
    /// </summary>
    public static readonly DependencyProperty ToolbarContentProperty =
        DependencyProperty.Register(nameof(ToolbarContent), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 表格上方附加内容。
    /// </summary>
    public static readonly DependencyProperty LeadingContentProperty =
        DependencyProperty.Register(nameof(LeadingContent), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null));

    /// <summary>
    /// 分页源。
    /// </summary>
    public static readonly DependencyProperty PagedSourceProperty =
        DependencyProperty.Register(nameof(PagedSource), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null, OnPagedSourceChanged));

    /// <summary>
    /// 选中行。
    /// </summary>
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(TaktDataTable), new PropertyMetadata(null, OnSelectedItemChanged));

    /// <summary>
    /// 已选行数。
    /// </summary>
    public static readonly DependencyProperty SelectedCountProperty =
        DependencyProperty.Register(nameof(SelectedCount), typeof(int), typeof(TaktDataTable), new PropertyMetadata(0));

    /// <summary>
    /// 已选行。
    /// </summary>
    public static readonly DependencyProperty SelectedItemsProperty =
        DependencyProperty.Register(nameof(SelectedItems), typeof(IReadOnlyList<object>), typeof(TaktDataTable), new PropertyMetadata(Array.Empty<object>()));

    /// <summary>
    /// 是否自动生成列。
    /// </summary>
    public static readonly DependencyProperty AutoGenerateColumnsProperty =
        DependencyProperty.Register(nameof(AutoGenerateColumns), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false));

    /// <summary>
    /// 是否显示查询栏。
    /// </summary>
    public static readonly DependencyProperty ShowQueryBarProperty =
        DependencyProperty.Register(nameof(ShowQueryBar), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(true, OnShowQueryBarChanged));

    /// <summary>
    /// 操作列是否显示编辑。
    /// </summary>
    public static readonly DependencyProperty ShowEditProperty =
        DependencyProperty.Register(nameof(ShowEdit), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 操作列是否显示删除。
    /// </summary>
    public static readonly DependencyProperty ShowDeleteProperty =
        DependencyProperty.Register(nameof(ShowDelete), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 操作列是否显示选用。
    /// </summary>
    public static readonly DependencyProperty ShowPickProperty =
        DependencyProperty.Register(nameof(ShowPick), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 操作列是否显示明细。
    /// </summary>
    public static readonly DependencyProperty ShowViewProperty =
        DependencyProperty.Register(nameof(ShowView), typeof(bool), typeof(TaktDataTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 操作列选用按钮提示文本。
    /// </summary>
    /// <remarks>
    /// 默认「选用」。权限页可改为「分配角色」「分配用户」「分配」。
    /// </remarks>
    public static readonly DependencyProperty PickTooltipProperty =
        DependencyProperty.Register(nameof(PickTooltip), typeof(string), typeof(TaktDataTable), new PropertyMetadata("ui.text.select.hint"));

    /// <summary>
    /// 操作列明细按钮提示文本。
    /// </summary>
    /// <remarks>
    /// 默认「明细」。角色页可改为「角色菜单」。
    /// </remarks>
    public static readonly DependencyProperty ViewTooltipProperty =
        DependencyProperty.Register(nameof(ViewTooltip), typeof(string), typeof(TaktDataTable), new PropertyMetadata("ui.text.details.hint"));

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktDataTable()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnTableSizeChanged;
        grdHost.SizeChanged += OnGridHostSizeChanged;
        dgInner.ColumnDisplayIndexChanged += OnColumnDisplayIndexChanged;
        dgInner.LoadingRow += OnLoadingRow;
        dgInner.SelectionChanged += OnGridSelectionChanged;
        dgInner.CurrentCellChanged += OnCurrentCellChanged;
        dgInner.AutoGeneratingColumn += OnAutoGeneratingColumn;
        dgInner.LayoutUpdated += OnGridLayoutUpdated;
        dgInner.SelectionMode = DataGridSelectionMode.Extended;
        dgInner.CanUserSortColumns = true;
        dgInner.CanUserReorderColumns = true;
        dgInner.CanUserResizeColumns = true;
        dgInner.IncrementalLoadingTrigger = IncrementalLoadingTrigger.None;
        dgInner.AllowDrop = true;
        ucToolbar.TargetGrid = dgInner;
        TransposeCommand ??= new RelayCommand(ToggleTranspose);
    }

    /// <summary>
    /// 内部表格。
    /// </summary>
    public DataGrid Grid => dgInner;

    /// <summary>
    /// 表格列。
    /// </summary>
    public IList<DataGridColumn> Columns => dgInner.Columns;

    /// <summary>
    /// 查询标签。
    /// </summary>
    public string QueryLabel
    {
        get => (string)GetValue(QueryLabelProperty);
        set => SetValue(QueryLabelProperty, value);
    }

    /// <summary>
    /// 关键字。
    /// </summary>
    public string Keyword
    {
        get => (string)GetValue(KeywordProperty);
        set => SetValue(KeywordProperty, value);
    }

    /// <summary>
    /// 关键字占位文本。
    /// </summary>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>
    /// 查询命令。
    /// </summary>
    public ICommand? QueryCommand
    {
        get => (ICommand?)GetValue(QueryCommandProperty);
        set => SetValue(QueryCommandProperty, value);
    }

    /// <summary>
    /// 重置命令。
    /// </summary>
    public ICommand? ResetCommand
    {
        get => (ICommand?)GetValue(ResetCommandProperty);
        set => SetValue(ResetCommandProperty, value);
    }

    /// <summary>
    /// 刷新命令。
    /// </summary>
    public ICommand? RefreshCommand
    {
        get => (ICommand?)GetValue(RefreshCommandProperty);
        set => SetValue(RefreshCommandProperty, value);
    }

    /// <summary>
    /// 是否显示转置按钮。
    /// </summary>
    /// <remarks>
    /// 默认 false。需要转置的页面设为 true。
    /// </remarks>
    public bool ShowTranspose
    {
        get => (bool)GetValue(ShowTransposeProperty);
        set => SetValue(ShowTransposeProperty, value);
    }

    /// <summary>
    /// 转置命令。
    /// </summary>
    /// <remarks>
    /// 未指定时由本组件切换当前页行列。
    /// </remarks>
    public ICommand? TransposeCommand
    {
        get => (ICommand?)GetValue(TransposeCommandProperty);
        set => SetValue(TransposeCommandProperty, value);
    }

    /// <summary>
    /// 自定义查询字段。
    /// </summary>
    public object? QueryFields
    {
        get => GetValue(QueryFieldsProperty);
        set => SetValue(QueryFieldsProperty, value);
    }

    /// <summary>
    /// 自定义查询按钮。
    /// </summary>
    public object? QueryActions
    {
        get => GetValue(QueryActionsProperty);
        set => SetValue(QueryActionsProperty, value);
    }

    /// <summary>
    /// 左侧工具栏内容。
    /// </summary>
    public object? ToolbarContent
    {
        get => GetValue(ToolbarContentProperty);
        set => SetValue(ToolbarContentProperty, value);
    }

    /// <summary>
    /// 表格上方附加内容。
    /// </summary>
    public object? LeadingContent
    {
        get => GetValue(LeadingContentProperty);
        set => SetValue(LeadingContentProperty, value);
    }

    /// <summary>
    /// 分页源。
    /// </summary>
    public object? PagedSource
    {
        get => GetValue(PagedSourceProperty);
        set => SetValue(PagedSourceProperty, value);
    }

    /// <summary>
    /// 选中行。
    /// </summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>
    /// 已选行数。
    /// </summary>
    /// <remarks>
    /// 由表格在选择变化时写入，页面绑定 Mode=TwoWay 后据此判断：编辑只在恰好 1 行时可用，删除在至少 1 行时可用。
    /// </remarks>
    public int SelectedCount
    {
        get => (int)GetValue(SelectedCountProperty);
        set => SetValue(SelectedCountProperty, value);
    }

    /// <summary>
    /// 已选行。
    /// </summary>
    /// <remarks>
    /// 由表格在选择变化时写入，页面绑定 Mode=TwoWay 后供多行删除读取。
    /// </remarks>
    public IReadOnlyList<object> SelectedItems
    {
        get => (IReadOnlyList<object>)GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    /// <summary>
    /// 操作列读取的已选行数。
    /// </summary>
    /// <remarks>
    /// 直接读内部表格，避免绑定尚未回写时操作列仍按旧行数判断。
    /// </remarks>
    int ITaktOperationHost.SelectedCount => dgInner?.SelectedItems.Count ?? 0;

    /// <summary>
    /// 是否自动生成列。
    /// </summary>
    public bool AutoGenerateColumns
    {
        get => (bool)GetValue(AutoGenerateColumnsProperty);
        set => SetValue(AutoGenerateColumnsProperty, value);
    }

    /// <summary>
    /// 是否显示查询栏。
    /// </summary>
    public bool ShowQueryBar
    {
        get => (bool)GetValue(ShowQueryBarProperty);
        set => SetValue(ShowQueryBarProperty, value);
    }

    /// <summary>
    /// 操作列是否显示编辑。
    /// </summary>
    public bool ShowEdit
    {
        get => (bool)GetValue(ShowEditProperty);
        set => SetValue(ShowEditProperty, value);
    }

    /// <summary>
    /// 操作列是否显示删除。
    /// </summary>
    public bool ShowDelete
    {
        get => (bool)GetValue(ShowDeleteProperty);
        set => SetValue(ShowDeleteProperty, value);
    }

    /// <summary>
    /// 操作列是否显示选用。
    /// </summary>
    public bool ShowPick
    {
        get => (bool)GetValue(ShowPickProperty);
        set => SetValue(ShowPickProperty, value);
    }

    /// <summary>
    /// 操作列是否显示明细。
    /// </summary>
    public bool ShowView
    {
        get => (bool)GetValue(ShowViewProperty);
        set => SetValue(ShowViewProperty, value);
    }

    /// <summary>
    /// 操作列选用按钮提示文本。
    /// </summary>
    /// <remarks>
    /// 默认「选用」。
    /// </remarks>
    public string PickTooltip
    {
        get => (string)GetValue(PickTooltipProperty);
        set => SetValue(PickTooltipProperty, value);
    }

    /// <summary>
    /// 操作列明细按钮提示文本。
    /// </summary>
    /// <remarks>
    /// 默认「明细」。
    /// </remarks>
    public string ViewTooltip
    {
        get => (string)GetValue(ViewTooltipProperty);
        set => SetValue(ViewTooltipProperty, value);
    }

    /// <summary>
    /// 操作列编辑。sender 的 DataContext 为当前行。
    /// </summary>
    public event RoutedEventHandler? OperationEdit;

    /// <summary>
    /// 操作列删除。sender 的 DataContext 为当前行。
    /// </summary>
    public event RoutedEventHandler? OperationDelete;

    /// <summary>
    /// 操作列选用。sender 的 DataContext 为当前行。
    /// </summary>
    public event RoutedEventHandler? OperationPick;

    /// <summary>
    /// 操作列明细。sender 的 DataContext 为当前行。
    /// </summary>
    public event RoutedEventHandler? OperationView;

    /// <summary>
    /// 触发操作列编辑。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    public void RaiseOperationEdit(object cell)
    {
        if (!CanUseSingleRowOperation())
            return;
        SelectRow(cell);
        OperationEdit?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发操作列删除。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    public void RaiseOperationDelete(object cell)
    {
        if ((dgInner?.SelectedItems.Count ?? 0) <= 1)
            SelectRow(cell);
        OperationDelete?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发操作列选用。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    public void RaiseOperationPick(object cell)
    {
        SelectRow(cell);
        OperationPick?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发操作列明细。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    public void RaiseOperationView(object cell)
    {
        SelectRow(cell);
        OperationView?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 载入后套用分页源和操作列。
    /// </summary>
    /// <param name="sender">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        try
        {
            if (dgInner is not null)
            {
                dgInner.LayoutUpdated -= OnGridLayoutUpdated;
                dgInner.LayoutUpdated += OnGridLayoutUpdated;
            }

            ApplyPagedSource();
            ApplyQueryBarVisibility();
            EnsureLeadingColumns();
            _operationColumnReady = true;
            EnsureOperationColumn();
            EnsureInheritedColumns();
            ApplyBoundColumnStyles();
            ApplyGridBounds();
            HookGridScrollViewer();
            RefreshSummary();
            ucToolbar.TargetGrid = dgInner;
            TaktGridColumnStore.Apply(dgInner);
            TaktUiLocalizer.Apply(this);
            AutoFitColumnWidths();
            HookTheme();
            HookCulture();
        }
        catch (Exception ex)
        {
            TaktExceptionGuard.Catch(ex, "TaktDataTable.OnLoaded");
        }
    }

    /// <summary>
    /// 分页源变更后重新绑定。
    /// </summary>
    /// <param name="d">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnPagedSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktDataTable table)
            table.ApplyPagedSource();
    }

    /// <summary>
    /// 查询栏显示变更。
    /// </summary>
    /// <param name="d">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnShowQueryBarChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktDataTable table)
            table.ApplyQueryBarVisibility();
    }

    /// <summary>
    /// 操作列按钮变更。
    /// </summary>
    /// <param name="d">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnOperationFlagChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktDataTable table)
            table.EnsureOperationColumn();
    }

    /// <summary>
    /// 把分页源绑到表格和分页栏。
    /// </summary>
    private void ApplyPagedSource()
    {
        if (dgInner is null)
            return;

        dgInner.Tag = PagedSource;
        ucPager.DataContext = PagedSource;
        AttachPageItems(ReadPageItems(PagedSource));
        BindGridItems();
        UpdateSelectionHeaderIndicator();
        AutoFitColumnWidths();
        RefreshSummary();
        if (_operationColumnReady)
        {
            EnsureInheritedColumns();
            TaktGridColumnStore.Apply(dgInner);
        }
    }

    /// <summary>
    /// 监视当前页集合，并把当前页全部行载入表格。
    /// </summary>
    /// <param name="pageItems">
    /// 当前页集合。
    /// </param>
    private void AttachPageItems(IEnumerable? pageItems)
    {
        if (_pageItemsNotify is not null)
            _pageItemsNotify.CollectionChanged -= OnPageItemsChanged;

        _pageItemsNotify = pageItems as INotifyCollectionChanged;
        if (_pageItemsNotify is not null)
            _pageItemsNotify.CollectionChanged += OnPageItemsChanged;

        var pageSize = ReadPageSize();
        var count = pageItems is System.Collections.ICollection collection ? collection.Count : 0;
        if (dgInner is not null)
            dgInner.ItemsSource = null;
        Serilog.Log.Debug(
            TaktLocalizer.T("ui.text.taktdatatablepaginationpagesizepageitems.message"),
            pageSize,
            count,
            count);
    }

    /// <summary>
    /// 读取分页源每页条数。
    /// </summary>
    /// <remarks>
    /// 缺省 50，与 TaktPager.PageSize 默认值一致。
    /// </remarks>
    /// <returns>
    /// 每页条数。缺省 50。
    /// </returns>
    private int ReadPageSize()
    {
        if (PagedSource is null)
            return 50;
        if (PagedSource.GetType().GetProperty("PageSize")?.GetValue(PagedSource) is int size && size > 0)
            return size;
        return 50;
    }

    /// <summary>
    /// 当前页行变化后排队载入当前页全部行。
    /// </summary>
    /// <param name="sender">
    /// 当前页集合。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    /// <remarks>
    /// 翻页会连续改 PageItems。同一轮只刷新一次，并重新绑定表格，避免末行残留在第一行。
    /// </remarks>
    private void OnPageItemsChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => QueuePageReload();

    /// <summary>
    /// 把当前页刷新排到本轮集合变更之后。
    /// </summary>
    private void QueuePageReload()
    {
        if (_pageReloadQueued)
            return;

        _pageReloadQueued = true;
        if (DispatcherQueue is null || !DispatcherQueue.TryEnqueue(ReloadPageItems))
        {
            _pageReloadQueued = false;
            ReloadPageItems();
        }
    }

    /// <summary>
    /// 按当前页重新载入表格行并刷新合计。
    /// </summary>
    private void ReloadPageItems()
    {
        _pageReloadQueued = false;
        if (dgInner is null)
            return;

        var pageItems = ReadPageItems(PagedSource);
        var pageSize = ReadPageSize();
        var count = pageItems is System.Collections.ICollection collection ? collection.Count : 0;
        dgInner.ItemsSource = null;
        BindGridItems();
        UpdateSelectionHeaderIndicator();
        AutoFitColumnWidths();
        RefreshSummary();
        RefreshVisibleRowChrome();
        Serilog.Log.Debug(
            TaktLocalizer.T("ui.text.taktdatatablepaginationpagesizepageitems.message"),
            pageSize,
            count,
            count);
    }

    /// <summary>
    /// 重新绑定内部表格数据源。
    /// </summary>
    /// <remarks>
    /// 先清空再绑回，丢掉换页后残留的旧行，保证第一行从当前页首行开始。
    /// 转置时绑定当前页转置行，并按当前页重建转置列。
    /// </remarks>
    private void BindGridItems()
    {
        if (dgInner is null)
            return;

        if (_transposed)
            RebuildTransposeView();

        IEnumerable? pageItems = _transposed ? _transposeRows : ReadPageItems(PagedSource);
        if (ReferenceEquals(dgInner.ItemsSource, pageItems))
            dgInner.ItemsSource = null;
        dgInner.ItemsSource = pageItems;
    }

    /// <summary>
    /// 组件卸载时取消当前页监视。
    /// </summary>
    /// <param name="sender">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _pageReloadQueued = false;
        UnhookTheme();
        UnhookCulture();
        if (dgInner is not null)
            dgInner.LayoutUpdated -= OnGridLayoutUpdated;
        if (_pageItemsNotify is not null)
        {
            _pageItemsNotify.CollectionChanged -= OnPageItemsChanged;
            _pageItemsNotify = null;
        }

        if (_gridScrollViewer is not null)
        {
            _gridScrollViewer.ViewChanged -= OnGridViewChanged;
            _gridScrollViewer = null;
        }

        if (_gridHorizontalBar is not null)
        {
            _gridHorizontalBar.ValueChanged -= OnGridHorizontalBarValueChanged;
            _gridHorizontalBar = null;
        }
    }

    /// <summary>
    /// 挂钩主题变更，切换后立即重套已实现行。
    /// </summary>
    private void HookTheme()
    {
        if (_themeHooked)
            return;

        _themeHooked = true;
        ActualThemeChanged += OnActualThemeChanged;
        TaktThemeHelper.ThemeChanged += OnAppThemeChanged;
        QueueThemeRefresh();
    }

    /// <summary>
    /// 取消主题变更挂钩。
    /// </summary>
    private void UnhookTheme()
    {
        if (!_themeHooked)
            return;

        _themeHooked = false;
        ActualThemeChanged -= OnActualThemeChanged;
        TaktThemeHelper.ThemeChanged -= OnAppThemeChanged;
    }

    /// <summary>
    /// 挂钩语言变更，切换后重新按列头和当前页内容计算列宽。
    /// </summary>
    private void HookCulture()
    {
        if (_cultureHooked)
            return;

        _cultureHooked = true;
        TaktLocalizer.Changed += OnTableCultureChanged;
    }

    /// <summary>
    /// 取消语言变更挂钩。
    /// </summary>
    private void UnhookCulture()
    {
        if (!_cultureHooked)
            return;

        _cultureHooked = false;
        TaktLocalizer.Changed -= OnTableCultureChanged;
    }

    /// <summary>
    /// 语言切换后刷新列头并重新自动列宽。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnTableCultureChanged(object? sender, EventArgs e)
    {
        if (DispatcherQueue is null || !DispatcherQueue.TryEnqueue(RefreshColumnWidthsAfterCulture))
            RefreshColumnWidthsAfterCulture();
    }

    /// <summary>
    /// 语言切换后套用列头译文并自动列宽。
    /// </summary>
    private void RefreshColumnWidthsAfterCulture()
    {
        TaktUiLocalizer.Apply(this);
        AutoFitColumnWidths();
    }

    /// <summary>
    /// 控件实际主题变化后刷新表格行。
    /// </summary>
    /// <param name="sender">
    /// 表格组件。
    /// </param>
    /// <param name="args">
    /// 主题变更参数。
    /// </param>
    private void OnActualThemeChanged(FrameworkElement sender, object args)
        => QueueThemeRefresh();

    /// <summary>
    /// 应用主题变化后刷新表格行。
    /// </summary>
    /// <param name="theme">
    /// 当前主题。
    /// </param>
    private void OnAppThemeChanged(ElementTheme theme)
        => QueueThemeRefresh();

    /// <summary>
    /// 排队按当前主题重套已实现行。
    /// </summary>
    /// <remarks>
    /// 等窗口根 RequestedTheme 生效后再刷，避免仍读到旧主题画刷。
    /// </remarks>
    private void QueueThemeRefresh()
    {
        if (dgInner is null)
            return;
        if (DispatcherQueue is null || !DispatcherQueue.TryEnqueue(() => TaktDataGridTheme.Apply(dgInner)))
            TaktDataGridTheme.Apply(dgInner);
    }

    /// <summary>
    /// 读取分页源当前页。
    /// </summary>
    /// <param name="source">
    /// 分页源。
    /// </param>
    /// <returns>
    /// 当前页集合。
    /// </returns>
    private static IEnumerable? ReadPageItems(object? source)
        => source?.GetType().GetProperty("PageItems")?.GetValue(source) as IEnumerable;

    /// <summary>
    /// 按 ShowQueryBar 显示查询栏。
    /// </summary>
    private void ApplyQueryBarVisibility()
    {
        if (ucQueryBar is null)
            return;
        ucQueryBar.Visibility = ShowQueryBar ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 按分页源行类型补齐主键列，并按对应实体继承关系补齐基类列与审计列。
    /// </summary>
    /// <remarks>
    /// 操作列就绪后才补列，避免主键列排到选择列前面。
    /// </remarks>
    private void EnsureInheritedColumns()
    {
        if (dgInner is null)
            return;

        var pageItems = ReadPageItems(PagedSource);
        TaktInheritedColumns.Ensure(dgInner, TaktInheritedColumns.ReadRowType(PagedSource, pageItems));
    }

    /// <summary>
    /// 按操作标志增删通用操作列，并始终放在内容列之后。
    /// </summary>
    /// <remarks>
    /// ShowEdit 等属性在页面列加入之前就会触发。Loaded 之前不插入操作列，避免操作列排到第一列。
    /// </remarks>
    private void EnsureOperationColumn()
    {
        if (dgInner is null)
            return;

        var count = _transposed
            ? 0
            : (ShowEdit ? 1 : 0) + (ShowDelete ? 1 : 0) + (ShowPick ? 1 : 0) + (ShowView ? 1 : 0);
        if (count == 0)
        {
            if (_operationColumn is not null)
            {
                MutateColumns(() => dgInner.Columns.Remove(_operationColumn));
                _operationColumn = null;
            }

            return;
        }

        if (!_operationColumnReady)
        {
            if (_operationColumn is not null)
                _operationColumn.ApplyWidth(count);
            return;
        }

        if (_operationColumn is null)
            _operationColumn = new TaktOperationColumn();

        MutateColumns(() =>
        {
            if (dgInner.Columns.Contains(_operationColumn))
                dgInner.Columns.Remove(_operationColumn);
            dgInner.Columns.Add(_operationColumn);
        });
        _operationColumn.ApplyWidth(count);
        if (dgInner is not null)
            dgInner.FrozenColumnCount = 2;
        TaktDataGridFrozenPane.Apply(dgInner);
    }

    /// <summary>
    /// 列显示顺序变化后把操作列固定在最后。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 列事件。
    /// </param>
    private void OnColumnDisplayIndexChanged(object? sender, DataGridColumnEventArgs e)
    {
        QueueColumnDisplayFix();
    }

    /// <summary>
    /// 列集合稳定后再固定选择列、行号列和操作列。
    /// </summary>
    /// <remarks>
    /// DataGrid 在删除列的 PreNotification 阶段仍会触发本事件，此时立刻改 DisplayIndex 会越界。
    /// </remarks>
    private void QueueColumnDisplayFix()
    {
        if (_fixingOperationDisplayIndex || _columnDisplayFixQueued)
            return;

        _columnDisplayFixQueued = true;
        if (DispatcherQueue is null || !DispatcherQueue.TryEnqueue(ApplyColumnDisplayFix))
        {
            _columnDisplayFixQueued = false;
            ApplyColumnDisplayFix();
        }
    }

    /// <summary>
    /// 执行已排队的列显示顺序校正。
    /// </summary>
    private void ApplyColumnDisplayFix()
    {
        _columnDisplayFixQueued = false;
        KeepLeadingColumnsFirst();
        KeepOperationColumnLast();
    }

    /// <summary>
    /// 批量改列时暂停 DisplayIndex 校正，完成后再固定前后列。
    /// </summary>
    /// <param name="action">
    /// 列增删操作。
    /// </param>
    private void MutateColumns(Action action)
    {
        var previous = _fixingOperationDisplayIndex;
        _fixingOperationDisplayIndex = true;
        try
        {
            action();
        }
        finally
        {
            _fixingOperationDisplayIndex = previous;
        }

        if (!previous)
        {
            KeepLeadingColumnsFirst();
            KeepOperationColumnLast();
        }
    }

    /// <summary>
    /// 把操作列的 DisplayIndex 设为最后一列。
    /// </summary>
    private void KeepOperationColumnLast()
    {
        if (dgInner is null || _operationColumn is null || _fixingOperationDisplayIndex)
            return;
        if (!dgInner.Columns.Contains(_operationColumn))
            return;

        var last = dgInner.Columns.Count - 1;
        if (last < 0 || _operationColumn.DisplayIndex == last)
            return;

        _fixingOperationDisplayIndex = true;
        try
        {
            _operationColumn.DisplayIndex = last;
        }
        catch (ArgumentOutOfRangeException)
        {
        }
        finally
        {
            _fixingOperationDisplayIndex = false;
        }
    }

    /// <summary>
    /// 组件尺寸变化后把内部表格限制在可视区域。
    /// </summary>
    /// <param name="sender">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 尺寸变更。
    /// </param>
    private void OnTableSizeChanged(object sender, SizeChangedEventArgs e)
    {
        ApplyGridBounds();
        AutoFitColumnWidths();
    }

    /// <summary>
    /// 表格宿主尺寸变化后把内部表格限制在可视区域。
    /// </summary>
    /// <param name="sender">
    /// 表格宿主。
    /// </param>
    /// <param name="e">
    /// 尺寸变更。
    /// </param>
    private void OnGridHostSizeChanged(object sender, SizeChangedEventArgs e)
    {
        ApplyGridBounds();
        AutoFitColumnWidths();
    }

    /// <summary>
    /// 给内部表格有限宽高，并始终显示横向、纵向滚动条。
    /// </summary>
    /// <remarks>
    /// CommunityToolkit DataGrid 在无限高度测量时会铺开全部行。Width / Height 使用 grdHost 的实际尺寸。
    /// HorizontalScrollBarVisibility 与 VerticalScrollBarVisibility 固定为 Visible。
    /// </remarks>
    private void ApplyGridBounds()
    {
        if (_applyingGridBounds || grdHost is null || dgInner is null)
            return;
        if (grdHost.ActualWidth <= 0 || grdHost.ActualHeight <= 0)
            return;
        var summaryHeight = brdSummaryBar?.ActualHeight ?? 0;
        var gridHeight = Math.Max(0, grdHost.ActualHeight - summaryHeight);
        var sizeMatched = Math.Abs(dgInner.Width - grdHost.ActualWidth) < 0.5
            && Math.Abs(dgInner.Height - gridHeight) < 0.5;
        if (!sizeMatched)
        {
            _applyingGridBounds = true;
            try
            {
                dgInner.Width = grdHost.ActualWidth;
                dgInner.Height = gridHeight;
                dgInner.MaxWidth = grdHost.ActualWidth;
                dgInner.MaxHeight = gridHeight;
                dgInner.HorizontalScrollBarVisibility = Microsoft.UI.Xaml.Controls.ScrollBarVisibility.Visible;
                dgInner.VerticalScrollBarVisibility = Microsoft.UI.Xaml.Controls.ScrollBarVisibility.Visible;
            }
            finally
            {
                _applyingGridBounds = false;
            }
        }

        _applyingGridBounds = true;
        try
        {
            EnsureTemplateScrollBars();
        }
        finally
        {
            _applyingGridBounds = false;
        }
    }

    /// <summary>
    /// 强制显示内部表格模板中的横向、纵向滚动条。
    /// </summary>
    /// <remarks>
    /// CommunityToolkit DataGrid 模板里的 ScrollBar 初始为 Collapsed。IndicatorMode 固定为 MouseIndicator，避免覆盖条隐藏。
    /// </remarks>
    private void EnsureTemplateScrollBars()
    {
        if (dgInner is null)
            return;

        dgInner.ApplyTemplate();
        ShowScrollBars(dgInner);
    }

    /// <summary>
    /// 递归把可视树中的滚动条设为可见。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    private static void ShowScrollBars(DependencyObject root)
    {
        TaktVisualTree.Walk(root, current =>
        {
            if (current is ScrollBar bar)
            {
                bar.Visibility = Visibility.Visible;
                bar.IndicatorMode = ScrollingIndicatorMode.MouseIndicator;
                if (bar.Orientation == Orientation.Vertical)
                    bar.MinWidth = 12;
                else
                    bar.MinHeight = 12;
            }

            return true;
        });
    }

    /// <summary>
    /// 多选时禁止操作列编辑和删除。
    /// </summary>
    /// <returns>
    /// 已选行数不超过 1 时为 true。
    /// </returns>
    /// <remarks>
    /// 必须在 SelectRow 之前判断。SelectRow 会把多选收成单行。
    /// </remarks>
    private bool CanUseSingleRowOperation()
        => (dgInner?.SelectedItems.Count ?? 0) <= 1;

    /// <summary>
    /// 刷新一行操作列按钮的可用状态。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    private void RefreshOperationCell(DataGridRow row)
    {
        TaktVisualTree.Walk(this, current =>
        {
            if (current is TaktOperationCell cell)
                cell.RefreshChrome();
            return true;
        });
    }

    /// <summary>
    /// 操作前先选中当前行。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    private void SelectRow(object cell)
    {
        if (cell is FrameworkElement { DataContext: { } row })
            SelectedItem = row;
    }

    /// <summary>
    /// 插入最前的选择列和行号列。
    /// </summary>
    private void EnsureLeadingColumns()
    {
        if (dgInner is null)
            return;

        dgInner.SelectionMode = DataGridSelectionMode.Extended;
        _selectColumn ??= CreateSelectColumn();
        _rowNumberColumn ??= new TaktRowNumberColumn();
        _selectColumn.EnsureStyles();
        _rowNumberColumn.EnsureStyles();

        if (!dgInner.Columns.Contains(_selectColumn))
            dgInner.Columns.Insert(0, _selectColumn);

        if (!dgInner.Columns.Contains(_rowNumberColumn))
            dgInner.Columns.Insert(Math.Min(1, dgInner.Columns.Count), _rowNumberColumn);

        dgInner.FrozenColumnCount = 2;
        KeepLeadingColumnsFirst();
        dgInner.DispatcherQueue.TryEnqueue(AttachSelectHeader);
        UpdateSelectionHeaderIndicator();
    }

    /// <summary>
    /// 创建选择列。
    /// </summary>
    /// <returns>
    /// 选择列。
    /// </returns>
    private static TaktSelectColumn CreateSelectColumn()
        => new();

    /// <summary>
    /// 列头生成后套用选择框并绑定全选点击。
    /// </summary>
    private void AttachSelectHeader()
    {
        if (dgInner is null || _selectColumn is null)
            return;

        var header = FindSelectHeader(dgInner);
        if (header is null)
            return;
        if (!_selectColumn.AttachHeader(header) || _selectColumn.HeaderCheckBox is null)
            return;

        if (!_headerClickWired)
        {
            _selectColumn.HeaderCheckBox.Click += OnSelectionHeaderClick;
            _headerClickWired = true;
        }

        UpdateSelectionHeaderIndicator();
    }

    /// <summary>
    /// 在表格可视树中查找选择列列头。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <returns>
    /// 选择列列头。
    /// </returns>
    private DataGridColumnHeader? FindSelectHeader(DependencyObject root)
        => TaktVisualTree.Find<DataGridColumnHeader>(
            root,
            current => current is DataGridColumnHeader header
                && _selectColumn is not null
                && (header.Content is null || Equals(header.Content, _selectColumn.Header) || Equals(header.Content, string.Empty))
                && (_selectColumn.HeaderStyle is null
                    ? header.Style is null
                    : Equals(header.Style, _selectColumn.HeaderStyle))
                ? header
                : null);

    /// <summary>
    /// 把选择列和行号列固定在最前。
    /// </summary>
    private void KeepLeadingColumnsFirst()
    {
        if (dgInner is null || _fixingOperationDisplayIndex)
            return;
        if (_selectColumn is null || _rowNumberColumn is null)
            return;
        if (!dgInner.Columns.Contains(_selectColumn) || !dgInner.Columns.Contains(_rowNumberColumn))
            return;

        _fixingOperationDisplayIndex = true;
        try
        {
            if (_selectColumn.DisplayIndex != 0)
                _selectColumn.DisplayIndex = 0;
            if (_rowNumberColumn.DisplayIndex != 1)
                _rowNumberColumn.DisplayIndex = 1;
        }
        catch (ArgumentOutOfRangeException)
        {
        }
        finally
        {
            _fixingOperationDisplayIndex = false;
        }
    }

    /// <summary>
    /// 行加载后写入行号并同步选择框。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 行事件。
    /// </param>
    private void OnLoadingRow(object? sender, DataGridRowEventArgs e)
    {
        var row = e.Row;
        row.DispatcherQueue.TryEnqueue(() =>
        {
            TaktDataGridTheme.ApplyRow(dgInner, row);
            ApplyRowChrome(row);
            ApplyOverflowToolTips(row);
            TaktDataGridFrozenPane.Apply(dgInner);
            EnableRowDrag(row);
            TaktUiLocalizer.Apply(row);
        });
    }

    /// <summary>
    /// 选择变化后同步选择框和列头三态。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 选择变更。
    /// </param>
    private void OnGridSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_updatingSelection)
            return;
        RefreshVisibleRowChrome();
        TaktDataGridFrozenPane.Apply(dgInner);
        UpdateSelectionHeaderIndicator();
        if (_transposed)
            ApplyTransposeSelection();
        else
            PushGridSelectionToTable();
    }

    /// <summary>
    /// 页面改写选中行后同步到内部表格。
    /// </summary>
    /// <param name="d">
    /// 表格组件。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktDataTable table)
            table.PushTableSelectionToGrid();
    }

    /// <summary>
    /// 转置后按当前单元格所在原行选中原始数据。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCurrentCellChanged(object? sender, EventArgs e)
    {
        if (_transposed)
            ApplyTransposeSelection();
    }

    /// <summary>
    /// 把内部表格选中行写回 SelectedItem。
    /// </summary>
    /// <remarks>
    /// 转置行不会写入 SelectedItem，避免页面绑定类型被改写。
    /// </remarks>
    private void PushGridSelectionToTable()
    {
        if (dgInner is null || _syncingSelectedItem || _transposed)
            return;
        if (dgInner.SelectedItem is TaktTransposeRow)
            return;

        _syncingSelectedItem = true;
        try
        {
            SelectedItem = dgInner.SelectedItem;
        }
        finally
        {
            _syncingSelectedItem = false;
        }
    }

    /// <summary>
    /// 把 SelectedItem 同步到内部表格。
    /// </summary>
    /// <remarks>
    /// 转置时内部表格选中的是转置行，不回写 SelectedItem 对应的原始行。
    /// </remarks>
    private void PushTableSelectionToGrid()
    {
        if (dgInner is null || _syncingSelectedItem || _transposed)
            return;
        if (SelectedItem is TaktTransposeRow)
            return;

        _syncingSelectedItem = true;
        try
        {
            if (!Equals(dgInner.SelectedItem, SelectedItem))
                dgInner.SelectedItem = SelectedItem;
        }
        finally
        {
            _syncingSelectedItem = false;
        }
    }

    /// <summary>
    /// 刷新当前可见行的行号和选择框。
    /// </summary>
    private void RefreshVisibleRowChrome()
    {
        if (dgInner is null)
            return;
        RefreshVisibleRowChrome(dgInner);
    }

    /// <summary>
    /// 递归刷新可视树中的数据行。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    private void RefreshVisibleRowChrome(DependencyObject root)
    {
        TaktVisualTree.Walk(root, current =>
        {
            if (current is DataGridRow row)
                ApplyRowChrome(row);
            return true;
        });
    }

    /// <summary>
    /// 写入一行的行号和选择框状态。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    private void ApplyRowChrome(DataGridRow row)
    {
        if (dgInner is null || row.DataContext is null)
            return;

        if (_rowNumberColumn is not null
            && _rowNumberColumn.GetCellContent(row) is TextBlock numberText)
            numberText.Text = ComputeRowNumber(row).ToString();

        RefreshOperationCell(row);

        if (_selectColumn is null)
            return;
        if (_selectColumn.GetCellContent(row) is not CheckBox box)
            return;

        box.IsChecked = dgInner.SelectedItems.Contains(row.DataContext);
        if (box.Tag as string == "wired")
            return;

        box.Tag = "wired";
        box.AddHandler(UIElement.PointerPressedEvent, new PointerEventHandler(OnSelectionCellPointerPressed), true);
    }

    /// <summary>
    /// 点击行选择框：切换该行，其它已选行保持不变。
    /// </summary>
    /// <param name="sender">
    /// 单元格选择框。
    /// </param>
    /// <param name="e">
    /// 指针事件。
    /// </param>
    /// <remarks>
    /// Handled=true，避免表格把本次点击改成只选当前行。
    /// </remarks>
    private void OnSelectionCellPointerPressed(object sender, PointerRoutedEventArgs e)
    {
        if (sender is not CheckBox box || dgInner is null)
            return;

        var row = DataGridRow.GetRowContainingElement(box);
        if (row?.DataContext is not { } item)
            return;

        e.Handled = true;
        ToggleItem(item);
        box.IsChecked = dgInner.SelectedItems.Contains(item);
    }

    /// <summary>
    /// 列头选择框：未全选时全选，已全选时反选。
    /// </summary>
    /// <param name="sender">
    /// 列头选择框。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    /// <remarks>
    /// 全选选中当前页全部行。反选把当前页每一行的选中状态取反。
    /// </remarks>
    private void OnSelectionHeaderClick(object sender, RoutedEventArgs e)
    {
        var items = ReadCurrentPageItems();
        var selectedCount = CountSelected(items);
        if (items.Count > 0 && selectedCount >= items.Count)
            InvertSelection(items);
        else
            SelectAll(items);
    }

    /// <summary>
    /// 切换一行是否选中。
    /// </summary>
    /// <param name="item">
    /// 行数据。
    /// </param>
    private void ToggleItem(object item)
    {
        if (dgInner is null)
            return;

        _updatingSelection = true;
        try
        {
            if (dgInner.SelectedItems.Contains(item))
            {
                dgInner.SelectedItems.Remove(item);
                if (Equals(dgInner.SelectedItem, item))
                    dgInner.SelectedItem = dgInner.SelectedItems.Count > 0 ? dgInner.SelectedItems[0] : null;
            }
            else
            {
                dgInner.SelectedItems.Add(item);
                dgInner.SelectedItem = item;
            }
        }
        finally
        {
            _updatingSelection = false;
        }

        RefreshVisibleRowChrome();
        UpdateSelectionHeaderIndicator();
        if (!_transposed)
            PushGridSelectionToTable();
    }

    /// <summary>
    /// 全选当前页。
    /// </summary>
    /// <param name="items">
    /// 当前页行。
    /// </param>
    private void SelectAll(IReadOnlyList<object> items)
    {
        if (dgInner is null)
            return;

        _updatingSelection = true;
        try
        {
            dgInner.SelectedItems.Clear();
            foreach (var item in items)
                dgInner.SelectedItems.Add(item);
            dgInner.SelectedItem = items.Count > 0 ? items[0] : null;
        }
        finally
        {
            _updatingSelection = false;
        }

        RefreshVisibleRowChrome();
        UpdateSelectionHeaderIndicator();
        if (!_transposed)
            PushGridSelectionToTable();
    }

    /// <summary>
    /// 反选当前页。
    /// </summary>
    /// <param name="items">
    /// 当前页行。
    /// </param>
    private void InvertSelection(IReadOnlyList<object> items)
    {
        if (dgInner is null)
            return;

        var selected = new HashSet<object>();
        foreach (var item in dgInner.SelectedItems)
        {
            if (item is not null)
                selected.Add(item);
        }

        _updatingSelection = true;
        try
        {
            dgInner.SelectedItems.Clear();
            object? first = null;
            foreach (var item in items)
            {
                if (selected.Contains(item))
                    continue;
                dgInner.SelectedItems.Add(item);
                first ??= item;
            }

            dgInner.SelectedItem = first;
        }
        finally
        {
            _updatingSelection = false;
        }

        RefreshVisibleRowChrome();
        UpdateSelectionHeaderIndicator();
        if (!_transposed)
            PushGridSelectionToTable();
    }

    /// <summary>
    /// 按已选数量更新列头三态，并写出已选行数。
    /// </summary>
    private void UpdateSelectionHeaderIndicator()
    {
        var count = dgInner?.SelectedItems.Count ?? 0;
        TaktBoundCount.Push(this, SelectedCountProperty, count);
        TaktBoundCount.PushItems(this, SelectedItemsProperty, CopySelectedItems());

        if (_selectColumn?.HeaderCheckBox is null)
        {
            AttachSelectHeader();
            if (_selectColumn?.HeaderCheckBox is null)
                return;
        }

        var items = ReadCurrentPageItems();
        var selectedCount = CountSelected(items);
        if (items.Count <= 0 || selectedCount <= 0)
            _selectColumn.HeaderCheckBox.IsChecked = false;
        else if (selectedCount >= items.Count)
            _selectColumn.HeaderCheckBox.IsChecked = true;
        else
            _selectColumn.HeaderCheckBox.IsChecked = null;
    }

    /// <summary>
    /// 当前页行号，从 1 起，跨页连续。
    /// </summary>
    /// <remarks>
    /// 优先使用表格行索引，找不到时再按 PageItems 中的位置计算，并限制在当前页行号范围内。
    /// </remarks>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <returns>
    /// 显示行号。
    /// </returns>
    private int ComputeRowNumber(DataGridRow row)
    {
        if (_transposed)
        {
            var transposeOffset = row.GetIndex();
            return transposeOffset < 0 ? 1 : transposeOffset + 1;
        }

        var pageIndex = 1;
        var pageSize = 50;
        if (PagedSource is not null)
        {
            var type = PagedSource.GetType();
            if (type.GetProperty("PageIndex")?.GetValue(PagedSource) is int index && index > 0)
                pageIndex = index;
            if (type.GetProperty("PageSize")?.GetValue(PagedSource) is int size && size > 0)
                pageSize = size;
        }

        var pageItems = ReadCurrentPageItems();
        var pageOffset = row.GetIndex();
        if (pageOffset < 0 || pageOffset >= pageItems.Count)
            pageOffset = row.DataContext is null ? -1 : IndexOfPageItem(row.DataContext);
        if (pageOffset < 0)
            pageOffset = 0;
        var number = (pageIndex - 1) * pageSize + pageOffset + 1;
        var pageCount = ReadCurrentPageItems().Count;
        var pageMax = pageCount <= 0 ? number : (pageIndex - 1) * pageSize + pageCount;
        if (number > pageMax)
            number = pageMax;
        if (number < 1)
            number = 1;
        return number;
    }

    /// <summary>
    /// 读取当前页行。
    /// </summary>
    /// <returns>
    /// 当前页数据。
    /// </returns>
    private List<object> ReadCurrentPageItems()
    {
        var items = new List<object>();
        var source = _transposed
            ? dgInner?.ItemsSource as IEnumerable
            : ReadPageItems(PagedSource) ?? dgInner?.ItemsSource as IEnumerable;
        if (source is null)
            return items;

        foreach (var item in source)
        {
            if (item is not null)
                items.Add(item);
        }

        return items;
    }

    /// <summary>
    /// 复制当前已选行。
    /// </summary>
    /// <returns>
    /// 已选行快照。
    /// </returns>
    private IReadOnlyList<object> CopySelectedItems()
    {
        var items = new List<object>();
        if (dgInner is null)
            return items;

        foreach (var item in dgInner.SelectedItems)
        {
            if (item is not null)
                items.Add(item);
        }

        return items;
    }

    /// <summary>
    /// 统计当前页已选行数。
    /// </summary>
    /// <param name="items">
    /// 当前页行。
    /// </param>
    /// <returns>
    /// 已选行数。
    /// </returns>
    private int CountSelected(IReadOnlyList<object> items)
    {
        if (dgInner is null)
            return 0;

        var count = 0;
        foreach (var item in items)
        {
            if (dgInner.SelectedItems.Contains(item))
                count++;
        }

        return count;
    }

    /// <summary>
    /// 列头排序后同步分页源。
    /// </summary>
    /// <param name="sender">
    /// 表格。
    /// </param>
    /// <param name="e">
    /// 排序列。
    /// </param>
    private void OnGridSorting(object sender, DataGridColumnEventArgs e)
    {
        if (_transposed)
            return;
        TaktDataGridPagerSort.Handle(sender, e);
        RefreshSummary();
    }

    /// <summary>
    /// 自动生成列后套用溢出省略样式。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 自动列。
    /// </param>
    private void OnAutoGeneratingColumn(object? sender, DataGridAutoGeneratingColumnEventArgs e)
    {
        var rowType = TaktInheritedColumns.ReadRowType(PagedSource, ReadPageItems(PagedSource));
        if (TaktInheritedColumns.ShouldCancelAutoColumn(rowType, e.PropertyName))
        {
            e.Cancel = true;
            return;
        }

        ApplyBoundColumnStyle(e.Column);
        EnsureInheritedColumns();
        TaktGridColumnStore.Apply(dgInner);
        AutoFitColumnWidths();
    }

    /// <summary>
    /// 表格布局后同步合计行列宽。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 布局事件。
    /// </param>
    private void OnGridLayoutUpdated(object? sender, object e)
    {
        if (_gridScrollViewer is null)
            HookGridScrollViewer();
        if (_selectColumn?.HeaderCheckBox is null)
            AttachSelectHeader();

        if (dgInner is not null
            && dgInner.ActualWidth > 0
            && Math.Abs(dgInner.ActualWidth - _lastFitWidth) >= 0.5
            && !_fittingColumns)
        {
            AutoFitColumnWidths();
        }

        if (_transposed && !_applyingTranspose && HasUnhiddenContentColumns())
        {
            BindGridItems();
            RefreshSummary();
            RefreshVisibleRowChrome();
        }

        if (!_fittingColumns)
            TaktDataGridColumnFit.ApplyHeaderChrome(dgInner);
        TaktDataGridFrozenPane.Apply(dgInner);

        var key = BuildSummaryLayoutKey();
        if (key == _summaryLayoutKey)
            return;
        RefreshSummary();
    }

    /// <summary>
    /// 给绑定列套用省略文本样式。
    /// </summary>
    private void ApplyBoundColumnStyles()
    {
        if (dgInner is null)
            return;

        foreach (var column in dgInner.Columns)
            ApplyBoundColumnStyle(column);
    }

    /// <summary>
    /// 给单个绑定列套用省略文本样式。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    private static void ApplyBoundColumnStyle(DataGridColumn column)
        => TaktDataGridColumnFit.ApplyColumnChrome(column);

    /// <summary>
    /// 单元格文本溢出时写入完整内容提示。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    private static void ApplyOverflowToolTips(DependencyObject row)
        => TaktDataGridColumnFit.ApplyRowOverflow(row);

    /// <summary>
    /// 找到内部横向滚动条并同步合计行位移。
    /// </summary>
    private void HookGridScrollViewer()
    {
        if (dgInner is null)
            return;

        var bar = TaktDataGridFrozenPane.FindHorizontalBar(dgInner);
        if (bar is not null && !ReferenceEquals(bar, _gridHorizontalBar))
        {
            if (_gridHorizontalBar is not null)
                _gridHorizontalBar.ValueChanged -= OnGridHorizontalBarValueChanged;
            _gridHorizontalBar = bar;
            _gridHorizontalBar.ValueChanged += OnGridHorizontalBarValueChanged;
        }

        var viewer = FindScrollViewer(dgInner);
        if (viewer is null || ReferenceEquals(viewer, _gridScrollViewer))
        {
            SyncSummaryShift();
            return;
        }

        if (_gridScrollViewer is not null)
            _gridScrollViewer.ViewChanged -= OnGridViewChanged;

        _gridScrollViewer = viewer;
        _gridScrollViewer.ViewChanged += OnGridViewChanged;
        SyncSummaryShift();
    }

    /// <summary>
    /// 横向滚动后平移合计行。
    /// </summary>
    /// <param name="sender">
    /// 内部滚动条。
    /// </param>
    /// <param name="e">
    /// 滚动变更。
    /// </param>
    private void OnGridViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
        => SyncFrozenChrome();

    /// <summary>
    /// 横向滚动后重套冻结列和合计行。
    /// </summary>
    /// <param name="sender">
    /// 横向滚动条。
    /// </param>
    /// <param name="e">
    /// 滚动值变更。
    /// </param>
    private void OnGridHorizontalBarValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        => SyncFrozenChrome();

    /// <summary>
    /// 横向滚动后同步冻结列、合计行和可见行。
    /// </summary>
    private void SyncFrozenChrome()
    {
        TaktDataGridFrozenPane.Apply(dgInner);
        SyncSummaryShift();
        RefreshVisibleRowChrome();
    }

    /// <summary>
    /// 按表格横向偏移平移合计行。
    /// </summary>
    private void SyncSummaryShift()
    {
        TaktDataGridFrozenPane.ApplySummary(dgInner, pnlSummary, brdSummaryBar, xfSummaryShift);
    }

    /// <summary>
    /// 递归查找第一个 ScrollViewer。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <returns>
    /// 找到的滚动条。
    /// </returns>
    private static ScrollViewer? FindScrollViewer(DependencyObject root)
        => TaktVisualTree.Find<ScrollViewer>(root, current => current as ScrollViewer);

    /// <summary>
    /// 刷新表尾合计行。
    /// </summary>
    /// <remarks>
    /// 数量列对当前查询全量求和。标志位、主键、类型、状态、排序号不求和。
    /// 没有任何可合计数量列时隐藏合计行。
    /// </remarks>
    private void RefreshSummary()
    {
        if (dgInner is null || pnlSummary is null)
            return;

        _summaryLayoutKey = BuildSummaryLayoutKey();
        pnlSummary.Children.Clear();

        var items = ReadSummaryItems();
        var columns = dgInner.Columns
            .Where(column => column.Visibility == Visibility.Visible)
            .OrderBy(column => column.DisplayIndex)
            .ToList();

        var sums = new Dictionary<DataGridColumn, string>();
        if (!_transposed)
        {
            foreach (var column in columns)
            {
                if (TrySumColumn(column, items, out var sumText))
                    sums[column] = sumText;
            }
        }

        ApplySummaryVisibility(sums.Count > 0);
        if (sums.Count == 0)
            return;

        var labelPlaced = false;
        foreach (var column in columns)
        {
            var width = column.ActualWidth > 0 ? column.ActualWidth : column.Width.DisplayValue;
            if (double.IsNaN(width) || width <= 0)
                width = column.MinWidth > 0 ? column.MinWidth : 80;

            var text = string.Empty;
            if (column is TaktRowNumberColumn)
            {
                text = TaktLocalizer.T("ui.text.total2.message");
                labelPlaced = true;
            }
            else if (sums.TryGetValue(column, out var sumText))
            {
                text = sumText;
            }
            else if (!labelPlaced && column is not TaktSelectColumn)
            {
                text = TaktLocalizer.T("ui.text.total2.message");
                labelPlaced = true;
            }

            var cell = new Border
            {
                Width = width,
                BorderBrush = brdSummaryBar.BorderBrush,
                BorderThickness = new Thickness(0, 0, 1, 0),
                Padding = new Thickness(column is TaktSelectColumn or TaktRowNumberColumn ? 0 : 12, 0, 8, 0),
                Child = new TextBlock
                {
                    Text = text,
                    VerticalAlignment = VerticalAlignment.Center,
                    HorizontalAlignment = column is TaktSelectColumn or TaktRowNumberColumn
                        ? HorizontalAlignment.Center
                        : HorizontalAlignment.Left,
                    FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
                    TextTrimming = TextTrimming.CharacterEllipsis
                }
            };
            cell.Tag = column;
            pnlSummary.Children.Add(cell);
        }

        SyncSummaryShift();
    }

    /// <summary>
    /// 按是否存在可合计数量列显示或隐藏表尾合计行。
    /// </summary>
    /// <param name="visible">
    /// true=显示合计行。
    /// </param>
    private void ApplySummaryVisibility(bool visible)
    {
        if (brdSummaryBar is null)
            return;

        var visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        if (brdSummaryBar.Visibility == visibility)
            return;

        brdSummaryBar.Visibility = visibility;
        ApplyGridBounds();
    }

    /// <summary>
    /// 生成合计行列宽快照。
    /// </summary>
    /// <returns>
    /// 列宽与显示顺序组成的键。
    /// </returns>
    private string BuildSummaryLayoutKey()
    {
        if (dgInner is null)
            return string.Empty;

        return string.Join(
            "|",
            dgInner.Columns
                .OrderBy(column => column.DisplayIndex)
                .Select(column => $"{column.DisplayIndex}:{column.Visibility}:{column.ActualWidth:0.##}"));
    }

    /// <summary>
    /// 读取合计用的全量行。
    /// </summary>
    /// <returns>
    /// 当前查询全量行。
    /// </returns>
    private IReadOnlyList<object> ReadSummaryItems()
    {
        if (PagedSource is ITaktPagedObjectSource source)
            return source.GetItems();
        return ReadCurrentPageItems();
    }

    /// <summary>
    /// 对可合计数量列求和。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <param name="items">
    /// 全量行。
    /// </param>
    /// <param name="sumText">
    /// 合计文本。
    /// </param>
    /// <returns>
    /// 该列需要合计时为 true。
    /// </returns>
    private static bool TrySumColumn(DataGridColumn column, IReadOnlyList<object> items, out string sumText)
    {
        sumText = string.Empty;
        if (column is not DataGridBoundColumn bound)
            return false;
        if (bound.Binding is not Binding binding || TaktStringHelper.IsNullOrWhiteSpace(binding.Path?.Path))
            return false;

        var path = binding.Path.Path;
        if (path.Contains('[', StringComparison.Ordinal) || string.Equals(path, "Item", StringComparison.Ordinal))
            return false;
        if (!ShouldSumProperty(path))
            return false;

        decimal sum = 0;
        var counted = 0;
        foreach (var item in items)
        {
            var value = ReadPropertyValue(item, path);
            if (value is null)
                continue;
            if (!TryConvertDecimal(value, out var number))
                return false;
            sum += number;
            counted++;
        }

        if (counted == 0)
            return false;

        sumText = sum == decimal.Truncate(sum)
            ? decimal.Truncate(sum).ToString(CultureInfo.InvariantCulture)
            : sum.ToString("0.##", CultureInfo.InvariantCulture);
        return true;
    }

    /// <summary>
    /// 判断属性是否按数量合计。
    /// </summary>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <returns>
    /// 需要合计时为 true。
    /// </returns>
    /// <remarks>
    /// 排除 Id、*Id、Is*、*Type、*Status、*Order、LineNumber。
    /// </remarks>
    private static bool ShouldSumProperty(string path)
    {
        if (path.Equals("Id", StringComparison.OrdinalIgnoreCase) || path.EndsWith("Id", StringComparison.Ordinal))
            return false;
        if (path.StartsWith("Is", StringComparison.Ordinal))
            return false;
        if (path.EndsWith("Type", StringComparison.Ordinal) || path.EndsWith("Status", StringComparison.Ordinal))
            return false;
        if (path.EndsWith("Order", StringComparison.Ordinal) || path.Equals("LineNumber", StringComparison.Ordinal))
            return false;
        return true;
    }

    /// <summary>
    /// 按路径读取属性值，支持嵌套路径。
    /// </summary>
    /// <param name="item">
    /// 行对象。
    /// </param>
    /// <param name="path">
    /// 属性路径。
    /// </param>
    /// <returns>
    /// 属性值。索引器或路径无效时返回 null。
    /// </returns>
    /// <remarks>
    /// 索引器属性需要参数，不能直接 GetValue。
    /// </remarks>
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

    /// <summary>
    /// 把数值转成 decimal。
    /// </summary>
    /// <param name="value">
    /// 属性值。
    /// </param>
    /// <param name="number">
    /// 转换结果。
    /// </param>
    /// <returns>
    /// 可合计数值时为 true。
    /// </returns>
    private static bool TryConvertDecimal(object value, out decimal number)
    {
        switch (value)
        {
            case byte or sbyte or short or ushort or int or uint or long or ulong or float or double or decimal:
                number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
                return true;
            default:
                number = 0;
                return false;
        }
    }

    /// <summary>
    /// 给数据行打开拖放。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    private void EnableRowDrag(DataGridRow row)
    {
        if (row.Tag as string == "row-drag")
            return;

        row.Tag = "row-drag";
        row.CanDrag = !_transposed;
        row.AllowDrop = !_transposed;
        row.DragStarting += OnRowDragStarting;
        row.DragOver += OnRowDragOver;
        row.Drop += OnRowDrop;
    }

    /// <summary>
    /// 开始拖动一行。
    /// </summary>
    /// <param name="sender">
    /// 数据行。
    /// </param>
    /// <param name="e">
    /// 拖动开始事件。
    /// </param>
    private void OnRowDragStarting(UIElement sender, DragStartingEventArgs e)
    {
        if (_transposed || sender is not DataGridRow row || row.DataContext is null)
        {
            e.Cancel = true;
            return;
        }

        _rowDragItem = row.DataContext;
        e.Data.SetText("TaktDataTableRow");
        e.AllowedOperations = DataPackageOperation.Move;
    }

    /// <summary>
    /// 拖到另一行上方时允许放下。
    /// </summary>
    /// <param name="sender">
    /// 目标行。
    /// </param>
    /// <param name="e">
    /// 拖动经过事件。
    /// </param>
    private void OnRowDragOver(object sender, DragEventArgs e)
    {
        if (_rowDragItem is null)
            return;

        e.AcceptedOperation = DataPackageOperation.Move;
        e.Handled = true;
    }

    /// <summary>
    /// 把拖动行放到目标行位置。
    /// </summary>
    /// <param name="sender">
    /// 目标行。
    /// </param>
    /// <param name="e">
    /// 放下事件。
    /// </param>
    private void OnRowDrop(object sender, DragEventArgs e)
    {
        if (sender is not DataGridRow row || row.DataContext is not { } target)
            return;
        if (_rowDragItem is null || PagedSource is not ITaktReorderablePagedSource source)
        {
            _rowDragItem = null;
            return;
        }

        var from = IndexOfPageItem(_rowDragItem);
        var to = IndexOfPageItem(target);
        _rowDragItem = null;
        if (from < 0 || to < 0 || from == to)
            return;

        source.MovePageItem(from, to);
        e.Handled = true;
        RefreshVisibleRowChrome();
        UpdateSelectionHeaderIndicator();
        RefreshSummary();
    }

    /// <summary>
    /// 在当前页中查找行位置。
    /// </summary>
    /// <param name="item">
    /// 行数据。
    /// </param>
    /// <returns>
    /// 从 0 起的位置。找不到时为 -1。
    /// </returns>
    private int IndexOfPageItem(object item)
    {
        var items = ReadCurrentPageItems();
        for (var i = 0; i < items.Count; i++)
        {
            if (ReferenceEquals(items[i], item) || Equals(items[i], item))
                return i;
        }

        return -1;
    }

    /// <summary>
    /// 切换当前页行列转置。
    /// </summary>
    /// <remarks>
    /// 分页仍按原分页源翻页。转置只作用于当前页可见内容列。
    /// </remarks>
    public void ToggleTranspose()
    {
        if (dgInner is null)
            return;

        var next = !_transposed;
        try
        {
            _transposed = next;
            if (_transposed)
            {
                dgInner.CanUserSortColumns = false;
            }
            else
            {
                RestoreTransposeColumns();
                dgInner.CanUserSortColumns = true;
            }

            dgInner.ItemsSource = null;
            BindGridItems();
            EnsureOperationColumn();
            ApplyBoundColumnStyles();
            KeepLeadingColumnsFirst();
            AutoFitColumnWidths();
            RefreshSummary();
            RefreshVisibleRowChrome();
            UpdateSelectionHeaderIndicator();
            if (!_transposed)
                PushTableSelectionToGrid();
        }
        catch (Exception ex)
        {
            TaktExceptionGuard.Catch(ex, "TaktDataTable.ToggleTranspose");
            RestoreNormalLayoutAfterTransposeFailure();
        }
    }

    /// <summary>
    /// 转置失败后恢复普通行列，避免表格停在半成品状态。
    /// </summary>
    private void RestoreNormalLayoutAfterTransposeFailure()
    {
        try
        {
            _transposed = false;
            RestoreTransposeColumns();
            dgInner.CanUserSortColumns = true;
            dgInner.ItemsSource = null;
            BindGridItems();
            EnsureOperationColumn();
            ApplyBoundColumnStyles();
            KeepLeadingColumnsFirst();
            AutoFitColumnWidths();
            RefreshSummary();
            RefreshVisibleRowChrome();
            UpdateSelectionHeaderIndicator();
            PushTableSelectionToGrid();
        }
        catch (Exception restoreEx)
        {
            TaktExceptionGuard.Catch(restoreEx, "TaktDataTable.RestoreNormalLayoutAfterTransposeFailure");
        }
    }

    /// <summary>
    /// 按当前页重建转置列和转置行。
    /// </summary>
    private void RebuildTransposeView()
    {
        if (dgInner is null)
            return;

        _applyingTranspose = true;
        try
        {
            MutateColumns(() =>
            {
                RemoveTransposeColumns();
                RestoreHiddenContentColumns();

                var sourceColumns = ReadTransposeSourceColumns();
                foreach (var column in sourceColumns)
                {
                    _transposeHiddenColumns[column] = column.Visibility;
                    column.Visibility = Visibility.Collapsed;
                }

                var pageItems = ReadOriginalPageItems();
                BuildTransposeColumns(pageItems, sourceColumns);
                BuildTransposeRows(pageItems, sourceColumns);
            });
            ApplyBoundColumnStyles();
            AutoFitColumnWidths();
        }
        finally
        {
            _applyingTranspose = false;
        }
    }

    /// <summary>
    /// 退出转置时还原内容列并去掉转置列。
    /// </summary>
    private void RestoreTransposeColumns()
    {
        MutateColumns(() =>
        {
            RemoveTransposeColumns();
            RestoreHiddenContentColumns();
        });
        _transposeRows.Clear();
    }

    /// <summary>
    /// 去掉转置生成的列。
    /// </summary>
    private void RemoveTransposeColumns()
    {
        if (dgInner is null)
            return;

        var columns = dgInner.Columns
            .Where(column => column.Tag is string tag && tag.StartsWith(TransposeTagPrefix, StringComparison.Ordinal))
            .ToList();
        foreach (var column in columns)
            dgInner.Columns.Remove(column);
    }

    /// <summary>
    /// 还原转置前收起的内容列。
    /// </summary>
    private void RestoreHiddenContentColumns()
    {
        foreach (var pair in _transposeHiddenColumns)
            pair.Key.Visibility = pair.Value;
        _transposeHiddenColumns.Clear();
    }

    /// <summary>
    /// 读取参与转置的内容列。
    /// </summary>
    /// <returns>
    /// 按显示顺序排列的可见内容列。
    /// </returns>
    private List<DataGridColumn> ReadTransposeSourceColumns()
    {
        if (dgInner is null)
            return [];

        return dgInner.Columns
            .Where(IsTransposeSourceColumn)
            .OrderBy(column => column.DisplayIndex)
            .ToList();
    }

    /// <summary>
    /// 判断列是否为可转置的内容列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 可见内容列时为 true。
    /// </returns>
    private bool IsTransposeSourceColumn(DataGridColumn column)
    {
        if (column.Visibility != Visibility.Visible)
            return false;
        if (column is TaktSelectColumn or TaktRowNumberColumn or TaktOperationColumn)
            return false;
        if (column.Tag is string tag && tag.StartsWith(TransposeTagPrefix, StringComparison.Ordinal))
            return false;
        return true;
    }

    /// <summary>
    /// 判断是否出现尚未收起的内容列。
    /// </summary>
    /// <returns>
    /// 转置后页面又插入了可见内容列时为 true。
    /// </returns>
    private bool HasUnhiddenContentColumns()
        => dgInner?.Columns.Any(IsTransposeSourceColumn) == true;

    /// <summary>
    /// 读取原分页源当前页。
    /// </summary>
    /// <returns>
    /// 当前页原始行。
    /// </returns>
    private List<object> ReadOriginalPageItems()
    {
        var items = new List<object>();
        var source = ReadPageItems(PagedSource);
        if (source is null)
            return items;

        foreach (var item in source)
        {
            if (item is not null)
                items.Add(item);
        }

        return items;
    }

    /// <summary>
    /// 生成转置后的字段列和当前页数据列。
    /// </summary>
    /// <param name="pageItems">
    /// 当前页原始行。
    /// </param>
    /// <param name="sourceColumns">
    /// 原内容列。
    /// </param>
    private void BuildTransposeColumns(IReadOnlyList<object> pageItems, IReadOnlyList<DataGridColumn> sourceColumns)
    {
        if (dgInner is null)
            return;

        dgInner.Columns.Add(new DataGridTextColumn
        {
            Header = TaktLocalizer.T("ui.text.column.label"),
            Tag = TransposeFieldTag,
            MinWidth = 120,
            Width = new DataGridLength(1, DataGridLengthUnitType.Star),
            Binding = new Binding
            {
                Path = new PropertyPath(nameof(TaktTransposeRow.FieldName)),
                Mode = BindingMode.OneWay
            }
        });

        var usedHeaders = new HashSet<string>(StringComparer.Ordinal);
        var headerColumn = sourceColumns.Count > 0 ? sourceColumns[0] : null;
        for (var i = 0; i < pageItems.Count; i++)
        {
            var header = ReadTransposeColumnHeader(pageItems[i], headerColumn, i);
            if (!usedHeaders.Add(header))
            {
                var suffix = 2;
                var unique = header + " (" + suffix + ")";
                while (!usedHeaders.Add(unique))
                {
                    suffix++;
                    unique = header + " (" + suffix + ")";
                }

                header = unique;
            }

            var key = "C" + i;
            dgInner.Columns.Add(new DataGridTextColumn
            {
                Header = header,
                Tag = TransposeTagPrefix + "c" + i,
                MinWidth = 120,
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                Binding = new Binding
                {
                    Mode = BindingMode.OneWay,
                    Converter = _transposeConverter,
                    ConverterParameter = key
                }
            });
        }
    }

    /// <summary>
    /// 生成转置行：每一原列变成一行。
    /// </summary>
    /// <param name="pageItems">
    /// 当前页原始行。
    /// </param>
    /// <param name="sourceColumns">
    /// 原内容列。
    /// </param>
    private void BuildTransposeRows(IReadOnlyList<object> pageItems, IReadOnlyList<DataGridColumn> sourceColumns)
    {
        _transposeRows.Clear();
        foreach (var column in sourceColumns)
        {
            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            for (var i = 0; i < pageItems.Count; i++)
                values["C" + i] = ReadColumnDisplayText(pageItems[i], column);
            _transposeRows.Add(new TaktTransposeRow(ReadColumnHeader(column), values));
        }
    }

    /// <summary>
    /// 转置后数据列标题。
    /// </summary>
    /// <param name="item">
    /// 原行。
    /// </param>
    /// <param name="headerColumn">
    /// 用作列标题的第一内容列。
    /// </param>
    /// <param name="index">
    /// 当前页从 0 起的行号。
    /// </param>
    /// <returns>
    /// 第一内容列文本；空则回退为页内行号。
    /// </returns>
    private string ReadTransposeColumnHeader(object item, DataGridColumn? headerColumn, int index)
    {
        if (headerColumn is not null)
        {
            var text = ReadColumnDisplayText(item, headerColumn);
            if (!TaktStringHelper.IsNullOrWhiteSpace(text))
                return text;
        }

        return (index + 1).ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 按列头和当前页内容自动调整列宽。
    /// </summary>
    /// <remarks>
    /// 内容列写成像素宽度并铺满当前视口。列头或单元格超出列宽时显示省略号。
    /// 选择列、行号列、操作列保持固定宽度。用户拖动列宽后，视口尺寸变化时重新适配。
    /// </remarks>
    private void AutoFitColumnWidths()
    {
        if (dgInner is null || _fittingColumns)
            return;

        _fittingColumns = true;
        try
        {
            IReadOnlyList<object> items = _transposed
                ? _transposeRows.Cast<object>().ToList()
                : ReadOriginalPageItems();
            TaktDataGridColumnFit.Fit(dgInner, items, _declaredMinWidths);
            _lastFitWidth = dgInner.ActualWidth;
        }
        finally
        {
            _fittingColumns = false;
        }
    }

    /// <summary>
    /// 列显隐变更后按当前视口重新分配列宽并冻结左右列。
    /// </summary>
    /// <remarks>
    /// 可见内容列按当前表格宽度铺满视口。
    /// </remarks>
    internal void RefreshAfterColumnVisibility()
    {
        AutoFitColumnWidths();
        TaktDataGridFrozenPane.Apply(dgInner);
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
    private double MeasureHeaderNeed(DataGridColumn column)
    {
        var text = ResolveHeaderText(column);
        var textWidth = MeasureTextWidth(text, 14, Microsoft.UI.Text.FontWeights.SemiBold);
        var padding = column is TaktRowNumberColumn ? 8 : HeaderHorizontalPadding;
        var sort = column.CanUserSort ? SortGlyphWidth : 0;
        return Math.Ceiling(textWidth + padding + sort + ColumnGridLineWidth + AutoFitSlack);
    }

    /// <summary>
    /// 计算当前页单元格完整显示所需宽度。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <param name="items">
    /// 当前页行。
    /// </param>
    /// <returns>
    /// 含内边距和网格线的单元格宽度；没有可测文本时为 0。
    /// </returns>
    private double MeasureCellNeed(DataGridColumn column, IReadOnlyList<object> items)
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
    /// 当前语言列头；仍是翻译键时先翻译。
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
    /// 读取列标题文本。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 列标题；空则为“列”。
    /// </returns>
    private static string ReadColumnHeader(DataGridColumn column)
    {
        var header = column.Header?.ToString();
        return TaktStringHelper.IsNullOrWhiteSpace(header) ? TaktLocalizer.T("ui.text.column.label") : header;
    }

    /// <summary>
    /// 读取一行在指定列上的显示文本。
    /// </summary>
    /// <param name="item">
    /// 原行。
    /// </param>
    /// <param name="column">
    /// 原内容列。
    /// </param>
    /// <returns>
    /// 单元格文本。
    /// </returns>
    /// <remarks>
    /// 有绑定路径时读属性。路径为空时把整行交给转换器，供翻译语言列使用。
    /// </remarks>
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
    /// 转置后把当前数据列对应的原行写入 SelectedItem。
    /// </summary>
    private void ApplyTransposeSelection()
    {
        if (!_transposed || dgInner?.CurrentColumn?.Tag is not string tag)
            return;
        if (!tag.StartsWith(TransposeTagPrefix + "c", StringComparison.Ordinal))
            return;
        if (!int.TryParse(tag[(TransposeTagPrefix.Length + 1)..], NumberStyles.Integer, CultureInfo.InvariantCulture, out var index))
            return;

        var items = ReadOriginalPageItems();
        if (index < 0 || index >= items.Count)
            return;

        _syncingSelectedItem = true;
        try
        {
            SelectedItem = items[index];
        }
        finally
        {
            _syncingSelectedItem = false;
        }
    }
}
