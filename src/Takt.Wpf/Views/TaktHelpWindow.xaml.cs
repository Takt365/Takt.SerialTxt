// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktHelpWindow.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：应用内帮助窗：加载程序目录 Help\help.html。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Wpf.Helpers;

namespace Takt.Wpf.Views;

/// <summary>
/// 应用内帮助窗：加载程序目录 Help\help.html。
/// </summary>
public sealed partial class TaktHelpWindow : Window
{
    private const int DefaultWidth = 900;
    private const int DefaultHeight = 720;
    private bool _navigated;

    public TaktHelpWindow()
    {
        InitializeComponent();
        TaktThemeHelper.Register(this);
        var title = $"帮助 — {TaktBrand.ProductName}";
        Title = title;
        AppTitleBar.Title = title;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon("Assets/takt-serial.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, DefaultWidth, DefaultHeight);
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        Closed += OnClosed;
        Activated += OnActivated;
    }

    private void OnClosed(object sender, WindowEventArgs args)
    {
        TaktThemeHelper.ThemeChanged -= OnThemeChanged;
        Closed -= OnClosed;
    }

    private void OnThemeChanged(ElementTheme theme)
        => _ = ApplyWebThemeAsync();

    private async void OnActivated(object sender, WindowActivatedEventArgs args)
    {
        if (_navigated || args.WindowActivationState == WindowActivationState.Deactivated)
            return;
        _navigated = true;
        Activated -= OnActivated;
        await LoadHelpAsync();
    }

    private async Task LoadHelpAsync()
    {
        var path = TaktHelpHelper.HelpPath;
        if (!File.Exists(path))
        {
            ShowError("未找到帮助文件：" + path);
            return;
        }

        try
        {
            await HelpView.EnsureCoreWebView2Async();
            HelpView.CoreWebView2.NavigationCompleted -= OnHelpNavigationCompleted;
            HelpView.CoreWebView2.NavigationCompleted += OnHelpNavigationCompleted;
            await ApplyWebThemeAsync();
            HelpView.Source = new Uri(path);
            ErrorText.Visibility = Visibility.Collapsed;
            HelpView.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "加载帮助失败 Path={Path}", path);
            ShowError("无法在窗口中打开帮助：" + ex.Message + Environment.NewLine + path);
        }
    }

    private void OnHelpNavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        => _ = ApplyWebThemeAsync();

    private async Task ApplyWebThemeAsync()
    {
        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        HelpView.DefaultBackgroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 32, 33, 36)
            : Windows.UI.Color.FromArgb(255, 255, 255, 255);

        if (HelpView.CoreWebView2 is null)
            return;

        var mode = dark ? "dark" : "light";
        try
        {
            await HelpView.CoreWebView2.ExecuteScriptAsync(
                $"document.documentElement.setAttribute('data-theme','{mode}');");
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "帮助页套用主题失败 Mode={Mode}", mode);
        }
    }

    private void ShowError(string message)
    {
        HelpView.Visibility = Visibility.Collapsed;
        ErrorText.Text = message;
        ErrorText.Visibility = Visibility.Visible;
    }
}
