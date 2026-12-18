using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Takt.Infrastructure.DependencyInjection;
using Takt.Infrastructure.Logging;
using Takt.Models.Options;
using Takt.Services.DependencyInjection;
using Takt.Wpf.Composition;
using Takt.Wpf.Helpers;
using Takt.Wpf.Scheduling;
using Takt.Wpf.Services;
using Takt.Wpf.Views;

namespace Takt.Wpf;

public partial class TaktApp : Application
{
    private ServiceProvider? _services;
    private TaktLoginWindow? _loginWindow;
    private TaktMainWindow? _mainWindow;

    public TaktApp()
    {
        TaktThemeHelper.Initialize();
        TaktThemeHelper.ApplyApplicationThemeBeforeInit();
        InitializeComponent();
        UnhandledException += OnUnhandledException;
    }

    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        if (!TaktMemoryGuard.IsResourceExhausted(e.Exception))
            return;

        e.Handled = true;
        try
        {
            TaktMemoryGuard.ReleasePressure();
            Serilog.Log.Error(e.Exception, "未捕获资源耗尽");
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "处理未捕获资源耗尽时二次失败");
        }
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        TaktDocsScreenshotMode.Initialize();
        TaktThemeHelper.Initialize();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        TaktSerilogBootstrap.Initialize(configuration);

        var dbOptions = new TaktDbOptions();
        configuration.GetSection(TaktDbOptions.SectionName).Bind(dbOptions);
        var serialOptions = new TaktSerialOptions();
        configuration.GetSection(TaktSerialOptions.SectionName).Bind(serialOptions);

        var runtime = new TaktRuntimeSettings
        {
            ConnectionString = configuration.GetConnectionString(TaktDbOptions.DefaultConnectionName) ?? string.Empty,
            InitDb = dbOptions.InitDb
        };

        var services = new ServiceCollection();
        services.AddSingleton(configuration);
        services.AddSingleton(dbOptions);
        services.AddSingleton(serialOptions);
        services.AddSingleton(runtime);
        services.AddTaktInfrastructure();
        services.AddTaktServices();
        services.AddTaktWpf();
        _services = services.BuildServiceProvider();

        _loginWindow = _services.GetRequiredService<TaktLoginWindow>();
        _loginWindow.LoginCompleted += OnLoginCompleted;
        _loginWindow.Activate();
    }

    private async void OnLoginCompleted(bool success)
    {
        if (_loginWindow is not null)
            _loginWindow.LoginCompleted -= OnLoginCompleted;

        if (!success || _services is null || _loginWindow is null)
        {
            TaktWindowCloseHelper.TryClose(_loginWindow);
            _loginWindow = null;
            ExitApp();
            return;
        }

        // 已有目录记录则直接沿用；仅首次（无记录）才弹出选择器。
        string root;
        string download;
        string backup;
        if (TaktDataRootHelper.TryLoadSaved(out root, out download, out backup, out _))
        {
            Serilog.Log.Information("沿用已保存数据根目录 Root={Root} Download={Download} Backup={Backup}", root, download, backup);
        }
        else
        {
            var picked = await TaktDataRootHelper.PickRootAsync(_loginWindow);
            if (string.IsNullOrWhiteSpace(picked))
            {
                TaktWindowCloseHelper.TryClose(_loginWindow);
                _loginWindow = null;
                ExitApp();
                return;
            }

            if (!TaktDataRootHelper.TryApply(picked, out root, out download, out backup, out var error))
            {
                Serilog.Log.Warning("数据根目录无效：{Error}", error);
                TaktWindowCloseHelper.TryClose(_loginWindow);
                _loginWindow = null;
                ExitApp();
                return;
            }

            TaktDataRootHelper.SaveDirs(root, download, backup);
            Serilog.Log.Information("首次选定数据根目录 Root={Root} Download={Download} Backup={Backup}", root, download, backup);
        }

        var serialOptions = _services.GetRequiredService<TaktSerialOptions>();
        serialOptions.DownloadDirectory = download;
        serialOptions.BackupDirectory = backup;
        TaktDataRootHelper.SaveDirs(root, download, backup);

        _services.GetRequiredService<TaktUiDispatch>().Capture();

        _mainWindow = _services.GetRequiredService<TaktMainWindow>();
        _mainWindow.Closed += OnMainWindowClosed;
        _mainWindow.Activate();
        TaktWindowCloseHelper.TryClose(_loginWindow);
        _loginWindow = null;
    }

    private void OnMainWindowClosed(object sender, WindowEventArgs args)
    {
        if (_mainWindow is not null)
            _mainWindow.Closed -= OnMainWindowClosed;
        _mainWindow = null;
        ExitApp();
    }

    private void StopHangfire()
    {
        if (_services is null)
            return;

        _services.GetService<TaktHangfireScheduler>()?.Stop();
    }

    private void ExitApp()
    {
        StopHangfire();
        _services?.Dispose();
        TaktSerilogBootstrap.Close();
        Current.Exit();
    }
}
