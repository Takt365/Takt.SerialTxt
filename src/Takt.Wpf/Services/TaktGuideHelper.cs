// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktGuideHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：指南菜单：文档 / 许可 / 关于。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Wpf.Views;
using Takt.Wpf.Composition;
using Takt.Wpf.Controls;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Services;

/// <summary>
/// 帮助菜单：查看帮助 / 查看许可 / 关于。
/// </summary>
public static class TaktGuideHelper
{
    /// <summary>
    /// 查看帮助菜单标记。
    /// </summary>
    public const string TagView = "HelpView";

    /// <summary>
    /// 查看许可菜单标记。
    /// </summary>
    public const string TagLicense = "HelpLicense";

    /// <summary>
    /// 关于菜单标记。
    /// </summary>
    public const string TagAbout = "HelpAbout";

    /// <summary>
    /// 关于框关闭后打开服务条款。
    /// </summary>
    private const string PendingTerms = "terms";

    /// <summary>
    /// 关于框关闭后打开许可状态。
    /// </summary>
    private const string PendingStatus = "status";

    /// <summary>
    /// 当前帮助窗口。
    /// </summary>
    /// <remarks>
    /// 关闭后置为 null，下次再创建。
    /// </remarks>
    private static TaktHelpWindow? _window;

    /// <summary>
    /// 帮助对话框正在显示。
    /// </summary>
    /// <remarks>
    /// 1=许可/关于对话框已打开或正在打开，0=空闲。重复点击菜单时直接返回。
    /// </remarks>
    private static int _helpDialogBusy;

    /// <summary>
    /// 当前语言帮助 HTML 的绝对路径。
    /// </summary>
    /// <remarks>
    /// 按当前语言加载 Docs\Guides\{语言}\index.html；当前语言文件缺失时回落 Docs\Guides\zh-CN\index.html。
    /// </remarks>
    public static string GuidePath => ResolveGuidePath();

    /// <summary>
    /// 打开帮助窗口。
    /// </summary>
    /// <param name="owner">
    /// 所属窗口。
    /// </param>
    /// <param name="error">
    /// 失败原因。
    /// </param>
    /// <returns>
    /// 打开成功为 true。
    /// </returns>
    public static bool TryOpenHelp(Window owner, out string error)
    {
        ArgumentNullException.ThrowIfNull(owner);
        error = string.Empty;
        var path = GuidePath;
        if (!File.Exists(path))
        {
            error = TaktLocalizer.T("ui.text.helpfilenotfound.message") + path;
            Log.Warning("{Error}", error);
            return false;
        }

        try
        {
            if (_window is null)
            {
                _window = new TaktHelpWindow();
                _window.Closed += (_, _) => _window = null;
            }

            TaktWindowPlacementHelper.ShowAboveOwner(_window, owner);
            _window.ReloadForLanguage();
            return true;
        }
        catch (Exception ex)
        {
            error = TaktLocalizer.T("ui.text.failedtoopenhelp.error") + ex.Message;
            Log.Warning(ex, "打开帮助失败 Path={Path}", path);
            return false;
        }
    }

