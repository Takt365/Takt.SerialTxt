// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktLoginViewModel.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：启动登录：应用用户编码、本机信息、登录日志。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Serilog;
using System.Diagnostics;
using System.Globalization;
using Newtonsoft.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Services;
using Takt.Serial.Localization;
using Takt.Models.Helpers;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 启动登录 ViewModel。
/// </summary>
public partial class TaktLoginViewModel : ObservableObject
{
    private readonly ITaktSerialTxtLoginLogService _loginLogService;
    private readonly ITaktRbacService _rbac;
    private readonly ITaktSerialTxtCultureService _culture;
    private readonly ITaktSerialTxtTranslationService _translation;
    private readonly string _osUiCultureCode;
    private readonly string _realUserDisplayName;
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private bool _logged;
    private bool _rememberReady;

    /// <summary>
    /// 请求关闭登录窗。
    /// </summary>
    public event Action<bool>? CloseRequested;

    /// <summary>
    /// 请求弹出计算机信息。
    /// </summary>
    public event Action? ShowHostInfoRequested;

    /// <summary>
    /// 登录用户编码。
    /// </summary>
    [ObservableProperty]
    public partial string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 是否记住登录用户。
    /// </summary>
    /// <remarks>
    /// true=下次启动回填应用用户编码。变更后立即写入本地配置。
    /// </remarks>
    [ObservableProperty]
    public partial bool RememberLoginUser { get; set; }

    /// <summary>
    /// 用户是否取消了已勾选的记住登录用户。
    /// </summary>
    /// <remarks>
    /// true=由勾选改为取消，登录窗在记住我下方显示警告文本。打开登录窗时为 false，重新勾选后恢复为 false。
    /// </remarks>
    [ObservableProperty]
    public partial bool HasCancelledRememberLoginUser { get; set; }

