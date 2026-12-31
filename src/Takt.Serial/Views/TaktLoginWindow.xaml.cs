// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktLoginWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：启动登录窗：回车登录。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.ViewModels;
using Windows.System;
using Takt.Serial.Composition;
using Takt.Serial.Controls;
using Takt.Serial.Services;
using Takt.Serial.Localization;

namespace Takt.Serial.Views;

/// <summary>
/// 启动登录窗体。
/// </summary>
public sealed partial class TaktLoginWindow : Window
{
    /// <summary>
    /// 登录是否已结束。
    /// </summary>
    private bool _completed;

    /// <summary>
    /// 本机信息窗。
    /// </summary>
    private TaktHostInfoWindow? _hostInfo;

    /// <summary>
    /// 语言服务。
    /// </summary>
    private readonly ITaktSerialTxtCultureService _culture;

    /// <summary>
    /// 登录结束；true=成功。
    /// </summary>
    public event Action<bool>? LoginCompleted;

    /// <summary>
    /// 绑定的 ViewModel。
    /// </summary>
    public TaktLoginViewModel ViewModel { get; }

    /// <summary>
    /// 产品名（登录品牌区）。
    /// </summary>
    public string ProductName => TaktLocalizer.T(TaktBrand.ProductName);

    /// <summary>
    /// 品牌副标。
    /// </summary>
    public string Tagline => TaktBrand.Tagline;

    /// <summary>
    /// 品牌口号。
    /// </summary>
    public string Slogan => TaktBrand.Slogan;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="viewModel">
    /// 登录 ViewModel。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    public TaktLoginWindow(TaktLoginViewModel viewModel, ITaktSerialTxtCultureService culture)
    {
        ViewModel = viewModel;
        _culture = culture;
        InitializeComponent();
        ViewModel.PropertyChanged += OnLoginViewModelPropertyChanged;
        TaktThemeHelper.Register(this);
        if (Content is FrameworkElement root)
        {
            root.Loaded += (_, _) =>
            {
                TaktThemeHelper.Reapply(this);
                txtUserName.Focus(FocusState.Programmatic);
                if (!TaktStringHelper.IsNullOrEmpty(txtUserName.Text))
                    txtUserName.SelectAll();
            };
        }
        Title = AppendProductName(Title);
        barAppTitle.Title = Title;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(barAppTitle);
        TaktChromePickerHelper.AttachCulture(btnCulture, flyCulture, _culture);
        TaktUiLocalizer.Attach(this);
        ApplyAboutTooltip();
        TaktLocalizer.Changed += OnAboutCultureChanged;
        TaktChromePickerHelper.AttachTheme(btnTheme, icoTheme, flyTheme, mfiThemeLight, mfiThemeDark, this);
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-serial.ico");
        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Microsoft.UI.Xaml.Controls.Panel rootPanel)
                rootPanel.Background = new Microsoft.UI.Xaml.Media.SolidColorBrush(Microsoft.UI.Colors.White);
        }

        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.55, 0.66);
        ViewModel.CloseRequested += accepted =>
        {
            _completed = true;
            LoginCompleted?.Invoke(accepted);
        };
        ViewModel.ShowHostInfoRequested += () =>
        {
            if (_hostInfo is null)
            {
                _hostInfo = new TaktHostInfoWindow(ViewModel);
                _hostInfo.Closed += (_, _) => _hostInfo = null;
            }

            TaktWindowPlacementHelper.ShowAboveOwner(_hostInfo, this);
        };
        Closed += (_, _) =>
        {
            TaktLocalizer.Changed -= OnAboutCultureChanged;
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            TaktWindowCloseHelper.TryClose(_hostInfo);
            _hostInfo = null;
            ViewModel.EnsureFailureLoggedOnAbort();
            if (!_completed)
                LoginCompleted?.Invoke(false);
        };
    }

    /// <summary>
    /// 主题变更后刷新主题图标下拉。
    /// </summary>
    /// <param name="_">
    /// 当前主题。
    /// </param>
    private void OnThemeChanged(ElementTheme _) =>
        TaktChromePickerHelper.SyncTheme(btnTheme, icoTheme, mfiThemeLight, mfiThemeDark);

    /// <summary>
    /// 用户编码或系统用户框回车：执行登录。
    /// </summary>
    /// <param name="sender">
    /// 用户编码输入框。
    /// </param>
    /// <param name="e">
    /// 按键事件。
    /// </param>
    /// <summary>
    /// 登录状态变化时显示或隐藏加载遮罩。
    /// </summary>
    /// <param name="sender">
    /// 登录 ViewModel。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private void OnLoginViewModelPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TaktLoginViewModel.LoginProgressText))
        {
            if (ViewModel.IsBusy && !string.IsNullOrWhiteSpace(ViewModel.LoginProgressText))
                ucWait.Message = ViewModel.LoginProgressText;
            return;
        }

        if (e.PropertyName == nameof(TaktLoginViewModel.UserNameError))
        {
            if (string.IsNullOrEmpty(ViewModel.UserNameError))
            {
                txtUserName.ClearValue(Control.BorderBrushProperty);
                txtUserName.ClearValue(Control.BorderThicknessProperty);
            }
            else
            {
                txtUserName.BorderBrush = tbUserNameError.Foreground;
                txtUserName.BorderThickness = new Thickness(1);
            }

            return;
        }

        if (e.PropertyName != nameof(TaktLoginViewModel.IsBusy))
            return;

        var busy = ViewModel.IsBusy;
        txtUserName.IsEnabled = !busy;
        chkRememberLoginUser.IsEnabled = !busy;
        btnLogin.IsEnabled = !busy;
        btnCancel.IsEnabled = !busy;
        if (busy)
            ucWait.Show(TaktLocalizer.T("ui.text.signing.status"));
        else
            _ = ucWait.HideAsync();
    }

    private void OnLoginEnterKeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key != VirtualKey.Enter)
            return;
        e.Handled = true;
        if (ViewModel.LoginCommand.CanExecute(null))
            ViewModel.LoginCommand.Execute(null);
    }

    /// <summary>
    /// 在已翻译标题后追加产品名。
    /// </summary>
    /// <param name="title">
    /// 当前标题。
    /// </param>
    /// <returns>
    /// 带产品名的标题。
    /// </returns>
    private static string AppendProductName(string? title)
    {
        var text = TaktStringHelper.IsNullOrWhiteSpace(title) ? TaktLocalizer.T("ui.text.signin.title") : title;
        const string sep = " — ";
        if (text.Contains(sep, StringComparison.Ordinal))
            return text;
        return text + sep + TaktLocalizer.T(TaktBrand.ProductName);
    }

    /// <summary>
    /// 按当前语言写入关于按钮提示。
    /// </summary>
    /// <remarks>
    /// 提示为关于加 Directory.Build.props 的 Product。
    /// </remarks>
    private void ApplyAboutTooltip()
        => ToolTipService.SetToolTip(btnAboutHost, TaktBrand.AboutMenuLabel);

    /// <summary>
    /// 语言切换后刷新关于按钮提示。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnAboutCultureChanged(object? sender, EventArgs e) => ApplyAboutTooltip();
}
