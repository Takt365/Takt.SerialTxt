// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktStartupDialogHelper.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：登录窗出现前显示启动错误、密码重绑成功提示，并一次收集需重新加密的密码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Runtime.InteropServices;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Helpers;
using Takt.Wpf.Controls;
using Takt.Wpf.Localization;
using WinRT.Interop;

namespace Takt.Wpf.Services;

/// <summary>
/// 启动阶段消息框：登录窗尚未打开时，用独立宿主窗显示说明。
/// </summary>
/// <remarks>
/// 关闭按钮文案为关闭，样式为 CloseButtonStyle。
/// 密码重绑成功后在本窗提示重新打开程序，标题栏不显示最小化、最大化和关闭，点确定关闭本窗。
/// 需重新加密的密码在同一个对话框中一次输入。
/// 本窗先读取操作系统界面语言，译文始终与操作系统语言一致。
/// 译文取自四语言资源文件，不读翻译表。
/// </remarks>
internal static class TaktStartupDialogHelper
{
    /// <summary>
    /// 窗口样式索引。
    /// </summary>
    private const int GwlStyle = -16;

    /// <summary>
    /// 系统菜单与标题栏按钮。
    /// </summary>
    private const int WsSysMenu = 0x00080000;

    /// <summary>
    /// 最小化按钮。
    /// </summary>
    private const int WsMinimizeBox = 0x00020000;

    /// <summary>
    /// 最大化按钮。
    /// </summary>
    private const int WsMaximizeBox = 0x00010000;

    /// <summary>
    /// 保持窗口位置。
    /// </summary>
    private const uint SwpNomove = 0x0002;

    /// <summary>
    /// 保持窗口大小。
    /// </summary>
    private const uint SwpNosize = 0x0001;

    /// <summary>
    /// 保持 Z 序。
    /// </summary>
    private const uint SwpNozorder = 0x0004;

    /// <summary>
    /// 刷新窗口边框。
    /// </summary>
    private const uint SwpFramechanged = 0x0020;

    /// <summary>
    /// 显示启动错误并等待用户关闭。
    /// </summary>
    /// <param name="title">
    /// 对话框标题。
    /// </param>
    /// <param name="message">
    /// 错误说明。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowErrorAsync(string title, string message)
    {
        ApplyOsUiCulture();
        var host = new Window();
        var root = new Grid
        {
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
        };
        host.Content = root;
        host.Title = StartupText(title);
        TaktWindowPlacementHelper.CenterOnWorkArea(host.AppWindow, 560, 320);
        host.Activate();
        await WaitLoadedAsync(root);
        if (root.XamlRoot is null)
            return;

        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = StartupText(TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.error.error" : title.Trim()),
            Content = new ScrollViewer
            {
                Content = new TextBlock
                {
                    Text = TaktStringHelper.IsNullOrWhiteSpace(message) ? string.Empty : StartupText(message.Trim()),
                    TextWrapping = TextWrapping.WrapWholeWords,
                    IsTextSelectionEnabled = true
                },
                MaxHeight = 360
            },
            CloseButtonText = StartupText("ui.text.close.message"),
            DefaultButton = ContentDialogButton.Close
        };
        if (Application.Current?.Resources.TryGetValue("CloseButtonStyle", out var styleObj) == true
            && styleObj is Style style)
            dialog.CloseButtonStyle = style;
        TaktThemeHelper.ApplyToContentDialog(dialog);
        TaktButtonIcons.Attach(dialog);
        try
        {
            await TaktContentDialogHelper.ShowAsync(dialog);
        }
        finally
        {
            TaktWindowCloseHelper.TryClose(host);
        }
    }