    /// <summary>
    /// 是否正在登录。
    /// </summary>
    /// <remarks>
    /// true=登录过程进行中，登录窗显示加载遮罩。
    /// </remarks>
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    /// <summary>
    /// 登录过程中的前置资源加载进度。
    /// </summary>
    /// <remarks>
    /// 按验证用户、角色、权限、语言、翻译、主题的顺序更新。
    /// </remarks>
    [ObservableProperty]
    public partial string LoginProgressText { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户；只读，来自 Windows 当前登录用户。
    /// </summary>
    public string SystemUserName { get; }

    /// <summary>
    /// 界面显示用应用用户编码；未登录前为空。
    /// </summary>
    public string UserDisplayName { get; private set; } = string.Empty;

    /// <summary>
    /// 计算机名。
    /// </summary>
    public string MachineName { get; }

    /// <summary>
    /// 主机名。
    /// </summary>
    public string HostName { get; }

    /// <summary>
    /// 本机 IPv4 地址。
    /// </summary>
    public string LocalIpv4Addresses { get; }

    /// <summary>
    /// 系统信息。
    /// </summary>
    public string SystemInfo { get; }

    /// <summary>
    /// 操作系统界面语言。
    /// </summary>
    public string OsCulture { get; }

    /// <summary>
    /// CPU 名称。
    /// </summary>
    public string CpuName { get; }

    /// <summary>
    /// CPU 标识。
    /// </summary>
    public string CpuId { get; }

    /// <summary>
    /// CPU 颗数。
    /// </summary>
    public string CpuPackageCount { get; }

    /// <summary>
    /// 物理核心数。
    /// </summary>
    public string CpuCoreCount { get; }

    /// <summary>
    /// 逻辑处理器数。
    /// </summary>
    public string CpuLogicalCount { get; }

    /// <summary>
    /// 操作系统与进程架构。
    /// </summary>
    public string Architecture { get; }

    /// <summary>
    /// 运行时框架描述。
    /// </summary>
    public string FrameworkDescription { get; }

    /// <summary>
    /// 本机信息采集时间。
    /// </summary>
    public string CapturedAtText { get; }

    /// <summary>
    /// 用户校验通过后，加载角色、权限等资源失败的提示。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasStatusText))]
    public partial string StatusText { get; set; } = string.Empty;

    /// <summary>
    /// 是否有资源加载失败提示。
    /// </summary>
    public bool HasStatusText => !string.IsNullOrEmpty(StatusText);

    /// <summary>
    /// 用户编码校验提示，显示在用户编码输入框下方。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasUserNameError))]
    public partial string UserNameError { get; set; } = string.Empty;

    /// <summary>
    /// 是否有用户编码校验提示。
    /// </summary>
    public bool HasUserNameError => !string.IsNullOrEmpty(UserNameError);

    /// <summary>
    /// 系统用户校验提示，显示在系统用户输入框下方。
    /// </summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSystemUserError))]
    public partial string SystemUserError { get; set; } = string.Empty;

    /// <summary>
    /// 是否有系统用户校验提示。
    /// </summary>
    public bool HasSystemUserError => !string.IsNullOrEmpty(SystemUserError);

    /// <summary>
    /// 修改用户编码后清除其校验提示。
    /// </summary>
    /// <param name="value">
    /// 新的用户编码。
    /// </param>
    partial void OnUserNameChanged(string value)
        => UserNameError = string.Empty;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="hostInfoService">
    /// 本机信息。
    /// </param>
    /// <param name="loginLogService">
    /// 登录日志服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    /// <param name="translation">
    /// 翻译服务。
    /// </param>
    public TaktLoginViewModel(
        ITaktHostInfoService hostInfoService,
        ITaktSerialTxtLoginLogService loginLogService,
        ITaktRbacService rbac,
        ITaktSerialTxtCultureService culture,
        ITaktSerialTxtTranslationService translation)
    {
        _loginLogService = loginLogService;
        _rbac = rbac;
        _culture = culture;
        _translation = translation;
        var host = hostInfoService.GetCurrent();
        _osUiCultureCode = host.OsUiCulture;
        _realUserDisplayName = DisplayOrDash(host.UserDisplayName);
        SystemUserName = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskUser
            : _realUserDisplayName;
        MachineName = DisplayOrDash(host.MachineName);
        HostName = DisplayOrDash(host.HostName);
        LocalIpv4Addresses = DisplayOrDash(host.LocalIpv4Addresses);
        SystemInfo = DisplayOrDash(host.SystemInfo);
        OsCulture = FormatHostOsCulture(host);
        CpuName = DisplayOrDash(host.CpuName);
        CpuId = DisplayOrDash(host.CpuId);
        CpuPackageCount = DisplayCount(host.CpuPackageCount);
        CpuCoreCount = DisplayCount(host.CpuCoreCount);
        CpuLogicalCount = DisplayCount(host.CpuLogicalCount);
        Architecture = TaktLocalizer.Fill(
            "ui.text.osandprocessarchitecture.message",
            ("Os", DisplayOrDash(host.OsArchitecture)),
            ("Process", DisplayOrDash(host.ProcessArchitecture)));
        FrameworkDescription = DisplayOrDash(host.FrameworkDescription);
        CapturedAtText = TaktDateHelper.FormatDateTime(host.CapturedAt);
        _culture.PrepareLocalCatalog(_osUiCultureCode);
        _translation.PrepareLocalCatalog();
        LoadRememberedLogin();
    }

    /// <summary>
    /// 记住登录用户勾选变化后立即持久化。
    /// </summary>
    /// <param name="value">
    /// 是否记住。
    /// </param>
    partial void OnRememberLoginUserChanged(bool value)
    {
        if (!_rememberReady)
            return;
        HasCancelledRememberLoginUser = !value;
        PersistRememberedLogin();
    }

    /// <summary>
    /// 读取上次记住的登录用户。
    /// </summary>
    /// <remarks>
    /// 截图模式不回填。Remember=true 且用户编码非空时勾选并填入用户编码。
    /// </remarks>
    private void LoadRememberedLogin()
    {
        if (!TaktDocsScreenshotMode.Enabled)
        {
            TaktLoginRememberHelper.Load(out var remember, out var userName);
            RememberLoginUser = remember;
            if (remember)
                UserName = userName;
        }

        _rememberReady = true;
    }

    /// <summary>
    /// 按当前勾选和用户编码写入本地配置。
    /// </summary>
    private void PersistRememberedLogin()
        => TaktLoginRememberHelper.Save(RememberLoginUser, UserName);

    /// <summary>
    /// 空值显示为横杠。
    /// </summary>
    /// <param name="value">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 去空白后的文本，空则返回 "-"。
    /// </returns>
    private static string DisplayOrDash(string? value)
        => TaktStringHelper.IsNullOrWhiteSpace(value) ? "-" : value.Trim();

    /// <summary>
    /// 格式化主机信息窗的操作系统语言。
    /// </summary>
    /// <param name="host">
    /// 本机信息。
    /// </param>
    /// <returns>
    /// 语言显示名与编码。
    /// </returns>
    /// <remarks>
    /// 主机信息窗属于登录界面。英文界面使用 EnglishName，避免夹入中文显示名。系统信息页仍显示采集原文。
    /// </remarks>
    private static string FormatHostOsCulture(TaktHostInfo host)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(host.OsUiCultureDisplayName))
            return DisplayOrDash(host.OsUiCulture);

