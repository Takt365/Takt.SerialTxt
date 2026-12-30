// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktTreeTable.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用树表组件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Collections;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Reflection;
using System.Windows.Input;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Markup;
using Takt.Serial.Localization;
using Takt.Serial.Services;
using Takt.Models.Security;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用树表。按键与父键把平铺数据收成可展开层级。
/// </summary>
/// <remarks>
/// Columns 为内容属性，绑定路径仍指向业务行属性。
/// ItemsSource 或 PagedSource 可为普通列表或 ITaktPagedObjectSource，树表读取全量行。
/// 默认展开全部节点。关键字过滤后仍保留命中行的祖先，由页面过滤函数负责。
/// 行号以外的内容字段默认按视口显示 5 列，主键列默认隐藏，其余由用户选择显隐并持久化。
/// 展开列固定在左侧，操作列按当前视口固定在右侧，只有中间列横向滚动。
/// </remarks>
[ContentProperty(Name = nameof(Columns))]
public sealed partial class TaktTreeTable : UserControl, ITaktOperationHost
{
    /// <summary>
    /// 当前可见树行。
    /// </summary>
    private readonly ObservableCollection<object> _visible = [];

    /// <summary>
    /// 已展开节点键。
    /// </summary>
    private readonly HashSet<string> _expanded = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 已见过的父节点键，用于新节点默认展开。
    /// </summary>
    private readonly HashSet<string> _knownParents = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 节点层级。
    /// </summary>
    private readonly Dictionary<object, int> _levels = [];

    /// <summary>
    /// 有子节点的键。
    /// </summary>
    private readonly HashSet<string> _parents = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 展开列。
    /// </summary>
    private DataGridTemplateColumn? _expandColumn;

    /// <summary>
    /// 操作列。
    /// </summary>
    private TaktOperationColumn? _operationColumn;

    /// <summary>
    /// 正在同步选中行。
    /// </summary>
    private bool _syncingSelection;

    /// <summary>
    /// Loaded 之后才允许插入操作列。
    /// </summary>
    private bool _loaded;

    /// <summary>
    /// 是否已挂钩主题变更。
    /// </summary>
    /// <remarks>
    /// true 时 Loaded 不再重复订阅 ThemeChanged。
    /// </remarks>
    private bool _themeHooked;

    /// <summary>
    /// 页面声明的列最小宽度。
    /// </summary>
    private readonly Dictionary<DataGridColumn, double> _declaredMinWidths = [];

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
    /// 表格内部横向滚动条。
    /// </summary>
    private ScrollBar? _gridHorizontalBar;

