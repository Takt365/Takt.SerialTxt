// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktTrayIconService.cs
// 创建时间：2026-12-28
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口最小化后放入系统托盘，通知用户，并从托盘唤醒。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Serilog;
using Takt.Serial.Composition;
using Takt.Serial.Localization;
using WinRT.Interop;

namespace Takt.Serial.Services;

/// <summary>
/// 主窗口系统托盘。
/// </summary>
/// <remarks>
/// 最小化后隐藏主窗口，在通知区域显示图标并弹出提示。
/// 单击图标、双击图标或菜单「打开」唤醒主窗口。菜单「退出」关闭程序。
/// </remarks>
public sealed class TaktTrayIconService : IDisposable
{
    private const int NimAdd = 0;
    private const int NimModify = 1;
    private const int NimDelete = 2;
    private const int NifMessage = 0x00000001;
    private const int NifIcon = 0x00000002;
    private const int NifTip = 0x00000004;
    private const int NifInfo = 0x00000010;
    private const int NiifInfo = 0x00000001;
    private const int WmApp = 0x8000;
    private const int TrayCallbackMessage = WmApp + 21;
    private const int WmLButtonUp = 0x0202;
    private const int WmLButtonDblClk = 0x0203;
    private const int WmRButtonUp = 0x0205;
    private const int WmCommand = 0x0111;
    private const int WmDestroy = 0x0002;
    private const int MenuRestoreId = 1;
    private const int MenuExitId = 2;
    private const int ImageIcon = 1;
    private const int LrLoadFromFile = 0x00000010;
    private const int LrDefaultSize = 0x00000040;
    private const uint MfString = 0x00000000;
    private const uint TpmRightButton = 0x0002;
    private const uint TpmReturnCmd = 0x0100;
    private static readonly IntPtr HwndMessage = new(-3);

    private readonly Window _window;
    private readonly string _iconPath;
    private readonly WndProc _wndProc;
    private readonly uint _taskbarCreatedMessage;
    private IntPtr _messageHwnd;
    private IntPtr _iconHandle;
    private bool _iconAdded;
    private bool _hiddenToTray;
    private bool _restoreMaximized;
    private bool _disposed;

    /// <summary>
    /// 构造托盘服务。
    /// </summary>
    /// <param name="window">
    /// 主窗口。
    /// </param>
    /// <param name="iconRelativePath">
    /// 相对程序目录的图标路径。
    /// </param>
    public TaktTrayIconService(Window window, string iconRelativePath)
    {
        _window = window ?? throw new ArgumentNullException(nameof(window));
        _iconPath = Path.Combine(AppContext.BaseDirectory, iconRelativePath.Replace('/', Path.DirectorySeparatorChar));
        _wndProc = OnMessage;
        _taskbarCreatedMessage = RegisterWindowMessage("TaskbarCreated");
    }

    /// <summary>
    /// 主窗口当前是否藏在托盘中。
    /// </summary>
    public bool IsHiddenToTray => _hiddenToTray;

    /// <summary>
    /// 最小化后藏到通知区域，并提示用户从托盘唤醒。
    /// </summary>
    /// <param name="restoreMaximized">
    /// 唤醒后是否恢复最大化。
    /// </param>
    public void HideToTray(bool restoreMaximized)
    {
        if (_disposed || TaktDocsScreenshotMode.Enabled)
            return;

        _restoreMaximized = restoreMaximized;
        EnsureMessageWindow();
        EnsureIcon();
        AddOrUpdateIcon(showBalloon: true);
        if (_window.AppWindow.Presenter is OverlappedPresenter presenter
            && presenter.State == OverlappedPresenterState.Minimized)
        {
            if (restoreMaximized)
                presenter.Maximize();
            else
                presenter.Restore();
        }

        _window.AppWindow.Hide();
        _hiddenToTray = true;
        Log.Information("主窗口已最小化到通知区域");
    }

    /// <summary>
    /// 从通知区域唤醒主窗口。
    /// </summary>
    public void RestoreFromTray()
    {
        if (_disposed || !_hiddenToTray)
            return;

        _window.AppWindow.Show();
        if (_window.AppWindow.Presenter is OverlappedPresenter presenter)
        {
            if (_restoreMaximized)
                presenter.Maximize();
            else
                presenter.Restore();
        }

        _window.Activate();
        var hwnd = WindowNative.GetWindowHandle(_window);
        if (hwnd != IntPtr.Zero)
            SetForegroundWindow(hwnd);

        RemoveIcon();
        _hiddenToTray = false;
        Log.Information("已从通知区域唤醒主窗口");
    }

