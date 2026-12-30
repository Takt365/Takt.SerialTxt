// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktMasterDetail.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用主子表组件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用主子表。上方主表，下方子表。
/// </summary>
/// <remarks>
/// Master、Detail 分别放入一张通用表格或树表。
/// 主表选中变化通过 MasterTable.SelectedItem 由页面同步到子表过滤。
/// </remarks>
public sealed partial class TaktMasterDetail : UserControl
{
    /// <summary>
    /// 主表内容。
    /// </summary>
    public static readonly DependencyProperty MasterProperty =
        DependencyProperty.Register(nameof(Master), typeof(object), typeof(TaktMasterDetail), new PropertyMetadata(null, OnPaneChanged));

    /// <summary>
    /// 子表内容。
    /// </summary>
    public static readonly DependencyProperty DetailProperty =
        DependencyProperty.Register(nameof(Detail), typeof(object), typeof(TaktMasterDetail), new PropertyMetadata(null, OnPaneChanged));

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktMasterDetail()
    {
        InitializeComponent();
        Loaded += OnLoaded;
    }

    /// <summary>
    /// 主表。
    /// </summary>
    public object? Master
    {
        get => GetValue(MasterProperty);
        set => SetValue(MasterProperty, value);
    }

    /// <summary>
    /// 子表。
    /// </summary>
    public object? Detail
    {
        get => GetValue(DetailProperty);
        set => SetValue(DetailProperty, value);
    }

    /// <summary>
    /// 主表控件。主表是通用表格时返回该表。
    /// </summary>
    public TaktDataTable? MasterTable => Master as TaktDataTable;

    /// <summary>
    /// 子表控件。子表是通用表格时返回该表。
    /// </summary>
    public TaktDataTable? DetailTable => Detail as TaktDataTable;

    /// <summary>
    /// 主表或子表变化后刷新显示。
    /// </summary>
    /// <param name="d">
    /// 主子表。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnPaneChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TaktMasterDetail host)
            host.ApplyPanes();
    }

    /// <summary>
    /// 载入后放入主表和子表。
    /// </summary>
    /// <param name="sender">
    /// 主子表。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
        => ApplyPanes();

    /// <summary>
    /// 把主表和子表放入对应区域。
    /// </summary>
    private void ApplyPanes()
    {
        if (cpMaster is not null)
            cpMaster.Content = Master;
        if (cpDetail is not null)
            cpDetail.Content = Detail;
    }
}
