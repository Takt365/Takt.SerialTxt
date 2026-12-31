// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktThemeHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：应用主题：默认明亮，支持明亮 / 暗黑，持久化并应用到各窗。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Xml;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Windows.UI;
using Takt.Serial.Controls;
using Takt.Models.Security;

namespace Takt.Serial.Services;

/// <summary>
/// 主题切换：默认明亮，支持明亮 / 暗黑。
/// </summary>
public static class TaktThemeHelper
{
    /// <summary>
    /// 主题配置文件名。
    /// </summary>
    public const string FileName = "TaktTheme.xml";

    private static readonly List<WeakReference<Window>> Windows = [];
    private static readonly object Gate = new();

    /// <summary>
    /// 当前主题（默认明亮）。
    /// </summary>
    public static ElementTheme Current { get; private set; } = ElementTheme.Light;

    /// <summary>
    /// 主题变更后通知（帮助 WebView 等）。
    /// </summary>
    public static event Action<ElementTheme>? ThemeChanged;

    /// <summary>
    /// 主题配置文件绝对路径。
    /// </summary>
    public static string ConfigPath
        => Path.Combine(AppContext.BaseDirectory, FileName);

    /// <summary>
    /// 启动时读取；无效则明亮。不修改 Application.RequestedTheme（OnLaunched 后不可设）。
    /// </summary>
    public static void Initialize()
    {
        Current = TryLoad(out var theme) ? theme : ElementTheme.Light;
    }

    /// <summary>
    /// 仅在 Application 构造函数、InitializeComponent 之前调用，写入应用级初始主题。
    /// </summary>
    public static void ApplyApplicationThemeBeforeInit()
    {
        if (Application.Current is null)
            return;

        Application.Current.RequestedTheme = Current == ElementTheme.Dark
            ? ApplicationTheme.Dark
            : ApplicationTheme.Light;
    }

    /// <summary>
    /// 注册窗口并立即套用当前主题。
    /// </summary>
    public static void Register(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        lock (Gate)
        {
            PruneLocked();
            Windows.Add(new WeakReference<Window>(window));
        }

        ApplyToWindow(window, Current);
        TaktImeMode.Attach(window);
    }

    /// <summary>
    /// 弹出 ContentDialog 强制当前主题（不设则常跟系统色）。
    /// </summary>
    /// <param name="dialog">
    /// 待显示对话框。
    /// </param>
    /// <remarks>
    /// 同时挂钩按钮图标；统一消息框以外的对话框另挂右上角标题栏关闭。显示前套用命令按钮样式，模板就绪后按文案补图标。
    /// </remarks>
    public static void ApplyToContentDialog(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        dialog.RequestedTheme = Current;
        TaktButtonIcons.Attach(dialog);
        TaktContentDialogChrome.Attach(dialog);
    }

    /// <summary>
    /// 再次套用当前主题（登录窗 Loaded / Activated）。
    /// </summary>
    public static void Reapply(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        ApplyToWindow(window, Current);
    }

    /// <summary>
    /// 语言字典替换后刷新已打开窗口的 ThemeResource。
    /// </summary>
    public static void RefreshResources()
    {
        Window[] targets;
        lock (Gate)
        {
            PruneLocked();
            targets = Windows
                .Select(w => w.TryGetTarget(out var win) ? win : null)
                .Where(w => w is not null)
                .Cast<Window>()
                .ToArray();
        }

        foreach (var window in targets)
            ApplyToWindow(window, Current);
    }
    public static void SetTheme(ElementTheme theme)
    {
        var next = theme == ElementTheme.Dark ? ElementTheme.Dark : ElementTheme.Light;
        Current = next;
        TrySave(next);

        Window[] targets;
        lock (Gate)
        {
            PruneLocked();
            targets = Windows
                .Select(w => w.TryGetTarget(out var win) ? win : null)
                .Where(w => w is not null)
                .Cast<Window>()
                .ToArray();
        }

        foreach (var window in targets)
            ApplyToWindow(window, next);

        ThemeChanged?.Invoke(next);
    }

