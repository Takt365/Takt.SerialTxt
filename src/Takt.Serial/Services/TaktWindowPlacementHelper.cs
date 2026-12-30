// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktWindowPlacementHelper.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：窗口相对显示器工作区居中（MoveAndResize）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Windows.Graphics;
using WinRT.Interop;

namespace Takt.Serial.Services;

/// <summary>
/// AppWindow 工作区居中放置；子窗相对主窗置顶。
/// </summary>
public static class TaktWindowPlacementHelper
{
    private const int GwlpHwndParent = -8;
    private static readonly nint HwndTopmost = new(-1);
    private static readonly nint HwndNoTopmost = new(-2);
    private const uint SwpNosize = 0x0001;
    private const uint SwpNomove = 0x0002;
    private const uint SwpShowwindow = 0x0040;
    private const uint SwpNoactivate = 0x0010;

    /// <summary>
    /// 按固定像素宽高，相对最近显示器工作区居中。
    /// </summary>
    /// <param name="appWindow">
    /// 目标 AppWindow。
    /// </param>
    /// <param name="width">
    /// 宽度（像素）。
    /// </param>
    /// <param name="height">
    /// 高度（像素）。
    /// </param>
    public static void CenterOnWorkArea(AppWindow appWindow, int width, int height)
    {
        ArgumentNullException.ThrowIfNull(appWindow);
        if (width < 1 || height < 1)
            throw new ArgumentOutOfRangeException(nameof(width), "ui.text.widthandheightmustbepositive.message");

        var work = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        width = Math.Min(width, work.Width);
        height = Math.Min(height, work.Height);
        var x = work.X + (work.Width - width) / 2;
        var y = work.Y + (work.Height - height) / 2;
        appWindow.MoveAndResize(new RectInt32(x, y, width, height));
    }

    /// <summary>
    /// 按工作区宽高比例居中（例如 0.9 表示占工作区九成）。
    /// </summary>
    /// <param name="appWindow">
    /// 目标 AppWindow。
    /// </param>
    /// <param name="widthRatio">
    /// 宽度比例（0–1）。
    /// </param>
    /// <param name="heightRatio">
    /// 高度比例（0–1）；缺省与宽度相同。
    /// </param>
    public static void CenterOnWorkArea(AppWindow appWindow, double widthRatio, double? heightRatio = null)
    {
        ArgumentNullException.ThrowIfNull(appWindow);
        var wr = Math.Clamp(widthRatio, 0.2, 1.0);
        var hr = Math.Clamp(heightRatio ?? widthRatio, 0.2, 1.0);
        var work = DisplayArea.GetFromWindowId(appWindow.Id, DisplayAreaFallback.Nearest).WorkArea;
        var width = Math.Max(1, (int)Math.Round(work.Width * wr));
        var height = Math.Max(1, (int)Math.Round(work.Height * hr));
        CenterOnWorkArea(appWindow, width, height);
    }

    /// <summary>
    /// 将独立子窗叠到主窗之上（ContentDialog 不需要；独立 Window 需要）。
    /// 在点击处理内同步置顶，并再延后一次，抵消主窗 ItemInvoked 结束后抢前台。
    /// </summary>
    public static void ShowAboveOwner(Window window, Window owner)
    {
        ArgumentNullException.ThrowIfNull(window);
        ArgumentNullException.ThrowIfNull(owner);

        void Show()
        {
            window.Activate();
            SetOwner(window, owner);
            window.AppWindow.MoveInZOrderAtTop();
            ForceForeground(window);
        }

        // 同步：仍在菜单点击的前台权限内
        Show();

        // 延后：主窗点击收尾后再拉一次，避免又被压到下面
        var queue = DispatcherQueue.GetForCurrentThread();
        queue?.TryEnqueue(DispatcherQueuePriority.Normal, Show);
        queue?.TryEnqueue(DispatcherQueuePriority.Low, Show);
    }

    /// <summary>
    /// 设定 Win32 所有者，使子窗始终叠在主窗之上（不压过其它应用）。
    /// </summary>
    public static void SetOwner(Window child, Window owner)
    {
        ArgumentNullException.ThrowIfNull(child);
        ArgumentNullException.ThrowIfNull(owner);

        var childHwnd = WindowNative.GetWindowHandle(child);
        var ownerHwnd = WindowNative.GetWindowHandle(owner);
        if (childHwnd == nint.Zero || ownerHwnd == nint.Zero)
            return;

        if (nint.Size == 8)
            SetWindowLongPtr(childHwnd, GwlpHwndParent, ownerHwnd);
        else
            SetWindowLong(childHwnd, GwlpHwndParent, (int)ownerHwnd);
    }

    private static void ForceForeground(Window window)
    {
        var hwnd = WindowNative.GetWindowHandle(window);
        if (hwnd == nint.Zero)
            return;

        BringWindowToTop(hwnd);
        // 先 TOPMOST 再取消，把窗体抽到 Z 序顶端，但不永久置顶其它应用
        var flags = SwpNomove | SwpNosize | SwpShowwindow | SwpNoactivate;
        SetWindowPos(hwnd, HwndTopmost, 0, 0, 0, 0, flags);
        SetWindowPos(hwnd, HwndNoTopmost, 0, 0, 0, 0, flags);
        SetForegroundWindow(hwnd);
    }

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
    private static extern nint SetWindowLongPtr(nint hWnd, int nIndex, nint dwNewLong);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
    private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetForegroundWindow(nint hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool BringWindowToTop(nint hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);
}
