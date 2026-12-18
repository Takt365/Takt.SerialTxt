using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Wpf.Helpers;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Views;

public sealed partial class TaktLoginWindow : Window
{
    private bool _completed;
    private bool _themeSwitchSyncing;
    private TaktHostInfoWindow? _hostInfo;

    public event Action<bool>? LoginCompleted;

    public TaktLoginViewModel ViewModel { get; }

    public string ProductName => TaktBrand.ProductName;

    public string Tagline => TaktBrand.Tagline;

    public string Slogan => TaktBrand.Slogan;

    public TaktLoginWindow(TaktLoginViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        TaktThemeHelper.Register(this);
        if (Content is FrameworkElement root)
            root.Loaded += (_, _) => TaktThemeHelper.Reapply(this);
        Title = $"登录 — {TaktBrand.ProductName}";
        AppTitleBar.Title = Title;
        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        SyncThemeSwitch();
        TaktThemeHelper.ThemeChanged += OnThemeChanged;
        AppWindow.SetIcon("Assets/takt-serial.ico");
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.IsMinimizable = false;
            presenter.IsMaximizable = false;
            presenter.IsResizable = false;
        }

        TaktWindowPlacementHelper.CenterOnWorkArea(AppWindow, 0.55);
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
            TaktThemeHelper.ThemeChanged -= OnThemeChanged;
            TaktWindowCloseHelper.TryClose(_hostInfo);
            _hostInfo = null;
            ViewModel.EnsureFailureLoggedOnAbort();
            if (!_completed)
                LoginCompleted?.Invoke(false);
        };
    }

    private void OnThemeChanged(ElementTheme _) => SyncThemeSwitch();

    private void SyncThemeSwitch()
    {
        _themeSwitchSyncing = true;
        ThemeSwitch.IsOn = TaktThemeHelper.Current == ElementTheme.Dark;
        ThemeSwitch.OnContent = null;
        ThemeSwitch.OffContent = null;
        _themeSwitchSyncing = false;
        ToolTipService.SetToolTip(ThemeSwitch, ThemeSwitch.IsOn ? "当前：暗黑" : "当前：明亮");
    }

    private void OnThemeSwitchToggled(object sender, RoutedEventArgs e)
    {
        if (_themeSwitchSyncing)
            return;
        TaktThemeHelper.SetTheme(ThemeSwitch.IsOn ? ElementTheme.Dark : ElementTheme.Light);
        TaktThemeHelper.Reapply(this);
    }
}
