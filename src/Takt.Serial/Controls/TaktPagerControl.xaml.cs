// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktPagerControl.xaml.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：分页控件，属性名与行为对齐 WinUI PagerControl。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Controls;

/// <summary>
/// 分页控件。
/// </summary>
/// <remarks>
/// Windows App SDK 未提供 PagerControl，本控件沿用其属性名：
/// NumberOfPages、SelectedPageIndex（从 0 起）、PrefixText、SuffixText。
/// 显示方式同 PagerControl 的 Auto：总页数小于 10 用下拉框，否则用数字框。
/// </remarks>
public sealed partial class TaktPagerControl : UserControl
{
    /// <summary>
    /// 下拉框与数字框的切换页数。
    /// </summary>
    /// <remarks>
    /// 总页数小于该值用下拉框，大于等于该值用数字框。
    /// </remarks>
    private const int ComboBoxPageLimit = 10;

    /// <summary>
    /// 总页数依赖属性。
    /// </summary>
    public static readonly DependencyProperty NumberOfPagesProperty = DependencyProperty.Register(
        nameof(NumberOfPages), typeof(int), typeof(TaktPagerControl),
        new PropertyMetadata(1, OnPagerPropertyChanged));

    /// <summary>
    /// 当前页依赖属性。
    /// </summary>
    public static readonly DependencyProperty SelectedPageIndexProperty = DependencyProperty.Register(
        nameof(SelectedPageIndex), typeof(int), typeof(TaktPagerControl),
        new PropertyMetadata(0, OnPagerPropertyChanged));

    /// <summary>
    /// 页码前缀依赖属性。
    /// </summary>
    public static readonly DependencyProperty PrefixTextProperty = DependencyProperty.Register(
        nameof(PrefixText), typeof(string), typeof(TaktPagerControl),
        new PropertyMetadata(string.Empty, OnPagerPropertyChanged));

    /// <summary>
    /// 页码后缀依赖属性。
    /// </summary>
    public static readonly DependencyProperty SuffixTextProperty = DependencyProperty.Register(
        nameof(SuffixText), typeof(string), typeof(TaktPagerControl),
        new PropertyMetadata(string.Empty, OnPagerPropertyChanged));

    /// <summary>
    /// 正在把属性值写回界面。
    /// </summary>
    /// <remarks>
    /// 写回期间下拉框与数字框的变更事件不再回写当前页。
    /// </remarks>
    private bool _syncing;

    /// <summary>
    /// 构造分页控件。
    /// </summary>
    public TaktPagerControl()
    {
        InitializeComponent();
        Refresh();
    }

    /// <summary>
    /// 总页数。
    /// </summary>
    /// <remarks>
    /// 小于 1 时按 1 处理。
    /// </remarks>
    public int NumberOfPages
    {
        get => (int)GetValue(NumberOfPagesProperty);
        set => SetValue(NumberOfPagesProperty, value);
    }

    /// <summary>
    /// 当前页。
    /// </summary>
    /// <remarks>
    /// 从 0 起，范围 0 到 NumberOfPages - 1。
    /// </remarks>
    public int SelectedPageIndex
    {
        get => (int)GetValue(SelectedPageIndexProperty);
        set => SetValue(SelectedPageIndexProperty, value);
    }

    /// <summary>
    /// 页码前缀文本。
    /// </summary>
    public string PrefixText
    {
        get => (string)GetValue(PrefixTextProperty);
        set => SetValue(PrefixTextProperty, value);
    }

    /// <summary>
    /// 页码后缀文本。
    /// </summary>
    public string SuffixText
    {
        get => (string)GetValue(SuffixTextProperty);
        set => SetValue(SuffixTextProperty, value);
    }

    /// <summary>
    /// 分页属性变更后刷新界面。
    /// </summary>
    /// <param name="d">
    /// 分页控件。
    /// </param>
    /// <param name="e">
    /// 变更参数。
    /// </param>
    private static void OnPagerPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        => ((TaktPagerControl)d).Refresh();