    /// <summary>
    /// 语言切换后刷新托盘提示。
    /// </summary>
    public void RefreshTip()
    {
        if (_disposed || !_iconAdded)
            return;
        AddOrUpdateIcon(showBalloon: false);
    }

    /// <summary>
    /// 移除托盘图标并释放消息窗口。
    /// </summary>
    public void Dispose()
    {
        if (_disposed)
            return;
        _disposed = true;
        RemoveIcon();
        if (_iconHandle != IntPtr.Zero)
        {
            DestroyIcon(_iconHandle);
            _iconHandle = IntPtr.Zero;
        }

        if (_messageHwnd != IntPtr.Zero)
        {
            DestroyWindow(_messageHwnd);
            _messageHwnd = IntPtr.Zero;
        }
    }

    /// <summary>
    /// 创建接收托盘回调的消息窗口。
    /// </summary>
    private void EnsureMessageWindow()
    {
        if (_messageHwnd != IntPtr.Zero)
            return;

        var className = "TaktSerialTxtTrayIconWindow";
        var wndClass = new WndClass
        {
            lpfnWndProc = Marshal.GetFunctionPointerForDelegate(_wndProc),
            hInstance = GetModuleHandle(null),
            lpszClassName = className
        };
        RegisterClass(ref wndClass);
        _messageHwnd = CreateWindowEx(
            0,
            className,
            "TaktSerialTxtTray",
            0,
            0,
            0,
            0,
            0,
            HwndMessage,
            IntPtr.Zero,
            wndClass.hInstance,
            IntPtr.Zero);
        if (_messageHwnd == IntPtr.Zero)
            throw new InvalidOperationException("无法创建通知区域消息窗口。");
    }

    /// <summary>
    /// 加载托盘图标。
    /// </summary>
    private void EnsureIcon()
    {
        if (_iconHandle != IntPtr.Zero)
            return;
        if (!File.Exists(_iconPath))
            throw new FileNotFoundException("找不到托盘图标。", _iconPath);

        _iconHandle = LoadImage(IntPtr.Zero, _iconPath, ImageIcon, 16, 16, LrLoadFromFile);
        if (_iconHandle == IntPtr.Zero)
            _iconHandle = LoadImage(IntPtr.Zero, _iconPath, ImageIcon, 0, 0, LrLoadFromFile | LrDefaultSize);
        if (_iconHandle == IntPtr.Zero)
            throw new InvalidOperationException("无法加载托盘图标。");
    }

    /// <summary>
    /// 添加或更新托盘图标。
    /// </summary>
    /// <param name="showBalloon">
    /// true 时弹出通知。
    /// </param>
    private void AddOrUpdateIcon(bool showBalloon)
    {
        var data = CreateIconData(showBalloon);
        var action = _iconAdded ? NimModify : NimAdd;
        if (!Shell_NotifyIcon(action, ref data))
        {
            if (_iconAdded)
                return;
            throw new InvalidOperationException("无法把图标放到通知区域。");
        }

        _iconAdded = true;
    }

    /// <summary>
    /// 删除托盘图标。
    /// </summary>
    private void RemoveIcon()
    {
        if (!_iconAdded)
            return;

        var data = CreateIconData(showBalloon: false);
        Shell_NotifyIcon(NimDelete, ref data);
        _iconAdded = false;
    }

    /// <summary>
    /// 组装托盘图标数据。
    /// </summary>
    /// <param name="showBalloon">
    /// true 时带通知标题与正文。
    /// </param>
    /// <returns>
    /// 托盘图标数据。
    /// </returns>
    private NotifyIconData CreateIconData(bool showBalloon)
    {
        var product = TaktLocalizer.T(TaktBrand.ProductName);
        var tip = product + " - " + TaktLocalizer.T("ui.text.trayicon.hint");
        if (tip.Length > 127)
            tip = tip[..127];

        var data = new NotifyIconData
        {
            cbSize = Marshal.SizeOf<NotifyIconData>(),
            hWnd = _messageHwnd,
            uID = 1,
            uFlags = NifMessage | NifIcon | NifTip,
            uCallbackMessage = TrayCallbackMessage,
            hIcon = _iconHandle,
            szTip = tip,
            szInfo = string.Empty,
            szInfoTitle = string.Empty
        };
        if (!showBalloon)
            return data;

        data.uFlags |= NifInfo;
        data.szInfoTitle = Truncate(TaktLocalizer.T("ui.text.minimizedtotray.title"), 63);
        data.szInfo = Truncate(TaktLocalizer.T("ui.text.minimizedtotray.message"), 255);
        data.dwInfoFlags = NiifInfo;
        data.uTimeoutOrVersion = 8000;
        return data;
    }

