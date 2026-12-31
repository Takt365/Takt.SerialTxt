// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial
// 文件名称：TaktApp.xaml.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：应用入口：登录 → 主窗。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.DependencyInjection;
using Takt.Infrastructure.Logging;
using Takt.Infrastructure.Security;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Models.Repositories;
using Takt.Services.DependencyInjection;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Composition;
using Takt.Serial.Scheduling;
using Takt.Serial.Services;
using Takt.Serial.Views;

using Takt.Models.Ports;
using Takt.Services.Implementations.Auth;
using Takt.Serial.Localization;

namespace Takt.Serial;

/// <summary>
/// 应用程序入口。
/// </summary>
public partial class TaktApp : Application
{
    private ServiceProvider? _services;
    private TaktLoginWindow? _loginWindow;
    private TaktMainWindow? _mainWindow;
    private string? _startupError;

    /// <summary>
    /// DI 根。
    /// </summary>
    /// <remarks>
    /// 登录前完成注册，供页面解析本机信息服务。
    /// </remarks>
    public static IServiceProvider Services { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktApp()
    {
        TaktThemeHelper.Initialize();
        TaktThemeHelper.ApplyApplicationThemeBeforeInit();
        InitializeComponent();
        UnhandledException += OnUnhandledException;
        TaktExceptionGuard.RegisterDomainHandlers();
    }

    /// <summary>
    /// 处理界面未捕获异常。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 异常参数。
    /// </param>
    /// <remarks>
    /// 记录日志后标记 Handled=true，进程继续运行。
    /// </remarks>
    private void OnUnhandledException(object sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
        => TaktExceptionGuard.HandleUi(e);

    /// <summary>
    /// 启动登录窗并绑定配置。
    /// </summary>
    /// <param name="args">
    /// 启动参数。
    /// </param>
    /// <remarks>
    /// ConnectionStrings 的 Password 为 Windows DPAPI（CurrentUser）Base64 密文，写入运行时前解密。
    /// </remarks>
    protected override async void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
        TaktDocsScreenshotMode.Initialize();
        TaktThemeHelper.Initialize();

        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var securityOptions = new TaktSecurityOptions();
        configuration.GetSection(TaktSecurityOptions.SectionName).Bind(securityOptions);
        TaktSecurityRuntime.Apply(securityOptions);
        TaktConfigGuard.EnsureSafePairs(configuration.AsEnumerable());

        TaktSerilogBootstrap.Initialize(configuration);

        var dbOptions = new TaktDbOptions();
        configuration.GetSection(TaktDbOptions.SectionName).Bind(dbOptions);
        var serialOptions = new TaktSerialOptions();
        configuration.GetSection(TaktSerialOptions.SectionName).Bind(serialOptions);

        var startupSecrets = await ResolveStartupPasswordsAsync(
            dbOptions.DbType,
            TaktDbOptions.RequireConnectionString(
                dbOptions.DbType,
                configuration.GetConnectionString(TaktDbOptions.GetConnectionName(dbOptions.DbType))));
        if (startupSecrets.Rebound)
        {
            Serilog.Log.Information("启动密码已按当前 Windows 用户重新加密，等待重新打开程序");
            await TaktStartupDialogHelper.ShowInfoAsync(
                "ui.text.dialoginfo.title",
                "ui.text.dialogpasswordsverified.success",
                "ui.text.dialogreopenprogram.message");
            ExitApp();
            return;
        }

        dbOptions.ConnectionString = startupSecrets.ConnectionString;

        var runtime = new TaktRuntimeSettings
        {
            ConnectionString = dbOptions.ConnectionString,
            InitDb = dbOptions.InitDb
        };

        var services = new ServiceCollection();
        services.AddSingleton<IConfiguration>(configuration);
        services.AddSingleton(dbOptions);
        services.AddSingleton(serialOptions);
        services.AddSingleton(securityOptions);
        services.AddSingleton(runtime);
        services.AddTaktInfrastructure();
        services.AddTaktServices();
        services.AddTaktSerial();
        _services = services.BuildServiceProvider();
        Services = _services;
        var translation = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktSerialTxtTranslationService>();
        var culture = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktSerialTxtCultureService>();
        Serilog.Log.Information("开始读取本机信息");
        var host = _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktHostInfoService>().GetCurrent();
        Serilog.Log.Information("本机信息读取完成 Machine={Machine}", host.MachineName);
        culture.PrepareLocalCatalog(host.OsUiCulture);
        translation.PrepareLocalCatalog();
        TaktLocalizer.Bind(translation, culture);
        TaktCultureDictionary.Attach(translation, culture);
        TaktExceptionGuard.BindStatus(_services.GetService<ITaktAppStatusService>());

        if (!InitializeDatabase())
        {
            await TaktStartupDialogHelper.ShowErrorAsync(
                "ui.text.databaseinitializationfailed.error",
                TaktStringHelper.IsNullOrWhiteSpace(_startupError) ? "ui.text.databaseinitializationfailed.error" : _startupError);
            ExitApp();
            return;
        }

        _loginWindow = _services.GetRequiredService<TaktLoginWindow>();
        _loginWindow.LoginCompleted += OnLoginCompleted;
        _loginWindow.Activate();
        Serilog.Log.Information("登录界面已打开");
        }
        catch (Exception ex)
        {
            try
            {
                Serilog.Log.Error(ex, "启动失败");
            }
            catch
            {
            }

            await TaktStartupDialogHelper.ShowErrorAsync("ui.text.startupfailed.error", ex.Message);
            ExitApp();
        }
    }

