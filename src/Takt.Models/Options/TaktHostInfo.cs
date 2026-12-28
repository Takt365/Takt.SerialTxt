// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktHostInfo.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：当前计算机、登录会话、使用率、硬盘、显卡与打印机快照。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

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
    /// CPU 制造商。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_Processor.Manufacturer。
    /// </remarks>
    public string CpuManufacturer { get; init; } = string.Empty;

    /// <summary>
    /// CPU 序列号。
    /// </summary>
    /// <remarks>
    /// 优先 Win32_Processor.SerialNumber，为空时使用 ProcessorId。
    /// </remarks>
    public string CpuSerialNumber { get; init; } = string.Empty;

    /// <summary>
    /// CPU 颗数。
    /// </summary>
    /// <remarks>
    /// 物理处理器封装数量。优先 GetLogicalProcessorInformationEx，失败时回落 Win32_Processor 实例数。
    /// </remarks>
    public int CpuPackageCount { get; init; }

    /// <summary>
    /// 物理核心数。
    /// </summary>
    /// <remarks>
    /// 全部封装的物理核心合计。优先 GetLogicalProcessorInformationEx，失败时回落 Win32_Processor.NumberOfCores。
    /// </remarks>
    public int CpuCoreCount { get; init; }

    /// <summary>
    /// 逻辑处理器数。
    /// </summary>
    /// <remarks>
    /// 含超线程的逻辑处理器合计。优先 GetActiveProcessorCount，失败时回落注册表 CentralProcessor 项数。
    /// </remarks>
    public int CpuLogicalCount { get; init; }

    /// <summary>
    /// 性能核心数。
    /// </summary>
    /// <remarks>
    /// 混合架构中 EfficiencyClass 最高的物理核心数。非混合架构时等于物理核心数。
    /// </remarks>
    public int CpuPerformanceCoreCount { get; init; }

    /// <summary>
    /// 能效核心数。
    /// </summary>
    /// <remarks>
    /// 混合架构中 EfficiencyClass 较低的物理核心数。非混合架构时为 0。
    /// </remarks>
    public int CpuEfficiencyCoreCount { get; init; }

    /// <summary>
    /// 主板制造商。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BaseBoard.Manufacturer。
    /// </remarks>
    public string BoardManufacturer { get; init; } = string.Empty;

    /// <summary>
    /// 主板型号。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BaseBoard.Product。
    /// </remarks>
    public string BoardModel { get; init; } = string.Empty;

    /// <summary>
    /// 主板编号。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BaseBoard.SerialNumber。
    /// </remarks>
    public string BoardSerialNumber { get; init; } = string.Empty;

    /// <summary>
    /// BIOS 制造商。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BIOS.Manufacturer。
    /// </remarks>
    public string BiosManufacturer { get; init; } = string.Empty;

    /// <summary>
    /// BIOS 版本。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BIOS.SMBIOSBIOSVersion。
    /// </remarks>
    public string BiosVersion { get; init; } = string.Empty;

    /// <summary>
    /// BIOS 序列号。
    /// </summary>
    /// <remarks>
    /// 来自 Win32_BIOS.SerialNumber。
    /// </remarks>
    public string BiosSerialNumber { get; init; } = string.Empty;

    /// <summary>
    /// GPU 数量。
    /// </summary>
    /// <remarks>
    /// Win32_VideoController 的数量。
    /// </remarks>
    public string GpuCount { get; init; } = string.Empty;

    /// <summary>
    /// GPU 型号。
    /// </summary>
    /// <remarks>
    /// 全部显卡型号，以逗号分隔。
    /// </remarks>
    public string GpuNames { get; init; } = string.Empty;

    /// <summary>
    /// 全部硬盘名称。
    /// </summary>
    /// <remarks>
    /// 全部物理硬盘名称，以逗号分隔。
    /// </remarks>
    public string DiskNames { get; init; } = string.Empty;

    /// <summary>
    /// 全部硬盘序列号。
    /// </summary>
    /// <remarks>
    /// 全部物理硬盘序列号，以逗号分隔。
    /// </remarks>
    public string DiskSerialNumbers { get; init; } = string.Empty;

    /// <summary>
    /// 全部网卡 MAC 地址。
    /// </summary>
    /// <remarks>
    /// 全部网卡 MAC，以逗号分隔。
    /// </remarks>
    public string MacAddresses { get; init; } = string.Empty;

    /// <summary>
    /// .NET 运行时描述。
    /// </summary>
    public string FrameworkDescription { get; init; } = string.Empty;

    /// <summary>
    /// 本机 IPv4 地址列表（逗号分隔）。
    /// </summary>
    public string LocalIpv4Addresses { get; init; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 IPv4。
    /// </summary>
    /// <remarks>
    /// 取 WMI IPEnabled 首项，与 <see cref="MacAddress"/> 同源。
    /// </remarks>
    public string ActiveIpv4 { get; init; } = string.Empty;

    /// <summary>
    /// 当前激活网卡 MAC。
    /// </summary>
    /// <remarks>
    /// 取 WMI IPEnabled 首项。
    /// </remarks>
    public string MacAddress { get; init; } = string.Empty;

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
            if (TaktStringHelper.IsNullOrWhiteSpace(OsProductName))
                return TaktStringHelper.IsNullOrWhiteSpace(OsDescription) ? "-" : OsDescription;
            return TaktStringHelper.IsNullOrWhiteSpace(OsDisplayVersion)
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
            var name = TaktStringHelper.IsNullOrWhiteSpace(MachineName) ? "-" : MachineName;
            var lang = TaktStringHelper.IsNullOrWhiteSpace(OsUiLanguage) ? "-" : OsUiLanguage;
            var ip = TaktStringHelper.IsNullOrWhiteSpace(LocalIpv4Addresses) ? "-" : LocalIpv4Addresses;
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
            var lang = TaktStringHelper.IsNullOrWhiteSpace(OsUiLanguage) ? "-" : OsUiLanguage;
            var cpu = TaktStringHelper.IsNullOrWhiteSpace(CpuId) ? "-" : CpuId;
            return $"{MachineName} | {UserDisplayName} | {SystemInfo} | {lang} | CPU:{cpu} | {CpuPackageCount}P/{CpuCoreCount}C/{CpuLogicalCount}T | {OsArchitecture} | {FrameworkDescription}";
        }
    }
}

