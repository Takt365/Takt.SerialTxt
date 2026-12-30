// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktQueryBar.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：通用查询栏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Windows.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用查询栏。默认显示关键字输入框、查询、重置；页面可替换字段或按钮。
/// </summary>
/// <remarks>
/// 默认关键字框不显示「关键字」标签，提示文本为请输入关键字（xxx）查询。
/// QueryFields 有值时隐藏默认关键字框。QueryActions 有值时隐藏默认查询与重置。
/// </remarks>
public sealed partial class TaktQueryBar : UserControl
{
    /// <summary>
    /// 查询标签。
    /// </summary>
    /// <remarks>
    /// 界面不再显示该标签。默认值为关键字；页面改为设变号、目录时，用于生成提示文本中的 xxx。
    /// </remarks>
    public static readonly DependencyProperty QueryLabelProperty =
        DependencyProperty.Register(nameof(QueryLabel), typeof(string), typeof(TaktQueryBar), new PropertyMetadata("ui.text.keywords.message", OnHintChanged));

    /// <summary>
    /// 关键字。
    /// </summary>
    /// <remarks>
    /// 绑定到默认关键字输入框。
    /// </remarks>
    public static readonly DependencyProperty KeywordProperty =
        DependencyProperty.Register(nameof(Keyword), typeof(string), typeof(TaktQueryBar), new PropertyMetadata(string.Empty));

    /// <summary>
    /// 关键字字段说明。
    /// </summary>
    /// <remarks>
    /// 写入提示文本括号内，例如品号 / 品名 / 属性。
    /// </remarks>
    public static readonly DependencyProperty PlaceholderTextProperty =
        DependencyProperty.Register(nameof(PlaceholderText), typeof(string), typeof(TaktQueryBar), new PropertyMetadata(string.Empty, OnHintChanged));

    /// <summary>
    /// 查询命令。
    /// </summary>
    /// <remarks>
    /// 绑定到查询按钮。
    /// </remarks>
    public static readonly DependencyProperty QueryCommandProperty =
        DependencyProperty.Register(nameof(QueryCommand), typeof(ICommand), typeof(TaktQueryBar), new PropertyMetadata(null, OnQueryCommandChanged));

