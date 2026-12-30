// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktSelectorTabs.xaml.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：子菜单容器：选择器栏切换页签内容。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Collections.Specialized;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Markup;

namespace Takt.Serial.Controls;

/// <summary>
/// 子菜单页签容器。
/// </summary>
/// <remarks>
/// 顶部用选择器栏切换页签，下方是对应页签内容。
/// SelectedIndex 与 SelectedItem 的含义与原先的 TabView 一致。
/// </remarks>
[ContentProperty(Name = nameof(Tabs))]
public sealed partial class TaktSelectorTabs : UserControl
{
    /// <summary>
    /// 当前选中页签序号的依赖属性。
    /// </summary>
    public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register(
        nameof(SelectedIndex),
        typeof(int),
        typeof(TaktSelectorTabs),
        new PropertyMetadata(0, OnSelectedIndexChanged));

    private readonly Dictionary<TaktSelectorTab, SelectorBarItem> _items = [];
    private readonly Dictionary<TaktSelectorTab, Border> _pages = [];
    private bool _syncing;
    private bool _rebuilding;

    /// <summary>
    /// 页签选择变化。
    /// </summary>
    public event SelectionChangedEventHandler? SelectionChanged;

    /// <summary>
    /// 构造子菜单页签容器。
    /// </summary>
    public TaktSelectorTabs()
    {
        InitializeComponent();
        Tabs.CollectionChanged += OnTabsChanged;
        selTabs.SelectionChanged += OnSelectorSelectionChanged;
        Loaded += OnLoaded;
    }

    /// <summary>
    /// 页签集合。
    /// </summary>
    public ObservableCollection<TaktSelectorTab> Tabs { get; } = [];

