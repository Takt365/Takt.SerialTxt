// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktHelpWindow.xaml.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：应用内手册窗：按当前语言加载 Docs\Guides\{语言}\index.html。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Serial.Composition;
using Takt.Serial.Services;
using Takt.Serial.Localization;

namespace Takt.Serial.Views;

/// <summary>
/// 应用内手册窗：按当前语言加载 Docs\Guides\{语言}\index.html。
/// </summary>
public sealed partial class TaktHelpWindow : Window
{
    /// <summary>
    /// 帮助窗默认宽度。
    /// </summary>
    private const int DefaultWidth = 900;

    /// <summary>
    /// 帮助窗默认高度。
    /// </summary>
    private const int DefaultHeight = 720;

    /// <summary>
    /// 是否已触发首次导航加载。
    /// </summary>
    private bool _navigated;

    /// <summary>
    /// 构造帮助窗口。
    /// </summary>
    /// <remarks>
    /// 文档截图模式关闭 Mica，并铺白底，避免截图像壁纸。
    /// </remarks>
    public TaktHelpWindow()
    {
        InitializeComponent();
        TaktThemeHelper.Register(this);
        TaktUiLocalizer.Attach(this);
        ApplyTitle();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(barAppTitle);
        AppWindow.SetIcon("Assets/takt-serial.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, DefaultWidth, DefaultHeight);
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        TaktLocalizer.Changed += OnCultureChanged;
        Closed += OnClosed;
        Activated += OnActivated;

        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Panel rootPanel)
                rootPanel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);
        }
    }

    /// <summary>
    /// 关闭时取消主题订阅。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private void OnClosed(object sender, WindowEventArgs args)
    {
        TaktThemeHelper.ThemeChanged -= OnThemeChanged;
        TaktLocalizer.Changed -= OnCultureChanged;
        Closed -= OnClosed;
    }

    /// <summary>
    /// 按当前语言重新加载帮助页。
    /// </summary>
    public void ReloadForCulture()
        => _ = LoadHelpAsync();

    /// <summary>
    /// 语言切换后刷新帮助标题与正文。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCultureChanged(object? sender, EventArgs e)
    {
        ApplyTitle();
        ReloadForCulture();
    }

    /// <summary>
    /// 按当前语言写入窗口标题。
    /// </summary>
    private void ApplyTitle()
    {
        var title = TaktLocalizer.T("ui.text.help.title") + " — " + TaktLocalizer.T(TaktBrand.ProductName);
        Title = title;
        barAppTitle.Title = title;
    }

    /// <summary>
    /// 主题变更后刷新帮助页。
    /// </summary>
    /// <param name="theme">
    /// 当前主题。
    /// </param>
    private void OnThemeChanged(ElementTheme theme)
        => _ = ApplyWebThemeAsync();

    /// <summary>
    /// 首次激活时加载帮助文件。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 激活参数。
    /// </param>
    private async void OnActivated(object sender, WindowActivatedEventArgs args)
    {
        if (_navigated || args.WindowActivationState == WindowActivationState.Deactivated)
            return;
        _navigated = true;
        Activated -= OnActivated;
        await LoadHelpAsync();
    }

    /// <summary>
    /// 加载当前语言帮助文件。
    /// </summary>
    /// <returns>
    /// 加载完成的任务。
    /// </returns>
    private async Task LoadHelpAsync()
    {
        var path = TaktGuideHelper.GuidePath;
        if (!File.Exists(path))
        {
            ShowError(TaktLocalizer.T("ui.text.helpfilenotfound.message") + path);
            return;
        }

        try
        {
            await webHelp.EnsureCoreWebView2Async();
            webHelp.CoreWebView2.NavigationCompleted -= OnHelpNavigationCompleted;
            webHelp.CoreWebView2.NavigationCompleted += OnHelpNavigationCompleted;
            await ApplyWebThemeAsync();
            webHelp.Source = new Uri(path);
            tbError.Visibility = Visibility.Collapsed;
            webHelp.Visibility = Visibility.Visible;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "加载帮助失败 Path={Path}", path);
            ShowError(TaktLocalizer.T("ui.text.unabletoopenhelpinwindow.message") + ex.Message + Environment.NewLine + path);
        }
    }

    /// <summary>
    /// 帮助页导航完成后套用主题。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 导航结果。
    /// </param>
    private void OnHelpNavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs e)
        => _ = ApplyWebThemeAsync();

    /// <summary>
    /// 按当前主题刷新 WebView 背景与页面 data-theme。
    /// </summary>
    /// <returns>
    /// 刷新完成的任务。
    /// </returns>
    private async Task ApplyWebThemeAsync()
    {
        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        webHelp.DefaultBackgroundColor = dark
            ? Windows.UI.Color.FromArgb(255, 32, 33, 36)
            : Windows.UI.Color.FromArgb(255, 255, 255, 255);

        if (webHelp.CoreWebView2 is null)
            return;

        var mode = dark ? "dark" : "light";
        try
        {
            await webHelp.CoreWebView2.ExecuteScriptAsync(
                $"document.documentElement.setAttribute('data-theme','{mode}');");
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "帮助页套用主题失败 Mode={Mode}", mode);
        }
    }

    /// <summary>
    /// 显示帮助加载失败信息。
    /// </summary>
    /// <param name="message">
    /// 错误文本。
    /// </param>
    private void ShowError(string message)
    {
        webHelp.Visibility = Visibility.Collapsed;
        tbError.Text = message;
        tbError.Visibility = Visibility.Visible;
    }
}
