// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktHostInfoService.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：从本机环境采集计算机名、登录用户、系统类型、语言、CPU、使用率、显卡与打印机。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Globalization;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using Microsoft.Win32;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 本机信息采集实现。
/// </summary>
public sealed partial class TaktHostInfoService : ITaktHostInfoService
{
    /// <summary>
    /// 本机快照缓存锁。
    /// </summary>
    private readonly object _gate = new();

    /// <summary>
    /// 进程内已采集的本机快照。
    /// </summary>
    private TaktHostInfo? _cached;

    /// <summary>
    /// CPU 取样锁。
    /// </summary>
    private readonly object _cpuGate = new();

    /// <summary>
    /// 上次 CPU 空闲时间。
    /// </summary>
    private ulong _lastIdle;

    /// <summary>
    /// 上次 CPU 内核时间。
    /// </summary>
    private ulong _lastKernel;

    /// <summary>
    /// 上次 CPU 用户时间。
    /// </summary>
    private ulong _lastUser;

    /// <summary>
    /// 是否已有 CPU 取样。
    /// </summary>
    private bool _cpuSampled;

    /// <summary>
    /// 采集当前计算机与登录会话快照（机器名、用户、系统版本、CPU、网卡地址等）。
    /// </summary>
    /// <returns>
    /// 本机信息快照。
    /// </returns>
    /// <remarks>
    /// WMI 与网卡枚举只在首次调用时执行，后续返回同一快照。
    /// </remarks>
    public TaktHostInfo GetCurrent()
    {
        lock (_gate)
        {
            return _cached ??= Capture();
        }
    }