        var display = host.OsUiCultureDisplayName;
        if (string.Equals(TaktLocalizer.CurrentCulture, "en-US", StringComparison.OrdinalIgnoreCase)
            && !TaktStringHelper.IsNullOrWhiteSpace(host.OsUiCulture))
        {
            try
            {
                display = CultureInfo.GetCultureInfo(host.OsUiCulture).EnglishName;
            }
            catch (CultureNotFoundException)
            {
            }
        }

        return $"{display} ({host.OsUiCulture})";
    }

    /// <summary>
    /// 把计数显示为文本。
    /// </summary>
    /// <param name="value">
    /// 颗数、核心数或逻辑处理器数。
    /// </param>
    /// <returns>
    /// 大于 0 的数字；否则为 "-".
    /// </returns>
    private static string DisplayCount(int value)
        => value > 0 ? value.ToString() : "-";

    /// <summary>
    /// 校验用户、按 Database:SeedData 写入种子并加载权限后登录。
    /// </summary>
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        StatusText = string.Empty;
        UserNameError = string.Empty;
        SystemUserError = string.Empty;
        if (_realUserDisplayName == "-")
        {
            SystemUserError = "ui.text.thesystemusercannotbeidentifiedandcannotlogin.message";
            Write(false, "Login", SystemUserError, false);
            return;
        }

        string loginUserName;
        try
        {
            loginUserName = Takt.Models.Security.TaktInputGuard.Clean(UserName.Trim(), "ui.text.usercode.label", 20);
            Takt.Models.Security.TaktBruteForceGuard.EnsureAllowed(loginUserName);
        }
        catch (Exception ex)
        {
            UserNameError = ex.Message;
            Write(false, "Login", UserNameError, false);
            return;
        }

        if (loginUserName.Length > 0 && !TaktRegexHelper.IsUserName(loginUserName))
        {
            UserNameError = "ui.text.usercode.invalid";
            Write(false, "Login", UserNameError, false);
            return;
        }

        if (loginUserName.Length == 0)
        {
            UserNameError = "ui.text.enterusercode.required";
            Write(false, "Login", UserNameError, false);
            return;
        }

        var userVerified = false;
        IsBusy = true;
        try
        {
            await Takt.Serial.Controls.TaktWaitOverlay.WaitForFrameAsync();
            Serilog.Log.Information("开始登录 UserName={UserName}", loginUserName);
            await Task.Run(() => _rbac.LoadUser(loginUserName)).ConfigureAwait(true);
            userVerified = true;
            UserDisplayName = loginUserName;
            Takt.Models.Security.TaktBruteForceGuard.RecordSuccess(loginUserName);
            await ShowLoginProgressAsync("ui.text.userverified.success", "ui.text.userverifiedsigninuser.message" + loginUserName).ConfigureAwait(true);

            await Task.Run(() => _rbac.LoadRoles()).ConfigureAwait(true);
            WriteRoleLog(loginUserName);
            await ShowLoginProgressAsync("ui.text.rolesloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _rbac.LoadPerms()).ConfigureAwait(true);
            WriteRbacLog(loginUserName);
            await ShowLoginProgressAsync("ui.text.permsloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _culture.Load(loginUserName, _osUiCultureCode)).ConfigureAwait(true);
            Serilog.Log.Information("语言加载完成 当前语言={Culture}", _culture.CurrentCulture);
            await ShowLoginProgressAsync("ui.text.culturesloaded.success", null).ConfigureAwait(true);

            await Task.Run(() => _translation.Load(loginUserName)).ConfigureAwait(true);
            Takt.Serial.Localization.TaktCultureDictionary.Apply();
            Serilog.Log.Information("翻译加载完成 当前语言={Culture}", _culture.CurrentCulture);
            await ShowLoginProgressAsync("ui.text.translationsloaded.success", null).ConfigureAwait(true);

            TaktThemeHelper.Initialize();
            Serilog.Log.Information("主题加载完成 当前主题={Theme}", TaktThemeHelper.Current);
            await ShowLoginProgressAsync("ui.text.themeloaded.success", null).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Serilog.Log.Error(ex, "登录前置资源加载失败 UserName={UserName}", loginUserName);
            Takt.Models.Security.TaktBruteForceGuard.RecordFailure(loginUserName);
            TaktActor.SetAppUser(string.Empty);
            if (userVerified)
                StatusText = ex.Message;
            else
                UserNameError = ex.Message;
            Write(false, "Login", ex.Message, false);
            IsBusy = false;
            return;
        }

        PersistRememberedLogin();
        Write(true, "Login", string.Empty);
        WriteLoginSuccessLog(loginUserName);
        await Task.Delay(400).ConfigureAwait(true);
        CloseRequested?.Invoke(true);
    }

    /// <summary>
    /// 取消登录并关闭窗口。
    /// </summary>
    [RelayCommand]
    private void Cancel()
    {
        Write(false, "Cancel", "ui.text.usercancelslogin.message");
        CloseRequested?.Invoke(false);
    }

    /// <summary>
    /// 显示本机信息。
    /// </summary>
    [RelayCommand]
    private void ShowHostInfo() => ShowHostInfoRequested?.Invoke();

    /// <summary>
    /// 记录退出登录。
    /// </summary>
    /// <param name="elapsedMs">
    /// 会话时长毫秒。
    /// </param>
    public void WriteLogout(int elapsedMs)
        => _loginLogService.WriteLogout("ui.text.logoutcompleted.success", elapsedMs);

    /// <summary>
    /// 关闭窗口且未登录时补记失败日志。
    /// </summary>
    public void EnsureFailureLoggedOnAbort()
    {
        if (_logged)
            return;
        Write(false, "Abort", "ui.text.closetheloginwindowandtheloginisnotcompleted.error");
    }

    /// <summary>
    /// 更新登录加载进度并留出一帧显示时间。
    /// </summary>
    /// <param name="key">
    /// 进度文案翻译键。
    /// </param>
    /// <param name="logMessage">
    /// 额外日志；为空时不重复记录。
    /// </param>
    /// <returns>
    /// 进度显示完成任务。
    /// </returns>
    private async Task ShowLoginProgressAsync(string key, string? logMessage)
    {
        LoginProgressText = Takt.Serial.Localization.TaktLocalizer.T(key);
        if (!string.IsNullOrEmpty(logMessage))
            Serilog.Log.Information("{Progress}", TaktLocalizer.T(logMessage));
        await Takt.Serial.Controls.TaktWaitOverlay.WaitForFrameAsync().ConfigureAwait(true);
        await Task.Delay(180).ConfigureAwait(true);
    }

    /// <summary>
    /// 记录登录后加载到的角色。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteRoleLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        Serilog.Log.Information(
            "角色加载完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? TaktLocalizer.T("ui.text.none2.message") : string.Join(",", roles));
    }

    /// <summary>
    /// 记录登录后加载到的角色与权限。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteRbacLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        var Perms = snapshot.Grants
            .Where(grant => grant.IsGranted != 0)
            .Select(grant => grant.PermCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
        Serilog.Log.Information(
            "权限加载完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles} 权限数={PermCount} 权限={Perms}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? TaktLocalizer.T("ui.text.none2.message") : string.Join(",", roles),
            Perms.Count,
            Perms.Count == 0 ? TaktLocalizer.T("ui.text.none2.message") : string.Join(",", Perms));
    }

    /// <summary>
    /// 记录登录成功及已加载的 RBAC 信息。
    /// </summary>
    /// <param name="loginUserName">
    /// 登录用户编码。
    /// </param>
    private void WriteLoginSuccessLog(string loginUserName)
    {
        var snapshot = _rbac.CurrentSnapshot;
        var roles = snapshot.Roles
            .Select(role => string.IsNullOrWhiteSpace(role.RoleName) ? role.RoleCode : role.RoleCode + "/" + role.RoleName)
            .ToList();
        var Perms = snapshot.Grants
            .Where(grant => grant.IsGranted != 0)
            .Select(grant => grant.PermCode)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(code => code, StringComparer.OrdinalIgnoreCase)
            .ToList();
        Serilog.Log.Information(
            "登录完成 登录用户{LoginUser} 角色数={RoleCount} 角色={Roles} 权限数={PermCount} 权限={Perms}",
            loginUserName,
            roles.Count,
            roles.Count == 0 ? TaktLocalizer.T("ui.text.none2.message") : string.Join(",", roles),
            Perms.Count,
            Perms.Count == 0 ? TaktLocalizer.T("ui.text.none2.message") : string.Join(",", Perms));
    }

    /// <summary>
    /// 写入登录日志。
    /// </summary>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="loginType">
    /// 登录类型。
    /// </param>
    /// <param name="errorMsg">
    /// 失败原因。
    /// </param>
    /// <param name="markClosed">
    /// 是否标记本次登录流程已结束。
    /// </param>
    private void Write(bool success, string loginType, string errorMsg, bool markClosed = true)
    {
        if (markClosed && _logged)
            return;
        if (markClosed)
            _logged = true;

        _loginLogService.Write(UserName, loginType, success, success ? "ui.text.loginsucceeded.success" : errorMsg, (int)_watch.ElapsedMilliseconds);
    }
}

