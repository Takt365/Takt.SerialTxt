// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Localization
// 文件名称：TaktUiLocalizer.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按种子翻译刷新窗口与控件文案。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Models.Helpers;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Takt.Serial.Composition;
using Takt.Serial.Controls;
using Takt.Serial.Services;
using Takt.Serial.Views;

namespace Takt.Serial.Localization;

/// <summary>
/// 界面种子文案刷新。
/// </summary>
/// <remarks>
/// XAML 文案由 TaktDynamicResource 随语言字典刷新。
/// Binding 写入的状态、提示、只读日志同样按种子翻译。
/// 输入框提示文本始终按当前语言回写。
/// 不改写可编辑输入框内容和表格单元格业务数据。
/// 翻译管理表的翻译键、翻译值和各语言列按库中原文显示。
/// </remarks>
public static class TaktUiLocalizer
{
    /// <summary>
    /// 正文原文附加属性。
    /// </summary>
    private static readonly DependencyProperty TextSourceProperty =
        RegisterSource("TextSource");

    /// <summary>
    /// 内容原文附加属性。
    /// </summary>
    private static readonly DependencyProperty ContentSourceProperty =
        RegisterSource("ContentSource");

    /// <summary>
    /// 标题原文附加属性。
    /// </summary>
    private static readonly DependencyProperty HeaderSourceProperty =
        RegisterSource("HeaderSource");

    /// <summary>
    /// 占位原文附加属性。
    /// </summary>
    private static readonly DependencyProperty PlaceholderSourceProperty =
        RegisterSource("PlaceholderSource");

    /// <summary>
    /// 提示原文附加属性。
    /// </summary>
    private static readonly DependencyProperty ToolTipSourceProperty =
        RegisterSource("ToolTipSource");

    /// <summary>
    /// 标签原文附加属性。
    /// </summary>
    private static readonly DependencyProperty LabelSourceProperty =
        RegisterSource("LabelSource");

    /// <summary>
    /// 已挂钩窗口。
    /// </summary>
    private static readonly HashSet<Window> Attached = [];

    /// <summary>
    /// 各窗口的语言切换回调，关闭后必须退订。
    /// </summary>
    private static readonly Dictionary<Window, EventHandler> ChangedHandlers = [];

    /// <summary>
    /// 正文监视附加属性。
    /// </summary>
    private static readonly DependencyProperty WatchingTextProperty =
        RegisterSource("WatchingText");

    /// <summary>
    /// 提示监视附加属性。
    /// </summary>
    private static readonly DependencyProperty WatchingToolTipProperty =
        RegisterSource("WatchingToolTip");

    /// <summary>
    /// 占位监视附加属性。
    /// </summary>
    private static readonly DependencyProperty WatchingPlaceholderProperty =
        RegisterSource("WatchingPlaceholder");

    /// <summary>
    /// 延迟加载监视附加属性。
    /// </summary>
    private static readonly DependencyProperty WatchingLoadedProperty =
        RegisterSource("WatchingLoaded");

    /// <summary>
    /// 正在回写译文，避免属性变更回调重入。
    /// </summary>
    private static bool _updating;

    /// <summary>
    /// 窗口标题原文。
    /// </summary>
    private static readonly Dictionary<Window, string> WindowTitles = [];

    /// <summary>
    /// 注册原文附加属性。
    /// </summary>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 附加属性。
    /// </returns>
    private static DependencyProperty RegisterSource(string name)
        => DependencyProperty.RegisterAttached(
            name,
            typeof(string),
            typeof(TaktUiLocalizer),
            new PropertyMetadata(null));

    /// <summary>
    /// 绑定窗口：加载后与语言切换时刷新文案。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    public static void Attach(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (!Attached.Add(window))
        {
            Apply(window);
            return;
        }

