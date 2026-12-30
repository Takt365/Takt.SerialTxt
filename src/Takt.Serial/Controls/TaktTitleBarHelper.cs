// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktTitleBarHelper.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗体页眉标题栏高度、系统按钮留白与可点击区域。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.UI.Input;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Graphics;

namespace Takt.Serial.Controls;

/// <summary>
/// 主窗体页眉标题栏。
/// </summary>
/// <remarks>
/// PreferredHeightOption 使用 Tall，页眉高度 48。
/// RightInset 为系统最小化、最大化、关闭按钮占用宽度，单位是物理像素。
/// Passthrough 矩形让语言、主题、退出按钮在拖动区内仍可点击。
/// 窗体关闭后读取 Content 或 AppWindow 会抛出 COMException，同步方法直接返回。
/// </remarks>
public static class TaktTitleBarHelper
{
    /// <summary>
    /// 各窗体上次写入的 Passthrough 矩形。
    /// </summary>
    /// <remarks>
    /// 矩形未变化时不再 SetRegionRects，避免 AppWindow.Changed 反复进入页眉同步。
    /// </remarks>
    private static readonly ConditionalWeakTable<Window, RectInt32[]> LastPassthroughRects = [];

    /// <summary>
    /// 页眉内容左右留白。
    /// </summary>
    /// <remarks>
    /// 左侧 16，与主区域边距一致。右侧按系统按钮宽度计算，最小 16。
    /// </remarks>
    public const double HeaderSidePadding = 16;

    /// <summary>
    /// 将系统标题按钮改为与页眉同高。
    /// </summary>
    /// <param name="window">
    /// 主窗体。
    /// </param>
    public static void ApplyTallCaption(Window window)
    {
        try
        {
            window.AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
        }
        catch (COMException)
        {
        }
    }

    /// <summary>
    /// 按系统按钮宽度刷新标题栏右侧留白。
    /// </summary>
    /// <param name="window">
    /// 主窗体。
    /// </param>
    /// <param name="titleBar">
    /// 最上方标题栏，标题靠左，系统最小化、最大化、关闭靠右。
    /// </param>
    /// <remarks>
    /// RightInset 为系统按钮占用宽度，单位是物理像素。
    /// 留白未变化时不改 Padding，避免 SizeChanged 再次进入同步。
    /// </remarks>
    public static void SyncTitleBar(Window window, Grid titleBar)
    {
        try
        {
            var scale = titleBar.XamlRoot?.RasterizationScale ?? 1d;
            var rightInset = window.AppWindow.TitleBar.RightInset / scale;
            var padding = new Thickness(HeaderSidePadding, 0, Math.Max(HeaderSidePadding, rightInset), 0);
            if (titleBar.Padding != padding)
                titleBar.Padding = padding;
        }
        catch (COMException)
        {
        }
    }

    /// <summary>
    /// 刷新主窗体页眉留白，并同步可点击区域。
    /// </summary>
    /// <param name="window">
    /// 主窗体。
    /// </param>
    /// <param name="header">
    /// 主窗体页眉，语言、主题、退出按钮组靠右。
    /// </param>
    /// <param name="interactive">
    /// 页眉中需要接收点击的控件。
    /// </param>
    public static void SyncHeader(Window window, Grid header, params FrameworkElement[] interactive)
    {
        var padding = new Thickness(HeaderSidePadding, 0, HeaderSidePadding, 0);
        if (header.Padding != padding)
            header.Padding = padding;
        SyncPassthrough(window, interactive);
    }

    /// <summary>
    /// 把页眉按钮标成非拖动可点击区域。
    /// </summary>
    /// <param name="window">
    /// 主窗体。
    /// </param>
    /// <param name="interactive">
    /// 页眉中需要接收点击的控件。
    /// </param>
    public static void SyncPassthrough(Window window, params FrameworkElement[] interactive)
    {
        try
        {
            if (window.Content is not FrameworkElement root || root.XamlRoot is null)
                return;

            var scale = root.XamlRoot.RasterizationScale;
            var rects = new List<RectInt32>();
            foreach (var element in interactive)
            {
                if (element.Visibility != Visibility.Visible || element.ActualWidth <= 0 || element.ActualHeight <= 0)
                    continue;

                var bounds = element.TransformToVisual(null)
                    .TransformBounds(new Windows.Foundation.Rect(0, 0, element.ActualWidth, element.ActualHeight));
                rects.Add(new RectInt32(
                    (int)Math.Round(bounds.X * scale),
                    (int)Math.Round(bounds.Y * scale),
                    (int)Math.Round(bounds.Width * scale),
                    (int)Math.Round(bounds.Height * scale)));
            }

            var next = rects.ToArray();
            if (LastPassthroughRects.TryGetValue(window, out var previous) && SameRects(previous, next))
                return;

            var source = InputNonClientPointerSource.GetForWindowId(window.AppWindow.Id);
            source.SetRegionRects(NonClientRegionKind.Passthrough, next);
            LastPassthroughRects.Remove(window);
            LastPassthroughRects.Add(window, next);
        }
        catch (COMException)
        {
        }
    }

    /// <summary>
    /// 判断两组可点击矩形是否相同。
    /// </summary>
    /// <param name="left">
    /// 上次写入的矩形。
    /// </param>
    /// <param name="right">
    /// 本次计算出的矩形。
    /// </param>
    /// <returns>
    /// 数量与坐标均相同时为 true。
    /// </returns>
    private static bool SameRects(RectInt32[] left, RectInt32[] right)
    {
        if (left.Length != right.Length)
            return false;
        for (var i = 0; i < left.Length; i++)
        {
            if (left[i].X != right[i].X
                || left[i].Y != right[i].Y
                || left[i].Width != right[i].Width
                || left[i].Height != right[i].Height)
                return false;
        }

        return true;
    }
}