    /// <summary>
    /// 按总页数与当前页刷新按钮、页码与文字。
    /// </summary>
    /// <remarks>
    /// 当前页超出范围时先校正 SelectedPageIndex，校正后再次进入本方法。
    /// </remarks>
    private void Refresh()
    {
        if (cmbPage is null)
            return;

        var count = Math.Max(1, NumberOfPages);
        var index = Math.Clamp(SelectedPageIndex, 0, count - 1);
        if (index != SelectedPageIndex)
        {
            SelectedPageIndex = index;
            return;
        }

        var useComboBox = count < ComboBoxPageLimit;
        cmbPage.Visibility = useComboBox ? Visibility.Visible : Visibility.Collapsed;
        numPage.Visibility = useComboBox ? Visibility.Collapsed : Visibility.Visible;

        _syncing = true;
        try
        {
            if (useComboBox)
            {
                if (cmbPage.Items.Count != count)
                    cmbPage.ItemsSource = Enumerable.Range(1, count).ToList();
                cmbPage.SelectedIndex = index;
            }
            else
            {
                numPage.Maximum = count;
                numPage.Value = index + 1;
            }
        }
        finally
        {
            _syncing = false;
        }

        btnFirstPage.IsEnabled = index > 0;
        btnPrevPage.IsEnabled = index > 0;
        btnNextPage.IsEnabled = index < count - 1;
        btnLastPage.IsEnabled = index < count - 1;
        tbPrefix.Text = PrefixText ?? string.Empty;
        tbPrefix.Visibility = string.IsNullOrEmpty(tbPrefix.Text) ? Visibility.Collapsed : Visibility.Visible;
        tbSuffix.Text = SuffixText ?? string.Empty;
        tbSuffix.Visibility = string.IsNullOrEmpty(tbSuffix.Text) ? Visibility.Collapsed : Visibility.Visible;
    }

    /// <summary>
    /// 跳到首页。
    /// </summary>
    /// <param name="sender">
    /// 首页按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnFirstPageClick(object sender, RoutedEventArgs e)
        => SelectedPageIndex = 0;

    /// <summary>
    /// 上一页。
    /// </summary>
    /// <param name="sender">
    /// 上一页按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnPrevPageClick(object sender, RoutedEventArgs e)
        => SelectedPageIndex = Math.Max(0, SelectedPageIndex - 1);

    /// <summary>
    /// 下一页。
    /// </summary>
    /// <param name="sender">
    /// 下一页按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnNextPageClick(object sender, RoutedEventArgs e)
        => SelectedPageIndex = Math.Min(Math.Max(1, NumberOfPages) - 1, SelectedPageIndex + 1);

    /// <summary>
    /// 跳到末页。
    /// </summary>
    /// <param name="sender">
    /// 末页按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnLastPageClick(object sender, RoutedEventArgs e)
        => SelectedPageIndex = Math.Max(1, NumberOfPages) - 1;

    /// <summary>
    /// 下拉框选页后跳转。
    /// </summary>
    /// <param name="sender">
    /// 页码下拉框。
    /// </param>
    /// <param name="e">
    /// 选择参数。
    /// </param>
    private void OnPageComboSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_syncing || cmbPage.SelectedIndex < 0)
            return;
        SelectedPageIndex = cmbPage.SelectedIndex;
    }

    /// <summary>
    /// 数字框输入页码后跳转。
    /// </summary>
    /// <param name="sender">
    /// 页码数字框。
    /// </param>
    /// <param name="args">
    /// 数值变更参数。
    /// </param>
    /// <remarks>
    /// 空值或非数字恢复当前页；超出范围按 1 到总页数校正。
    /// </remarks>
    private void OnPageNumberValueChanged(NumberBox sender, NumberBoxValueChangedEventArgs args)
    {
        if (_syncing)
            return;
        if (double.IsNaN(args.NewValue))
        {
            Refresh();
            return;
        }

        var page = Math.Clamp((int)Math.Round(args.NewValue), 1, Math.Max(1, NumberOfPages));
        SelectedPageIndex = page - 1;
        if (page != (int)Math.Round(args.NewValue))
            Refresh();
    }
}