        EventHandler handler = (_, _) => ApplyOnUi(window);
        ChangedHandlers[window] = handler;
        TaktLocalizer.Changed += handler;
        window.Closed += OnWindowClosed;
        if (window.Content is FrameworkElement root)
        {
            if (root.IsLoaded)
                Apply(window);
            root.Loaded += (_, _) => Apply(window);
        }
        else
        {
            Apply(window);
        }
    }

    /// <summary>
    /// 窗口关闭后停止语言刷新，避免已关闭登录窗打断主窗切换。
    /// </summary>
    /// <param name="sender">
    /// 已关闭窗口。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private static void OnWindowClosed(object sender, WindowEventArgs args)
    {
        if (sender is Window window)
            Detach(window);
    }

    /// <summary>
    /// 退订窗口语言刷新。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    private static void Detach(Window window)
    {
        if (ChangedHandlers.Remove(window, out var handler))
            TaktLocalizer.Changed -= handler;
        Attached.Remove(window);
        WindowTitles.Remove(window);
        try
        {
            window.Closed -= OnWindowClosed;
        }
        catch (Exception ex)
        {
            Serilog.Log.Debug(ex, "退订已关闭窗口失败");
        }
    }

    /// <summary>
    /// 刷新指定根节点下的界面文案。
    /// </summary>
    /// <param name="root">
    /// 根元素。
    /// </param>
    public static void Apply(DependencyObject root)
    {
        ArgumentNullException.ThrowIfNull(root);
        try
        {
            Walk(root);
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "刷新控件文案失败");
        }
    }

    /// <summary>
    /// 刷新窗口标题与内容。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    public static void Apply(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (!Attached.Contains(window))
            return;

        try
        {
            ApplyWindowTitle(window);
            if (window.Content is DependencyObject content)
                Walk(content);
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "刷新窗口文案失败");
        }
    }

    /// <summary>
    /// 在 UI 线程刷新窗口。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    private static void ApplyOnUi(Window window)
    {
        try
        {
            var dispatcher = window.DispatcherQueue;
            if (dispatcher is null || dispatcher.HasThreadAccess)
            {
                Apply(window);
                return;
            }

            dispatcher.TryEnqueue(() => Apply(window));
        }
        catch (Exception ex)
        {
            Serilog.Log.Debug(ex, "已关闭窗口跳过语言刷新");
        }
    }

    /// <summary>
    /// 翻译窗口标题，保留产品名后缀。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    private static void ApplyWindowTitle(Window window)
    {
        if (!WindowTitles.TryGetValue(window, out var source) || TaktStringHelper.IsNullOrEmpty(source))
            source = window.Title;
        if (TaktStringHelper.IsNullOrEmpty(source))
            return;
        WindowTitles[window] = source;
        window.Title = TranslateTitle(source);
    }

    /// <summary>
    /// 翻译带产品名后缀的标题。
    /// </summary>
    /// <param name="source">
    /// 原文标题。
    /// </param>
    /// <returns>
    /// 当前语言标题。
    /// </returns>
    private static string TranslateTitle(string source)
    {
        const string sep = " — ";
        var index = source.IndexOf(sep, StringComparison.Ordinal);
        return index < 0
            ? TaktLocalizer.T(source)
            : TaktLocalizer.T(source[..index]) + sep + TaktLocalizer.T(TaktBrand.ProductName);
    }

    /// <summary>
    /// 遍历逻辑树并翻译界面文案。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <remarks>
    /// 对话框显示前可视树尚未生成，必须走逻辑子节点，避免首帧仍是简体原文。
    /// </remarks>
    private static void Walk(DependencyObject node)
    {
        TaktVisualTree.WalkContent(node, current =>
        {
            if (current is DataGrid grid)
                TranslateGridHeaders(grid);

            TranslateNode(current);
            return true;
        });
    }

    /// <summary>
    /// 翻译表格列标题。
    /// </summary>
    /// <param name="grid">
    /// 表格。
    /// </param>
    private static void TranslateGridHeaders(DataGrid grid)
    {
        foreach (var column in grid.Columns)
        {
            if (TaktCultureDictionary.IsDataGridHeaderBound(column))
                continue;
            if (column.Header is not string header || TaktStringHelper.IsNullOrWhiteSpace(header))
                continue;
            var source = GetSource(column, HeaderSourceProperty) ?? header;
            SetSource(column, HeaderSourceProperty, source);
            column.Header = TaktLocalizer.T(source);
        }
    }

    /// <summary>
    /// 读取表格列表头原文键。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 表头原文；没有则为空串。
    /// </returns>
    /// <remarks>
    /// 优先返回已保存的翻译键。语言切换后仍用原文键识别列。
    /// </remarks>
    public static string ReadHeaderKey(DataGridColumn column)
    {
        if (column.Header is not string header || TaktStringHelper.IsNullOrWhiteSpace(header))
            return string.Empty;

        return GetSource(column, HeaderSourceProperty) ?? header;
    }

    /// <summary>
    /// 翻译单个节点上的界面属性。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    private static void TranslateNode(DependencyObject node)
    {
        if (IsAboutChrome(node))
            return;

        if (node is TextBlock textBlock
            && !IsInsideInputChrome(textBlock)
            && !IsInsidePagerBar(textBlock)
            && !IsInsideTranslationManageData(textBlock)
            && !HasDynamicResource(textBlock, TextBlock.TextProperty))
        {
            if (!IsInsideSystemInfo(textBlock) || ShouldTranslateSystemInfo(textBlock.Text))
            {
                WatchText(textBlock);
                if (!IsInsideDataRow(textBlock) || ShouldTranslateDataRow(textBlock.Text))
                    TranslateStored(textBlock, TextSourceProperty, textBlock.Text, value => textBlock.Text = value);
            }
        }

        if (node is TextBox textBox)
        {
            WatchPlaceholder(textBox, TextBox.PlaceholderTextProperty, () => textBox.PlaceholderText, value => SetTextBoxPlaceholder(textBox, value));
            if (!TaktStringHelper.IsNullOrEmpty(textBox.PlaceholderText))
                textBox.PlaceholderText = TranslateStored(textBox, PlaceholderSourceProperty, textBox.PlaceholderText, value => SetTextBoxPlaceholder(textBox, value));
            if (textBox.IsReadOnly && !TaktStringHelper.IsNullOrEmpty(textBox.Text))
                textBox.Text = TranslateStored(textBox, TextSourceProperty, textBox.Text, value => textBox.Text = value);
            if (textBox.Header is string header && !HasDynamicResource(textBox, TextBox.HeaderProperty))
                textBox.Header = TranslateStored(textBox, HeaderSourceProperty, header, value => textBox.Header = value);
        }

        if (node is PasswordBox passwordBox)
        {
            WatchPlaceholder(passwordBox, PasswordBox.PlaceholderTextProperty, () => passwordBox.PlaceholderText, value => passwordBox.PlaceholderText = value);
            if (!TaktStringHelper.IsNullOrEmpty(passwordBox.PlaceholderText))
                passwordBox.PlaceholderText = TranslateStored(passwordBox, PlaceholderSourceProperty, passwordBox.PlaceholderText, value => passwordBox.PlaceholderText = value);
        }

        if (node is ComboBox comboBox)
        {
            WatchPlaceholder(comboBox, ComboBox.PlaceholderTextProperty, () => comboBox.PlaceholderText, value => comboBox.PlaceholderText = value);
            if (!TaktStringHelper.IsNullOrEmpty(comboBox.PlaceholderText))
                comboBox.PlaceholderText = TranslateStored(comboBox, PlaceholderSourceProperty, comboBox.PlaceholderText, value => comboBox.PlaceholderText = value);
        }

        if (node is CalendarDatePicker datePicker)
        {
            datePicker.DateFormat = TaktCultureFormat.WinUiDateFormat;
            WatchPlaceholder(datePicker, CalendarDatePicker.PlaceholderTextProperty, () => datePicker.PlaceholderText, value => datePicker.PlaceholderText = value);
            if (!TaktStringHelper.IsNullOrEmpty(datePicker.PlaceholderText))
                datePicker.PlaceholderText = TranslateStored(datePicker, PlaceholderSourceProperty, datePicker.PlaceholderText, value => datePicker.PlaceholderText = value);
        }

        if (node is TimePicker timePicker)
            timePicker.ClockIdentifier = TaktCultureFormat.IsTwelveHourClock ? "12HourClock" : "24HourClock";

        if (node is RadioButtons radioButtons && radioButtons.Header is string radioHeader)
            radioButtons.Header = TranslateStored(radioButtons, HeaderSourceProperty, radioHeader, value => radioButtons.Header = value);

        if (node is ItemsControl itemsControl)
            TranslateStringItems(itemsControl);

        if (node is UserControl userControl)
            WatchLoaded(userControl);

        if (node is ContentControl contentControl && contentControl.Content is string content && !HasDynamicResource(contentControl, ContentControl.ContentProperty))
            contentControl.Content = TranslateStored(contentControl, ContentSourceProperty, content, value => contentControl.Content = value);

        if (node is MenuFlyoutItem menuItem && !TaktStringHelper.IsNullOrEmpty(menuItem.Text) && !HasDynamicResource(menuItem, MenuFlyoutItem.TextProperty))
            menuItem.Text = TranslateStored(menuItem, TextSourceProperty, menuItem.Text, value => menuItem.Text = value);

        if (node is AppBarButton appBar && !TaktStringHelper.IsNullOrEmpty(appBar.Label) && !HasDynamicResource(appBar, AppBarButton.LabelProperty))
            appBar.Label = TranslateStored(appBar, LabelSourceProperty, appBar.Label, value => appBar.Label = value);

        if (node is NavigationViewItem navItem && navItem.Content is string navText && !HasDynamicResource(navItem, NavigationViewItem.ContentProperty))
            navItem.Content = TranslateStored(navItem, ContentSourceProperty, navText, value => navItem.Content = value);

        if (node is TitleBar titleBar && !TaktStringHelper.IsNullOrEmpty(titleBar.Title))
        {
            var source = GetSource(titleBar, HeaderSourceProperty) ?? titleBar.Title;
            if (!string.Equals(titleBar.Title, source, StringComparison.Ordinal)
                && !string.Equals(titleBar.Title, TranslateTitle(source), StringComparison.Ordinal))
                source = titleBar.Title;
            SetSource(titleBar, HeaderSourceProperty, source);
            titleBar.Title = TranslateTitle(source);
        }

        if (node is FrameworkElement element)
        {
            if (ToolTipService.GetToolTip(element) is string tip && !HasDynamicResource(element, ToolTipService.ToolTipProperty))
            {
                if (!IsInsideTranslationManageData(element)
                    && (!IsInsideSystemInfo(element) || ShouldTranslateSystemInfo(tip)))
                {
                    WatchToolTip(element);
                    var translated = TranslateStored(element, ToolTipSourceProperty, tip, value => ToolTipService.SetToolTip(element, value));
                    ToolTipService.SetToolTip(element, translated);
                }
            }

            if (element is TabViewItem tab && tab.Header is string tabHeader && !HasDynamicResource(tab, TabViewItem.HeaderProperty))
                tab.Header = TranslateStored(tab, HeaderSourceProperty, tabHeader, value => tab.Header = value);
        }
    }

    /// <summary>
    /// 关于菜单与登录关于按钮由窗口按产品名自行刷新。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 属于关于入口时为 true。
    /// </returns>
    /// <remarks>
    /// NavigationViewItem.Tag=HelpAbout；登录按钮 x:Name=AboutHostButton。
    /// </remarks>
    private static bool IsAboutChrome(DependencyObject node)
    {
        if (node is not FrameworkElement element)
            return false;
        if (string.Equals(element.Tag as string, TaktGuideHelper.TagAbout, StringComparison.Ordinal))
            return true;
        return string.Equals(element.Name, "AboutNavItem", StringComparison.Ordinal)
            || string.Equals(element.Name, "AboutHostButton", StringComparison.Ordinal);
    }

    /// <summary>
    /// 判断属性是否由 DynamicResource 提供。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="property">
    /// 依赖属性。
    /// </param>
    /// <returns>
    /// 已由资源标记提供时为 true。
    /// </returns>
    /// <remarks>
    /// Binding / x:Bind 的本地值不是字符串，但不能因此跳过翻译。
    /// </remarks>
    private static bool HasDynamicResource(DependencyObject target, DependencyProperty property)
        => TaktCultureDictionary.IsBound(target, property);

    /// <summary>
    /// 监视 TextBlock 正文，Binding 再次写入中文时立即翻译。
    /// </summary>
    /// <param name="textBlock">
    /// 文本块。
    /// </param>
    private static void WatchText(TextBlock textBlock)
    {
        if (textBlock.GetValue(WatchingTextProperty) is string)
            return;

        textBlock.SetValue(WatchingTextProperty, "1");
        textBlock.RegisterPropertyChangedCallback(TextBlock.TextProperty, OnWatchedTextChanged);
    }

    /// <summary>
    /// 监视提示文本，Binding 再次写入中文时立即翻译。
    /// </summary>
    /// <param name="element">
    /// 带提示的元素。
    /// </param>
    private static void WatchToolTip(FrameworkElement element)
    {
        if (element.GetValue(WatchingToolTipProperty) is string)
            return;

        element.SetValue(WatchingToolTipProperty, "1");
        element.RegisterPropertyChangedCallback(ToolTipService.ToolTipProperty, OnWatchedToolTipChanged);
    }

    /// <summary>
    /// Binding 更新正文后重新翻译。
    /// </summary>
    /// <param name="sender">
    /// 文本块。
    /// </param>
    /// <param name="dp">
    /// 变更属性。
    /// </param>
    private static void OnWatchedTextChanged(DependencyObject sender, DependencyProperty dp)
    {
        if (_updating || sender is not TextBlock textBlock)
            return;
        if (HasDynamicResource(textBlock, TextBlock.TextProperty))
            return;
        if (IsInsidePagerBar(textBlock))
            return;
        if (IsInsideTranslationManageData(textBlock))
            return;
        if (IsInsideSystemInfo(textBlock) && !ShouldTranslateSystemInfo(textBlock.Text))
            return;
        if (IsInsideDataRow(textBlock) && !ShouldTranslateDataRow(textBlock.Text))
            return;

        _updating = true;
        try
        {
            TranslateStored(textBlock, TextSourceProperty, textBlock.Text, value => textBlock.Text = value);
        }
        finally
        {
            _updating = false;
        }
    }

    /// <summary>
    /// Binding 更新提示后重新翻译。
    /// </summary>
    /// <param name="sender">
    /// 带提示的元素。
    /// </param>
    /// <param name="dp">
    /// 变更属性。
    /// </param>
    private static void OnWatchedToolTipChanged(DependencyObject sender, DependencyProperty dp)
    {
        if (_updating || sender is not FrameworkElement element)
            return;
        if (HasDynamicResource(element, ToolTipService.ToolTipProperty))
            return;
        if (ToolTipService.GetToolTip(element) is not string tip)
            return;
        if (IsInsideTranslationManageData(element))
            return;
        if (IsInsideSystemInfo(element) && !ShouldTranslateSystemInfo(tip))
            return;

        _updating = true;
        try
        {
            var translated = TranslateStored(element, ToolTipSourceProperty, tip, value => ToolTipService.SetToolTip(element, value));
            ToolTipService.SetToolTip(element, translated);
        }
        finally
        {
            _updating = false;
        }
    }

    /// <summary>
    /// 监视输入框提示文本，代码再次写入时立即翻译。
    /// </summary>
    /// <param name="target">
    /// 带 PlaceholderText 的控件。
    /// </param>
    /// <param name="property">
    /// PlaceholderText 依赖属性。
    /// </param>
    /// <param name="read">
    /// 读取当前提示文本。
    /// </param>
    /// <param name="assign">
    /// 写回提示文本。
    /// </param>
    private static void WatchPlaceholder(DependencyObject target, DependencyProperty property, Func<string> read, Action<string> assign)
    {
        if (target.GetValue(WatchingPlaceholderProperty) is string)
            return;

        target.SetValue(WatchingPlaceholderProperty, "1");
        target.RegisterPropertyChangedCallback(property, (_, _) =>
        {
            if (_updating)
                return;

            var current = read();
            if (TaktStringHelper.IsNullOrEmpty(current))
                return;

            _updating = true;
            try
            {
                assign(TranslateStored(target, PlaceholderSourceProperty, current, assign));
            }
            finally
            {
                _updating = false;
            }
        });
    }

    /// <summary>
    /// 回写 TextBox 提示文本，并强制模板刷新显示。
    /// </summary>
    /// <param name="textBox">
    /// 目标输入框。
    /// </param>
    /// <param name="value">
    /// 当前语言提示文本。
    /// </param>
    private static void SetTextBoxPlaceholder(TextBox textBox, string value)
    {
        if (string.Equals(textBox.PlaceholderText, value, StringComparison.Ordinal))
            return;
        textBox.PlaceholderText = string.Empty;
        textBox.PlaceholderText = value;
    }

    /// <summary>
    /// 翻译列表里的字符串项。
    /// </summary>
    /// <param name="itemsControl">
    /// 列表控件。
    /// </param>
    /// <remarks>
    /// RadioButtons 等控件的选项是字符串键，逻辑树遍历不到生成后的子按钮。
    /// </remarks>
    private static void TranslateStringItems(ItemsControl itemsControl)
    {
        for (var i = 0; i < itemsControl.Items.Count; i++)
        {
            if (itemsControl.Items[i] is not string itemText || TaktStringHelper.IsNullOrWhiteSpace(itemText))
                continue;
            if (!itemText.Contains("ui.text.", StringComparison.Ordinal) && !TaktLocalizer.IsKnown(itemText))
                continue;

            var translated = TaktLocalizer.T(itemText);
            if (!string.Equals(itemText, translated, StringComparison.Ordinal))
                itemsControl.Items[i] = translated;
        }
    }

    /// <summary>
    /// 控件加载后再刷一遍文案。
    /// </summary>
    /// <param name="element">
    /// 目标控件。
    /// </param>
    /// <remarks>
    /// 对话框打开前可视树尚未生成，加载完成后才能译到 RadioButtons 子项。
    /// </remarks>
    private static void WatchLoaded(FrameworkElement element)
    {
        if (element.GetValue(WatchingLoadedProperty) is string)
            return;

        element.SetValue(WatchingLoadedProperty, "1");
        if (element.IsLoaded)
            return;

        element.Loaded += OnWatchedLoaded;
    }

    /// <summary>
    /// 延迟加载完成后翻译当前控件。
    /// </summary>
    /// <param name="sender">
    /// 已加载控件。
    /// </param>
    /// <param name="args">
    /// 路由事件。
    /// </param>
    private static void OnWatchedLoaded(object sender, RoutedEventArgs args)
    {
        if (sender is not FrameworkElement element)
            return;

        element.Loaded -= OnWatchedLoaded;
        Apply(element);
    }

    /// <summary>
    /// 判断节点是否位于输入框模板内部。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 位于 TextBox、PasswordBox、ComboBox 或 CalendarDatePicker 内部时为 true。
    /// </returns>
    /// <remarks>
    /// 模板内提示 TextBlock 必须继续跟随 PlaceholderText，不能改成本地固定值。
    /// </remarks>
    private static bool IsInsideInputChrome(DependencyObject node)
    {
        var current = VisualTreeHelper.GetParent(node);
        while (current is not null)
        {
            if (current is TextBox or PasswordBox or ComboBox or CalendarDatePicker)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    /// <summary>
    /// 判断节点是否位于分页栏内部。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 位于 TaktPagerBar 内部时为 true。
    /// </returns>
    /// <remarks>
    /// 分页栏总数、每页条数已经由 TaktPager 按当前语言生成。再回写 Text 会拆掉 Binding，总数停在首次的共 0 条。
    /// </remarks>
    private static bool IsInsidePagerBar(DependencyObject node)
    {
        var current = VisualTreeHelper.GetParent(node);
        while (current is not null)
        {
            if (current is TaktPagerBar)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    /// <summary>
    /// 判断节点是否位于数据行内。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 在数据行内时为 true。
    /// </returns>
    private static bool IsInsideDataRow(DependencyObject node)
    {
        var current = VisualTreeHelper.GetParent(node);
        while (current is not null)
        {
            if (current is DataGridRow)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    /// <summary>
    /// 判断节点是否位于翻译管理表的数据行内。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 位于翻译管理表数据行内时为 true。
    /// </returns>
    /// <remarks>
    /// 翻译键、翻译值和各语言列必须按库中原文显示，不能随当前界面语言改写。
    /// </remarks>
    private static bool IsInsideTranslationManageData(DependencyObject node)
    {
        if (!IsInsideDataRow(node))
            return false;

        var current = VisualTreeHelper.GetParent(node);
        while (current is not null)
        {
            if (current is TaktTranslationManageView)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    /// <summary>
    /// 判断节点是否位于系统信息页。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <returns>
    /// 位于 TaktSystemInfoView 内部时为 true。
    /// </returns>
    /// <remarks>
    /// 系统信息页的采集值按原文显示，不随界面语言改写。
    /// </remarks>
    private static bool IsInsideSystemInfo(DependencyObject node)
    {
        var current = VisualTreeHelper.GetParent(node);
        while (current is not null)
        {
            if (current is TaktSystemInfoView)
                return true;
            current = VisualTreeHelper.GetParent(current);
        }

        return false;
    }

    /// <summary>
    /// 判断系统信息页文案是否仍须翻译。
    /// </summary>
    /// <param name="text">
    /// 当前文案。
    /// </param>
    /// <returns>
    /// 含翻译键时为 true。
    /// </returns>
    /// <remarks>
    /// 打印机状态等字段写入的是翻译键，仍按当前语言展开。采集到的主机、设备原文保持原样。
    /// </remarks>
    private static bool ShouldTranslateSystemInfo(string? text)
        => !TaktStringHelper.IsNullOrEmpty(text) && text.Contains("ui.text.", StringComparison.Ordinal);

    /// <summary>
    /// 判断数据行单元格是否应按种子翻译。
    /// </summary>
    /// <param name="text">
    /// 单元格当前文案。
    /// </param>
    /// <returns>
    /// 精确命中种子，或文案中含翻译键时为 true。
    /// </returns>
    /// <remarks>
    /// 执行日志会把翻译键与路径、异常拼在一起。业务数据不含 ui.text.，保持原样。
    /// </remarks>
    private static bool ShouldTranslateDataRow(string? text)
        => TaktLocalizer.IsKnown(text)
            || (!TaktStringHelper.IsNullOrEmpty(text) && text.Contains("ui.text.", StringComparison.Ordinal));

    /// <summary>
    /// 按首次原文翻译当前值。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="property">
    /// 保存原文的附加属性。
    /// </param>
    /// <param name="current">
    /// 当前显示值。
    /// </param>
    /// <param name="assign">
    /// 写回显示值。
    /// </param>
    /// <returns>
    /// 翻译后的文案。
    /// </returns>
    private static string TranslateStored(DependencyObject target, DependencyProperty property, string current, Action<string> assign)
    {
        if (TaktStringHelper.IsNullOrEmpty(current))
            return current;

        var source = GetSource(target, property);
        if (source is null || (!string.Equals(current, source, StringComparison.Ordinal) && !string.Equals(current, TaktLocalizer.T(source), StringComparison.Ordinal)))
            source = current;

        SetSource(target, property, source);
        var translated = TaktLocalizer.T(source);
        if (!string.Equals(current, translated, StringComparison.Ordinal))
            assign(translated);
        return translated;
    }

    /// <summary>
    /// 读取已保存原文。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="property">
    /// 附加属性。
    /// </param>
    /// <returns>
    /// 原文；没有则为 null。
    /// </returns>
    private static string? GetSource(DependencyObject target, DependencyProperty property)
        => target.GetValue(property) as string;

    /// <summary>
    /// 保存原文。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="property">
    /// 附加属性。
    /// </param>
    /// <param name="source">
    /// 原文。
    /// </param>
    private static void SetSource(DependencyObject target, DependencyProperty property, string source)
        => target.SetValue(property, source);
}
