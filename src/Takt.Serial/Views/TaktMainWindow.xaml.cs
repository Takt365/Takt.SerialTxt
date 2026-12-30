// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktMainWindow.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：主窗口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Diagnostics;
using Newtonsoft.Json;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Constants;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Services;
using Takt.Serial.ViewModels;
using Takt.Serial.Composition;
using Takt.Serial.Controls;
using Takt.Serial.Localization;

namespace Takt.Serial.Views;

/// <summary>
/// 主窗口。
/// </summary>
public sealed partial class TaktMainWindow : Window
{
    private const double PaneOpenWidth = 240;
    private const double PaneCompactWidth = 72;
    private const int DefaultWidth = 1024;
    private const int DefaultHeight = 768;

    private static readonly JsonSerializerSettings ExitLogJsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private OverlappedPresenterState? _lastPresenterState;
    private bool _isCentering;
    private readonly TaktTrayIconService _tray;
    private bool _hidingToTray;

    /// <summary>
    /// 主窗体已关闭。
    /// </summary>
    /// <remarks>
    /// Closed 之后 AppWindow.Changed 与 SizeChanged 仍可能进入页眉同步。
    /// </remarks>
    private bool _windowClosed;

    /// <summary>
    /// 正在同步页眉。
    /// </summary>
    /// <remarks>
    /// 同步过程中改 Padding 会再次触发 SizeChanged，必须挡住重入。
    /// </remarks>
    private bool _syncingHeaderChrome;
    private readonly TaktLoginViewModel _loginViewModel;
    private readonly ITaktSerialTxtOperLogService _operLogService;
    private readonly TaktRuntimeSettings _runtime;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktSerialTxtCultureService _culture;
    private readonly Stopwatch _sessionWatch = Stopwatch.StartNew();
    private TaktHostInfoWindow? _userInfo;
    private bool _paneOpen = true;
    private bool _exitLogged;
    private string _exitMethod = "Close";
    private string _currentPageTag = "Home";
    /// <summary>
    /// 页面视图模型。
    /// </summary>

    public TaktMainViewModel ViewModel { get; }