    /// <summary>
    /// 解密数据库、FTP 与邮件密码。当前用户解不开时，在同一个对话框中一次输入后再重新加密。
    /// </summary>
    /// <param name="dbType">
    /// 当前数据库类型。
    /// </param>
    /// <param name="configured">
    /// 配置中的连接串，Password 为 DPAPI 密文。
    /// </param>
    /// <returns>
    /// ConnectionString 为 Password 已替换成明文的连接串。Rebound 为 true 表示本次已重新加密，调用方应提示成功并退出，等待重新打开程序。
    /// </returns>
    private static async Task<(string ConnectionString, bool Rebound)> ResolveStartupPasswordsAsync(SqlSugar.DbType dbType, string configured)
    {
        const string databaseId = "database";
        var fields = new List<TaktStartupSecretField>();
        var pendingSlots = new List<TaktXmlPasswordSlot>();
        string? plainConnection = null;
        var databaseNeedsPrompt = false;

        try
        {
            plainConnection = TaktDbConnectionSecret.UnprotectPassword(configured);
        }
        catch (InvalidOperationException ex) when (TaktDbConnectionSecret.IsCurrentUserDecryptFailure(ex))
        {
            databaseNeedsPrompt = true;
            fields.Add(CreateSecretField(
                databaseId,
                "ui.text.databasepassword.label",
                "ui.text.databasepassword.placeholder",
                "ui.text.databasepassword.hint",
                "ui.text.databasepassword.required"));
        }

        foreach (var slot in TaktXmlConfig.ListPasswordSlots())
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(slot.Cipher))
                continue;

            var result = TaktDpapi.UnprotectDetailed(slot.Cipher);
            if (result.Success)
                continue;
            if (!string.Equals(result.Status, "DecryptFailed", StringComparison.Ordinal))
            {
                throw new InvalidOperationException(
                    Path.GetFileName(slot.FilePath) + " 的 PasswordEncrypted 必须是 Windows DPAPI（CurrentUser）Base64 密文，当前用户解密失败：" + result.Status + "。");
            }

