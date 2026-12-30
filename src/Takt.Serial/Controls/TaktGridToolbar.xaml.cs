// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktGridToolbar.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：通用表格工具栏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Windows.Input;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用表格工具栏。左侧放页面操作，右侧固定转置、高级查询、列显隐、刷新。
/// </summary>
/// <remarks>
/// 右侧按钮只显示图标。
/// 转置默认隐藏。需要转置的页面把 ShowTranspose 设为 true。
/// 转置 Feature，高级查询 Brand，列显隐 Accent，刷新 Info。
/// 提示文本分别为转置、高级查询、列显隐设置、刷新。
/// </remarks>
public sealed partial class TaktGridToolbar : UserControl
{
    /// <summary>
    /// 左侧页面按钮。
    /// </summary>
    public static readonly DependencyProperty ToolbarContentProperty =
        DependencyProperty.Register(nameof(ToolbarContent), typeof(object), typeof(TaktGridToolbar), new PropertyMetadata(null));

    /// <summary>
    /// 刷新命令。
    /// </summary>
    public static readonly DependencyProperty RefreshCommandProperty =
        DependencyProperty.Register(nameof(RefreshCommand), typeof(ICommand), typeof(TaktGridToolbar), new PropertyMetadata(null, OnRefreshCommandChanged));

    /// <summary>
    /// 目标表格。
    /// </summary>
    public static readonly DependencyProperty TargetGridProperty =
        DependencyProperty.Register(nameof(TargetGrid), typeof(DataGrid), typeof(TaktGridToolbar), new PropertyMetadata(null));

    /// <summary>
    /// 是否显示转置按钮。
    /// </summary>
    public static readonly DependencyProperty ShowTransposeProperty =
        DependencyProperty.Register(nameof(ShowTranspose), typeof(bool), typeof(TaktGridToolbar), new PropertyMetadata(false, OnShowTransposeChanged));

    /// <summary>
    /// 转置命令。
    /// </summary>
    public static readonly DependencyProperty TransposeCommandProperty =
        DependencyProperty.Register(nameof(TransposeCommand), typeof(ICommand), typeof(TaktGridToolbar), new PropertyMetadata(null));

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktGridToolbar()
    {
        InitializeComponent();
        TaktWaitOverlay.Attach(btnRefresh, () => RefreshCommand, "ui.text.querying.status");
    }

    /// <summary>
    /// 左侧页面按钮。
    /// </summary>
    public object? ToolbarContent
    {
        get => GetValue(ToolbarContentProperty);
        set => SetValue(ToolbarContentProperty, value);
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
    /// 目标表格。未设置时从可视树查找。
    /// </summary>
    public DataGrid? TargetGrid
    {
        get => (DataGrid?)GetValue(TargetGridProperty);
        set => SetValue(TargetGridProperty, value);
    }

    /// <summary>
    /// 是否显示转置按钮。
    /// </summary>
    public bool ShowTranspose
    {
        get => (bool)GetValue(ShowTransposeProperty);
        set => SetValue(ShowTransposeProperty, value);
    }

    /// <summary>
    /// 转置命令。
    /// </summary>
    public ICommand? TransposeCommand
    {
        get => (ICommand?)GetValue(TransposeCommandProperty);
        set => SetValue(TransposeCommandProperty, value);
    }

    /// <summary>
    /// 显示或隐藏转置按钮。
    /// </summary>
    /// <param name="d">
    /// 工具栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnShowTransposeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktGridToolbar toolbar)
            toolbar.btnTranspose.Visibility = toolbar.ShowTranspose ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 刷新命令到位后保持刷新按钮可点。
    /// </summary>
    /// <param name="d">
    /// 工具栏。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnRefreshCommandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktGridToolbar toolbar)
            TaktWaitOverlay.NotifyCanExecuteChanged(toolbar.btnRefresh);
    }

    /// <summary>
    /// 执行表格转置。
    /// </summary>
    /// <param name="sender">
    /// 转置按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnTransposeClick(object sender, RoutedEventArgs e)
    {
        if (TransposeCommand?.CanExecute(null) == true)
            TransposeCommand.Execute(null);
    }

    /// <summary>
    /// 打开高级查询。
    /// </summary>
    /// <param name="sender">
    /// 高级查询按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnAdvancedQueryClick(object sender, RoutedEventArgs e)
        => await TaktGridToolbarHelper.ShowAdvancedQueryAsync(sender, TargetGrid);

    /// <summary>
    /// 打开列显隐设置。
    /// </summary>
    /// <param name="sender">
    /// 列显隐按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnColumnVisibilityClick(object sender, RoutedEventArgs e)
        => TaktGridToolbarHelper.ShowColumnVisibility(sender, TargetGrid);
}
