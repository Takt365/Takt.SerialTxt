// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktStartupDialogHelper.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：登录窗出现前用 ContentDialog 显示启动错误，并一次收集需重新加密的密码。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Constants;
using Takt.Models.Helpers;
using Takt.Wpf.Controls;

namespace Takt.Wpf.Services;

/// <summary>
/// 启动阶段消息框：登录窗尚未打开时，用独立宿主窗承载 ContentDialog。
/// </summary>
/// <remarks>
/// 关闭按钮文案为关闭，样式为 CloseButtonStyle。
/// 需重新加密的密码在同一个对话框中一次输入。
/// </remarks>
internal static class TaktStartupDialogHelper
{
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
    /// 显示启动成功说明并等待用户关闭。
    /// </summary>
    /// <param name="title">
    /// 对话框标题。
    /// </param>
    /// <param name="message">
    /// 成功说明。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowInfoAsync(string title, string message)
    {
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
            Title = StartupText(TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.success.success" : title.Trim()),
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
            CloseButtonText = StartupText("ui.text.ok.message"),
            DefaultButton = ContentDialogButton.Close
        };
        if (Application.Current?.Resources.TryGetValue("PrimaryButtonStyle", out var styleObj) == true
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
    /// 登录前翻译服务尚未绑定，文案按系统界面语言从种子目录读取。
    /// </remarks>
    public static async Task<IReadOnlyDictionary<string, string>?> PromptSecretsAsync(
        IReadOnlyList<TaktStartupSecretField> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        if (fields.Count == 0)
            return new Dictionary<string, string>(StringComparer.Ordinal);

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
    /// 启动阶段取文案：翻译键走种子目录，其余原文保持不变。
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
    /// 按系统界面语言读取种子译文。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 当前语言译文；没有种子时回落 zh-CN。
    /// </returns>
    private static string SeedText(string key)
        => TaktTranslationSeed.Text(ResolveUiLanguage(), key);

    /// <summary>
    /// 把系统界面语言映射为种子语言代码。
    /// </summary>
    /// <returns>
    /// en-US、ja-JP、zh-CN 或 zh-HK。
    /// </returns>
    private static string ResolveUiLanguage()
    {
        var name = CultureInfo.CurrentUICulture.Name;
        if (name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase))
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