    /// <summary>
    /// 显示启动成功说明并等待用户点确定关闭本窗。
    /// </summary>
    /// <param name="title">
    /// 窗口标题。
    /// </param>
    /// <param name="message">
    /// 成功说明，例如请重新打开程序。
    /// </param>
    /// <returns>
    /// 窗口关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 正文和确定按钮直接放在本窗，不依赖 ContentDialog。
    /// 标题栏不显示最小化、最大化和关闭，点确定关闭本窗。
    /// </remarks>
    public static async Task ShowInfoAsync(string title, string message)
    {
        ApplyOsUiCulture();
        var closed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var confirmed = false;
        var host = new Window();
        var titleText = StartupText(TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.success.success" : title.Trim());
        var bodyText = TaktStringHelper.IsNullOrWhiteSpace(message) ? string.Empty : StartupText(message.Trim());
        var okText = StartupText("ui.text.ok.message");
        var okHint = StartupText("ui.text.ok.hint");

        var tbMessage = new TextBlock
        {
            Name = "tbMessage",
            Text = bodyText,
            TextWrapping = TextWrapping.WrapWholeWords,
            IsTextSelectionEnabled = true,
            VerticalAlignment = VerticalAlignment.Center
        };
        var btnOk = new Button
        {
            Name = "btnOk",
            Content = okText,
            MinWidth = 96,
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        ToolTipService.SetToolTip(btnOk, okHint);
        if (Application.Current?.Resources.TryGetValue("PrimaryButtonStyle", out var styleObj) == true
            && styleObj is Style style)
            btnOk.Style = style;
        TaktButtonIcons.Apply(btnOk, okText);

        var grdRoot = new Grid
        {
            Name = "grdRoot",
            Padding = new Thickness(24),
            RowSpacing = 24
        };
        grdRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        grdRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(tbMessage, 0);
        Grid.SetRow(btnOk, 1);
        grdRoot.Children.Add(tbMessage);
        grdRoot.Children.Add(btnOk);

        host.Content = grdRoot;
        host.Title = titleText;
        TaktThemeHelper.Register(host);
        ApplyStartupBackground(grdRoot);
        if (host.AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMaximizable = false;
            presenter.IsMinimizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(host.AppWindow, 560, 240);
        HideCaptionButtons(host);
        host.AppWindow.Closing += OnHostClosing;
        host.Closed += OnHostClosed;
        btnOk.Click += OnOkClick;
        host.Activate();
        HideCaptionButtons(host);
        try
        {
            await closed.Task;
        }
        finally
        {
            confirmed = true;
            host.AppWindow.Closing -= OnHostClosing;
            host.Closed -= OnHostClosed;
            btnOk.Click -= OnOkClick;
            TaktWindowCloseHelper.TryClose(host);
        }

        /// <summary>
        /// 点确定后关闭本窗。
        /// </summary>
        /// <param name="sender">
        /// 确定按钮。
        /// </param>
        /// <param name="e">
        /// 点击参数。
        /// </param>
        void OnOkClick(object sender, RoutedEventArgs e)
        {
            confirmed = true;
            closed.TrySetResult();
            TaktWindowCloseHelper.TryClose(host);
        }

        /// <summary>
        /// 未点确定时拦住关闭。
        /// </summary>
        /// <param name="sender">
        /// 本窗。
        /// </param>
        /// <param name="args">
        /// 关闭参数。
        /// </param>
        void OnHostClosing(AppWindow sender, AppWindowClosingEventArgs args)
        {
            if (!confirmed)
                args.Cancel = true;
        }

        /// <summary>
        /// 本窗关闭后结束等待。
        /// </summary>
        /// <param name="sender">
        /// 本窗。
        /// </param>
        /// <param name="args">
        /// 关闭参数。
        /// </param>
        void OnHostClosed(object sender, WindowEventArgs args)
            => closed.TrySetResult();
    }

    /// <summary>
    /// 在同一个对话框中一次输入全部需要重新加密的密码。
    /// </summary>
    /// <param name="fields">
    /// 当前 Windows 用户解不开、需要用户输入的密码项。
    /// </param>
    /// <returns>
    /// 各项明文密码；取消时为空。
    /// </returns>
    /// <remarks>
    /// 安装包中的密文属于打包时的 Windows 用户，换机器后无法解密。
    /// 登录前翻译服务尚未绑定，文案按操作系统界面语言从种子目录读取。
    /// </remarks>
    public static async Task<IReadOnlyDictionary<string, string>?> PromptSecretsAsync(
        IReadOnlyList<TaktStartupSecretField> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.Count == 0)
            return new Dictionary<string, string>(StringComparer.Ordinal);

        ApplyOsUiCulture();

        var host = new Window();
        var root = new Grid
        {
            Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent)
        };
        host.Content = root;
        host.Title = SeedText("ui.text.bindlocalpasswords.title");
        TaktThemeHelper.Register(host);
        var height = Math.Min(640, 280 + (fields.Count * 88));
        TaktWindowPlacementHelper.CenterOnWorkArea(host.AppWindow, 560, height);
        host.Activate();
        await WaitLoadedAsync(root);
        if (root.XamlRoot is null)
            return null;

        var boxes = new Dictionary<string, PasswordBox>(StringComparer.Ordinal);
        var error = new TextBlock
        {
            TextWrapping = TextWrapping.WrapWholeWords,
            Visibility = Visibility.Collapsed
        };
        var panel = new StackPanel { Spacing = 12 };
        panel.Children.Add(new TextBlock
        {
            Text = SeedText("ui.text.bindlocalpasswords.message"),
            TextWrapping = TextWrapping.WrapWholeWords
        });
        foreach (var field in fields)
        {
            panel.Children.Add(new TextBlock
            {
                Text = SeedText(field.LabelKey),
                FontWeight = Microsoft.UI.Text.FontWeights.SemiBold
            });
            var password = new PasswordBox
            {
                PlaceholderText = SeedText(field.PlaceholderKey),
                MinHeight = 36
            };
            ToolTipService.SetToolTip(password, SeedText(field.HintKey));
            boxes[field.Id] = password;
            panel.Children.Add(password);
        }

        panel.Children.Add(error);
        var dialog = new ContentDialog
        {
            XamlRoot = root.XamlRoot,
            Title = SeedText("ui.text.bindlocalpasswords.title"),
            Content = new ScrollViewer
            {
                Content = panel,
                MaxHeight = 420
            },
            PrimaryButtonText = SeedText("ui.text.ok.message"),
            CloseButtonText = SeedText("ui.text.cancel.label"),
            DefaultButton = ContentDialogButton.Primary
        };
        if (Application.Current?.Resources.TryGetValue("PrimaryButtonStyle", out var primaryObj) == true
            && primaryObj is Style primaryStyle)
            dialog.PrimaryButtonStyle = primaryStyle;
        if (Application.Current?.Resources.TryGetValue("CloseButtonStyle", out var closeObj) == true
            && closeObj is Style closeStyle)
            dialog.CloseButtonStyle = closeStyle;
        TaktThemeHelper.ApplyToContentDialog(dialog);
        TaktButtonIcons.Attach(dialog);
        dialog.PrimaryButtonClick += (_, args) =>
        {
            foreach (var field in fields)
            {
                if (!TaktStringHelper.IsNullOrWhiteSpace(boxes[field.Id].Password))
                    continue;

                error.Text = SeedText(field.RequiredKey);
                error.Visibility = Visibility.Visible;
                args.Cancel = true;
                return;
            }
        };
        try
        {
            var result = await TaktContentDialogHelper.ShowAsync(dialog);
            if (result != ContentDialogResult.Primary)
                return null;

            var values = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var field in fields)
                values[field.Id] = boxes[field.Id].Password;
            return values;
        }
        finally
        {
            TaktWindowCloseHelper.TryClose(host);
        }
    }