    /// <summary>
    /// 采集 CPU、内存与硬盘即时使用率。
    /// </summary>
    /// <returns>
    /// 使用率快照。
    /// </returns>
    /// <remarks>
    /// 不走身份快照缓存。首次采集 CPU 时会间隔取样。
    /// </remarks>
    public TaktHostUsage GetUsage()
    {
        var cpu = ReadCpuUsagePercent();
        var (total, available, usedPercent) = ReadMemory();
        return new TaktHostUsage
        {
            CpuUsagePercent = cpu,
            MemoryTotalBytes = total,
            MemoryAvailableBytes = available,
            MemoryUsedPercent = usedPercent,
            Disks = ReadDisks(),
            CapturedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 采集显卡与打印机清单。
    /// </summary>
    /// <returns>
    /// 设备清单。
    /// </returns>
    /// <remarks>
    /// WMI 失败时返回空列表。
    /// </remarks>
    public TaktHostDevices GetDevices()
        => new()
        {
            Gpus = ReadGpus(),
            Printers = ReadPrinters()
        };

    /// <summary>
    /// 实际采集本机快照。
    /// </summary>
    /// <returns>
    /// 新采集的本机信息。
    /// </returns>
    private static TaktHostInfo Capture()
    {
        var domain = Environment.UserDomainName;
        var user = Environment.UserName;
        var (product, display, build) = ReadWindowsVersion();
        var (cpuId, cpuName) = ReadCpuInfo();
        var (cpuPackages, cpuCores, cpuLogical, cpuPerformanceCores, cpuEfficiencyCores) = ReadCpuTopology();
        var (activeIp, activeMac) = ReadActiveNic();
        var ui = CultureInfo.InstalledUICulture;

        return new TaktHostInfo
        {
            MachineName = Environment.MachineName,
            HostName = SafeHostName(),
            UserName = user,
            UserDomainName = domain,
            UserDisplayName = TaktStringHelper.IsNullOrWhiteSpace(domain) ? user : $"{domain}\\{user}",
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
            CpuPackageCount = cpuPackages,
            CpuCoreCount = cpuCores,
            CpuLogicalCount = cpuLogical,
            CpuPerformanceCoreCount = cpuPerformanceCores,
            CpuEfficiencyCoreCount = cpuEfficiencyCores,
            FrameworkDescription = RuntimeInformation.FrameworkDescription,
            LocalIpv4Addresses = string.Join(", ", EnumerateLocalIpv4()),
            ActiveIpv4 = activeIp,
            MacAddress = activeMac,
            CpuManufacturer = ReadHardwareText("Win32_Processor", "Manufacturer"),
            CpuSerialNumber = ReadCpuSerial(),
            BoardManufacturer = ReadHardwareText("Win32_BaseBoard", "Manufacturer"),
            BoardModel = ReadHardwareText("Win32_BaseBoard", "Product"),
            BoardSerialNumber = ReadHardwareText("Win32_BaseBoard", "SerialNumber"),
            BiosManufacturer = ReadHardwareText("Win32_BIOS", "Manufacturer"),
            BiosVersion = ReadHardwareText("Win32_BIOS", "SMBIOSBIOSVersion"),
            BiosSerialNumber = ReadHardwareText("Win32_BIOS", "SerialNumber"),
            GpuCount = ReadHardwareCount("Win32_VideoController"),
            GpuNames = ReadHardwareText("Win32_VideoController", "Name"),
            DiskNames = ReadHardwareText("Win32_DiskDrive", "Model"),
            DiskSerialNumbers = ReadHardwareText("Win32_DiskDrive", "SerialNumber"),
            MacAddresses = ReadHardwareText("Win32_NetworkAdapter", "MACAddress"),
            CapturedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 读取当前激活网卡（WMI IPEnabled 首项）的 IPv4 与 MAC（同源，对齐 LeanSerial HardInfo）。
    /// </summary>
    private static (string Ip, string Mac) ReadActiveNic()
    {
        if (!OperatingSystem.IsWindows())
            return (string.Empty, string.Empty);

        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT IPAddress, MACAddress, IPEnabled FROM Win32_NetworkAdapterConfiguration");
            using var collection = searcher.Get();
            foreach (var item in collection)
            {
                using (item)
                {
                    if (item["IPEnabled"] is not true)
                        continue;

                    var mac = item["MACAddress"]?.ToString()?.Trim() ?? string.Empty;
                    var ip = string.Empty;
                    if (item["IPAddress"] is string[] addresses)
                    {
                        ip = addresses
                            .Where(a => !TaktStringHelper.IsNullOrWhiteSpace(a)
                                        && a.Contains('.', StringComparison.Ordinal)
                                        && !a.Contains(':', StringComparison.Ordinal))
                            .Select(a => a.Trim())
                            .FirstOrDefault() ?? string.Empty;
                    }

                    if (!TaktStringHelper.IsNullOrWhiteSpace(mac) || !TaktStringHelper.IsNullOrWhiteSpace(ip))
                        return (ip, mac);
                }
            }
        }
        catch
        {
            // ignore
        }

        return (string.Empty, string.Empty);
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
    /// 枚举本机已是否启用网卡的 IPv4 地址。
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
                    if (!TaktStringHelper.IsNullOrWhiteSpace(id))
                        ids.Add(id);
                    if (!TaktStringHelper.IsNullOrWhiteSpace(name))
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
    /// <returns>
    /// 去重后的处理器名称；没有时为空。
    /// </returns>
    /// <remarks>
    /// CentralProcessor 下每个逻辑处理器一项，名称通常相同，这里按名称去重。
    /// </remarks>
    private static string ReadCpuNameFromRegistry()
    {
        if (!OperatingSystem.IsWindows())
            return string.Empty;

        try
        {
            using var root = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor");
            if (root is null)
                return string.Empty;

            var names = new List<string>();
            foreach (var subName in root.GetSubKeyNames())
            {
                using var key = root.OpenSubKey(subName);
                var name = key?.GetValue("ProcessorNameString") as string;
                if (!TaktStringHelper.IsNullOrWhiteSpace(name))
                    names.Add(name.Trim());
            }

            return string.Join(", ", names.Distinct(StringComparer.OrdinalIgnoreCase));
        }
        catch
        {
            return string.Empty;
        }
    }

    /// <summary>
    /// 读取 CPU 颗数、物理核心、逻辑处理器与混合架构核心。
    /// </summary>
    /// <returns>
    /// 颗数、物理核心、逻辑处理器、性能核心、能效核心。
    /// </returns>
    /// <remarks>
    /// 物理核心以 GetLogicalProcessorInformationEx 为准，避免把插槽数或逻辑处理器数当成核心数。
    /// 逻辑处理器优先 GetActiveProcessorCount，覆盖超过 64 个逻辑处理器的机器。
    /// 读不到物理核心时保持 0，不用逻辑处理器数顶替。
    /// </remarks>
    private static (int Packages, int Cores, int Logical, int PerformanceCores, int EfficiencyCores) ReadCpuTopology()
    {
        var packages = 0;
        var cores = 0;
        var logical = 0;
        var performanceCores = 0;
        var efficiencyCores = 0;
        TryReadProcessorTopology(ref packages, ref cores, ref logical, ref performanceCores, ref efficiencyCores);

        if (logical <= 0)
            logical = CountRegistryLogicalProcessors();
        if (logical <= 0)
            logical = Environment.ProcessorCount;

        if (cores <= 0 || packages <= 0)
            FillCpuTopologyFromWmi(ref packages, ref cores, ref logical);

        if (packages <= 0)
            packages = 1;
        if (logical < cores && cores > 0)
            logical = cores;
        if (performanceCores <= 0 && cores > 0 && efficiencyCores <= 0)
            performanceCores = cores;

        return (packages, cores, logical, performanceCores, efficiencyCores);
    }

    /// <summary>
    /// 用 Windows API 读取处理器拓扑。
    /// </summary>
    /// <param name="packages">
    /// 物理封装数。
    /// </param>
    /// <param name="cores">
    /// 物理核心数。
    /// </param>
    /// <param name="logical">
    /// 逻辑处理器数。
    /// </param>
    /// <param name="performanceCores">
    /// 性能核心数。
    /// </param>
    /// <param name="efficiencyCores">
    /// 能效核心数。
    /// </param>
    /// <returns>
    /// 读到至少一项时为 true。
    /// </returns>
    private static bool TryReadProcessorTopology(ref int packages, ref int cores, ref int logical, ref int performanceCores, ref int efficiencyCores)
    {
        if (!OperatingSystem.IsWindows())
            return false;

        var length = 0;
        GetLogicalProcessorInformationEx(RelationAll, IntPtr.Zero, ref length);
        if (length <= 0)
            return false;

        var buffer = Marshal.AllocHGlobal(length);
        try
        {
            if (!GetLogicalProcessorInformationEx(RelationAll, buffer, ref length))
                return false;

            var offset = 0;
            var coreLogical = 0;
            var efficiencyClasses = new Dictionary<byte, int>();
            while (offset + 8 <= length)
            {
                var relationship = Marshal.ReadInt32(buffer, offset);
                var size = Marshal.ReadInt32(buffer, offset + 4);
                if (size < 8 || offset + size > length)
                    break;

                if (relationship == RelationProcessorCore)
                {
                    cores++;
                    coreLogical += CountCoreLogicalProcessors(buffer, offset, size);
                    var efficiency = size > 9 ? Marshal.ReadByte(buffer, offset + 9) : (byte)0;
                    efficiencyClasses[efficiency] = efficiencyClasses.TryGetValue(efficiency, out var count) ? count + 1 : 1;
                }
                else if (relationship == RelationProcessorPackage)
                {
                    packages++;
                }

                offset += size;
            }

            if (coreLogical > 0)
                logical = coreLogical;

            var active = GetActiveProcessorCount(AllProcessorGroups);
            if (active > 0)
                logical = (int)active;

            ApplyHybridCoreCounts(efficiencyClasses, cores, ref performanceCores, ref efficiencyCores);
            return packages > 0 || cores > 0 || logical > 0;
        }
        catch
        {
            return false;
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    /// <summary>
    /// 按 EfficiencyClass 拆分性能核心与能效核心。
    /// </summary>
    /// <param name="efficiencyClasses">
    /// 各 EfficiencyClass 的物理核心数。
    /// </param>
    /// <param name="cores">
    /// 物理核心合计。
    /// </param>
    /// <param name="performanceCores">
    /// 性能核心数。
    /// </param>
    /// <param name="efficiencyCores">
    /// 能效核心数。
    /// </param>
    /// <remarks>
    /// 只有一种 EfficiencyClass 时全部计为性能核心。多种时最高等级为性能核心。
    /// </remarks>
    private static void ApplyHybridCoreCounts(Dictionary<byte, int> efficiencyClasses, int cores, ref int performanceCores, ref int efficiencyCores)
    {
        if (cores <= 0 || efficiencyClasses.Count == 0)
            return;

        if (efficiencyClasses.Count == 1)
        {
            performanceCores = cores;
            efficiencyCores = 0;
            return;
        }

        var maxClass = efficiencyClasses.Keys.Max();
        performanceCores = efficiencyClasses[maxClass];
        efficiencyCores = Math.Max(0, cores - performanceCores);
    }

    /// <summary>
    /// 统计一颗物理核心上的逻辑处理器位数。
    /// </summary>
    /// <param name="buffer">
    /// GetLogicalProcessorInformationEx 缓冲区。
    /// </param>
    /// <param name="offset">
    /// 当前记录起始偏移。
    /// </param>
    /// <param name="size">
    /// 当前记录字节数。
    /// </param>
    /// <returns>
    /// 该核心的逻辑处理器数。
    /// </returns>
    private static int CountCoreLogicalProcessors(IntPtr buffer, int offset, int size)
    {
        const int relationshipHeader = 8;
        const int groupCountOffset = 22;
        const int groupMaskOffset = 24;
        var recordEnd = offset + size;
        var groupCountAddress = offset + relationshipHeader + groupCountOffset;
        if (groupCountAddress + 2 > recordEnd)
            return 0;

        var groupCount = Marshal.ReadInt16(buffer, groupCountAddress);
        if (groupCount <= 0)
            return 0;

        var affinitySize = IntPtr.Size == 8 ? 16 : 12;
        var maskOffset = offset + relationshipHeader + groupMaskOffset;
        var count = 0;
        for (var i = 0; i < groupCount; i++)
        {
            if (maskOffset + IntPtr.Size > recordEnd)
                break;

            var mask = IntPtr.Size == 8
                ? (ulong)Marshal.ReadInt64(buffer, maskOffset)
                : (uint)Marshal.ReadInt32(buffer, maskOffset);
            count += CountBits(mask);
            maskOffset += affinitySize;
        }

        return count;
    }

    /// <summary>
    /// 统计掩码中置位的位数。
    /// </summary>
    /// <param name="mask">
    /// 亲和性掩码。
    /// </param>
    /// <returns>
    /// 置位个数。
    /// </returns>
    private static int CountBits(ulong mask)
    {
        var count = 0;
        while (mask != 0)
        {
            mask &= mask - 1;
            count++;
        }

        return count;
    }

    /// <summary>
    /// 统计注册表中的逻辑处理器项。
    /// </summary>
    /// <returns>
    /// CentralProcessor 子项数量。
    /// </returns>
    private static int CountRegistryLogicalProcessors()
    {
        if (!OperatingSystem.IsWindows())
            return 0;

        try
        {
            using var root = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor");
            return root?.GetSubKeyNames().Length ?? 0;
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// API 失败时用 WMI 回填 CPU 拓扑。
    /// </summary>
    /// <param name="packages">
    /// 物理封装数。
    /// </param>
    /// <param name="cores">
    /// 物理核心数。
    /// </param>
    /// <param name="logical">
    /// 逻辑处理器数。
    /// </param>
    private static void FillCpuTopologyFromWmi(ref int packages, ref int cores, ref int logical)
    {
        if (!OperatingSystem.IsWindows())
            return;

        try
        {
            using var searcher = new ManagementObjectSearcher("SELECT NumberOfCores, NumberOfLogicalProcessors FROM Win32_Processor");
            using var collection = searcher.Get();
            var wmiPackages = 0;
            var wmiCores = 0;
            var wmiLogical = 0;
            foreach (var item in collection)
            {
                using (item)
                {
                    wmiPackages++;
                    wmiCores += ToInt(item["NumberOfCores"]);
                    wmiLogical += ToInt(item["NumberOfLogicalProcessors"]);
                }
            }

            if (packages <= 0)
                packages = wmiPackages;
            if (cores <= 0)
                cores = wmiCores;
            if (logical <= 0)
                logical = wmiLogical;
        }
        catch
        {
            // WMI 不可用时保持 API 与注册表结果。
        }
    }

    /// <summary>
    /// 读取 CPU 使用率。
    /// </summary>
    /// <returns>
    /// 0–100 的使用率。
    /// </returns>
    /// <remarks>
    /// 使用 GetSystemTimes。首次取样间隔约 180 毫秒。
    /// </remarks>
    private double ReadCpuUsagePercent()
    {
        if (!OperatingSystem.IsWindows() || !TryReadSystemTimes(out var idle, out var kernel, out var user))
            return 0;

        lock (_cpuGate)
        {
            if (!_cpuSampled)
            {
                _lastIdle = idle;
                _lastKernel = kernel;
                _lastUser = user;
                _cpuSampled = true;
                Thread.Sleep(180);
                if (!TryReadSystemTimes(out idle, out kernel, out user))
                    return 0;
            }

            var idleDelta = idle - _lastIdle;
            var kernelDelta = kernel - _lastKernel;
            var userDelta = user - _lastUser;
            _lastIdle = idle;
            _lastKernel = kernel;
            _lastUser = user;

            var total = kernelDelta + userDelta;
            if (total == 0)
                return 0;

            var busy = total > idleDelta ? total - idleDelta : 0;
            var percent = busy * 100d / total;
            return Math.Clamp(percent, 0, 100);
        }
    }

    /// <summary>
    /// 读取系统时间计数。
    /// </summary>
    /// <param name="idle">
    /// 空闲时间。
    /// </param>
    /// <param name="kernel">
    /// 内核时间（含空闲）。
    /// </param>
    /// <param name="user">
    /// 用户时间。
    /// </param>
    /// <returns>
    /// 读取成功时为 true。
    /// </returns>
    private static bool TryReadSystemTimes(out ulong idle, out ulong kernel, out ulong user)
    {
        idle = 0;
        kernel = 0;
        user = 0;
        if (!GetSystemTimes(out var idleTime, out var kernelTime, out var userTime))
            return false;

        idle = idleTime.ToUInt64();
        kernel = kernelTime.ToUInt64();
        user = userTime.ToUInt64();
        return true;
    }

    /// <summary>
    /// 读取物理内存总量、可用量与使用率。
    /// </summary>
    /// <returns>
    /// 总量、可用量与使用率。
    /// </returns>
    private static (long Total, long Available, double UsedPercent) ReadMemory()
    {
        if (!OperatingSystem.IsWindows())
            return (0, 0, 0);

        try
        {
            var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
            if (!GlobalMemoryStatusEx(ref status) || status.TotalPhys == 0)
                return (0, 0, 0);

            var total = (long)status.TotalPhys;
            var available = (long)status.AvailPhys;
            var used = Math.Clamp((total - available) * 100d / total, 0, 100);
            return (total, available, used);
        }
        catch
        {
            return (0, 0, 0);
        }
    }

    /// <summary>
    /// 枚举就绪磁盘。
    /// </summary>
    /// <returns>
    /// 磁盘列表。
    /// </returns>
    private static IReadOnlyList<TaktDiskInfo> ReadDisks()
    {
        var disks = new List<TaktDiskInfo>();
        try
        {
            foreach (var drive in DriveInfo.GetDrives())
            {
                try
                {
                    if (!drive.IsReady || drive.TotalSize <= 0)
                        continue;

                    var free = drive.AvailableFreeSpace;
                    var total = drive.TotalSize;
                    disks.Add(new TaktDiskInfo
                    {
                        Name = drive.Name,
                        VolumeLabel = drive.VolumeLabel ?? string.Empty,
                        DriveType = drive.DriveType.ToString(),
                        FileSystem = drive.DriveFormat ?? string.Empty,
                        TotalBytes = total,
                        FreeBytes = free,
                        UsedPercent = Math.Clamp((total - free) * 100d / total, 0, 100)
                    });
                }
                catch
                {
                    // 单盘读取失败时跳过。
                }
            }
        }
        catch
        {
            return [];
        }

        return disks;
    }

    /// <summary>
    /// 通过 WMI 读取显卡。
    /// </summary>
    /// <returns>
    /// 显卡列表。
    /// </returns>
    private static IReadOnlyList<TaktGpuInfo> ReadGpus()
    {
        if (!OperatingSystem.IsWindows())
            return [];

        var ramByName = ReadGpuMemoryByName();
        var gpus = new List<TaktGpuInfo>();
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, DriverVersion, VideoProcessor, AdapterRAM, CurrentHorizontalResolution, CurrentVerticalResolution FROM Win32_VideoController");
            using var collection = searcher.Get();
            foreach (var item in collection)
            {
                using (item)
                {
                    var name = item["Name"]?.ToString()?.Trim() ?? string.Empty;
                    if (TaktStringHelper.IsNullOrWhiteSpace(name))
                        continue;

                    var width = ToInt(item["CurrentHorizontalResolution"]);
                    var height = ToInt(item["CurrentVerticalResolution"]);
                    var ram = ramByName.TryGetValue(name, out var mapped) ? mapped : ToLong(item["AdapterRAM"]);
                    gpus.Add(new TaktGpuInfo
                    {
                        Name = name,
                        DriverVersion = item["DriverVersion"]?.ToString()?.Trim() ?? string.Empty,
                        VideoProcessor = item["VideoProcessor"]?.ToString()?.Trim() ?? string.Empty,
                        AdapterRamBytes = ram < 0 ? 0 : ram,
                        Resolution = width > 0 && height > 0 ? $"{width}×{height}" : string.Empty
                    });
                }
            }
        }
        catch
        {
            return gpus;
        }

        return gpus;
    }

    /// <summary>
    /// 从显示适配器类注册表读取显存。
    /// </summary>
    /// <returns>
    /// 适配器名称到显存字节数。
    /// </returns>
    /// <remarks>
    /// 键路径：SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}。
    /// </remarks>
    private static Dictionary<string, long> ReadGpuMemoryByName()
    {
        var map = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
        if (!OperatingSystem.IsWindows())
            return map;

        try
        {
            using var root = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Control\Class\{4d36e968-e325-11ce-bfc1-08002be10318}");
            if (root is null)
                return map;

            foreach (var subName in root.GetSubKeyNames())
            {
                if (subName.Length != 4 || !int.TryParse(subName, out _))
                    continue;

                using var sub = root.OpenSubKey(subName);
                var name = sub?.GetValue("DriverDesc") as string;
                if (TaktStringHelper.IsNullOrWhiteSpace(name))
                    continue;

                var ram = ReadRegistryMemory(sub, "HardwareInformation.qwMemorySize");
                if (ram <= 0)
                    ram = ReadRegistryMemory(sub, "HardwareInformation.MemorySize");
                if (ram > 0)
                    map[name.Trim()] = ram;
            }
        }
        catch
        {
            // 注册表失败时回退 WMI AdapterRAM。
        }

        return map;
    }

    /// <summary>
    /// 读取注册表中的显存数值。
    /// </summary>
    /// <param name="key">
    /// 适配器子键。
    /// </param>
    /// <param name="valueName">
    /// 值名称。
    /// </param>
    /// <returns>
    /// 字节数；读不到时为 0。
    /// </returns>
    private static long ReadRegistryMemory(RegistryKey? key, string valueName)
    {
        var value = key?.GetValue(valueName);
        return value switch
        {
            long l => l,
            int i => i < 0 ? 0 : i,
            uint u => u,
            ulong ul => ul > long.MaxValue ? 0 : (long)ul,
            byte[] bytes when bytes.Length >= 8 => BitConverter.ToInt64(bytes, 0),
            byte[] bytes when bytes.Length >= 4 => BitConverter.ToUInt32(bytes, 0),
            _ => 0
        };
    }

    /// <summary>
    /// 通过 WMI 读取打印机。
    /// </summary>
    /// <returns>
    /// 打印机列表。
    /// </returns>
    private static IReadOnlyList<TaktPrinterInfo> ReadPrinters()
    {
        if (!OperatingSystem.IsWindows())
            return [];

        var printers = new List<TaktPrinterInfo>();
        try
        {
            using var searcher = new ManagementObjectSearcher(
                "SELECT Name, DriverName, PortName, Default, PrinterStatus, WorkOffline FROM Win32_Printer");
            using var collection = searcher.Get();
            foreach (var item in collection)
            {
                using (item)
                {
                    var name = item["Name"]?.ToString()?.Trim() ?? string.Empty;
                    if (TaktStringHelper.IsNullOrWhiteSpace(name))
                        continue;

                    printers.Add(new TaktPrinterInfo
                    {
                        Name = name,
                        DriverName = item["DriverName"]?.ToString()?.Trim() ?? string.Empty,
                        PortName = item["PortName"]?.ToString()?.Trim() ?? string.Empty,
                        IsDefault = item["Default"] is true,
                        Status = MapPrinterStatus(item["WorkOffline"] is true, ToInt(item["PrinterStatus"]))
                    });
                }
            }
        }
        catch
        {
            return printers;
        }

        return printers
            .OrderByDescending(x => x.IsDefault)
            .ThenBy(x => x.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 把打印机状态码转成简体原文。
    /// </summary>
    /// <param name="offline">
    /// WorkOffline 为 true 时离线。
    /// </param>
    /// <param name="status">
    /// Win32_Printer.PrinterStatus。
    /// </param>
    /// <returns>
    /// 就绪、正在打印、离线、暂停、错误或未知。
    /// </returns>
    /// <remarks>
    /// PrinterStatus：3=就绪，4=正在打印，5=预热，6=停止打印，7=离线。
    /// </remarks>
    private static string MapPrinterStatus(bool offline, int status)
    {
        if (offline || status == 7)
            return "ui.text.offline.message";
        return status switch
        {
            3 => "ui.text.ready.message",
            4 or 5 => "ui.text.printing.status",
            6 => "ui.text.paused.message",
            1 or 2 => "ui.text.unknown.message",
            _ => status <= 0 ? "ui.text.unknown.message" : "ui.text.error.error"
        };
    }

    /// <summary>
    /// 把 WMI 数值转成 int。
    /// </summary>
    /// <param name="value">
    /// WMI 属性值。
    /// </param>
    /// <returns>
    /// 整数值；无法转换时为 0。
    /// </returns>
    private static int ToInt(object? value)
    {
        try
        {
            return value is null ? 0 : Convert.ToInt32(value);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 把 WMI 数值转成 long。
    /// </summary>
    /// <param name="value">
    /// WMI 属性值。
    /// </param>
    /// <returns>
    /// 长整数值；无法转换时为 0。
    /// </returns>
    private static long ToLong(object? value)
    {
        try
        {
            return value is null ? 0 : Convert.ToInt64(value);
        }
        catch
        {
            return 0;
        }
    }

    /// <summary>
    /// 读取全部关系类型的处理器拓扑。
    /// </summary>
    /// <remarks>
    /// 对应 Win32 LOGICAL_PROCESSOR_RELATIONSHIP.RelationAll。
    /// </remarks>
    private const int RelationAll = 0xffff;

    /// <summary>
    /// 物理核心关系。
    /// </summary>
    /// <remarks>
    /// 对应 RelationProcessorCore。每条记录代表一颗物理核心。
    /// </remarks>
    private const int RelationProcessorCore = 0;

    /// <summary>
    /// 物理封装关系。
    /// </summary>
    /// <remarks>
    /// 对应 RelationProcessorPackage。每条记录代表一颗 CPU。
    /// </remarks>
    private const int RelationProcessorPackage = 3;

    /// <summary>
    /// 全部处理器组。
    /// </summary>
    /// <remarks>
    /// 传给 GetActiveProcessorCount，统计所有处理器组的逻辑处理器。
    /// </remarks>
    private const ushort AllProcessorGroups = 0xffff;

    /// <summary>
    /// 读取系统空闲、内核与用户时间。
    /// </summary>
    /// <param name="idleTime">
    /// 空闲时间。
    /// </param>
    /// <param name="kernelTime">
    /// 内核时间。
    /// </param>
    /// <param name="userTime">
    /// 用户时间。
    /// </param>
    /// <returns>
    /// 成功时为 true。
    /// </returns>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetSystemTimes(out FileTime idleTime, out FileTime kernelTime, out FileTime userTime);

    /// <summary>
    /// 读取处理器拓扑信息。
    /// </summary>
    /// <param name="relationshipType">
    /// 关系类型。RelationAll 返回全部记录。
    /// </param>
    /// <param name="buffer">
    /// 输出缓冲区；首次可传空指针以取得长度。
    /// </param>
    /// <param name="returnedLength">
    /// 缓冲区长度。
    /// </param>
    /// <returns>
    /// 成功时为 true。
    /// </returns>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetLogicalProcessorInformationEx(int relationshipType, IntPtr buffer, ref int returnedLength);

    /// <summary>
    /// 读取指定处理器组的活动逻辑处理器数。
    /// </summary>
    /// <param name="groupNumber">
    /// 处理器组；0xffff 表示全部组。
    /// </param>
    /// <returns>
    /// 逻辑处理器数。
    /// </returns>
    [DllImport("kernel32.dll")]
    private static extern uint GetActiveProcessorCount(ushort groupNumber);

    /// <summary>
    /// 读取物理内存状态。
    /// </summary>
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);

    /// <summary>
    /// Win32 FILETIME。
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct FileTime
    {
        /// <summary>
        /// 低 32 位。
        /// </summary>
        public uint Low;

        /// <summary>
        /// 高 32 位。
        /// </summary>
        public uint High;

        /// <summary>
        /// 合成 64 位计数。
        /// </summary>
        /// <returns>
        /// 无符号 64 位时间。
        /// </returns>
        public readonly ulong ToUInt64() => ((ulong)High << 32) | Low;
    }

    /// <summary>
    /// Win32 MEMORYSTATUSEX。
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        /// <summary>
        /// 结构长度。
        /// </summary>
        public uint Length;

        /// <summary>
        /// 内存负载百分比。
        /// </summary>
        public uint MemoryLoad;

        /// <summary>
        /// 物理内存总量。
        /// </summary>
        public ulong TotalPhys;

        /// <summary>
        /// 物理内存可用量。
        /// </summary>
        public ulong AvailPhys;

        /// <summary>
        /// 页面文件总量。
        /// </summary>
        public ulong TotalPageFile;

        /// <summary>
        /// 页面文件可用量。
        /// </summary>
        public ulong AvailPageFile;

        /// <summary>
        /// 虚拟内存总量。
        /// </summary>
        public ulong TotalVirtual;

        /// <summary>
        /// 虚拟内存可用量。
        /// </summary>
        public ulong AvailVirtual;

        /// <summary>
        /// 保留可用扩展虚拟内存。
        /// </summary>
        public ulong AvailExtendedVirtual;
    }
}

