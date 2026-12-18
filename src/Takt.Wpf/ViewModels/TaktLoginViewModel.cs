using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;
using Takt.Wpf.Helpers;

namespace Takt.Wpf.ViewModels;

public partial class TaktLoginViewModel : ObservableObject
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ITaktOperLogService _operLogService;
    private readonly TaktRuntimeSettings _runtime;
    private readonly string _realUserDisplayName;
    private readonly Stopwatch _watch = Stopwatch.StartNew();
    private bool _logged;

    public event Action<bool>? CloseRequested;
    public event Action? ShowHostInfoRequested;

    /// <summary>界面显示用；文档截图模式下为 ***.</summary>
    public string UserDisplayName { get; }
    public string MachineName { get; }
    public string HostName { get; }
    public string LocalIpv4Addresses { get; }
    public string SystemInfo { get; }
    public string OsLanguage { get; }
    public string CpuName { get; }
    public string CpuId { get; }
    public string Architecture { get; }
    public string FrameworkDescription { get; }
    public string CapturedAtText { get; }

    [ObservableProperty]
    public partial string StatusText { get; set; } = string.Empty;

    public TaktLoginViewModel(
        ITaktHostInfoService hostInfoService,
        ITaktOperLogService operLogService,
        TaktRuntimeSettings runtime)
    {
        _operLogService = operLogService;
        _runtime = runtime;
        var host = hostInfoService.GetCurrent();
        _realUserDisplayName = DisplayOrDash(host.UserDisplayName);
        UserDisplayName = TaktDocsScreenshotMode.Enabled
            ? TaktDocsScreenshotMode.MaskUser
            : _realUserDisplayName;
        MachineName = DisplayOrDash(host.MachineName);
        HostName = DisplayOrDash(host.HostName);
        LocalIpv4Addresses = DisplayOrDash(host.LocalIpv4Addresses);
        SystemInfo = DisplayOrDash(host.SystemInfo);
        OsLanguage = string.IsNullOrWhiteSpace(host.OsUiLanguageDisplayName)
            ? DisplayOrDash(host.OsUiLanguage)
            : $"{host.OsUiLanguageDisplayName} ({host.OsUiLanguage})";
        CpuName = DisplayOrDash(host.CpuName);
        CpuId = DisplayOrDash(host.CpuId);
        Architecture = $"{DisplayOrDash(host.OsArchitecture)} / 进程 {DisplayOrDash(host.ProcessArchitecture)}";
        FrameworkDescription = DisplayOrDash(host.FrameworkDescription);
        CapturedAtText = host.CapturedAt.ToString("yyyy-MM-dd HH:mm:ss");
    }

    private static string DisplayOrDash(string? value)
        => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();

    [RelayCommand]
    private void Login()
    {
        if (_realUserDisplayName == "-")
        {
            StatusText = "无法识别当前用户，不能登录。";
            Write(false, "Login", """{"outcome":"failed","reason":"unknownUser"}""", StatusText, false);
            return;
        }

        Write(true, "Login", """{"outcome":"success"}""", string.Empty);
        CloseRequested?.Invoke(true);
    }

    [RelayCommand]
    private void Cancel()
    {
        Write(false, "Cancel", """{"outcome":"failed","reason":"cancelled"}""", "用户取消登录。");
        CloseRequested?.Invoke(false);
    }

    [RelayCommand]
    private void ShowHostInfo() => ShowHostInfoRequested?.Invoke();

    public void EnsureFailureLoggedOnAbort()
    {
        if (_logged)
            return;
        Write(false, "Abort", """{"outcome":"failed","reason":"windowClosed"}""", "关闭登录窗，未完成登录。");
    }

    private void Write(bool success, string method, string json, string error, bool markClosed = true)
    {
        if (markClosed && _logged)
            return;
        if (markClosed)
            _logged = true;

        _operLogService.Write(
            "login",
            method,
            JsonSerializer.Serialize(new { user = _realUserDisplayName, machine = MachineName, connection = TaktSecretSanitizer.Mask(_runtime.ConnectionString) }, JsonOptions),
            json,
            error,
            success,
            (int)_watch.ElapsedMilliseconds,
            _runtime.ConnectionString,
            _runtime.InitDb);
    }
}
