// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktHelpHelper.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：帮助菜单：文档 / 许可 / 关于。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Wpf.Views;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 帮助菜单：查看帮助 / 查看许可 / 关于。
/// </summary>
public static class TaktHelpHelper
{
    public const string RelativePath = "Help\\help.html";
    public const string TagView = "HelpView";
    public const string TagLicense = "HelpLicense";
    public const string TagAbout = "HelpAbout";

    private const string PendingTerms = "terms";
    private const string PendingStatus = "status";

    private static TaktHelpWindow? _window;

    public static string HelpPath
        => Path.Combine(AppContext.BaseDirectory, "Help", "help.html");

    public static bool TryOpenHelp(Window owner, out string error)
    {
        ArgumentNullException.ThrowIfNull(owner);
        error = string.Empty;
        var path = HelpPath;
        if (!File.Exists(path))
        {
            error = "未找到帮助文件：" + path;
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
            return true;
        }
        catch (Exception ex)
        {
            error = "打开帮助失败：" + ex.Message;
            Log.Warning(ex, "打开帮助失败 Path={Path}", path);
            return false;
        }
    }

    /// <summary>兼容旧调用名。</summary>
    public static bool TryOpen(Window owner, out string error) => TryOpenHelp(owner, out error);

    public static async Task ShowLicenseAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        var body = TaktBrand.LicenseSummary + Environment.NewLine + Environment.NewLine
                   + TaktAppCopyright.Text;
        await ShowTextDialogAsync(xamlRoot, "许可", body);
    }

    public static async Task ShowTermsAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        await ShowTextDialogAsync(xamlRoot, "服务条款", TaktBrand.TermsOfService);
    }

    public static async Task ShowLicenseStatusAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        await ShowTextDialogAsync(xamlRoot, "许可状态", TaktBrand.LicenseStatusText);
    }

    public static async Task ShowAboutAsync(XamlRoot xamlRoot)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        var panel = new StackPanel { Spacing = 8 };
        panel.Children.Add(new TextBlock
        {
            Text = TaktBrand.ProductName,
            Style = (Style)Application.Current.Resources["SubtitleTextBlockStyle"]
        });
        panel.Children.Add(new TextBlock { Text = "工程：" + TaktBrand.ProjectName });
        panel.Children.Add(new TextBlock { Text = TaktAppCopyright.VersionText });
        panel.Children.Add(new TextBlock { Text = "开发者：" + TaktBrand.CompanyName });
        panel.Children.Add(new TextBlock
        {
            Text = TaktBrand.Tagline,
            TextWrapping = TextWrapping.WrapWholeWords
        });
        panel.Children.Add(new TextBlock
        {
            Text = TaktBrand.Slogan,
            TextWrapping = TextWrapping.WrapWholeWords
        });
        panel.Children.Add(new TextBlock
        {
            Text = TaktAppCopyright.Text,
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
        var termsButton = new Button { Content = "服务条款", MinWidth = 96 };
        var statusButton = new Button { Content = "许可状态", MinWidth = 96 };
        actions.Children.Add(termsButton);
        actions.Children.Add(statusButton);
        panel.Children.Add(actions);

        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            Title = TaktBrand.AboutMenuLabel,
            Content = panel,
            CloseButtonText = "关闭",
            DefaultButton = ContentDialogButton.Close
        };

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
        await dialog.ShowAsync();

        if (string.Equals(pending, PendingTerms, StringComparison.Ordinal))
            await ShowTermsAsync(xamlRoot);
        else if (string.Equals(pending, PendingStatus, StringComparison.Ordinal))
            await ShowLicenseStatusAsync(xamlRoot);
    }

    public static async Task HandleMenuTagAsync(string? tag, XamlRoot xamlRoot, Window owner, Action<string>? onError)
    {
        ArgumentNullException.ThrowIfNull(owner);
        if (string.IsNullOrWhiteSpace(tag))
            return;

        if (string.Equals(tag, TagView, StringComparison.Ordinal))
        {
            if (!TryOpenHelp(owner, out var error))
                onError?.Invoke(error);
            return;
        }

        if (string.Equals(tag, TagLicense, StringComparison.Ordinal))
        {
            await ShowLicenseAsync(xamlRoot);
            return;
        }

        if (string.Equals(tag, TagAbout, StringComparison.Ordinal))
            await ShowAboutAsync(xamlRoot);
    }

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
            CloseButtonText = "关闭",
            DefaultButton = ContentDialogButton.Close
        };
        TaktThemeHelper.ApplyToContentDialog(dialog);
        await dialog.ShowAsync();
    }
}