    /// <summary>
    /// 重置命令。
    /// </summary>
    /// <remarks>
    /// 绑定到重置按钮。
    /// </remarks>
    public static readonly DependencyProperty ResetCommandProperty =
        DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand), typeof(TaktQueryBar), new PropertyMetadata(null, OnResetCommandChanged));

    /// <summary>
    /// 自定义查询字段。
    /// </summary>
    /// <remarks>
    /// 有值时隐藏默认关键字框。
    /// </remarks>
    public static readonly DependencyProperty QueryFieldsProperty =
        DependencyProperty.Register(nameof(QueryFields), typeof(object), typeof(TaktQueryBar), new PropertyMetadata(null, OnQueryFieldsChanged));

    /// <summary>
    /// 自定义查询按钮。
    /// </summary>
    /// <remarks>
    /// 有值时隐藏默认查询与重置。
    /// </remarks>
    public static readonly DependencyProperty QueryActionsProperty =
        DependencyProperty.Register(nameof(QueryActions), typeof(object), typeof(TaktQueryBar), new PropertyMetadata(null, OnQueryActionsChanged));

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <remarks>
    /// 载入后写入关键字提示文本。
    /// </remarks>
    public TaktQueryBar()
    {
        InitializeComponent();
        TaktWaitOverlay.Attach(btnQuery, () => QueryCommand, "ui.text.querying.status");
        TaktWaitOverlay.Attach(btnReset, () => ResetCommand, "ui.text.querying.status");
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        TaktLocalizer.Changed += OnCultureChanged;
    }

    /// <summary>
    /// 载入后写入关键字提示文本。
    /// </summary>
    /// <param name="sender">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        TaktLocalizer.Changed -= OnCultureChanged;
        TaktLocalizer.Changed += OnCultureChanged;
        ApplyPlaceholder();
        AttachCustomActions(cpActions);
    }

    /// <summary>
    /// 自定义查询按钮也先显示加载遮罩。
    /// </summary>
    /// <param name="node">
    /// 自定义查询区域。
    /// </param>
    /// <remarks>
    /// 浏览按钮只打开选择窗口，不显示加载遮罩。
    /// </remarks>
    private void AttachCustomActions(DependencyObject node)
    {
        TaktVisualTree.Walk(node, current =>
        {
            if (current is not Button button)
                return true;
            if (button.Name.Contains("Browse", StringComparison.OrdinalIgnoreCase))
                return true;
            var original = button.Command;
            if (original is not null)
                TaktWaitOverlay.Attach(button, () => original, "ui.text.querying.status");
            return true;
        });
    }

    /// <summary>
    /// 卸载时取消语言切换订阅。
    /// </summary>
    /// <param name="sender">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
        => TaktLocalizer.Changed -= OnCultureChanged;

    /// <summary>
    /// 语言切换后重写关键字提示文本。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCultureChanged(object? sender, EventArgs e)
    {
        if (DispatcherQueue is null || DispatcherQueue.HasThreadAccess)
        {
            ApplyPlaceholder();
            return;
        }

        DispatcherQueue.TryEnqueue(ApplyPlaceholder);
    }

    /// <summary>
    /// 查询标签。
    /// </summary>
    /// <remarks>
    /// 界面不再显示该标签。默认值为关键字；页面改为设变号、目录时，用于生成提示文本中的 xxx。
    /// </remarks>
    public string QueryLabel
    {
        get => (string)GetValue(QueryLabelProperty);
        set => SetValue(QueryLabelProperty, value);
    }

    /// <summary>
    /// 关键字。
    /// </summary>
    /// <remarks>
    /// 绑定到默认关键字输入框。
    /// </remarks>
    public string Keyword
    {
        get => (string)GetValue(KeywordProperty);
        set => SetValue(KeywordProperty, value);
    }

    /// <summary>
    /// 关键字字段说明。
    /// </summary>
    /// <remarks>
    /// 写入提示文本括号内，例如品号 / 品名 / 属性。
    /// </remarks>
    public string PlaceholderText
    {
        get => (string)GetValue(PlaceholderTextProperty);
        set => SetValue(PlaceholderTextProperty, value);
    }

    /// <summary>
    /// 查询命令。
    /// </summary>
    /// <remarks>
    /// 绑定到查询按钮。
    /// </remarks>
    public ICommand? QueryCommand
    {
        get => (ICommand?)GetValue(QueryCommandProperty);
        set => SetValue(QueryCommandProperty, value);
    }

    /// <summary>
    /// 重置命令。
    /// </summary>
    /// <remarks>
    /// 绑定到重置按钮。
    /// </remarks>
    public ICommand? ResetCommand
    {
        get => (ICommand?)GetValue(ResetCommandProperty);
        set => SetValue(ResetCommandProperty, value);
    }

    /// <summary>
    /// 自定义查询字段。
    /// </summary>
    /// <remarks>
    /// 有值时隐藏默认关键字框。
    /// </remarks>
    public object? QueryFields
    {
        get => GetValue(QueryFieldsProperty);
        set => SetValue(QueryFieldsProperty, value);
    }

    /// <summary>
    /// 自定义查询按钮。
    /// </summary>
    /// <remarks>
    /// 有值时隐藏默认查询与重置。
    /// </remarks>
    public object? QueryActions
    {
        get => GetValue(QueryActionsProperty);
        set => SetValue(QueryActionsProperty, value);
    }

    /// <summary>
    /// 标签或占位变更后刷新关键字提示文本。
    /// </summary>
    /// <param name="d">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnHintChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktQueryBar bar)
            bar.ApplyPlaceholder();
    }

    /// <summary>
    /// 按占位文本或查询标签生成请输入关键字（xxx）查询。
    /// </summary>
    /// <remarks>
    /// txtKeyword 尚未生成时直接返回。
    /// </remarks>
    private void ApplyPlaceholder()
    {
        if (txtKeyword is null)
            return;
        txtKeyword.PlaceholderText = BuildPlaceholder();
    }

    /// <summary>
    /// 生成关键字框提示文本。
    /// </summary>
    /// <returns>
    /// 有字段说明时为请输入关键字（xxx）查询，否则为请输入关键字查询。
    /// </returns>
    /// <remarks>
    /// 优先使用 PlaceholderText。为空且 QueryLabel 不是默认「关键字」时，使用 QueryLabel。
    /// </remarks>
    private string BuildPlaceholder()
    {
        var hint = PlaceholderText?.Trim() ?? string.Empty;
        if (hint.Length == 0)
        {
            var label = QueryLabel?.Trim() ?? string.Empty;
            if (label.Length > 0 && !string.Equals(label, "ui.text.keywords.message", StringComparison.Ordinal))
                hint = label;
        }

        return hint.Length == 0
            ? TaktLocalizer.T("ui.text.pleaseenterkeywordquery.message")
            : TaktLocalizer.T("ui.text.pleaseenterthekeyword.message") + TaktLocalizer.T(hint) + TaktLocalizer.T("ui.text.query.fragment");
    }

    /// <summary>
    /// 查询字段变更后切换默认关键字框。
    /// </summary>
    /// <param name="d">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnQueryFieldsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktQueryBar bar)
            bar.ApplyFieldVisibility();
    }

    /// <summary>
    /// 查询命令到位后刷新查询按钮可执行状态。
    /// </summary>
    /// <param name="d">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnQueryCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktQueryBar bar)
            TaktWaitOverlay.NotifyCanExecuteChanged(bar.btnQuery);
    }

    /// <summary>
    /// 重置命令到位后刷新重置按钮可执行状态。
    /// </summary>
    /// <param name="d">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnResetCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktQueryBar bar)
            TaktWaitOverlay.NotifyCanExecuteChanged(bar.btnReset);
    }

    /// <summary>
    /// 查询按钮变更后切换默认查询与重置。
    /// </summary>
    /// <param name="d">
    /// 查询栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnQueryActionsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktQueryBar bar)
            bar.ApplyActionVisibility();
    }

    /// <summary>
    /// 按 QueryFields 显示默认或自定义字段。
    /// </summary>
    /// <remarks>
    /// QueryFields 为 null 时显示默认关键字框。
    /// </remarks>
    private void ApplyFieldVisibility()
    {
        var custom = QueryFields is not null;
        grdDefaultFields.Visibility = custom ? Visibility.Collapsed : Visibility.Visible;
        cpFields.Visibility = custom ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 按 QueryActions 显示默认或自定义按钮。
    /// </summary>
    /// <remarks>
    /// QueryActions 为 null 时显示默认查询与重置。
    /// </remarks>
    private void ApplyActionVisibility()
    {
        var custom = QueryActions is not null;
        pnlDefaultActions.Visibility = custom ? Visibility.Collapsed : Visibility.Visible;
        cpActions.Visibility = custom ? Visibility.Visible : Visibility.Collapsed;
        if (custom)
            DispatcherQueue?.TryEnqueue(() => AttachCustomActions(cpActions));
    }
}