/// <summary>
/// 本机即时使用率。
/// </summary>
/// <remarks>
/// CPU、内存与硬盘使用率为 0–100。
/// 采集失败时对应百分比为 0，容量为 0。
/// </remarks>
public sealed class TaktHostUsage
{
    /// <summary>
    /// CPU 使用率。
    /// </summary>
    /// <remarks>
    /// 取值范围 0–100。
    /// </remarks>
    public double CpuUsagePercent { get; init; }

    /// <summary>
    /// 物理内存总量（字节）。
    /// </summary>
    public long MemoryTotalBytes { get; init; }

    /// <summary>
    /// 物理内存可用量（字节）。
    /// </summary>
    public long MemoryAvailableBytes { get; init; }

    /// <summary>
    /// 内存使用率。
    /// </summary>
    /// <remarks>
    /// 取值范围 0–100。
    /// </remarks>
    public double MemoryUsedPercent { get; init; }

    /// <summary>
    /// 就绪磁盘列表。
    /// </summary>
    public IReadOnlyList<TaktDiskInfo> Disks { get; init; } = [];

    /// <summary>
    /// 采集时间。
    /// </summary>
    public DateTime CapturedAt { get; init; }
}

/// <summary>
/// 一块就绪磁盘。
/// </summary>
public sealed class TaktDiskInfo
{
    /// <summary>
    /// 盘符，如 C:\。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 卷标。
    /// </summary>
    public string VolumeLabel { get; init; } = string.Empty;