    /// <summary>
    /// 处理托盘鼠标与菜单命令。
    /// </summary>
    private IntPtr OnMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
    {
        if (msg == _taskbarCreatedMessage && _hiddenToTray)
        {
            _iconAdded = false;
            AddOrUpdateIcon(showBalloon: false);
            return IntPtr.Zero;
        }

        if (msg == TrayCallbackMessage)
        {
            var mouse = lParam.ToInt32();
            if (mouse is WmLButtonUp or WmLButtonDblClk)
            {
                _window.DispatcherQueue.TryEnqueue(RestoreFromTray);
                return IntPtr.Zero;
            }

            if (mouse == WmRButtonUp)
            {
                ShowMenu();
                return IntPtr.Zero;
            }
        }

        if (msg == WmCommand)
        {
            var command = wParam.ToInt32() & 0xFFFF;
            if (command == MenuRestoreId)
                _window.DispatcherQueue.TryEnqueue(RestoreFromTray);
            else if (command == MenuExitId)
                _window.DispatcherQueue.TryEnqueue(() => _window.Close());
            return IntPtr.Zero;
        }

        if (msg == WmDestroy)
            RemoveIcon();

        return DefWindowProc(hWnd, msg, wParam, lParam);
    }

    /// <summary>
    /// 显示托盘右键菜单。
    /// </summary>
    private void ShowMenu()
    {
        var menu = CreatePopupMenu();
        if (menu == IntPtr.Zero)
            return;

        try
        {
            AppendMenu(menu, MfString, MenuRestoreId, TaktLocalizer.T("ui.text.trayrestore.label"));
            AppendMenu(menu, MfString, MenuExitId, TaktLocalizer.T("ui.text.trayexit.label"));
            GetCursorPos(out var point);
            SetForegroundWindow(_messageHwnd);
            var command = TrackPopupMenu(menu, TpmRightButton | TpmReturnCmd, point.X, point.Y, 0, _messageHwnd, IntPtr.Zero);
            if (command == MenuRestoreId)
                _window.DispatcherQueue.TryEnqueue(RestoreFromTray);
            else if (command == MenuExitId)
                _window.DispatcherQueue.TryEnqueue(() => _window.Close());
        }
        finally
        {
            DestroyMenu(menu);
        }
    }

    /// <summary>
    /// 截断通知文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="maxLength">
    /// 最大长度。
    /// </param>
    /// <returns>
    /// 截断后的文本。
    /// </returns>
    private static string Truncate(string text, int maxLength)
        => text.Length <= maxLength ? text : text[..maxLength];

    private delegate IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct WndClass
    {
        public uint style;
        public IntPtr lpfnWndProc;
        public int cbClsExtra;
        public int cbWndExtra;
        public IntPtr hInstance;
        public IntPtr hIcon;
        public IntPtr hCursor;
        public IntPtr hbrBackground;
        public string? lpszMenuName;
        public string lpszClassName;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct NotifyIconData
    {
        public int cbSize;
        public IntPtr hWnd;
        public int uID;
        public int uFlags;
        public int uCallbackMessage;
        public IntPtr hIcon;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
        public string szTip;
        public int dwState;
        public int dwStateMask;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string szInfo;
        public int uTimeoutOrVersion;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
        public string szInfoTitle;
        public int dwInfoFlags;
        public Guid guidItem;
        public IntPtr hBalloonIcon;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Point
    {
        public int X;
        public int Y;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern bool Shell_NotifyIcon(int dwMessage, ref NotifyIconData lpData);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern ushort RegisterClass(ref WndClass lpWndClass);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr CreateWindowEx(
        int dwExStyle,
        string lpClassName,
        string lpWindowName,
        int dwStyle,
        int x,
        int y,
        int nWidth,
        int nHeight,
        IntPtr hWndParent,
        IntPtr hMenu,
        IntPtr hInstance,
        IntPtr lpParam);

    [DllImport("user32.dll")]
    private static extern bool DestroyWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    private static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterWindowMessage(string lpString);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr LoadImage(IntPtr hInst, string name, int type, int cx, int cy, int fuLoad);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);

    [DllImport("user32.dll")]
    private static extern IntPtr CreatePopupMenu();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern bool AppendMenu(IntPtr hMenu, uint uFlags, int uIDNewItem, string lpNewItem);

    [DllImport("user32.dll")]
    private static extern bool DestroyMenu(IntPtr hMenu);

    [DllImport("user32.dll")]
    private static extern int TrackPopupMenu(IntPtr hMenu, uint uFlags, int x, int y, int nReserved, IntPtr hWnd, IntPtr prcRect);

    [DllImport("user32.dll")]
    private static extern bool GetCursorPos(out Point lpPoint);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandle(string? lpModuleName);
}