    /// <summary>
    /// 启动阶段取文案：翻译键走登录前资源文件，其余原文保持不变。
    /// </summary>
    /// <param name="text">
    /// 翻译键或原文。
    /// </param>
    /// <returns>
    /// 当前语言文案或原文。
    /// </returns>
    private static string StartupText(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return string.Empty;

        var trimmed = text.Trim();
        if (trimmed.StartsWith("ui.text.", StringComparison.Ordinal))
            return SeedText(trimmed);
        return trimmed;
    }

    /// <summary>
    /// 按操作系统界面语言读取登录前资源译文。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 操作系统语言译文；没有资源时回落 zh-CN。
    /// </returns>
    private static string SeedText(string key)
        => TaktPreLoginText.Text(ResolveUiLanguage(), key);

    /// <summary>
    /// 先读取操作系统界面语言，再同步到当前线程，使本窗译文与系统语言一致。
    /// </summary>
    private static void ApplyOsUiCulture()
    {
        var language = ResolveUiLanguage();
        try
        {
            var culture = CultureInfo.GetCultureInfo(language);
            CultureInfo.DefaultThreadCurrentUICulture = culture;
            CultureInfo.CurrentUICulture = culture;
        }
        catch (CultureNotFoundException)
        {
        }
    }

    /// <summary>
    /// 把操作系统界面语言映射为种子语言代码。
    /// </summary>
    /// <returns>
    /// en-US、ja-JP、zh-CN 或 zh-HK。
    /// </returns>
    /// <remarks>
    /// 操作系统语言取 CultureInfo.InstalledUICulture。
    /// zh-CN / zh-Hans 对应 zh-CN；zh-HK / zh-TW / zh-MO / zh-Hant 对应 zh-HK；ja 对应 ja-JP；en 对应 en-US。
    /// </remarks>
    private static string ResolveUiLanguage()
    {
        var name = CultureInfo.InstalledUICulture.Name.Replace('_', '-');
        if (name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Hant", StringComparison.OrdinalIgnoreCase))
            return "zh-HK";
        if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";
        if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            return "ja-JP";
        if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return "en-US";
        return "zh-CN";
    }

    /// <summary>
    /// 去掉启动提示窗标题栏上的最小化、最大化和关闭按钮。
    /// </summary>
    /// <param name="host">
    /// 启动提示窗。
    /// </param>
    private static void HideCaptionButtons(Window host)
    {
        var hwnd = WindowNative.GetWindowHandle(host);
        if (hwnd == nint.Zero)
            return;

        var style = nint.Size == 8
            ? GetWindowLongPtr(hwnd, GwlStyle).ToInt64()
            : GetWindowLong(hwnd, GwlStyle);
        style &= ~(WsSysMenu | WsMinimizeBox | WsMaximizeBox);
        if (nint.Size == 8)
            SetWindowLongPtr(hwnd, GwlStyle, (nint)style);
        else
            SetWindowLong(hwnd, GwlStyle, (int)style);

        SetWindowPos(hwnd, nint.Zero, 0, 0, 0, 0, SwpNomove | SwpNosize | SwpNozorder | SwpFramechanged);
    }

    /// <summary>
    /// 读取 64 位窗口样式。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="nIndex">
    /// 样式索引。
    /// </param>
    /// <returns>
    /// 当前样式。
    /// </returns>
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW", SetLastError = true)]
    private static extern nint GetWindowLongPtr(nint hWnd, int nIndex);

    /// <summary>
    /// 读取 32 位窗口样式。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="nIndex">
    /// 样式索引。
    /// </param>
    /// <returns>
    /// 当前样式。
    /// </returns>
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW", SetLastError = true)]
    private static extern int GetWindowLong(nint hWnd, int nIndex);

    /// <summary>
    /// 写入 64 位窗口样式。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="nIndex">
    /// 样式索引。
    /// </param>
    /// <param name="dwNewLong">
    /// 新样式。
    /// </param>
    /// <returns>
    /// 原样式。
    /// </returns>
    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW", SetLastError = true)]
    private static extern nint SetWindowLongPtr(nint hWnd, int nIndex, nint dwNewLong);

    /// <summary>
    /// 写入 32 位窗口样式。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="nIndex">
    /// 样式索引。
    /// </param>
    /// <param name="dwNewLong">
    /// 新样式。
    /// </param>
    /// <returns>
    /// 原样式。
    /// </returns>
    [DllImport("user32.dll", EntryPoint = "SetWindowLongW", SetLastError = true)]
    private static extern int SetWindowLong(nint hWnd, int nIndex, int dwNewLong);

    /// <summary>
    /// 刷新窗口边框以去掉标题栏按钮。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="hWndInsertAfter">
    /// Z 序参照。
    /// </param>
    /// <param name="x">
    /// 左边。
    /// </param>
    /// <param name="y">
    /// 上边。
    /// </param>
    /// <param name="cx">
    /// 宽度。
    /// </param>
    /// <param name="cy">
    /// 高度。
    /// </param>
    /// <param name="uFlags">
    /// 位置标志。
    /// </param>
    /// <returns>
    /// 成功时为 true。
    /// </returns>
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(nint hWnd, nint hWndInsertAfter, int x, int y, int cx, int cy, uint uFlags);

    /// <summary>
    /// 给启动提示窗套上当前主题背景。
    /// </summary>
    /// <param name="root">
    /// 窗口根元素。
    /// </param>
    private static void ApplyStartupBackground(Panel root)
    {
        if (Application.Current?.Resources.TryGetValue("ApplicationPageBackgroundThemeBrush", out var brushObj) == true
            && brushObj is Brush brush)
        {
            root.Background = brush;
            return;
        }

        root.Background = new SolidColorBrush(Microsoft.UI.Colors.White);
    }

    /// <summary>
    /// 等待宿主根元素完成加载，以便取得 XamlRoot。
    /// </summary>
    /// <param name="root">
    /// 宿主窗根元素。
    /// </param>
    /// <returns>
    /// 加载完成后的任务。
    /// </returns>
    private static Task WaitLoadedAsync(FrameworkElement root)
    {
        if (root.IsLoaded && root.XamlRoot is not null)
            return Task.CompletedTask;

        var loaded = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnHostLoaded(object sender, RoutedEventArgs e)
        {
            root.Loaded -= OnHostLoaded;
            loaded.TrySetResult();
        }

        root.Loaded += OnHostLoaded;
        return loaded.Task;
    }
}

/// <summary>
/// 启动时需要一次输入的密码项。
/// </summary>
/// <remarks>
/// Id 在同一次对话框中唯一。LabelKey、PlaceholderKey、HintKey、RequiredKey 为 ui.text 翻译键。
/// </remarks>
internal sealed class TaktStartupSecretField
{
    /// <summary>
    /// 密码项标识。
    /// </summary>
    public string Id { get; init; } = string.Empty;

    /// <summary>
    /// 可见标签翻译键。
    /// </summary>
    public string LabelKey { get; init; } = string.Empty;

    /// <summary>
    /// 占位翻译键。
    /// </summary>
    public string PlaceholderKey { get; init; } = string.Empty;

    /// <summary>
    /// 提示翻译键。
    /// </summary>
    public string HintKey { get; init; } = string.Empty;

    /// <summary>
    /// 必填校验翻译键。
    /// </summary>
    public string RequiredKey { get; init; } = string.Empty;
}