    /// <summary>
    /// 驱动器类型。
    /// </summary>
    /// <remarks>
    /// 取值来自 <see cref="System.IO.DriveType"/> 名称。
    /// </remarks>
    public string DriveType { get; init; } = string.Empty;

    /// <summary>
    /// 文件系统。
    /// </summary>
    public string FileSystem { get; init; } = string.Empty;

    /// <summary>
    /// 总容量（字节）。
    /// </summary>
    public long TotalBytes { get; init; }

    /// <summary>
    /// 可用容量（字节）。
    /// </summary>
    public long FreeBytes { get; init; }

    /// <summary>
    /// 已用百分比。
    /// </summary>
    /// <remarks>
    /// 取值范围 0–100。总量为 0 时为 0。
    /// </remarks>
    public double UsedPercent { get; init; }
}

/// <summary>
/// 显卡与打印机清单。
/// </summary>
public sealed class TaktHostDevices
{
    /// <summary>
    /// 显卡列表。
    /// </summary>
    public IReadOnlyList<TaktGpuInfo> Gpus { get; init; } = [];

    /// <summary>
    /// 打印机列表。
    /// </summary>
    public IReadOnlyList<TaktPrinterInfo> Printers { get; init; } = [];
}

/// <summary>
/// 一块显示适配器。
/// </summary>
public sealed class TaktGpuInfo
{
    /// <summary>
    /// 适配器名称。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 驱动版本。
    /// </summary>
    public string DriverVersion { get; init; } = string.Empty;

    /// <summary>
    /// 视频处理器。
    /// </summary>
    public string VideoProcessor { get; init; } = string.Empty;

    /// <summary>
    /// 显存字节数。
    /// </summary>
    /// <remarks>
    /// 优先注册表 HardwareInformation.qwMemorySize；读不到时为 0。
    /// </remarks>
    public long AdapterRamBytes { get; init; }

    /// <summary>
    /// 当前分辨率，如 1920×1080。
    /// </summary>
    public string Resolution { get; init; } = string.Empty;
}

/// <summary>
/// 一台已安装打印机。
/// </summary>
public sealed class TaktPrinterInfo
{
    /// <summary>
    /// 打印机名称。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 驱动名称。
    /// </summary>
    public string DriverName { get; init; } = string.Empty;

    /// <summary>
    /// 端口名称。
    /// </summary>
    public string PortName { get; init; } = string.Empty;

    /// <summary>
    /// 是否默认打印机。
    /// </summary>
    /// <remarks>
    /// true=默认打印机。
    /// </remarks>
    public bool IsDefault { get; init; }

    /// <summary>
    /// 打印机状态简体原文。
    /// </summary>
    /// <remarks>
    /// 取值：就绪、正在打印、离线、暂停、错误、未知。
    /// </remarks>
    public string Status { get; init; } = string.Empty;
}

/// <summary>
/// 本机硬件与系统清单。
/// </summary>
/// <remarks>
/// 按分类保存本机可读取的硬件和系统信息。
/// </remarks>
public sealed class TaktHostInventory
{
    /// <summary>
    /// 分类清单。
    /// </summary>
    public IReadOnlyList<TaktHostInventorySection> Sections { get; init; } = [];

    /// <summary>
    /// 采集时间。
    /// </summary>
    public DateTime CapturedAt { get; init; }
}

/// <summary>
/// 一类本机信息。
/// </summary>
public sealed class TaktHostInventorySection
{
    /// <summary>
    /// 分类名称。
    /// </summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// 分类条目。
    /// </summary>
    public IReadOnlyList<TaktHostInventoryItem> Items { get; init; } = [];
}

/// <summary>
/// 一条本机信息。
/// </summary>
public sealed class TaktHostInventoryItem
{
    /// <summary>
    /// 名称。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 内容。
    /// </summary>
    public string Value { get; init; } = string.Empty;

    /// <summary>
    /// 是否为需要在截图时隐藏的标识。
    /// </summary>
    /// <remarks>
    /// true=序列号、MAC、UUID 等标识。
    /// </remarks>
    public bool IsSensitive { get; init; }
}