    private static void ApplyToWindow(Window window, ElementTheme theme)
    {
        try
        {
            // 运行时只改窗口根 RequestedTheme；Application.RequestedTheme 启动后不可改
            if (window.Content is FrameworkElement root)
                root.RequestedTheme = theme;

            ApplyTitleBar(window, theme);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "套用主题失败 Theme={Theme}", theme);
        }
    }

    private static void ApplyTitleBar(Window window, ElementTheme theme)
    {
        var titleBar = window.AppWindow?.TitleBar;
        if (titleBar is null)
            return;

        var fg = theme == ElementTheme.Dark
            ? Color.FromArgb(255, 255, 255, 255)
            : Color.FromArgb(255, 0, 0, 0);
        var hoverBg = theme == ElementTheme.Dark
            ? Color.FromArgb(255, 45, 45, 45)
            : Color.FromArgb(255, 230, 230, 230);

        titleBar.ButtonForegroundColor = fg;
        titleBar.ButtonInactiveForegroundColor = fg;
        titleBar.ButtonHoverForegroundColor = fg;
        titleBar.ButtonPressedForegroundColor = fg;
        titleBar.ButtonBackgroundColor = Colors.Transparent;
        titleBar.ButtonInactiveBackgroundColor = Colors.Transparent;
        titleBar.ButtonHoverBackgroundColor = hoverBg;
        titleBar.ButtonPressedBackgroundColor = hoverBg;
    }

    /// <summary>
    /// 按当前主题取主文本色。Application.RequestedTheme 启动后不可改，
    /// 按当前主题字典取主文本色（Application.RequestedTheme 启动后不可改）。
    /// </summary>
    public static Brush GetTextPrimaryBrush()
    {
        var key = Current == ElementTheme.Dark ? "Dark" : "Light";
        if (Application.Current?.Resources.ThemeDictionaries.TryGetValue(key, out var dictObj) == true
            && dictObj is ResourceDictionary dict
            && dict.TryGetValue("TextFillColorPrimaryBrush", out var brushObj)
            && brushObj is Brush brush)
        {
            return brush;
        }

        return new SolidColorBrush(Current == ElementTheme.Dark
            ? Color.FromArgb(255, 255, 255, 255)
            : Color.FromArgb(255, 0, 0, 0));
    }

    /// <summary>
    /// 递归套用前景色到 TextBlock。
    /// </summary>
    public static void ApplyForeground(DependencyObject? node, Brush brush)
    {
        if (node is null)
            return;

        switch (node)
        {
case TextBlock text:
                text.Foreground = brush;
                break;
            case Panel panel:
                foreach (var child in panel.Children)
                    ApplyForeground(child, brush);
                break;
            case ContentControl contentControl:
                ApplyForeground(contentControl.Content as DependencyObject, brush);
                break;
            case Border border:
                ApplyForeground(border.Child, brush);
                break;
            case Viewbox viewbox:
                ApplyForeground(viewbox.Child, brush);
                break;
        }
    }

    private static bool TryLoad(out ElementTheme theme)
    {
        theme = ElementTheme.Light;
        var path = ConfigPath;
        if (!File.Exists(path))
            return false;

        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var value = doc.SelectSingleNode("/Root/Theme/@Mode")?.Value?.Trim();
            if (string.Equals(value, "Dark", StringComparison.OrdinalIgnoreCase))
            {
                theme = ElementTheme.Dark;
                return true;
            }

            if (string.Equals(value, "Light", StringComparison.OrdinalIgnoreCase))
            {
                theme = ElementTheme.Light;
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "读取主题失败 Path={Path}", path);
        }

        return false;
    }

    private static void TrySave(ElementTheme theme)
    {
        try
        {
            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            var root = doc.CreateElement("Root");
            doc.AppendChild(root);
            var node = doc.CreateElement("Theme");
            node.SetAttribute("Mode", theme == ElementTheme.Dark ? "Dark" : "Light");
            root.AppendChild(node);
            doc.Save(ConfigPath);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "保存主题失败 Path={Path}", ConfigPath);
        }
    }

    private static void PruneLocked()
    {
        for (var i = Windows.Count - 1; i >= 0; i--)
        {
            if (!Windows[i].TryGetTarget(out _))
                Windows.RemoveAt(i);
        }
    }
}