    /// <summary>
    /// 当前选中页签序号。
    /// </summary>
    public int SelectedIndex
    {
        get => (int)GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>
    /// 当前选中页签。
    /// </summary>
    public TaktSelectorTab? SelectedItem
    {
        get => SelectedIndex >= 0 && SelectedIndex < Tabs.Count ? Tabs[SelectedIndex] : null;
        set
        {
            if (value is null)
                return;
            var index = Tabs.IndexOf(value);
            if (index >= 0)
                SelectedIndex = index;
        }
    }

    /// <summary>
    /// 选中序号变化时同步子菜单与内容。
    /// </summary>
    /// <param name="d">
    /// 页签容器。
    /// </param>
    /// <param name="e">
    /// 属性变化。
    /// </param>
    private static void OnSelectedIndexChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktSelectorTabs tabs)
            tabs.ApplySelection((int)e.OldValue, (int)e.NewValue);
    }

    /// <summary>
    /// 加载后补齐默认选中项。
    /// </summary>
    /// <param name="sender">
    /// 页签容器。
    /// </param>
    /// <param name="e">
    /// 加载事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
        => ApplySelection(-1, SelectedIndex);

    /// <summary>
    /// 页签集合变化时重建子菜单。
    /// </summary>
    /// <param name="sender">
    /// 页签集合。
    /// </param>
    /// <param name="e">
    /// 集合变化。
    /// </param>
    private void OnTabsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RebuildTabs();
    }

    /// <summary>
    /// 按页签集合重建选择器栏与内容区。
    /// </summary>
    private void RebuildTabs()
    {
        if (_rebuilding)
            return;

        _rebuilding = true;
        try
        {
            foreach (var tab in _items.Keys.ToList())
            {
                tab.VisibilityChanged -= OnTabVisibilityChanged;
                if (_pages.TryGetValue(tab, out var page))
                {
                    page.Child = null;
                    grdSelectorPages.Children.Remove(page);
                }
            }

            _items.Clear();
            _pages.Clear();
            selTabs.Items.Clear();
            foreach (var tab in Tabs)
            {
                var item = new SelectorBarItem();
                if (!string.IsNullOrWhiteSpace(tab.Name))
                    AutomationProperties.SetAutomationId(item, tab.Name);
                item.SetBinding(SelectorBarItem.TextProperty, new Binding
                {
                    Source = tab,
                    Path = new PropertyPath(nameof(TaktSelectorTab.Header)),
                    Mode = BindingMode.OneWay
                });
                item.SetBinding(ToolTipService.ToolTipProperty, new Binding
                {
                    Source = tab,
                    Path = new PropertyPath(nameof(TaktSelectorTab.Hint)),
                    Mode = BindingMode.OneWay
                });
                item.Visibility = tab.Visibility;
                tab.VisibilityChanged += OnTabVisibilityChanged;
                selTabs.Items.Add(item);
                _items[tab] = item;
                DetachFromParent(tab);
                var page = new Border { Child = tab };
                _pages[tab] = page;
                grdSelectorPages.Children.Add(page);
            }

            ApplySelection(-1, SelectedIndex);
        }
        finally
        {
            _rebuilding = false;
        }
    }

    /// <summary>
    /// 把页签从当前父节点拆下，避免再次挂到内容区时形成环。
    /// </summary>
    /// <param name="tab">
    /// 待拆下的页签。
    /// </param>
    /// <remarks>
    /// 父节点可能是面板、边框、内容控件或用户控件。
    /// </remarks>
    private static void DetachFromParent(TaktSelectorTab tab)
    {
        switch (tab.Parent)
        {
            case Panel panel:
                panel.Children.Remove(tab);
                break;
            case Border border when ReferenceEquals(border.Child, tab):
                border.Child = null;
                break;
            case ContentPresenter presenter when ReferenceEquals(presenter.Content, tab):
                presenter.Content = null;
                break;
            case ContentControl contentControl when ReferenceEquals(contentControl.Content, tab):
                contentControl.Content = null;
                break;
            case UserControl userControl when ReferenceEquals(userControl.Content, tab):
                userControl.Content = null;
                break;
        }
    }

    /// <summary>
    /// 页签可见性变化时同步选择器栏。
    /// </summary>
    /// <param name="sender">
    /// 页签。
    /// </param>
    /// <param name="visibility">
    /// 可见性变化。
    /// </param>
    private void OnTabVisibilityChanged(TaktSelectorTab sender, Visibility visibility)
    {
        if (_items.TryGetValue(sender, out var item))
            item.Visibility = visibility;
        if (visibility == Visibility.Collapsed && ReferenceEquals(SelectedItem, sender))
        {
            var next = Tabs.FirstOrDefault(tab => tab.Visibility == Visibility.Visible);
            if (next is not null)
                SelectedItem = next;
        }
    }

    /// <summary>
    /// SelectorBar 选择变化后同步页签序号。
    /// </summary>
    /// <param name="sender">
    /// 选择器栏。
    /// </param>
    /// <param name="args">
    /// 选择变更。
    /// </param>
    private void OnSelectorSelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
    {
        if (_syncing || sender.SelectedItem is not SelectorBarItem selected)
            return;
        foreach (var pair in _items)
        {
            if (!ReferenceEquals(pair.Value, selected))
                continue;
            SelectedIndex = Tabs.IndexOf(pair.Key);
            return;
        }
    }

    /// <summary>
    /// 显示当前页签并隐藏其余页签。
    /// </summary>
    /// <param name="oldIndex">
    /// 先前选中序号。
    /// </param>
    /// <param name="newIndex">
    /// 当前选中序号。
    /// </param>
    private void ApplySelection(int oldIndex, int newIndex)
    {
        if (Tabs.Count == 0)
            return;

        if (newIndex < 0 || newIndex >= Tabs.Count || Tabs[newIndex].Visibility != Visibility.Visible)
        {
            var fallback = Tabs.FirstOrDefault(tab => tab.Visibility == Visibility.Visible);
            if (fallback is null)
                return;
            var fallbackIndex = Tabs.IndexOf(fallback);
            if (fallbackIndex != newIndex)
            {
                SelectedIndex = fallbackIndex;
                return;
            }
        }

        _syncing = true;
        try
        {
            for (var i = 0; i < Tabs.Count; i++)
            {
                var tab = Tabs[i];
                if (_pages.TryGetValue(tab, out var page))
                    page.Visibility = i == newIndex ? Visibility.Visible : Visibility.Collapsed;
                if (_items.TryGetValue(tab, out var item))
                    item.IsSelected = i == newIndex;
            }
        }
        finally
        {
            _syncing = false;
        }

        if (oldIndex == newIndex)
            return;

        var removed = oldIndex >= 0 && oldIndex < Tabs.Count ? new List<object> { Tabs[oldIndex] } : new List<object>();
        var added = newIndex >= 0 && newIndex < Tabs.Count ? new List<object> { Tabs[newIndex] } : new List<object>();
        SelectionChanged?.Invoke(this, new SelectionChangedEventArgs(removed, added));
    }
}

/// <summary>
/// 子菜单中的一页。
/// </summary>
/// <remarks>
/// Header 对应选择器栏文本。
/// </remarks>
public sealed class TaktSelectorTab : ContentControl
{
    /// <summary>
    /// 页签标题的依赖属性。
    /// </summary>
    public static readonly DependencyProperty HeaderProperty = DependencyProperty.Register(
        nameof(Header),
        typeof(string),
        typeof(TaktSelectorTab),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// 页签可见性变化。
    /// </summary>
    public event Action<TaktSelectorTab, Visibility>? VisibilityChanged;

    /// <summary>
    /// 构造子菜单中的一页。
    /// </summary>
    public TaktSelectorTab()
    {
        DefaultStyleKey = typeof(ContentControl);
        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        HorizontalContentAlignment = HorizontalAlignment.Stretch;
        VerticalContentAlignment = VerticalAlignment.Stretch;
        RegisterPropertyChangedCallback(VisibilityProperty, (_, _) => VisibilityChanged?.Invoke(this, Visibility));
    }

    /// <summary>
    /// 页签提示的依赖属性。
    /// </summary>
    public static readonly DependencyProperty HintProperty = DependencyProperty.Register(
        nameof(Hint),
        typeof(string),
        typeof(TaktSelectorTab),
        new PropertyMetadata(string.Empty));

    /// <summary>
    /// 页签标题。
    /// </summary>
    public string Header
    {
        get => (string)GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// 页签提示。
    /// </summary>
    public string Hint
    {
        get => (string)GetValue(HintProperty);
        set => SetValue(HintProperty, value);
    }
}