    /// <summary>
    /// 关键字。
    /// </summary>
    public static readonly DependencyProperty KeywordProperty =
        DependencyProperty.Register(nameof(Keyword), typeof(string), typeof(TaktTreeTable), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 关键字占位文本。
    /// </summary>
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(TaktTreeTable), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 查询命令。
    /// </summary>
    public static readonly DependencyProperty QueryCommandProperty =
        DependencyProperty.Register(nameof(QueryCommand), typeof(ICommand), typeof(TaktTreeTable), new PropertyMetadata(null));

    /// <summary>
    /// 重置命令。
    /// </summary>
    public static readonly DependencyProperty ResetCommandProperty =
        DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand), typeof(TaktTreeTable), new PropertyMetadata(null));

    /// <summary>
    /// 刷新命令。
    /// </summary>
    public static readonly DependencyProperty RefreshCommandProperty =
        DependencyProperty.Register(nameof(RefreshCommand), typeof(ICommand), typeof(TaktTreeTable), new PropertyMetadata(null));

    /// <summary>
    /// 左侧工具栏。
    /// </summary>
    public static readonly DependencyProperty ToolbarContentProperty =
        DependencyProperty.Register(nameof(ToolbarContent), typeof(object), typeof(TaktTreeTable), new PropertyMetadata(null));

    /// <summary>
    /// 高级查询字段。
    /// </summary>
    public static readonly DependencyProperty QueryFieldsProperty =
        DependencyProperty.Register(nameof(QueryFields), typeof(object), typeof(TaktTreeTable), new PropertyMetadata(null));

    /// <summary>
    /// 数据源。
    /// </summary>
    public static readonly DependencyProperty ItemsSourceProperty =
        DependencyProperty.Register(nameof(ItemsSource), typeof(object), typeof(TaktTreeTable), new PropertyMetadata(null, OnSourceChanged));

    /// <summary>
    /// 分页数据源别名，与 ItemsSource 等价。
    /// </summary>
    public static readonly DependencyProperty PagedSourceProperty =
        DependencyProperty.Register(nameof(PagedSource), typeof(object), typeof(TaktTreeTable), new PropertyMetadata(null, OnSourceChanged));

    /// <summary>
    /// 选中行。
    /// </summary>
    public static readonly DependencyProperty SelectedItemProperty =
        DependencyProperty.Register(nameof(SelectedItem), typeof(object), typeof(TaktTreeTable), new PropertyMetadata(null, OnSelectedItemChanged));

    /// <summary>
    /// 已选行数。
    /// </summary>
    /// <remarks>
    /// 随表格多选回写，供页面把编辑、删除限定为恰好 1 行。
    /// </remarks>
    public static readonly DependencyProperty SelectedCountProperty =
        DependencyProperty.Register(nameof(SelectedCount), typeof(int), typeof(TaktTreeTable), new PropertyMetadata(0));

    /// <summary>
    /// 已选行。
    /// </summary>
    public static readonly DependencyProperty SelectedItemsProperty =
        DependencyProperty.Register(nameof(SelectedItems), typeof(IReadOnlyList<object>), typeof(TaktTreeTable), new PropertyMetadata(Array.Empty<object>()));

    /// <summary>
    /// 节点键属性名。
    /// </summary>
    public static readonly DependencyProperty KeyMemberProperty =
        DependencyProperty.Register(nameof(KeyMember), typeof(string), typeof(TaktTreeTable), new PropertyMetadata(string.Empty, OnTreeShapeChanged));

    /// <summary>
    /// 父键属性名。
    /// </summary>
    public static readonly DependencyProperty ParentKeyMemberProperty =
        DependencyProperty.Register(nameof(ParentKeyMember), typeof(string), typeof(TaktTreeTable), new PropertyMetadata(string.Empty, OnTreeShapeChanged));

    /// <summary>
    /// 是否显示编辑。
    /// </summary>
    public static readonly DependencyProperty ShowEditProperty =
        DependencyProperty.Register(nameof(ShowEdit), typeof(bool), typeof(TaktTreeTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 是否显示删除。
    /// </summary>
    public static readonly DependencyProperty ShowDeleteProperty =
        DependencyProperty.Register(nameof(ShowDelete), typeof(bool), typeof(TaktTreeTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 是否显示选用。
    /// </summary>
    public static readonly DependencyProperty ShowPickProperty =
        DependencyProperty.Register(nameof(ShowPick), typeof(bool), typeof(TaktTreeTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 是否显示明细。
    /// </summary>
    public static readonly DependencyProperty ShowViewProperty =
        DependencyProperty.Register(nameof(ShowView), typeof(bool), typeof(TaktTreeTable), new PropertyMetadata(false, OnOperationFlagChanged));

    /// <summary>
    /// 选用提示。
    /// </summary>
    public static readonly DependencyProperty PickTooltipProperty =
        DependencyProperty.Register(nameof(PickTooltip), typeof(string), typeof(TaktTreeTable), new PropertyMetadata("ui.text.select.hint"));

    /// <summary>
    /// 明细提示。
    /// </summary>
    public static readonly DependencyProperty ViewTooltipProperty =
        DependencyProperty.Register(nameof(ViewTooltip), typeof(string), typeof(TaktTreeTable), new PropertyMetadata("ui.text.details.hint"));

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktTreeTable()
    {
        InitializeComponent();
        dgInner.ItemsSource = _visible;
        dgInner.SelectionChanged += OnGridSelectionChanged;
        dgInner.LoadingRow += OnLoadingRow;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        SizeChanged += OnTreeSizeChanged;
        dgInner.LayoutUpdated += OnTreeLayoutUpdated;
        dgInner.CanUserResizeColumns = true;
        ucToolbar.TargetGrid = dgInner;
    }

    /// <summary>
    /// 内容列。
    /// </summary>
    public IList<DataGridColumn> Columns => dgInner.Columns;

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
    /// 左侧工具栏。
    /// </summary>
    public object? ToolbarContent
    {
        get => GetValue(ToolbarContentProperty);
        set => SetValue(ToolbarContentProperty, value);
    }

    /// <summary>
    /// 高级查询字段。
    /// </summary>
    public object? QueryFields
    {
        get => GetValue(QueryFieldsProperty);
        set => SetValue(QueryFieldsProperty, value);
    }

    /// <summary>
    /// 数据源。
    /// </summary>
    public object? ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>
    /// 分页数据源。未设置 ItemsSource 时使用。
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
    /// 只由表格选择回写。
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
    /// 节点键属性名。
    /// </summary>
    public string KeyMember
    {
        get => (string)GetValue(KeyMemberProperty);
        set => SetValue(KeyMemberProperty, value);
    }

    /// <summary>
    /// 父键属性名。
    /// </summary>
    public string ParentKeyMember
    {
        get => (string)GetValue(ParentKeyMemberProperty);
        set => SetValue(ParentKeyMemberProperty, value);
    }

    /// <summary>
    /// 是否显示编辑。
    /// </summary>
    public bool ShowEdit
    {
        get => (bool)GetValue(ShowEditProperty);
        set => SetValue(ShowEditProperty, value);
    }

    /// <summary>
    /// 是否显示删除。
    /// </summary>
    public bool ShowDelete
    {
        get => (bool)GetValue(ShowDeleteProperty);
        set => SetValue(ShowDeleteProperty, value);
    }

    /// <summary>
    /// 是否显示选用。
    /// </summary>
    public bool ShowPick
    {
        get => (bool)GetValue(ShowPickProperty);
        set => SetValue(ShowPickProperty, value);
    }

    /// <summary>
    /// 是否显示明细。
    /// </summary>
    public bool ShowView
    {
        get => (bool)GetValue(ShowViewProperty);
        set => SetValue(ShowViewProperty, value);
    }

    /// <summary>
    /// 选用提示。
    /// </summary>
    public string PickTooltip
    {
        get => (string)GetValue(PickTooltipProperty);
        set => SetValue(PickTooltipProperty, value);
    }

    /// <summary>
    /// 明细提示。
    /// </summary>
    public string ViewTooltip
    {
        get => (string)GetValue(ViewTooltipProperty);
        set => SetValue(ViewTooltipProperty, value);
    }

    /// <summary>
    /// 操作列编辑。
    /// </summary>
    public event RoutedEventHandler? OperationEdit;

    /// <summary>
    /// 操作列删除。
    /// </summary>
    public event RoutedEventHandler? OperationDelete;

    /// <summary>
    /// 操作列选用。
    /// </summary>
    public event RoutedEventHandler? OperationPick;

    /// <summary>
    /// 操作列明细。
    /// </summary>
    public event RoutedEventHandler? OperationView;

    /// <summary>
    /// 触发编辑。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    public void RaiseOperationEdit(object cell)
    {
        if (!CanUseSingleRowOperation())
            return;
        SelectRow(cell);
        OperationEdit?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发删除。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    public void RaiseOperationDelete(object cell)
    {
        if ((dgInner?.SelectedItems.Count ?? 0) <= 1)
            SelectRow(cell);
        OperationDelete?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发选用。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    public void RaiseOperationPick(object cell)
    {
        SelectRow(cell);
        OperationPick?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 触发明细。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    public void RaiseOperationView(object cell)
    {
        SelectRow(cell);
        OperationView?.Invoke(cell, new RoutedEventArgs());
    }

    /// <summary>
    /// 载入后生成树列并刷新。
    /// </summary>
    /// <param name="sender">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _loaded = true;
        EnsureExpandColumn();
        EnsureOperationColumn();
        BindSourceTag();
        Rebuild();
        ucToolbar.TargetGrid = dgInner;
        TaktGridColumnStore.Apply(dgInner);
        TaktUiLocalizer.Apply(this);
        ApplyColumnChrome();
        AutoFitColumnWidths();
        HookGridHorizontalBar();
        TaktDataGridFrozenPane.Apply(dgInner);
        HookTheme();
    }

    /// <summary>
    /// 树表尺寸变化后按视口重新分配列宽。
    /// </summary>
    /// <param name="sender">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 尺寸变更。
    /// </param>
    private void OnTreeSizeChanged(object sender, SizeChangedEventArgs e)
        => AutoFitColumnWidths();

    /// <summary>
    /// 树表布局后裁切列头溢出文本。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 布局事件。
    /// </param>
    private void OnTreeLayoutUpdated(object? sender, object e)
    {
        if (dgInner is not null
            && dgInner.ActualWidth > 0
            && Math.Abs(dgInner.ActualWidth - _lastFitWidth) >= 0.5
            && !_fittingColumns)
        {
            AutoFitColumnWidths();
        }

        if (!_fittingColumns)
            TaktDataGridColumnFit.ApplyHeaderChrome(dgInner);
        if (_gridHorizontalBar is null)
            HookGridHorizontalBar();
        TaktDataGridFrozenPane.Apply(dgInner);
    }

    /// <summary>
    /// 卸载时取消主题挂钩。
    /// </summary>
    /// <param name="sender">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        UnhookTheme();
        if (_gridHorizontalBar is not null)
        {
            _gridHorizontalBar.ValueChanged -= OnGridHorizontalBarValueChanged;
            _gridHorizontalBar = null;
        }
    }

    /// <summary>
    /// 找到内部横向滚动条并在滚动后重套冻结列。
    /// </summary>
    private void HookGridHorizontalBar()
    {
        if (dgInner is null)
            return;

        var bar = TaktDataGridFrozenPane.FindHorizontalBar(dgInner);
        if (bar is null || ReferenceEquals(bar, _gridHorizontalBar))
            return;

        if (_gridHorizontalBar is not null)
            _gridHorizontalBar.ValueChanged -= OnGridHorizontalBarValueChanged;

        _gridHorizontalBar = bar;
        _gridHorizontalBar.ValueChanged += OnGridHorizontalBarValueChanged;
    }

    /// <summary>
    /// 横向滚动后重套冻结列。
    /// </summary>
    /// <param name="sender">
    /// 横向滚动条。
    /// </param>
    /// <param name="e">
    /// 滚动值变更。
    /// </param>
    private void OnGridHorizontalBarValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        => TaktDataGridFrozenPane.Apply(dgInner);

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
    /// 控件实际主题变化后刷新表格行。
    /// </summary>
    /// <param name="sender">
    /// 树表。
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
    /// 数据源变化后重建树。
    /// </summary>
    /// <param name="d">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not TaktTreeTable table)
            return;
        table.DetachSource(e.OldValue);
        table.AttachSource(e.NewValue);
        table.BindSourceTag();
        table.Rebuild();
    }

    /// <summary>
    /// 树形字段变化后重建。
    /// </summary>
    /// <param name="d">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnTreeShapeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktTreeTable table)
            table.Rebuild();
    }

    /// <summary>
    /// 操作标志变化后调整操作列。
    /// </summary>
    /// <param name="d">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnOperationFlagChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktTreeTable table)
            table.EnsureOperationColumn();
    }

    /// <summary>
    /// 外部改选中行时同步表格。
    /// </summary>
    /// <param name="d">
    /// 树表。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktTreeTable table)
            table.ApplySelectedItem();
    }

    /// <summary>
    /// 集合变化后重建。
    /// </summary>
    /// <param name="sender">
    /// 数据源。
    /// </param>
    /// <param name="e">
    /// 集合变更。
    /// </param>
    private void OnSourceCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        => Rebuild();

    /// <summary>
    /// 分页源属性变化后重建。
    /// </summary>
    /// <param name="sender">
    /// 数据源。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private void OnSourcePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
        => Rebuild();

    /// <summary>
    /// 当前生效的数据源。
    /// </summary>
    /// <returns>
    /// ItemsSource 优先，否则 PagedSource。
    /// </returns>
    private object? CurrentSource => ItemsSource ?? PagedSource;

    /// <summary>
    /// 订阅数据源变化。
    /// </summary>
    /// <param name="source">
    /// 数据源。
    /// </param>
    private void AttachSource(object? source)
    {
        if (source is INotifyCollectionChanged notify)
            notify.CollectionChanged += OnSourceCollectionChanged;
        if (source is TaktPager pager)
            pager.PropertyChanged += OnSourcePropertyChanged;
        else if (source is ITaktPagedObjectSource && source is System.ComponentModel.INotifyPropertyChanged pagedNotify)
            pagedNotify.PropertyChanged += OnSourcePropertyChanged;
    }

    /// <summary>
    /// 取消订阅数据源变化。
    /// </summary>
    /// <param name="source">
    /// 数据源。
    /// </param>
    private void DetachSource(object? source)
    {
        if (source is INotifyCollectionChanged notify)
            notify.CollectionChanged -= OnSourceCollectionChanged;
        if (source is TaktPager pager)
            pager.PropertyChanged -= OnSourcePropertyChanged;
        else if (source is ITaktPagedObjectSource && source is System.ComponentModel.INotifyPropertyChanged pagedNotify)
            pagedNotify.PropertyChanged -= OnSourcePropertyChanged;
    }

    /// <summary>
    /// 把分页源挂到内部表格，供高级查询使用。
    /// </summary>
    private void BindSourceTag()
    {
        if (dgInner is not null)
            dgInner.Tag = CurrentSource;
    }

    /// <summary>
    /// 插入展开列。
    /// </summary>
    private void EnsureExpandColumn()
    {
        if (_expandColumn is not null)
            return;

        const string xaml =
            "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>" +
            "<Button Padding='0' MinWidth='24' MinHeight='24' Width='24' Height='24' Background='Transparent' BorderThickness='0'>" +
            "<FontIcon x:Name='ExpandIcon' FontSize='12' Glyph='&#xE70D;'/>" +
            "</Button>" +
            "</DataTemplate>";
        _expandColumn = new DataGridTemplateColumn
        {
            Header = string.Empty,
            Width = new DataGridLength(72),
            CanUserSort = false,
            CanUserReorder = false,
            CanUserResize = false,
            CellTemplate = (DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(xaml))
        };
        dgInner.Columns.Insert(0, _expandColumn);
    }

    /// <summary>
    /// 按操作标志插入操作列。
    /// </summary>
    /// <remarks>
    /// Loaded 之前不插入操作列，避免操作列排到业务列前面。
    /// </remarks>
    private void EnsureOperationColumn()
    {
        if (dgInner is null || !_loaded)
            return;

        var count = (ShowEdit ? 1 : 0) + (ShowDelete ? 1 : 0) + (ShowPick ? 1 : 0) + (ShowView ? 1 : 0);
        if (count == 0)
        {
            if (_operationColumn is not null)
            {
                dgInner.Columns.Remove(_operationColumn);
                _operationColumn = null;
            }

            return;
        }

        _operationColumn ??= new TaktOperationColumn();
        if (dgInner.Columns.Contains(_operationColumn))
            dgInner.Columns.Remove(_operationColumn);
        dgInner.Columns.Add(_operationColumn);
        _operationColumn.ApplyWidth(count);
    }

    /// <summary>
    /// 按当前数据源重建可见树行。
    /// </summary>
    private void Rebuild()
    {
        if (dgInner is null)
            return;

        var items = ReadItems();
        var keyMember = KeyMember;
        var parentMember = ParentKeyMember;
        var map = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        var children = new Dictionary<string, List<object>>(StringComparer.OrdinalIgnoreCase);
        var roots = new List<object>();
        _parents.Clear();
        _levels.Clear();

        foreach (var item in items)
        {
            var key = ReadText(item, keyMember);
            if (key.Length > 0 && !map.ContainsKey(key))
                map[key] = item;
        }

        foreach (var item in items)
        {
            var parent = ReadText(item, parentMember);
            if (parent.Length > 0 && parent != "1" && map.ContainsKey(parent) && !string.Equals(parent, ReadText(item, keyMember), StringComparison.OrdinalIgnoreCase))
            {
                if (!children.TryGetValue(parent, out var list))
                {
                    list = [];
                    children[parent] = list;
                }

                list.Add(item);
                _parents.Add(parent);
            }
            else
            {
                roots.Add(item);
            }
        }

        foreach (var key in _parents)
        {
            if (_knownParents.Add(key))
                _expanded.Add(key);
        }

        var selected = SelectedItem;
        _visible.Clear();
        var visited = new HashSet<object>();
        foreach (var root in roots)
            AppendVisible(root, 0, keyMember, children, visited);

        foreach (var item in items)
        {
            if (!visited.Contains(item))
                AppendVisible(item, 0, keyMember, children, visited);
        }

        if (selected is not null && _visible.Contains(selected))
            ApplySelectedItem();

        EnsureInheritedColumns();
        ApplyColumnChrome();
        AutoFitColumnWidths();
    }

    /// <summary>
    /// 按当前树表行类型补齐主键列，并按对应实体继承关系补齐基类列与审计列。
    /// </summary>
    /// <remarks>
    /// 数据源尚未给出行类型时不改列。
    /// </remarks>
    private void EnsureInheritedColumns()
    {
        if (dgInner is null)
            return;

        Type? rowType = null;
        if (_visible.Count > 0 && _visible[0] is not null)
            rowType = _visible[0].GetType();
        else
        {
            var items = ReadItems();
            if (items.Count > 0 && items[0] is not null)
                rowType = items[0].GetType();
        }

        TaktInheritedColumns.Ensure(dgInner, rowType);
    }

    /// <summary>
    /// 给内容列套用省略文本并允许伸缩。
    /// </summary>
    private void ApplyColumnChrome()
    {
        if (dgInner is null)
            return;

        foreach (var column in dgInner.Columns)
            TaktDataGridColumnFit.ApplyColumnChrome(column);
    }

    /// <summary>
    /// 列显隐变更后按当前视口重新分配列宽。
    /// </summary>
    /// <remarks>
    /// 可见内容列按当前树表宽度铺满视口。
    /// </remarks>
    internal void RefreshAfterColumnVisibility()
        => AutoFitColumnWidths();

    /// <summary>
    /// 按视口和当前可见行分配列宽。
    /// </summary>
    private void AutoFitColumnWidths()
    {
        if (dgInner is null || _fittingColumns)
            return;

        _fittingColumns = true;
        try
        {
            TaktDataGridColumnFit.Fit(dgInner, _visible.ToList(), _declaredMinWidths);
            _lastFitWidth = dgInner.ActualWidth;
        }
        finally
        {
            _fittingColumns = false;
        }
    }

    /// <summary>
    /// 把展开节点及其可见子孙写入列表。
    /// </summary>
    /// <param name="item">
    /// 当前节点。
    /// </param>
    /// <param name="level">
    /// 层级，根为 0。
    /// </param>
    /// <param name="keyMember">
    /// 键属性名。
    /// </param>
    /// <param name="children">
    /// 子节点表。
    /// </param>
    /// <param name="visited">
    /// 已写入节点，防止环。
    /// </param>
    private void AppendVisible(object item, int level, string keyMember, Dictionary<string, List<object>> children, HashSet<object> visited)
    {
        if (!visited.Add(item))
            return;

        _levels[item] = level;
        _visible.Add(item);
        var key = ReadText(item, keyMember);
        if (key.Length == 0 || !_expanded.Contains(key) || !children.TryGetValue(key, out var list))
            return;

        foreach (var child in list)
            AppendVisible(child, level + 1, keyMember, children, visited);
    }

    /// <summary>
    /// 读取全量业务行。
    /// </summary>
    /// <returns>
    /// 业务行。
    /// </returns>
    private List<object> ReadItems()
    {
        var source = CurrentSource;
        if (source is ITaktPagedObjectSource paged)
            return [.. paged.GetItems()];
        if (source is IEnumerable enumerable)
            return [.. enumerable.Cast<object>()];
        return [];
    }

    /// <summary>
    /// 读取文本属性。
    /// </summary>
    /// <param name="item">
    /// 业务行。
    /// </param>
    /// <param name="member">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 文本；空则返回空串。
    /// </returns>
    private static string ReadText(object item, string member)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(member))
            return string.Empty;
        var value = item.GetType().GetProperty(member, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase)?.GetValue(item);
        return value?.ToString()?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// 行加载后设置展开按钮。
    /// </summary>
    /// <param name="sender">
    /// 表格。
    /// </param>
    /// <param name="e">
    /// 行参数。
    /// </param>
    private void OnLoadingRow(object? sender, DataGridRowEventArgs e)
    {
        TaktDataGridTheme.ApplyRow(dgInner, e.Row);
        TaktDataGridColumnFit.ApplyRowOverflow(e.Row);
        PrepareExpandCell(e.Row);
        TaktUiLocalizer.Apply(e.Row);
    }

    /// <summary>
    /// 按层级和展开状态刷新展开单元格。
    /// </summary>
    /// <param name="row">
    /// 当前行。
    /// </param>
    private void PrepareExpandCell(DataGridRow row)
    {
        DispatcherQueue.TryEnqueue(() =>
        {
            if (row.DataContext is null)
                return;
            var button = FindExpandButton(row);
            if (button is null)
                return;

            var level = _levels.TryGetValue(row.DataContext, out var found) ? found : 0;
            button.Margin = new Thickness(level * 16, 0, 0, 0);
            button.Tag = row.DataContext;
            button.Click -= OnExpandClick;
            button.Click += OnExpandClick;
            var key = ReadText(row.DataContext, KeyMember);
            var hasChildren = key.Length > 0 && _parents.Contains(key);
            button.Visibility = hasChildren ? Visibility.Visible : Visibility.Collapsed;
            if (button.Content is FontIcon icon)
                icon.Glyph = _expanded.Contains(key) ? "\uE70D" : "\uE76C";
        });
    }

    /// <summary>
    /// 查找行内展开按钮。
    /// </summary>
    /// <param name="row">
    /// 当前行。
    /// </param>
    /// <returns>
    /// 展开按钮。
    /// </returns>
    private static Button? FindExpandButton(DependencyObject row)
        => TaktVisualTree.Find<Button>(
            row,
            node => node is Button button && button.Content is FontIcon ? button : null);

    /// <summary>
    /// 展开或折叠节点。
    /// </summary>
    /// <param name="sender">
    /// 展开按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnExpandClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button { Tag: { } item })
            return;
        var key = ReadText(item, KeyMember);
        if (key.Length == 0)
            return;
        if (!_expanded.Add(key))
            _expanded.Remove(key);
        Rebuild();
    }

    /// <summary>
    /// 表格选中变化后回写 SelectedItem。
    /// </summary>
    /// <param name="sender">
    /// 表格。
    /// </param>
    /// <param name="e">
    /// 选中变更。
    /// </param>
    private void OnGridSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var count = dgInner.SelectedItems.Count;
        TaktBoundCount.Push(this, SelectedCountProperty, count);
        TaktBoundCount.PushItems(this, SelectedItemsProperty, CopySelectedItems());
        RefreshOperationCells();
        TaktDataGridFrozenPane.Apply(dgInner);
        if (_syncingSelection)
            return;
        SelectedItem = dgInner.SelectedItem;
    }

    /// <summary>
    /// 把 SelectedItem 同步到表格。
    /// </summary>
    private void ApplySelectedItem()
    {
        if (dgInner is null)
            return;
        _syncingSelection = true;
        try
        {
            dgInner.SelectedItem = SelectedItem;
        }
        finally
        {
            _syncingSelection = false;
        }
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
    /// 多选时禁止操作列编辑。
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
    /// 刷新可见行操作列按钮的可用状态。
    /// </summary>
    private void RefreshOperationCells()
    {
        if (dgInner is null)
            return;
        TaktVisualTree.Walk(this, current =>
        {
            if (current is TaktOperationCell cell)
                cell.RefreshChrome();
            return true;
        });
    }

    /// <summary>
    /// 选中操作单元格所在行。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格。
    /// </param>
    private void SelectRow(object cell)
    {
        if (cell is FrameworkElement { DataContext: { } item })
            SelectedItem = item;
    }
}
