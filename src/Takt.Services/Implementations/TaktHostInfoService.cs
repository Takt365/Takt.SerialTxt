// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models
// 文件名称：TaktHostInfoService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：从本机环境采集计算机名、登录用户、系统类型、语言、CPU ID 等。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================



using System.Globalization;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Takt.Models.Options;
using Takt.Services.Interfaces;

namespace Takt.Services;

/// <summary>
/// 本机信息采集实现。
/// </summary>
public sealed class TaktHostInfoService : ITaktHostInfoService
{
    /// <summary>
    /// 采集当前计算机与登录会话快照（机器名、用户、系统版本、CPU、网卡地址等）。
    /// </summary>
    /// <returns>本机信息快照。</returns>
    public TaktHostInfo GetCurrent()
    {
        var domain = Environment.UserDomainName;
        var user = Environment.UserName;
        var (product, display, build) = ReadWindowsVersion();
        var (cpuId, cpuName) = ReadCpuInfo();
        var ui = CultureInfo.InstalledUICulture;

        return new TaktHostInfo
        {
            MachineName = Environment.MachineName,
            HostName = SafeHostName(),
            UserName = user,
            UserDomainName = domain,
            UserDisplayName = string.IsNullOrWhiteSpace(domain) ? user : $"{domain}\\{user}",
            OsProductName = product,
            OsDisplayVersion = display,
            OsBuild = build,
            OsDescription = RuntimeInformation.OSDescription,
            OsVersion = Environment.OSVersion.ToString(),
            OsUiLanguage = ui.Name,
            OsUiLanguageDisplayName = ui.DisplayName,
            OsCulture = CultureInfo.CurrentCulture.Name,
            OsCurrentUiCulture = CultureInfo.CurrentUICulture.Name,
            OsArchitecture = RuntimeInformation.OSArchitecture.ToString(),
            ProcessArchitecture = RuntimeInformation.ProcessArchitecture.ToString(),
            Is64BitOperatingSystem = Environment.Is64BitOperatingSystem,
            Is64BitProcess = Environment.Is64BitProcess,
            CpuId = cpuId,
            CpuName = cpuName,
            FrameworkDescription = RuntimeInformation.FrameworkDescription,
            LocalIpv4Addresses = string.Join(", ", EnumerateLocalIpv4()),
            CapturedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 安全获取 DNS 主机名；失败回退到计算机名。
    /// </summary>
    private static string SafeHostName()
    {
        try
        {
            return Dns.GetHostName();
        }
        catch
        {
            return Environment.MachineName;
        }
    }

    /// <summary>
    /// 枚举本机已启用网卡的 IPv4 地址。
    /// </summary>
    private static IEnumerable<string> EnumerateLocalIpv4()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(n => n.OperationalStatus == OperationalStatus.Up
                            && n.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .SelectMany(n => n.GetIPProperties().UnicastAddresses)
                .Where(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
                .Select(a => a.Address.ToString())
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(x => x, StringComparer.Ordinal);
        }
        catch
        {
            return [];
        }
    }

    /// <summary>
    /// 从注册表读取 Windows 产品名、显示版本与 Build。
    /// </summary>
    private static (string ProductName, string DisplayVersion, string Build) ReadWindowsVersion()
    {
        if (!OperatingSystem.IsWindows())
            return (string.Empty, string.Empty, string.Empty);

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            if (key is null)
                return (string.Empty, string.Empty, string.Empty);

            var product = key.GetValue("ProductName") as string ?? string.Empty;
            var display = key.GetValue("DisplayVersion") as string
                          ?? key.GetValue("ReleaseId") as string
                          ?? string.Empty;
            var build = key.GetValue("CurrentBuild") as string ?? string.Empty;
            return (product, display, build);
        }
        catch
        {
            return (string.Empty, string.Empty, string.Empty);
        }
    }

    /// <summary>
    /// 通过 WMI 读取 CPU ID 与名称。
    /// </summary>
    private static (string CpuId, string CpuName) ReadCpuInfo()
    {
        if (!OperatingSystem.IsWindows())
            return (string.Empty, string.Empty);

        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT ProcessorId, Name FROM Win32_Processor");
            using var collection = searcher.Get();
            var ids = new List<string>();
            var names = new List<string>();
            foreach (var item in collection)
            {
                using (item)
                {
                    var id = item["ProcessorId"]?.ToString()?.Trim();
                    var name = item["Name"]?.ToString()?.Trim();
                    if (!string.IsNullOrWhiteSpace(id))
                        ids.Add(id);
                    if (!string.IsNullOrWhiteSpace(name))
                        names.Add(name);
                }
            }

            return (
                string.Join(", ", ids.Distinct(StringComparer.OrdinalIgnoreCase)),
                string.Join(", ", names.Distinct(StringComparer.OrdinalIgnoreCase)));
        }
        catch
        {
            return (string.Empty, ReadCpuNameFromRegistry());
        }
    }

    /// <summary>
    /// WMI 失败时从注册表读取 CPU 名称。
    /// </summary>
    private static string ReadCpuNameFromRegistry()
    {
        if (!OperatingSystem.IsWindows())
            return string.Empty;

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0");
            return key?.GetValue("ProcessorNameString") as string ?? string.Empty;
        }
        catch
        {
            return string.Empty;
        }
    }
}


