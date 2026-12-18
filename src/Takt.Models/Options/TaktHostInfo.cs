// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktHostInfo.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：当前计算机与登录会话信息快照。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// 本机运行环境信息。
/// </summary>
public sealed class TaktHostInfo
{
    /// <summary>
    /// 计算机名（Environment.MachineName）。
    /// </summary>
    public string MachineName { get; init; } = string.Empty;

    /// <summary>
    /// DNS 主机名。
    /// </summary>
    public string HostName { get; init; } = string.Empty;

    /// <summary>
    /// 当前登录用户名。
    /// </summary>
    public string UserName { get; init; } = string.Empty;

    /// <summary>
    /// 用户域名。
    /// </summary>
    public string UserDomainName { get; init; } = string.Empty;

    /// <summary>
    /// 域\用户 显示名。
    /// </summary>
    public string UserDisplayName { get; init; } = string.Empty;

    /// <summary>
    /// 操作系统产品名（注册表 ProductName，失败时为空）。
    /// </summary>
    public string OsProductName { get; init; } = string.Empty;

    /// <summary>
    /// 操作系统显示版本（如 24H2 / 注册表 DisplayVersion）。
    /// </summary>
    public string OsDisplayVersion { get; init; } = string.Empty;

    /// <summary>
    /// 操作系统内部版本号（注册表 CurrentBuild）。
    /// </summary>
    public string OsBuild { get; init; } = string.Empty;

    /// <summary>
    /// RuntimeInformation.OSDescription。
    /// </summary>
    public string OsDescription { get; init; } = string.Empty;

    /// <summary>
    /// Environment.OSVersion 字符串。
    /// </summary>
    public string OsVersion { get; init; } = string.Empty;

    /// <summary>
    /// OS 安装 UI 语言（CultureInfo.InstalledUICulture，如 zh-CN）。
    /// </summary>
    public string OsUiLanguage { get; init; } = string.Empty;

    /// <summary>
    /// OS UI 语言本地名称（如 中文(简体，中国)）。
    /// </summary>
    public string OsUiLanguageDisplayName { get; init; } = string.Empty;

    /// <summary>
    /// 当前区域格式（CultureInfo.CurrentCulture）。
    /// </summary>
    public string OsCulture { get; init; } = string.Empty;

    /// <summary>
    /// 当前线程 UI 语言（CultureInfo.CurrentUICulture）。
    /// </summary>
    public string OsCurrentUiCulture { get; init; } = string.Empty;

    /// <summary>
    /// 操作系统架构（X64 / Arm64 等）。
    /// </summary>
    public string OsArchitecture { get; init; } = string.Empty;

    /// <summary>
    /// 当前进程架构。
    /// </summary>
    public string ProcessArchitecture { get; init; } = string.Empty;

    /// <summary>
    /// 是否 64 位操作系统。
    /// </summary>
    public bool Is64BitOperatingSystem { get; init; }

    /// <summary>
    /// 是否 64 位进程。
    /// </summary>
    public bool Is64BitProcess { get; init; }

    /// <summary>
    /// CPU ID（WMI Win32_Processor.ProcessorId，多颗用逗号分隔）。
    /// </summary>
    public string CpuId { get; init; } = string.Empty;

    /// <summary>
    /// CPU 名称（WMI Win32_Processor.Name）。
    /// </summary>
    public string CpuName { get; init; } = string.Empty;

    /// <summary>
    /// .NET 运行时描述。
    /// </summary>
    public string FrameworkDescription { get; init; } = string.Empty;

    /// <summary>
    /// 本机 IPv4 地址列表（逗号分隔）。
    /// </summary>
    public string LocalIpv4Addresses { get; init; } = string.Empty;

    /// <summary>
    /// 采集时间。
    /// </summary>
    public DateTime CapturedAt { get; init; }

    /// <summary>
    /// 系统信息（产品名 + 显示版本）。
    /// </summary>
    public string SystemInfo
    {
        get
        {
            if (string.IsNullOrWhiteSpace(OsProductName))
                return string.IsNullOrWhiteSpace(OsDescription) ? "-" : OsDescription;
            return string.IsNullOrWhiteSpace(OsDisplayVersion)
                ? OsProductName
                : $"{OsProductName} {OsDisplayVersion}";
        }
    }

    /// <summary>
    /// 状态栏右侧固定：计算机名称 | 系统信息 | 语言 | 网络地址。
    /// </summary>
    public string StatusBarFixed
    {
        get
        {
            var name = string.IsNullOrWhiteSpace(MachineName) ? "-" : MachineName;
            var lang = string.IsNullOrWhiteSpace(OsUiLanguage) ? "-" : OsUiLanguage;
            var ip = string.IsNullOrWhiteSpace(LocalIpv4Addresses) ? "-" : LocalIpv4Addresses;
            return $"{name} | {SystemInfo} | {lang} | {ip}";
        }
    }

    /// <summary>
    /// 一行摘要，供日志使用。
    /// </summary>
    public string Summary
    {
        get
        {
            var lang = string.IsNullOrWhiteSpace(OsUiLanguage) ? "-" : OsUiLanguage;
            var cpu = string.IsNullOrWhiteSpace(CpuId) ? "-" : CpuId;
            return $"{MachineName} | {UserDisplayName} | {SystemInfo} | {lang} | CPU:{cpu} | {OsArchitecture} | {FrameworkDescription}";
        }
    }
}