            pendingSlots.Add(slot);
            fields.Add(CreateXmlSecretField(slot));
        }

        if (fields.Count == 0)
            return (plainConnection ?? TaktDbConnectionSecret.UnprotectPassword(configured), false);

        var entered = await TaktStartupDialogHelper.PromptSecretsAsync(fields);
        if (entered is null)
            throw new InvalidOperationException("ui.text.bindlocalpasswordscancelled.error");

        if (databaseNeedsPrompt)
        {
            var protectedText = TaktDbConnectionSecret.ProtectPassword(configured, entered[databaseId]);
            TaktAppSettingsConfig.SaveConnectionString(TaktDbOptions.GetConnectionName(dbType), protectedText);
            plainConnection = TaktDbConnectionSecret.UnprotectPassword(protectedText);
        }

        foreach (var slot in pendingSlots)
        {
            var id = CreateXmlSecretId(slot);
            var cipher = TaktDpapi.Protect(entered[id]);
            if (TaktStringHelper.IsNullOrEmpty(cipher))
                throw new InvalidOperationException(slot.Kind + "密码不能为空。");
            TaktXmlConfig.SavePasswordEncrypted(slot.FilePath, slot.NodePath, cipher);
            var verify = TaktDpapi.UnprotectDetailed(cipher);
            if (!verify.Success)
            {
                throw new InvalidOperationException(
                    slot.Kind + "密码重新加密后仍无法解密：" + verify.Status + "。");
            }
        }

        return (plainConnection ?? TaktDbConnectionSecret.UnprotectPassword(configured), true);
    }

    /// <summary>
    /// 按 XML 密码槽生成对话框字段。
    /// </summary>
    /// <param name="slot">
    /// FTP 或邮件密码槽。
    /// </param>
    /// <returns>
    /// 对应标签、占位、提示和必填键的密码项。
    /// </returns>
    private static TaktStartupSecretField CreateXmlSecretField(TaktXmlPasswordSlot slot)
    {
        if (slot.NodePath.Contains("/Ftp/", StringComparison.OrdinalIgnoreCase))
        {
            return CreateSecretField(
                CreateXmlSecretId(slot),
                "ui.text.ftppassword.label",
                "ui.text.ftppassword.placeholder",
                "ui.text.ftppassword.hint",
                "ui.text.ftppassword.required");
        }

        if (slot.NodePath.Contains("/Ecn/", StringComparison.OrdinalIgnoreCase))
        {
            return CreateSecretField(
                CreateXmlSecretId(slot),
                "ui.text.ecnmailpassword.label",
                "ui.text.ecnmailpassword.placeholder",
                "ui.text.ecnmailpassword.hint",
                "ui.text.ecnmailpassword.required");
        }

        return CreateSecretField(
            CreateXmlSecretId(slot),
            "ui.text.mailpassword.label",
            "ui.text.mailpassword.placeholder",
            "ui.text.mailpassword.hint",
            "ui.text.mailpassword.required");
    }

    /// <summary>
    /// 生成 XML 密码槽在对话框中的标识。
    /// </summary>
    /// <param name="slot">
    /// FTP 或邮件密码槽。
    /// </param>
    /// <returns>
    /// 文件路径与节点路径组成的标识。
    /// </returns>
    private static string CreateXmlSecretId(TaktXmlPasswordSlot slot)
        => slot.FilePath + "|" + slot.NodePath;

    /// <summary>
    /// 构造一项启动密码输入。
    /// </summary>
    /// <param name="id">
    /// 密码项标识。
    /// </param>
    /// <param name="labelKey">
    /// 可见标签翻译键。
    /// </param>
    /// <param name="placeholderKey">
    /// 占位翻译键。
    /// </param>
    /// <param name="hintKey">
    /// 提示翻译键。
    /// </param>
    /// <param name="requiredKey">
    /// 必填校验翻译键。
    /// </param>
    /// <returns>
    /// 对话框密码项。
    /// </returns>
    private static TaktStartupSecretField CreateSecretField(
        string id,
        string labelKey,
        string placeholderKey,
        string hintKey,
        string requiredKey)
        => new()
        {
            Id = id,
            LabelKey = labelKey,
            PlaceholderKey = placeholderKey,
            HintKey = hintKey,
            RequiredKey = requiredKey
        };

    /// <summary>
    /// 在登录界面打开前验证数据库上下文，并按需建库建表、写入种子。
    /// </summary>
    /// <returns>
    /// 验证与初始化成功为 true；失败为 false。
    /// </returns>
    /// <remarks>
    /// 成功与失败都写日志。失败弹出消息框，不打开登录窗。
    /// 后续业务一律使用本进程已创建的 <see cref="ITaktDbContext"/>。
    /// </remarks>
    private bool InitializeDatabase()
    {
        if (_services is null)
            return false;

        var watch = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            var dbOptions = _services.GetRequiredService<TaktDbOptions>();
            var db = _services.GetRequiredService<ITaktDbContext>();
            Serilog.Log.Information("开始验证数据库上下文");
            if (TaktStringHelper.IsNullOrWhiteSpace(db.ConnectionString))
                throw new InvalidOperationException("ui.text.thedatabaseconnectionstringcannotbeempty.required");

            var parsed = TaktConnectionSettings.FromConnectionString(db.ConnectionString);
            Serilog.Log.Information(
                "数据库信息 Server={Server} Database={Database} DbType={DbType} InitDb={InitDb} SeedData={SeedData}",
                parsed.Server,
                parsed.Database,
                dbOptions.DbType,
                dbOptions.InitDb,
                dbOptions.SeedData);

            Serilog.Log.Information("开始验证数据库连接");
            if (!db.TestConnection())
                throw new InvalidOperationException("ui.text.databaseconnectionfailed.error");
            Serilog.Log.Information("数据库连接验证成功 Server={Server} Database={Database}", parsed.Server, parsed.Database);

            Serilog.Log.Information("开始建库建表 InitDb={InitDb} SeedData={SeedData}", dbOptions.InitDb, dbOptions.SeedData);
            db.InitDb(dbOptions.InitDb);
            Serilog.Log.Information("建库建表完成");
            var seed = _services.GetRequiredService<ITaktSeedService>();
            seed.Apply(string.Empty);
            Serilog.Log.Information("数据库初始化完成 ElapsedMs={ElapsedMs}", watch.ElapsedMilliseconds);
            _services.GetRequiredService<Takt.Services.Interfaces.Auth.ITaktLogMaintenanceService>().Start();
            return true;
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "数据库初始化失败 ElapsedMs={ElapsedMs}", watch.ElapsedMilliseconds);
            _startupError = ex.Message;
            return false;
        }
    }

    /// <summary>
    /// 登录完成后打开主窗。
    /// </summary>
    /// <param name="success">
    /// 登录是否成功。
    /// </param>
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
        var xmlConfig = _services.GetRequiredService<ITaktXmlConfig>();
        if (TaktDataRootHelper.TryLoadSaved(xmlConfig, out root, out download, out backup, out _))
        {
            Serilog.Log.Information("沿用已保存数据根目录 Root={Root} Download={Download} Backup={Backup}", root, download, backup);
        }
        else
        {
            var picked = await TaktDataRootHelper.PickRootAsync(_loginWindow);
            if (TaktStringHelper.IsNullOrWhiteSpace(picked))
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

            TaktDataRootHelper.SaveDirs(xmlConfig, root, download, backup);
            Serilog.Log.Information("首次选定数据根目录 Root={Root} Download={Download} Backup={Backup}", root, download, backup);
        }

        var serialOptions = _services.GetRequiredService<TaktSerialOptions>();
        serialOptions.DownloadDirectory = download;
        serialOptions.BackupDirectory = backup;
        TaktDataRootHelper.SaveDirs(xmlConfig, root, download, backup);

        _services.GetRequiredService<TaktUiDispatch>().Capture();

        TaktCultureDictionary.Apply();
        _mainWindow = _services.GetRequiredService<TaktMainWindow>();
        _mainWindow.Closed += OnMainWindowClosed;
        _mainWindow.Activate();
        TaktWindowCloseHelper.TryClose(_loginWindow);
        _loginWindow = null;
    }

    /// <summary>
    /// 主窗关闭后退出应用。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private void OnMainWindowClosed(object sender, WindowEventArgs args)
    {
        if (_mainWindow is not null)
            _mainWindow.Closed -= OnMainWindowClosed;
        _mainWindow = null;
        ExitApp();
    }

    /// <summary>
    /// 停止定时调度。
    /// </summary>
    private void StopHangfire()
    {
        if (_services is null)
            return;

        _services.GetService<TaktHangfireScheduler>()?.Stop();
    }

    /// <summary>
    /// 释放服务并退出。
    /// </summary>
    private void ExitApp()
    {
        StopHangfire();
        _services?.Dispose();
        TaktSerilogBootstrap.Close();
        Current.Exit();
    }
}