    /// <summary>
    /// 构造主窗口。
    /// </summary>
    /// <param name="viewModel">
    /// 主窗体 ViewModel。
    /// </param>
    /// <param name="dialogs">
    /// 对话框。
    /// </param>
    /// <param name="loginViewModel">
    /// 登录信息。
    /// </param>
    /// <param name="operLogService">
    /// 操作日志。
    /// </param>
    /// <param name="runtime">
    /// 运行时连接配置。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    public TaktMainWindow(
        TaktMainViewModel viewModel,
        ITaktDialogService dialogs,
        TaktLoginViewModel loginViewModel,
        ITaktSerialTxtOperLogService operLogService,
        TaktRuntimeSettings runtime,
        ITaktRbacService rbac,
        ITaktSerialTxtCultureService culture)
    {
        ViewModel = viewModel;
        _loginViewModel = loginViewModel;
        _operLogService = operLogService;
        _runtime = runtime;
        _rbac = rbac;
        _culture = culture;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        Title = TaktLocalizer.T(TaktBrand.ProductName);
        tbAppTitle.Text = TaktLocalizer.T(TaktBrand.ProductName);
        ApplyUserNavToolTip();
        RefreshUserAvatar();
        _rbac.CurrentAvatarChanged += OnCurrentAvatarChanged;
        Activated += (_, _) => RefreshUserAvatar();
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(grdAppTitleBar);
        TaktTitleBarHelper.ApplyTallCaption(this);
        if (Content is FrameworkElement root)
        {
            root.Loaded += (_, _) =>
            {
                SyncHeaderChrome();
                RestoreCurrentPageSelection();
            };
            root.SizeChanged += (_, _) => SyncHeaderChrome();
        }

        grdAppTitleBar.SizeChanged += (_, _) => SyncHeaderChrome();
        grdHeaderBar.SizeChanged += (_, _) => SyncHeaderChrome();
        TaktChromePickerHelper.AttachCulture(btnCulture, flyCulture, _culture);
        TaktUiLocalizer.Attach(this);
        ApplyAboutMenu();
        TaktLocalizer.Changed += OnAboutCultureChanged;
        TaktChromePickerHelper.AttachTheme(btnTheme, icoTheme, flyTheme, mfiThemeLight, mfiThemeDark, null);
        tbAppTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
        SyncPaneColumn();
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-serial.ico");
        AppWindow.SetPresenter(AppWindowPresenterKind.Overlapped);
        if (TaktDocsScreenshotMode.Enabled)
        {
            SystemBackdrop = null;
            if (Content is Panel rootPanel)
                rootPanel.Background = new SolidColorBrush(Microsoft.UI.Colors.White);
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, DefaultWidth, DefaultHeight);
        if (AppWindow.Presenter is OverlappedPresenter startup)
            _lastPresenterState = startup.State;

        AppWindow.Changed += OnAppWindowChanged;
        _tray = new TaktTrayIconService(this, "Assets/takt-serial.ico");

        ucSettings.Attach(ViewModel.Download, _rbac);
        ucHelp.Attach(_rbac);
        ucLog.Attach(ViewModel.Log, _rbac);
        ucSchedule.Attach(ViewModel.Download);
        ucReport.Attach(ViewModel.Report);
        ucPerm.Attach(ViewModel.Perm, _rbac);
        ucLocale.Attach(ViewModel.Culture, ViewModel.Translation, _rbac);
        ucHelp.ApplyAboutTab();
        dialogs.Attach(this);
        ucHome.TileInvoked += OnHomeTileInvoked;
        ApplyMenuPerms();
        ShowPage("Home");
        DispatcherQueue.TryEnqueue(RestoreCurrentPageSelection);

        Closed += (_, _) =>
        {
            _windowClosed = true;
            AppWindow.Changed -= OnAppWindowChanged;
            _tray.Dispose();
            ucSettings.SetActive(false);
            ucHelp.SetActive(false);
            EnsureExitLogged(_exitMethod);
            TaktLocalizer.Changed -= OnAboutCultureChanged;
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            _rbac.CurrentAvatarChanged -= OnCurrentAvatarChanged;
            TaktWindowCloseHelper.TryClose(_userInfo);
            _userInfo = null;
        };
    }

    /// <summary>
    /// 退出程序。
    /// </summary>
    /// <param name="sender">
    /// 退出按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnExitClick(object sender, RoutedEventArgs e)
    {
        _exitMethod = "Exit";
        EnsureExitLogged("Exit");
        Close();
    }

    /// <summary>
    /// 写入退出操作日志，同一会话只写一次。
    /// </summary>
    /// <param name="operMethod">
    /// 退出方式，Close 或 Exit。
    /// </param>
    private void EnsureExitLogged(string operMethod)
    {
        if (_exitLogged)
            return;
        _exitLogged = true;

        var requestParam = JsonConvert.SerializeObject(new
        {
            source = operMethod,
            userDisplayName = _loginViewModel.UserDisplayName,
            machineName = _loginViewModel.MachineName,
            hostName = _loginViewModel.HostName,
            localIpv4Addresses = _loginViewModel.LocalIpv4Addresses,
            systemInfo = _loginViewModel.SystemInfo,
            osCulture = _loginViewModel.OsCulture,
            cpuName = _loginViewModel.CpuName,
            cpuId = _loginViewModel.CpuId,
            architecture = _loginViewModel.Architecture,
            frameworkDescription = _loginViewModel.FrameworkDescription,
            capturedAt = _loginViewModel.CapturedAtText,
            connection = TaktSecretSanitizer.Mask(_runtime.ConnectionString)
        }, ExitLogJsonOptions);

        _operLogService.Write("exit", operMethod, requestParam, """{"outcome":"success","message":"退出程序"}""", string.Empty, true, (int)_sessionWatch.ElapsedMilliseconds, true, _runtime.InitDb);
    }

    /// <summary>
    /// 展开或收窄左侧导航栏。
    /// </summary>
    /// <param name="sender">
    /// 导航栏开关按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnPaneToggleClick(object sender, RoutedEventArgs e)
    {
        _paneOpen = !_paneOpen;
        SyncPaneColumn();
    }

    /// <summary>
    /// 刷新标题栏系统按钮留白与页眉按钮可点击区域。
    /// </summary>
    /// <remarks>
    /// 最上方标题靠左，系统最小化、最大化、关闭靠右。语言、主题、退出在主窗体页眉。
    /// </remarks>
    private void SyncHeaderChrome()
    {
        if (_windowClosed || _syncingHeaderChrome)
            return;

        _syncingHeaderChrome = true;
        try
        {
            TaktTitleBarHelper.SyncTitleBar(this, grdAppTitleBar);
            TaktTitleBarHelper.SyncHeader(this, grdHeaderBar, btnPaneToggle, btnCulture, btnTheme, btnExit);
        }
        finally
        {
            _syncingHeaderChrome = false;
        }
    }

    /// <summary>
    /// 按展开状态同步导航栏宽度与底栏对齐。
    /// </summary>
    /// <remarks>
    /// 不关 IsPaneOpen：左栏 NavigationView 合上会丢图标；改为缩窄 OpenPaneLength。
    /// </remarks>
    private void SyncPaneColumn()
    {
        // 不关 IsPaneOpen：左栏 NavigationView 合上会丢图标；改为缩窄 OpenPaneLength
        var width = _paneOpen ? PaneOpenWidth : PaneCompactWidth;
        colPane.Width = new GridLength(width);
        SyncHeaderChrome();
        navRoot.IsPaneOpen = true;
        navRoot.OpenPaneLength = width;
        navRoot.CompactPaneLength = PaneCompactWidth;
        btnPaneToggle.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        btnPaneToggle.Padding = _paneOpen
            ? new Thickness(12, 0, 0, 0)
            : new Thickness(0);
        btnUserNav.HorizontalContentAlignment = _paneOpen
            ? HorizontalAlignment.Left
            : HorizontalAlignment.Center;
        btnUserNav.Padding = _paneOpen
            ? new Thickness(12, 10, 0, 10)
            : new Thickness(0, 10, 0, 10);
    }

    /// <summary>
    /// 打开当前用户与本机信息。
    /// </summary>
    /// <param name="sender">
    /// 底栏用户按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnUserFooterClick(object sender, RoutedEventArgs e)
    {
        RestoreCurrentPageSelection();
        ShowUserInfo();
    }

    /// <summary>
    /// 主题变更后刷新主题图标下拉与标题色。
    /// </summary>
    /// <param name="_">
    /// 当前主题。
    /// </param>
    private void OnThemeChanged(ElementTheme _)
    {
        TaktChromePickerHelper.SyncTheme(btnTheme, icoTheme, mfiThemeLight, mfiThemeDark);
        tbAppTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
        tbPageTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
    }

    /// <summary>
    /// 左侧菜单点击后校验权限并切页。
    /// </summary>
    /// <param name="sender">
    /// 导航栏。
    /// </param>
    /// <param name="args">
    /// 点击的菜单项。
    /// </param>
    private void OnNavigationItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
    {
        if (args.InvokedItemContainer is not NavigationViewItem { Tag: string tag })
            return;

        if (tag == "Culture")
        {
            if (!HasLocaleAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Download.ShowScheduleMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuLocale);
                return;
            }
        }
        else if (tag == "Settings")
        {
            if (!HasSettingsAccess())
            {
                RestoreCurrentPageSelection();
                ViewModel.Download.ShowScheduleMessage("ui.text.thecurrentuserdoesnothavepermission.message" + TaktPermCodes.MenuSettings);
                return;
            }
        }
        else
        {
            var menuCode = TaktPermCodes.MenuCodeForTag(tag);
            if (menuCode is not null && !_rbac.Has(menuCode))
            {
                RestoreCurrentPageSelection();
                ViewModel.Download.ShowScheduleMessage("ui.text.thecurrentuserdoesnothavepermission.message" + menuCode);
                return;
            }
        }

        ShowPage(tag);
    }

    /// <summary>
    /// 系统设置菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有系统设置、FTP 服务器、工作目录、系统参数或密码管理菜单权限时为 true。
    /// </returns>
    private bool HasSettingsAccess()
        => _rbac.Has(TaktPermCodes.MenuSettings)
            || _rbac.Has(TaktPermCodes.MenuFtp)
            || _rbac.Has(TaktPermCodes.MenuDirs)
            || _rbac.Has(TaktPermCodes.MenuParams)
            || _rbac.Has(TaktPermCodes.MenuPasswords);

    /// <summary>
    /// 本地化菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有本地化、语言或翻译菜单权限时为 true。
    /// </returns>
    private bool HasLocaleAccess()
        => _rbac.Has(TaktPermCodes.MenuLocale)
            || _rbac.Has(TaktPermCodes.MenuCulture)
            || _rbac.Has(TaktPermCodes.MenuTranslation);

    /// <summary>
    /// 身份认证菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有身份认证或其子菜单权限时为 true。
    /// </returns>
    private bool HasIdentityAccess()
        => _rbac.Has(TaktPermCodes.MenuPerm)
            || _rbac.Has(TaktPermCodes.MenuUser)
            || _rbac.Has(TaktPermCodes.MenuCatalog)
            || _rbac.Has(TaktPermCodes.MenuRole)
            || _rbac.Has(TaktPermCodes.MenuUserRole)
            || _rbac.Has(TaktPermCodes.MenuRoleMenu);

    /// <summary>
    /// 系统日志菜单是否可见。
    /// </summary>
    /// <returns>
    /// 拥有系统日志或其子菜单权限时为 true。
    /// </returns>
    private bool HasLogAccess()
        => _rbac.Has(TaktPermCodes.MenuLog)
            || _rbac.Has(TaktPermCodes.MenuLogOper)
            || _rbac.Has(TaktPermCodes.MenuLogProcess)
            || _rbac.Has(TaktPermCodes.MenuLogRun);

    /// <summary>
    /// 按当前用户权限显示或隐藏菜单。
    /// </summary>
    private void ApplyMenuPerms()
    {
        nviSettings.Visibility = HasSettingsAccess() ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.ApplyTabPerms();
        ucHelp.ApplyTabPerms();
        ucLog.ApplyTabPerms();
        ucPerm.ApplyTabPerms();
        nviLog.Visibility = HasLogAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviSchedule.Visibility = _rbac.Has(TaktPermCodes.MenuSchedule) ? Visibility.Visible : Visibility.Collapsed;
        nviReport.Visibility = _rbac.Has(TaktPermCodes.MenuReport) ? Visibility.Visible : Visibility.Collapsed;
        nviPerm.Visibility = HasIdentityAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviCulture.Visibility = HasLocaleAccess() ? Visibility.Visible : Visibility.Collapsed;
        nviHelp.Visibility = Visibility.Visible;
        nviHome.Visibility = Visibility.Visible;
        RefreshHomeTiles();
    }

    /// <summary>
    /// 主页快捷入口：菜单标记与卡片说明原文。
    /// </summary>
    /// <remarks>
    /// 固定三个，按此顺序排列。说明原文经 TaktLocalizer 翻译。
    /// </remarks>
    private static readonly (string Tag, string Description)[] HomeQuickTiles =
    [
        ("Schedule", "ui.text.homeschedule.message"),
        ("Log", "ui.text.homelog.message"),
        ("Settings", "ui.text.homesettings.message")
    ];

    /// <summary>
    /// 主页横幅卡片：菜单标记与卡片说明原文。
    /// </summary>
    /// <remarks>
    /// 固定四个：身份认证、本地化、系统日志、系统帮助，按此顺序排列。说明原文经 TaktLocalizer 翻译。
    /// </remarks>
    private static readonly (string Tag, string Description)[] HomeHeaderTiles =
    [
        ("Perm", "ui.text.homeauth.message"),
        ("Culture", "ui.text.homelocalization.message"),
        ("Log", "ui.text.homelog.message"),
        ("Help", "ui.text.homemanual.message")
    ];

    /// <summary>
    /// 重建主页横幅卡片与快捷入口卡片。
    /// </summary>
    /// <remarks>
    /// 无权限而隐藏的菜单不出现在主页。
    /// </remarks>
    private void RefreshHomeTiles()
    {
        ucHome.SetHeaderTiles(ResolveHomeTiles(HomeHeaderTiles));
        ucHome.SetTiles(ResolveHomeTiles(HomeQuickTiles));
    }

    /// <summary>
    /// 把菜单标记换成可见菜单项与翻译后的说明。
    /// </summary>
    /// <param name="tiles">
    /// 菜单标记与说明原文。
    /// </param>
    /// <returns>
    /// 可见菜单项与说明。
    /// </returns>
    private List<(NavigationViewItem Item, string Description)> ResolveHomeTiles(IEnumerable<(string Tag, string Description)> tiles)
        => [.. tiles
            .Select(tile => (Item: FindMenuItem(tile.Tag), Description: TaktLocalizer.T(tile.Description)))
            .Where(tile => tile.Item is { Visibility: Visibility.Visible })
            .Select(tile => (tile.Item!, tile.Description))];

    /// <summary>
    /// 主页卡片点击后切到对应页并同步左侧选中。
    /// </summary>
    /// <param name="sender">
    /// 主页。
    /// </param>
    /// <param name="tag">
    /// 目标页面标记。
    /// </param>
    private void OnHomeTileInvoked(object? sender, string tag)
    {
        var item = FindMenuItem(tag);
        if (item is null)
            return;
        navRoot.SelectedItem = item;
        ShowPage(tag);
    }
    /// <summary>
    /// 当前头像变更后刷新底栏。
    /// </summary>
    /// <param name="sender">
    /// 权限服务。
    /// </param>
    /// <param name="args">
    /// 事件参数。
    /// </param>
    private void OnCurrentAvatarChanged(object? sender, EventArgs args)
        => RefreshUserAvatar();

    /// <summary>
    /// 用当前用户头像刷新底栏。空路径显示默认图标。
    /// </summary>
    private void RefreshUserAvatar()
        => ucUserAvatar.Avatar = _rbac.CurrentAvatar ?? string.Empty;

    /// <summary>
    /// 显示当前用户与本机信息窗。
    /// </summary>
    private void ShowUserInfo()
    {
        if (_userInfo is null)
        {
            _userInfo = new TaktHostInfoWindow(_loginViewModel);
            _userInfo.Closed += (_, _) => _userInfo = null;
        }

        TaktWindowPlacementHelper.ShowAboveOwner(_userInfo, this);
    }

    /// <summary>
    /// 切换到指定页面并刷新页眉标题。
    /// </summary>
    /// <param name="tag">
    /// 页面标记，例如 Schedule、Settings。
    /// </param>
    private void ShowPage(string tag)
    {
        ucHome.Visibility = tag == "Home" ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.Visibility = tag == "Settings" ? Visibility.Visible : Visibility.Collapsed;
        ucSettings.SetActive(tag == "Settings");
        ucLog.Visibility = tag == "Log" ? Visibility.Visible : Visibility.Collapsed;
        ucSchedule.Visibility = tag == "Schedule" ? Visibility.Visible : Visibility.Collapsed;
        ucReport.Visibility = tag == "Report" ? Visibility.Visible : Visibility.Collapsed;
        ucPerm.Visibility = tag == "Perm" ? Visibility.Visible : Visibility.Collapsed;
        ucLocale.Visibility = tag == "Culture" ? Visibility.Visible : Visibility.Collapsed;
        ucHelp.Visibility = tag == "Help" ? Visibility.Visible : Visibility.Collapsed;
        ucHelp.SetActive(tag == "Help");
        if (tag == "Log")
            Takt.Serial.Controls.TaktWaitOverlay.DeferLoad(ucLog, () => ViewModel.Log.EnsureLoadedAsync());
        if (tag == "Perm")
            Takt.Serial.Controls.TaktWaitOverlay.DeferLoad(ucPerm, () => ViewModel.Perm.EnsureLoadedAsync());
        if (tag == "Culture")
            Takt.Serial.Controls.TaktWaitOverlay.DeferLoad(ucLocale, ucLocale.EnsureLoaded);

        _currentPageTag = tag;
        ApplyPageHeaderTitle(tag);
        SelectMenuItem(tag);
    }

    /// <summary>
    /// 按页面标记选中左侧对应菜单项。
    /// </summary>
    /// <param name="tag">
    /// 页面标记，例如 Home、Schedule。
    /// </param>
    /// <remarks>
    /// 找不到菜单项时保持当前选中。登录后与切页后都把选中落到菜单项。
    /// </remarks>
    private void SelectMenuItem(string tag)
    {
        var item = FindMenuItem(tag);
        if (item is null)
            return;
        navRoot.SelectedItem = item;
        item.IsSelected = true;
    }

    /// <summary>
    /// 把主窗体页眉左侧标题写成当前选中菜单文案。
    /// </summary>
    /// <param name="tag">
    /// 当前页面标记，例如 Schedule、Settings。
    /// </param>
    /// <remarks>
    /// 标题取对应 NavigationViewItem 的 Content，语言切换后随菜单文案刷新。
    /// </remarks>
    private void ApplyPageHeaderTitle(string tag)
    {
        tbPageTitle.Text = FindMenuItem(tag)?.Content?.ToString() ?? string.Empty;
        tbPageTitle.Foreground = TaktThemeHelper.GetTextPrimaryBrush();
    }

    /// <summary>
    /// 按页面标记查找菜单项，包含帮助下级。
    /// </summary>
    /// <param name="tag">
    /// 页面或帮助菜单标记。
    /// </param>
    /// <returns>
    /// 匹配的菜单项；没有则为 null。
    /// </returns>
    private NavigationViewItem? FindMenuItem(string tag)
    {
        foreach (var entry in navRoot.MenuItems)
        {
            if (entry is not NavigationViewItem item)
                continue;
            if (item.Tag as string == tag)
                return item;
            foreach (var child in item.MenuItems)
            {
                if (child is NavigationViewItem childItem && childItem.Tag as string == tag)
                    return childItem;
            }
        }

        return null;
    }

    /// <summary>
    /// 无权限时把左侧选中恢复到当前页。
    /// </summary>
    private void RestoreCurrentPageSelection()
    {
        if (ucSettings.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviSettings;
        else if (ucLog.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviLog;
        else if (ucPerm.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviPerm;
        else if (ucLocale.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviCulture;
        else if (ucHelp.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviHelp;
        else if (ucSchedule.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviSchedule;
        else if (ucReport.Visibility == Visibility.Visible)
            navRoot.SelectedItem = nviReport;
        else
            navRoot.SelectedItem = nviHome;
    }

    /// <summary>
    /// 窗体尺寸或最大化状态变化后刷新页眉，并在还原时重新居中。
    /// </summary>
    /// <param name="sender">
    /// 应用窗体。
    /// </param>
    /// <param name="args">
    /// 变化参数。
    /// </param>
    private void OnAppWindowChanged(AppWindow sender, AppWindowChangedEventArgs args)
    {
        if (_windowClosed)
            return;

        if (args.DidSizeChange || args.DidPositionChange || args.DidPresenterChange || args.DidVisibilityChange)
            SyncHeaderChrome();
        if (sender.Presenter is not OverlappedPresenter presenter)
            return;

        var state = presenter.State;
        if (!_hidingToTray
            && !_tray.IsHiddenToTray
            && !TaktDocsScreenshotMode.Enabled
            && state == OverlappedPresenterState.Minimized)
        {
            HideMainWindowToTray();
            return;
        }

        var leftMaximized = _lastPresenterState == OverlappedPresenterState.Maximized
                            && state == OverlappedPresenterState.Restored;
        _lastPresenterState = state;
        if (!leftMaximized || _isCentering)
            return;

        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Normal, () =>
        {
            if (_isCentering || _windowClosed)
                return;
            if (AppWindow.Presenter is not OverlappedPresenter current
                || current.State != OverlappedPresenterState.Restored)
                return;
            _isCentering = true;
            try
            {
                TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, DefaultWidth, DefaultHeight);
            }
            finally
            {
                _isCentering = false;
            }
        });
    }

    /// <summary>
    /// 按当前语言写入「关于」页签文案。
    /// </summary>
    /// <remarks>
    /// 文案为关于加 Directory.Build.props 的 Product，不走 ui.text.about。
    /// </remarks>
    private void ApplyAboutMenu()
        => ucHelp.ApplyAboutTab();

    /// <summary>
    /// 语言切换后刷新关于页签、页眉标题与主页卡片。
    /// </summary>
    /// <remarks>
    /// 主页卡片取菜单文案，排到低优先级等菜单文案先刷新。
    /// </remarks>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnAboutCultureChanged(object? sender, EventArgs e)
    {
        ApplyAboutMenu();
        ApplyPageHeaderTitle(_currentPageTag);
        ApplyUserNavToolTip();
        Title = TaktLocalizer.T(TaktBrand.ProductName);
        tbAppTitle.Text = TaktLocalizer.T(TaktBrand.ProductName);
        _tray.RefreshTip();
        DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () =>
        {
            if (!_windowClosed)
                RefreshHomeTiles();
        });
    }

    /// <summary>
    /// 最小化后隐藏主窗口并放入通知区域。
    /// </summary>
    private void HideMainWindowToTray()
    {
        _hidingToTray = true;
        try
        {
            _tray.HideToTray(_lastPresenterState == OverlappedPresenterState.Maximized);
        }
        finally
        {
            _hidingToTray = false;
        }
    }

    /// <summary>
    /// 按当前语言刷新底栏用户按钮提示。
    /// </summary>
    /// <remarks>
    /// 没有显示名称时绑定 ui.text.currentloggedinuserandmachineinformation.hint。
    /// </remarks>
    private void ApplyUserNavToolTip()
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(_loginViewModel.UserDisplayName))
        {
            TaktCultureDictionary.Bind(
                btnUserNav,
                ToolTipService.ToolTipProperty,
                "ui.text.currentloggedinuserandmachineinformation.hint");
            return;
        }

        ToolTipService.SetToolTip(
            btnUserNav,
            _loginViewModel.UserDisplayName + " / " + _loginViewModel.SystemUserName);
    }
}
