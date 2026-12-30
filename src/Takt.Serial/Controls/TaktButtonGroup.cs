// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktButtonGroup.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用按钮组。子按钮紧挨排列，首尾圆角，中间直角。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用按钮组。
/// </summary>
/// <remarks>
/// 横向排列子按钮。Spacing 固定为 0。相邻按钮左边距 -1，重叠 1 像素边框。
/// 仅一个按钮时四角圆角 4。多个按钮时：首按钮圆角 4,0,0,4，中间圆角 0，末按钮圆角 0,4,4,0。
/// </remarks>
public sealed class TaktButtonGroup : StackPanel
{
    /// <summary>
    /// 组内圆角半径。
    /// </summary>
    /// <remarks>
    /// 与现有图标按钮 CornerRadius=4 一致。
    /// </remarks>
    private const double GroupCornerRadius = 4;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktButtonGroup()
    {
        Orientation = Orientation.Horizontal;
        Spacing = 0;
        Loaded += OnLoaded;
        SizeChanged += OnSizeChanged;
    }

    /// <summary>
    /// 载入后套用按钮组外形。
    /// </summary>
    /// <param name="sender">
    /// 按钮组。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
        => ApplyGroupChrome();

    /// <summary>
    /// 尺寸变化后保持按钮组外形。
    /// </summary>
    /// <param name="sender">
    /// 按钮组。
    /// </param>
    /// <param name="e">
    /// 尺寸变化。
    /// </param>
    private void OnSizeChanged(object sender, SizeChangedEventArgs e)
        => ApplyGroupChrome();

    /// <summary>
    /// 按子按钮位置设置圆角和重叠边框。
    /// </summary>
    private void ApplyGroupChrome()
    {
        var buttons = new List<Button>();
        foreach (var child in Children)
        {
            if (child is Button button)
                buttons.Add(button);
        }

        for (var i = 0; i < buttons.Count; i++)
        {
            var button = buttons[i];
            var first = i == 0;
            var last = i == buttons.Count - 1;
            var radius = buttons.Count == 1
                ? new CornerRadius(GroupCornerRadius)
                : first
                    ? new CornerRadius(GroupCornerRadius, 0, 0, GroupCornerRadius)
                    : last
                        ? new CornerRadius(0, GroupCornerRadius, GroupCornerRadius, 0)
                        : new CornerRadius(0);
            var margin = first ? new Thickness(0) : new Thickness(-1, 0, 0, 0);
            if (button.CornerRadius != radius)
                button.CornerRadius = radius;
            if (button.Margin != margin)
                button.Margin = margin;
        }
    }
}