    /// <summary>
    /// 显示许可对话框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowLicenseAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        var body = TaktLocalizer.T(TaktBrand.LicenseSummary) + Environment.NewLine + Environment.NewLine
                   + LocalizedCopyright();
        await ShowTextDialogAsync(xamlRoot, TaktLocalizer.T("ui.text.viewlicense.menu"), body);
    }

    /// <summary>
    /// 显示服务条款对话框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowTermsAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        await ShowTextDialogAsync(xamlRoot, TaktLocalizer.T("ui.text.termsofservice.message"), TranslateLines(TaktBrand.TermsOfService));
    }

    /// <summary>
    /// 显示许可状态对话框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowLicenseStatusAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        await ShowTextDialogAsync(xamlRoot, TaktLocalizer.T("ui.text.licensestatus.message"), TranslateLicenseStatus());
    }

    /// <summary>
    /// 显示关于对话框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    public static async Task ShowAboutAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = TaktLocalizer.T(TaktBrand.ProductName),
            Style = (Style)Application.Current.Resources["SubtitleTextBlockStyle"]
        });
        panel.Children.Add(new TextBlock { Text = TaktLocalizer.T("ui.text.engineering.message") + TaktBrand.ProjectName });
        panel.Children.Add(new TextBlock { Text = LocalizedVersion() });
        panel.Children.Add(new TextBlock { Text = TaktLocalizer.T("ui.text.developer.message") + TaktBrand.DeveloperName });
        panel.Children.Add(new TextBlock
        {
            Text = TaktLocalizer.T(TaktBrand.Tagline),
            TextWrapping = TextWrapping.WrapWholeWords
        });
        panel.Children.Add(new TextBlock
        {
            Text = TaktLocalizer.T(TaktBrand.Slogan),
            TextWrapping = TextWrapping.WrapWholeWords
        });
        panel.Children.Add(new TextBlock
        {
            Text = LocalizedCopyright(),
            TextWrapping = TextWrapping.WrapWholeWords,
            Margin = new Thickness(0, 8, 0, 0)
        });

        string? pending = null;
        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            Margin = new Thickness(0, 12, 0, 0)
        };
        var termsButton = new Button { Content = TaktLocalizer.T("ui.text.termsofservice.message"), MinWidth = 96 };
        var statusButton = new Button { Content = TaktLocalizer.T("ui.text.licensestatus.message"), MinWidth = 96 };
        ApplyButtonStyle(termsButton, "TermsButtonStyle");
        ApplyButtonStyle(statusButton, "LicenseStatusButtonStyle");
        TaktButtonIcons.Apply(termsButton);
        TaktButtonIcons.Apply(statusButton);
        actions.Children.Add(termsButton);
        actions.Children.Add(statusButton);
        panel.Children.Add(actions);

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = TaktBrand.AboutMenuLabel,
            Content = panel,
            CloseButtonText = TaktLocalizer.T("ui.text.close.message"),
            DefaultButton = ContentDialogButton.Close
        };
        ApplyDialogCloseStyle(dialog, "CloseButtonStyle");

        termsButton.Click += (_, _) =>
        {
            pending = PendingTerms;
            dialog.Hide();
        };
        statusButton.Click += (_, _) =>
        {
            pending = PendingStatus;
            dialog.Hide();
        };

        TaktThemeHelper.ApplyToContentDialog(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);

        if (string.Equals(pending, PendingTerms, StringComparison.Ordinal))
            await ShowTermsAsync(xamlRoot);
        else if (string.Equals(pending, PendingStatus, StringComparison.Ordinal))
            await ShowLicenseStatusAsync(xamlRoot);
    }

    /// <summary>
    /// 按帮助菜单标记打开对应窗口或对话框。
    /// </summary>
    /// <param name="tag">
    /// 菜单标记。
    /// </param>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <param name="owner">
    /// 所属窗口。
    /// </param>
    /// <param name="onError">
    /// 打开帮助失败时的回调。
    /// </param>
    /// <returns>
    /// 处理完成后的任务。
    /// </returns>
    /// <remarks>
    /// 许可与关于对话框同一时刻只打开一次。重复点击直接返回，显示失败写入日志并回调 onError。
    /// </remarks>
    public static async Task HandleMenuTagAsync(string? tag, XamlRoot xamlRoot, Window owner, Action<string>? onError)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (TaktStringHelper.IsNullOrWhiteSpace(tag))
            return;

        if (string.Equals(tag, TagView, StringComparison.Ordinal))
        {
            if (!TryOpenHelp(owner, out var error))
                onError?.Invoke(error);
            return;
        }

        if (string.Equals(tag, TagLicense, StringComparison.Ordinal)
            || string.Equals(tag, TagAbout, StringComparison.Ordinal))
        {
            if (Interlocked.CompareExchange(ref _helpDialogBusy, 1, 0) != 0)
                return;

            try
            {
                if (string.Equals(tag, TagLicense, StringComparison.Ordinal))
                    await ShowLicenseAsync(xamlRoot);
                else
                    await ShowAboutAsync(xamlRoot);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "帮助对话框显示失败 Tag={Tag}", tag);
                onError?.Invoke(TaktLocalizer.T("ui.text.failedtoopenhelp.error") + ex.Message);
            }
            finally
            {
                Interlocked.Exchange(ref _helpDialogBusy, 0);
            }
        }
    }

    /// <summary>
    /// 显示只读文本对话框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属 XamlRoot。
    /// </param>
    /// <param name="title">
    /// 对话框标题。
    /// </param>
    /// <param name="body">
    /// 对话框正文。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 关闭按钮使用 CloseButtonStyle。同一时刻只允许一个 ContentDialog。
    /// </remarks>
    private static async Task ShowTextDialogAsync(XamlRoot xamlRoot, string title, string body)
    {
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = title,
            Content = new ScrollViewer
            {
                Content = new TextBlock
                {
                    Text = body,
                    TextWrapping = TextWrapping.WrapWholeWords
                },
                MaxHeight = 360
            },
            CloseButtonText = TaktLocalizer.T("ui.text.close.message"),
            DefaultButton = ContentDialogButton.Close
        };
        ApplyDialogCloseStyle(dialog, "CloseButtonStyle");
        TaktThemeHelper.ApplyToContentDialog(dialog);
        await TaktContentDialogHelper.ShowAsync(dialog);
    }

    /// <summary>
    /// 按当前语言解析帮助文件路径。
    /// </summary>
    /// <returns>
    /// 存在的帮助 HTML 绝对路径。
    /// </returns>
    /// <remarks>
    /// 目录为 Docs\Guides\{语言}\index.html，语言目录为 zh-CN、en-US、ja-JP、zh-HK。
    /// </remarks>
    private static string ResolveGuidePath()
    {
        var localized = Path.Combine(
            AppContext.BaseDirectory,
            "Docs",
            "Guides",
            TaktLocalizer.CurrentLanguage,
            "index.html");
        if (File.Exists(localized))
            return localized;

        return Path.Combine(AppContext.BaseDirectory, "Docs", "Guides", "zh-CN", "index.html");
    }

    /// <summary>
    /// 按行翻译多行文案。
    /// </summary>
    /// <param name="text">
    /// 简体原文。
    /// </param>
    /// <returns>
    /// 当前语言多行文案。
    /// </returns>
    private static string TranslateLines(string text)
    {
        var lines = text.Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        for (var i = 0; i < lines.Length; i++)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(lines[i]))
                continue;
            lines[i] = TaktLocalizer.T(lines[i]);
        }

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// 当前语言的许可状态正文。
    /// </summary>
    /// <returns>
    /// 许可类型、状态、产品、工程与开发者。
    /// </returns>
    private static string TranslateLicenseStatus()
        => TaktLocalizer.T("ui.text.licensetypeproprietarylicense.message") + Environment.NewLine
           + TaktLocalizer.T("ui.text.licensestatusauthorizedforlocalinstallatef139d.message") + Environment.NewLine
           + TaktLocalizer.T("ui.text.products.message") + TaktLocalizer.T(TaktBrand.ProductName) + Environment.NewLine
           + TaktLocalizer.T("ui.text.engineering.message") + TaktBrand.ProjectName + Environment.NewLine
           + TaktLocalizer.T("ui.text.developer.message") + TaktBrand.DeveloperName;

    /// <summary>
    /// 当前语言的版权声明。
    /// </summary>
    /// <returns>
    /// 已替换年份的版权文案。
    /// </returns>
    private static string LocalizedCopyright()
        => TaktLocalizer
            .T("ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message")
            .Replace("{DateTime.Now:yyyy}", DateTime.Now.Year.ToString(), StringComparison.Ordinal);

    /// <summary>
    /// 当前语言的版本行。
    /// </summary>
    /// <returns>
    /// 如 Version 0.1.0.0。
    /// </returns>
    private static string LocalizedVersion()
        => TaktLocalizer.Format("ui.text.versionversion.message", "Version", TaktAppCopyright.Version);

    /// <summary>
    /// 给按钮套用资源样式。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <param name="styleKey">
    /// 按钮样式资源键。
    /// </param>
    /// <remarks>
    /// 资源缺失时保留按钮默认外观，不中断帮助流程。
    /// </remarks>
    private static void ApplyButtonStyle(Button button, string styleKey)
    {
        if (Application.Current?.Resources.TryGetValue(styleKey, out var styleObj) == true
            && styleObj is Style style)
            button.Style = style;
    }

    /// <summary>
    /// 给对话框关闭按钮套用资源样式。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="styleKey">
    /// 关闭按钮样式资源键。关闭动作使用 CloseButtonStyle。
    /// </param>
    /// <remarks>
    /// 资源缺失时保留对话框默认关闭按钮外观。
    /// </remarks>
    private static void ApplyDialogCloseStyle(ContentDialog dialog, string styleKey)
    {
        if (Application.Current?.Resources.TryGetValue(styleKey, out var styleObj) == true
            && styleObj is Style style)
            dialog.CloseButtonStyle = style;
    }
}
