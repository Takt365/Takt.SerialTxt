// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Views
// 文件名称：TaktHelpView.xaml.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：帮助页：选择器栏切换查看文档、查看许可、关于与系统信息。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;
using Takt.Models.Constants;
using Takt.Services.Interfaces.Auth;
using Takt.Wpf.Composition;
using Takt.Wpf.Controls;
using Takt.Wpf.Localization;
using Takt.Wpf.Services;

namespace Takt.Wpf.Views;

/// <summary>
/// 帮助页。
/// </summary>
/// <remarks>
/// 使用选择器栏切换查看文档、查看许可、关于与系统信息。
/// 查看文档按当前语言加载 Docs\Guides\{语言}\index.html。
/// </remarks>
public sealed partial class TaktHelpView : UserControl
{
    /// <summary>
    /// 是否已完成首次手册加载。
    /// </summary>
    private bool _guideLoaded;

    /// <summary>
    /// 帮助页是否处于显示状态。
    /// </summary>
    private bool _pageActive;

    /// <summary>
    /// 当前权限服务。
    /// </summary>
    private ITaktRbacService? _rbac;

    /// <summary>
    /// 构造帮助页。
    /// </summary>
    public TaktHelpView()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        ApplyLocalizedContent();
    }

    /// <summary>
    /// 进入或离开帮助页。
    /// </summary>
    /// <param name="active">
    /// 显示本页时为 true。
    /// </param>
    public void SetActive(bool active)
    {
        _pageActive = active;
        if (_pageActive)
            _ = LoadHelpAsync();
        SyncSystemInfoActive();
    }

    /// <summary>
    /// 绑定权限服务并刷新系统信息页签。
    /// </summary>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    public void Attach(ITaktRbacService rbac)
    {
        _rbac = rbac;
        ApplyTabPerms();
    }

    /// <summary>
    /// 按菜单权限显示系统信息页签。
    /// </summary>
    public void ApplyTabPerms()
    {
        if (_rbac is null)
            return;

        tbiView.Visibility = _rbac.Has(TaktPermCodes.MenuHelpDoc) ? Visibility.Visible : Visibility.Collapsed;
        tbiLicense.Visibility = _rbac.Has(TaktPermCodes.MenuHelpLicense) ? Visibility.Visible : Visibility.Collapsed;
        tbiAbout.Visibility = _rbac.Has(TaktPermCodes.MenuHelpAbout) ? Visibility.Visible : Visibility.Collapsed;
        tbiSystem.Visibility = _rbac.Has(TaktPermCodes.MenuSystem)
            ? Visibility.Visible
            : Visibility.Collapsed;
        SyncSystemInfoActive();
    }

    /// <summary>
    /// 选择器栏切换后刷新系统信息页停留状态。
    /// </summary>
    /// <param name="sender">
    /// 选择器栏。
    /// </param>
    /// <param name="e">
    /// 选择变更。
    /// </param>
    private void OnHelpSelectionChanged(object sender, SelectionChangedEventArgs e)
        => SyncSystemInfoActive();

    /// <summary>
    /// 仅在帮助页且选中系统信息时启动主机信息刷新。
    /// </summary>
    private void SyncSystemInfoActive()
    {
        if (tabHelp is null || tbiSystem is null || ucSystem is null)
            return;

        var onSystem = _pageActive
            && tbiSystem.Visibility == Visibility.Visible
            && ReferenceEquals(tabHelp.SelectedItem, tbiSystem);
        ucSystem.SetActive(onSystem);
    }

    /// <summary>
    /// 按当前语言写入关于页签文案。
    /// </summary>
    /// <remarks>
    /// 文案为关于加 Directory.Build.props 的 Product，不走 ui.text.about。
    /// </remarks>
    public void ApplyAboutTab()
    {
        var label = TaktBrand.AboutMenuLabel;
        tbiAbout.Header = label;
        tbiAbout.Hint = label;
    }

    /// <summary>
    /// 加载后订阅主题与语言，并刷新关于页签。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 加载参数。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        TaktLocalizer.Changed += OnLanguageChanged;
        ApplyAboutTab();
        ApplyLocalizedContent();
        TaktButtonIcons.Apply(btnTerms);
        TaktButtonIcons.Apply(btnLicenseStatus);
        if (_pageActive)
            _ = LoadHelpAsync();
    }

    /// <summary>
    /// 卸载时取消主题与语言订阅。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 卸载参数。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        TaktThemeHelper.ThemeChanged -= OnThemeChanged;
        TaktLocalizer.Changed -= OnLanguageChanged;
    }

    /// <summary>
    /// 语言切换后刷新帮助正文、许可与关于。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnLanguageChanged(object? sender, EventArgs e)
    {
        ApplyAboutTab();
        ApplyLocalizedContent();
        _guideLoaded = false;
        if (_pageActive)
            _ = LoadHelpAsync();
    }

    /// <summary>
    /// 主题变更后刷新手册页主题。
    /// </summary>
    /// <param name="theme">
    /// 当前主题。
    /// </param>
    private void OnThemeChanged(ElementTheme theme)
        => _ = ApplyWebThemeAsync();

    /// <summary>
    /// 打开服务条款。
    /// </summary>
    /// <param name="sender">
    /// 服务条款按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private async void OnTermsClick(object sender, RoutedEventArgs e)
    {
        if (XamlRoot is null)
            return;
        await TaktGuideHelper.ShowTermsAsync(XamlRoot);
    }

    /// <summary>
    /// 打开许可状态。
    /// </summary>
    /// <param name="sender">
    /// 许可状态按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private async void OnLicenseStatusClick(object sender, RoutedEventArgs e)
    {
        if (XamlRoot is null)
            return;
        await TaktGuideHelper.ShowLicenseStatusAsync(XamlRoot);
    }

    /// <summary>
    /// 按当前语言写入许可、关于与按钮文案。
    /// </summary>
    private void ApplyLocalizedContent()
    {
        tbLicense.Text = TaktLocalizer.T(TaktBrand.LicenseSummary) + Environment.NewLine + Environment.NewLine
                         + TaktLocalizer
                             .T("ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message")
                             .Replace("{DateTime.Now:yyyy}", DateTime.Now.Year.ToString(), StringComparison.Ordinal);
        tbAboutProduct.Text = TaktLocalizer.T(TaktBrand.ProductName);
        tbAboutProject.Text = TaktLocalizer.T("ui.text.engineering.message") + TaktBrand.ProjectName;
        tbAboutVersion.Text = TaktLocalizer.Format("ui.text.versionversion.message", "Version", TaktAppCopyright.Version);
        tbAboutDeveloper.Text = TaktLocalizer.T("ui.text.developer.message") + TaktBrand.DeveloperName;
        tbAboutTagline.Text = TaktLocalizer.T(TaktBrand.Tagline);
        tbAboutSlogan.Text = TaktLocalizer.T(TaktBrand.Slogan);
        tbAboutCopyright.Text = TaktLocalizer
            .T("ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message")
            .Replace("{DateTime.Now:yyyy}", DateTime.Now.Year.ToString(), StringComparison.Ordinal);
        btnTerms.Content = TaktLocalizer.T("ui.text.termsofservice.message");
        btnLicenseStatus.Content = TaktLocalizer.T("ui.text.licensestatus.message");
    }

    /// <summary>
    /// 加载当前语言帮助文件。
    /// </summary>
    /// <returns>
    /// 加载完成的任务。
    /// </returns>
    private async Task LoadHelpAsync()
    {
        if (_guideLoaded)
            return;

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
            _guideLoaded = true;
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
