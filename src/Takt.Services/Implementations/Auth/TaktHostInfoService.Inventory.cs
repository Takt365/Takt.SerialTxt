// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktHostInfoService.Inventory.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：采集本机 BIOS、主板、处理器、内存、磁盘、网卡等全部主机信息。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Management;
using Microsoft.Win32;
using Takt.Models.Helpers;
using Takt.Models.Options;

namespace Takt.Services.Implementations.Auth;

public sealed partial class TaktHostInfoService
{
    /// <summary>
    /// 主机清单缓存锁。
    /// </summary>
    private readonly object _inventoryGate = new();

    /// <summary>
    /// 进程内已采集的主机清单。
    /// </summary>
    private TaktHostInventory? _inventory;

    /// <summary>
    /// 采集本机全部主机信息。
    /// </summary>
    /// <returns>
    /// 主机清单。
    /// </returns>
    /// <remarks>
    /// 首次调用后进程内缓存。单项 WMI 失败时跳过该项。
    /// </remarks>
    public TaktHostInventory GetInventory()
    {
        lock (_inventoryGate)
        {
            return _inventory ??= CaptureInventory();
        }
    }

    /// <summary>
    /// 实际采集主机清单。
    /// </summary>
    /// <returns>
    /// 新采集的主机清单。
    /// </returns>
    private static TaktHostInventory CaptureInventory()
    {
        var sections = new List<TaktHostInventorySection>();
        AddSection(sections, "ui.text.hostcomputer.label", ReadComputerSystem());
        AddSection(sections, "ui.text.hostos.label", ReadOperatingSystem());
        AddSection(sections, "BIOS", ReadBios());
        AddSection(sections, "ui.text.hostboard.label", ReadBaseBoard());
        AddSection(sections, "ui.text.hostchassis.label", ReadEnclosure());
        AddSection(sections, "ui.text.hostprocessor.label", ReadProcessors());
        AddSection(sections, "ui.text.hostcpucache.label", ReadCache());
        AddSection(sections, "ui.text.hostmemory.label", ReadPhysicalMemory());
        AddSection(sections, "ui.text.hostdisk.label", ReadPhysicalDisks());
        AddSection(sections, "ui.text.hostlogicaldisk.label", ReadLogicalDisks());
        AddSection(sections, "ui.text.hostpartition.label", ReadPartitions());
        AddSection(sections, "ui.text.hostoptical.label", ReadOpticalDrives());
        AddSection(sections, "ui.text.hostgpu.label", ReadVideoControllers());
        AddSection(sections, "ui.text.hostmonitor.label", ReadMonitors());
        AddSection(sections, "ui.text.hostnic.label", ReadNetworkAdapters());
        AddSection(sections, "ui.text.hostsound.label", ReadSoundDevices());
        AddSection(sections, "USB", ReadUsb());
        AddSection(sections, "ui.text.hostbattery.label", ReadBatteries());
        AddSection(sections, "ui.text.hostinput.label", ReadInputDevices());
        AddSection(sections, "ui.text.hostports.label", ReadPorts());
        AddSection(sections, "ui.text.hostsensor.label", ReadSensors());
        AddSection(sections, "TPM", ReadTpm());
        AddSection(sections, "ui.text.text4f106a95.label", ReadPrinterInventory());
        AddSection(sections, "ui.text.hosttimezone.label", ReadTimeZone());
        AddSection(sections, "ui.text.hostaccount.label", ReadAccounts());
        AddSection(sections, "ui.text.hosthotfix.label", ReadHotfixes());
        AddSection(sections, "ui.text.hoststartup.label", ReadStartup());
        AddSection(sections, "ui.text.hostshare.label", ReadShares());
        AddSection(sections, "ui.text.hostprograms.label", ReadInstalledPrograms());
        AddSection(sections, "ui.text.hostpnp.label", ReadPnP());
        AddSection(sections, "ui.text.hoststorage.label", ReadStorageMedia());
        AddSection(sections, "ui.text.hostservices.label", ReadServices());
        AddSection(sections, "ui.text.hostprocess.label", ReadProcesses());
        AddSection(sections, "ui.text.hostenv.label", ReadEnvironment());
        return new TaktHostInventory
        {
            Sections = sections,
            CapturedAt = DateTime.Now
        };
    }

    /// <summary>
    /// 加入非空分类。
    /// </summary>
    /// <param name="sections">
    /// 分类列表。
    /// </param>
    /// <param name="title">
    /// 分类名称。
    /// </param>
    /// <param name="items">
    /// 条目。
    /// </param>
    private static void AddSection(List<TaktHostInventorySection> sections, string title, List<TaktHostInventoryItem> items)
    {
        if (items.Count == 0)
            return;
        sections.Add(new TaktHostInventorySection { Title = title, Items = items });
    }

    /// <summary>
    /// 采集计算机系统。
    /// </summary>
    /// <returns>
    /// 计算机条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadComputerSystem()
    {
        var items = new List<TaktHostInventoryItem>();
        var (packages, cores, logical, performanceCores, efficiencyCores) = ReadCpuTopology();
        foreach (var row in QueryCim("Win32_ComputerSystem", "Manufacturer", "Model", "SystemType", "SystemFamily", "SystemSKUNumber", "Domain", "Workgroup", "PartOfDomain", "TotalPhysicalMemory", "NumberOfProcessors", "NumberOfLogicalProcessors", "PrimaryOwnerName", "PCSystemType", "HypervisorPresent"))
        {
            Add(items, "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, "ui.text.hostmodel.label", Text(row, "Model"));
            Add(items, "ui.text.hostsystemtype.label", Text(row, "SystemType"));
            Add(items, "ui.text.hostsystemfamily.label", Text(row, "SystemFamily"));
            Add(items, "SKU", Text(row, "SystemSKUNumber"));
            Add(items, "ui.text.hostdomain.label", Text(row, "Domain"), true);
            Add(items, "ui.text.hostworkgroup.label", Text(row, "Workgroup"));
            Add(items, "ui.text.hostpartofdomain.label", YesNo(row, "PartOfDomain"));
            Add(items, "ui.text.hostphysicalmemory.label", Bytes(row, "TotalPhysicalMemory"));
            Add(items, "ui.text.hostpackages.label", packages.ToString(CultureInfo.InvariantCulture));
            Add(items, "ui.text.hostphysicalcores.label", cores.ToString(CultureInfo.InvariantCulture));
            AddHybridCoreItems(items, performanceCores, efficiencyCores);
            Add(items, "ui.text.hostlogicalprocessorcount.label", logical.ToString(CultureInfo.InvariantCulture));
            AddThreadsPerCoreItem(items, cores, logical);
            Add(items, "ui.text.hostowner.label", Text(row, "PrimaryOwnerName"), true);
            Add(items, "ui.text.hosthypervisor.label", YesNo(row, "HypervisorPresent"));
        }
        if (items.All(item => item.Name != "ui.text.hostphysicalcores.label"))
        {
            Add(items, "ui.text.hostpackages.label", packages.ToString(CultureInfo.InvariantCulture));
            Add(items, "ui.text.hostphysicalcores.label", cores.ToString(CultureInfo.InvariantCulture));
            AddHybridCoreItems(items, performanceCores, efficiencyCores);
            Add(items, "ui.text.hostlogicalprocessorcount.label", logical.ToString(CultureInfo.InvariantCulture));
            AddThreadsPerCoreItem(items, cores, logical);
        }
        foreach (var row in QueryCim("Win32_ComputerSystemProduct", "UUID", "Vendor", "Name", "Version", "IdentifyingNumber"))
        {
            Add(items, "ui.text.hostuuid.label", Text(row, "UUID"), true);
            Add(items, "ui.text.hostsystemvendor.label", Text(row, "Vendor"));
            Add(items, "ui.text.hostsystemname.label", Text(row, "Name"));
            Add(items, "ui.text.hostsystemversion.label", Text(row, "Version"));
            Add(items, "ui.text.hostsystemid.label", Text(row, "IdentifyingNumber"), true);
        }
        return items;
    }

    /// <summary>
    /// 采集操作系统。
    /// </summary>
    /// <returns>
    /// 操作系统条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadOperatingSystem()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_OperatingSystem", "Caption", "Version", "BuildNumber", "OSArchitecture", "InstallDate", "LastBootUpTime", "SerialNumber", "RegisteredUser", "Organization", "WindowsDirectory", "SystemDirectory", "FreePhysicalMemory", "TotalVirtualMemorySize", "FreeVirtualMemory", "NumberOfUsers", "MUILanguages"))
        {
            Add(items, "ui.text.name.label", Text(row, "Caption"));
            Add(items, "ui.text.version.message", Text(row, "Version"));
            Add(items, "ui.text.hostbuild.label", Text(row, "BuildNumber"));
            Add(items, "ui.text.architecture.label", Text(row, "OSArchitecture"));
            Add(items, "ui.text.hostinstalldate.label", When(row, "InstallDate"));
            Add(items, "ui.text.hostlastboot.label", When(row, "LastBootUpTime"));
            Add(items, "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, "ui.text.hostregistereduser.label", Text(row, "RegisteredUser"), true);
            Add(items, "ui.text.hostorganization.label", Text(row, "Organization"));
            Add(items, "ui.text.hostwindowsdir.label", Text(row, "WindowsDirectory"));
            Add(items, "ui.text.hostsystemdir.label", Text(row, "SystemDirectory"));
            Add(items, "ui.text.hostfreememory.label", Kilobytes(row, "FreePhysicalMemory"));
            Add(items, "ui.text.hostvirtualtotal.label", Kilobytes(row, "TotalVirtualMemorySize"));
            Add(items, "ui.text.hostvirtualfree.label", Kilobytes(row, "FreeVirtualMemory"));
            Add(items, "ui.text.hostusercount.label", Text(row, "NumberOfUsers"));
            Add(items, "ui.text.hostuilanguage.label", Join(row, "MUILanguages"));
        }
        foreach (var row in QueryCim("Win32_PageFileUsage", "Name", "AllocatedBaseSize", "CurrentUsage", "PeakUsage"))
        {
            Add(items, "ui.text.hostpagefile.label", Text(row, "Name"));
            Add(items, "ui.text.hostpagefilesize.label", Megabytes(row, "AllocatedBaseSize"));
            Add(items, "ui.text.hostpagefileused.label", Megabytes(row, "CurrentUsage"));
            Add(items, "ui.text.hostpagefilepeak.label", Megabytes(row, "PeakUsage"));
        }
        Add(items, "ui.text.hostuptime.label", FormatUptime());
        var (_, osCores, logical, _, _) = ReadCpuTopology();
        Add(items, "ui.text.hostphysicalcores.label", osCores.ToString(CultureInfo.InvariantCulture));
        Add(items, "ui.text.hostlogicalprocessorcount.label", logical.ToString(CultureInfo.InvariantCulture));
        return items;
    }

    /// <summary>
    /// 采集 BIOS。
    /// </summary>
    /// <returns>
    /// BIOS 条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadBios()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_BIOS", "Manufacturer", "Name", "Version", "SMBIOSBIOSVersion", "SMBIOSMajorVersion", "SMBIOSMinorVersion", "ReleaseDate", "SerialNumber", "CurrentLanguage", "Status", "BIOSVersion"))
        {
            Add(items, "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, "ui.text.name.label", Text(row, "Name"));
            Add(items, "ui.text.version.message", Text(row, "Version"));
            Add(items, "ui.text.hostsmbios.label", Text(row, "SMBIOSBIOSVersion"));
            Add(items, "ui.text.hostsmbiosmajor.label", Text(row, "SMBIOSMajorVersion"));
            Add(items, "ui.text.hostsmbiosminor.label", Text(row, "SMBIOSMinorVersion"));
            Add(items, "ui.text.hostreleasedate.label", When(row, "ReleaseDate"));
            Add(items, "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, "ui.text.hostcurrentlanguage.label", Text(row, "CurrentLanguage"));
            Add(items, "ui.text.status.label", Text(row, "Status"));
            Add(items, "ui.text.hostbiosversion.label", Join(row, "BIOSVersion"));
        }
        return items;
    }

    /// <summary>
    /// 采集主板。
    /// </summary>
    /// <returns>
    /// 主板条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadBaseBoard()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_BaseBoard", "Manufacturer", "Product", "Model", "SerialNumber", "Version", "Tag", "Status"))
        {
            Add(items, "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, "ui.text.hostmodel.label", Text(row, "Product"));
            Add(items, "ui.text.hostboardmodel.label", Text(row, "Model"));
            Add(items, "ui.text.hostboardserial.label", Text(row, "SerialNumber"), true);
            Add(items, "ui.text.version.message", Text(row, "Version"));
            Add(items, "ui.text.hosttag.label", Text(row, "Tag"));
            Add(items, "ui.text.status.label", Text(row, "Status"));
        }
        return items;
    }

    /// <summary>
    /// 采集机箱。
    /// </summary>
    /// <returns>
    /// 机箱条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadEnclosure()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_SystemEnclosure", "Manufacturer", "Model", "SerialNumber", "SMBIOSAssetTag", "ChassisTypes", "LockPresent"))
        {
            Add(items, "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, "ui.text.hostmodel.label", Text(row, "Model"));
            Add(items, "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, "ui.text.hostasset.label", Text(row, "SMBIOSAssetTag"), true);
            Add(items, "ui.text.hostchassistype.label", Chassis(row));
            Add(items, "ui.text.hostchassislock.label", YesNo(row, "LockPresent"));
        }
        return items;
    }

    /// <summary>
    /// 采集处理器。
    /// </summary>
    /// <returns>
    /// 处理器条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadProcessors()
    {
        var items = new List<TaktHostInventoryItem>();
        var (packages, cores, logical, performanceCores, efficiencyCores) = ReadCpuTopology();
        var rows = QueryAllCim("Win32_Processor");
        if (rows.Count == 0)
            rows = QueryCim("Win32_Processor", "Name", "Manufacturer", "ProcessorId", "SerialNumber", "NumberOfCores", "NumberOfLogicalProcessors", "ThreadCount", "NumberOfEnabledCore", "MaxClockSpeed", "CurrentClockSpeed", "SocketDesignation", "L2CacheSize", "L3CacheSize", "Architecture", "Caption", "Status", "VirtualizationFirmwareEnabled", "AddressWidth");

        var index = 0;
        foreach (var row in rows)
        {
            index++;
            var prefix = "CPU " + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.name.label", Text(row, "Name"));
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, prefix + "ui.text.hostprocessorid.label", Text(row, "ProcessorId"), true);
            var serial = Text(row, "SerialNumber");
            Add(items, prefix + "ui.text.serialnumber.message", TaktStringHelper.IsNullOrWhiteSpace(serial) ? Text(row, "ProcessorId") : serial, true);
            Add(items, prefix + "ui.text.hostcores.label", ProcessorCoreText(row, rows.Count, cores));
            Add(items, prefix + "ui.text.hostlogicalprocessors.label", ProcessorLogicalText(row, rows.Count, logical));
            Add(items, prefix + "ui.text.hostmaxclock.label", Clock(row, "MaxClockSpeed"));
            Add(items, prefix + "ui.text.hostcurrentclock.label", Clock(row, "CurrentClockSpeed"));
            Add(items, prefix + "ui.text.hostsocket.label", Text(row, "SocketDesignation"));
            Add(items, prefix + "ui.text.hostl2.label", Kilobytes(row, "L2CacheSize"));
            Add(items, prefix + "ui.text.hostl3.label", Kilobytes(row, "L3CacheSize"));
            Add(items, prefix + "ui.text.architecture.label", ProcessorArchitecture(row));
            Add(items, prefix + "ui.text.description.label", Text(row, "Caption"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
            Add(items, prefix + "ui.text.hostvirtualization.label", YesNo(row, "VirtualizationFirmwareEnabled"));
            Add(items, prefix + "ui.text.hostaddresswidth.label", Text(row, "AddressWidth"));
        }

        var header = new List<TaktHostInventoryItem>
        {
            Item("ui.text.hostpackages.label", (index > 0 ? index : packages).ToString(CultureInfo.InvariantCulture)),
            Item("ui.text.hostphysicalcores.label", cores.ToString(CultureInfo.InvariantCulture))
        };
        if (efficiencyCores > 0)
        {
            header.Add(Item("ui.text.hostperformancecores.label", performanceCores.ToString(CultureInfo.InvariantCulture)));
            header.Add(Item("ui.text.hostefficiencycores.label", efficiencyCores.ToString(CultureInfo.InvariantCulture)));
        }
        header.Add(Item("ui.text.hostlogicalprocessorcount.label", logical.ToString(CultureInfo.InvariantCulture)));
        if (cores > 0 && logical >= cores && logical % cores == 0)
            header.Add(Item("ui.text.hostthreadspercore.label", (logical / cores).ToString(CultureInfo.InvariantCulture)));
        items.InsertRange(0, header);
        return items;
    }

    /// <summary>
    /// 混合架构时写入性能核心与能效核心。
    /// </summary>
    /// <param name="items">
    /// 清单条目。
    /// </param>
    /// <param name="performanceCores">
    /// 性能核心数。
    /// </param>
    /// <param name="efficiencyCores">
    /// 能效核心数。
    /// </param>
    private static void AddHybridCoreItems(List<TaktHostInventoryItem> items, int performanceCores, int efficiencyCores)
    {
        if (efficiencyCores <= 0)
            return;

        Add(items, "ui.text.hostperformancecores.label", performanceCores.ToString(CultureInfo.InvariantCulture));
        Add(items, "ui.text.hostefficiencycores.label", efficiencyCores.ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// 写入每颗物理核心的线程数。
    /// </summary>
    /// <param name="items">
    /// 清单条目。
    /// </param>
    /// <param name="cores">
    /// 物理核心数。
    /// </param>
    /// <param name="logical">
    /// 逻辑处理器数。
    /// </param>
    private static void AddThreadsPerCoreItem(List<TaktHostInventoryItem> items, int cores, int logical)
    {
        if (cores <= 0 || logical < cores || logical % cores != 0)
            return;

        Add(items, "ui.text.hostthreadspercore.label", (logical / cores).ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>
    /// 读取单颗 CPU 的物理核心数。
    /// </summary>
    /// <param name="row">
    /// Win32_Processor 行。
    /// </param>
    /// <param name="packageCount">
    /// 已读到的 CPU 颗数。
    /// </param>
    /// <param name="totalCores">
    /// 整机物理核心数。
    /// </param>
    /// <returns>
    /// 核心数文本。
    /// </returns>
    private static string ProcessorCoreText(Dictionary<string, object?> row, int packageCount, int totalCores)
    {
        if (packageCount == 1 && totalCores > 0)
            return totalCores.ToString(CultureInfo.InvariantCulture);

        var cores = ToInt(Value(row, "NumberOfCores"));
        if (cores <= 0)
            cores = ToInt(Value(row, "NumberOfEnabledCore"));
        return cores <= 0 ? string.Empty : cores.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 读取单颗 CPU 的逻辑处理器数。
    /// </summary>
    /// <param name="row">
    /// Win32_Processor 行。
    /// </param>
    /// <param name="packageCount">
    /// 已读到的 CPU 颗数。
    /// </param>
    /// <param name="totalLogical">
    /// 整机逻辑处理器数。
    /// </param>
    /// <returns>
    /// 逻辑处理器文本。
    /// </returns>
    private static string ProcessorLogicalText(Dictionary<string, object?> row, int packageCount, int totalLogical)
    {
        if (packageCount == 1 && totalLogical > 0)
            return totalLogical.ToString(CultureInfo.InvariantCulture);

        var logical = ToInt(Value(row, "NumberOfLogicalProcessors"));
        if (logical <= 0)
            logical = ToInt(Value(row, "ThreadCount"));
        return logical <= 0 ? string.Empty : logical.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 把 Win32_Processor.Architecture 转成架构名。
    /// </summary>
    /// <param name="row">
    /// Win32_Processor 行。
    /// </param>
    /// <returns>
    /// x86、x64、ARM、ARM64 或原始编号。
    /// </returns>
    private static string ProcessorArchitecture(Dictionary<string, object?> row)
    {
        var code = ToInt(Value(row, "Architecture"));
        return code switch
        {
            0 => "x86",
            5 => "ARM",
            9 => "x64",
            12 => "ARM64",
            _ => Text(row, "Architecture")
        };
    }

    /// <summary>
    /// 采集处理器缓存。
    /// </summary>
    /// <returns>
    /// 缓存条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadCache()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_CacheMemory", "Purpose", "Level", "InstalledSize", "MaxCacheSize", "Status"))
        {
            index++;
            var prefix = "ui.text.cache.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.hostpurpose.label", Text(row, "Purpose"));
            Add(items, prefix + "ui.text.hostlevel.label", Text(row, "Level"));
            Add(items, prefix + "ui.text.hostcapacity.label", Kilobytes(row, "InstalledSize"));
            Add(items, prefix + "ui.text.hostmaxcapacity.label", Kilobytes(row, "MaxCacheSize"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
        }
        return items;
    }

    /// <summary>
    /// 采集内存条。
    /// </summary>
    /// <returns>
    /// 内存条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPhysicalMemory()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_PhysicalMemory", "Manufacturer", "PartNumber", "SerialNumber", "Capacity", "Speed", "ConfiguredClockSpeed", "DeviceLocator", "BankLabel", "SMBIOSMemoryType", "FormFactor"))
        {
            index++;
            var prefix = "ui.text.memorymodule.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, prefix + "ui.text.hostpartnumber.label", Text(row, "PartNumber"));
            Add(items, prefix + "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, prefix + "ui.text.hostcapacity.label", Bytes(row, "Capacity"));
            Add(items, prefix + "ui.text.hostspeed.label", Clock(row, "Speed"));
            Add(items, prefix + "ui.text.hostconfiguredclock.label", Clock(row, "ConfiguredClockSpeed"));
            Add(items, prefix + "ui.text.hostsocket.label", Text(row, "DeviceLocator"));
            Add(items, prefix + "Bank", Text(row, "BankLabel"));
            Add(items, prefix + "ui.text.type.label", Text(row, "SMBIOSMemoryType"));
            Add(items, prefix + "ui.text.hostformfactor.label", Text(row, "FormFactor"));
        }
        items.Insert(0, Item("ui.text.hostmemorycount.label", index.ToString(CultureInfo.InvariantCulture)));
        foreach (var row in QueryCim("Win32_PhysicalMemoryArray", "MemoryDevices", "MaxCapacity"))
        {
            Add(items, "ui.text.hostmemoryslots.label", Text(row, "MemoryDevices"));
            Add(items, "ui.text.hostmaxcapacity.label", Kilobytes(row, "MaxCapacity"));
        }
        return items;
    }

    /// <summary>
    /// 采集物理硬盘。
    /// </summary>
    /// <returns>
    /// 硬盘条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPhysicalDisks()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_DiskDrive", "Model", "Caption", "SerialNumber", "InterfaceType", "MediaType", "Size", "FirmwareRevision", "Partitions", "Status", "DeviceID"))
        {
            index++;
            var prefix = "ui.text.disk.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            var model = Text(row, "Model");
            Add(items, prefix + "ui.text.name.label", TaktStringHelper.IsNullOrWhiteSpace(model) ? Text(row, "Caption") : model);
            Add(items, prefix + "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, prefix + "ui.text.hostinterface.label", Text(row, "InterfaceType"));
            Add(items, prefix + "ui.text.hostmedia.label", Text(row, "MediaType"));
            Add(items, prefix + "ui.text.hostcapacity.label", Bytes(row, "Size"));
            Add(items, prefix + "ui.text.hostfirmware.label", Text(row, "FirmwareRevision"));
            Add(items, prefix + "ui.text.hostpartitioncount.label", Text(row, "Partitions"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
            Add(items, prefix + "ui.text.hostdevice.label", Text(row, "DeviceID"));
        }
        items.Insert(0, Item("ui.text.hostdiskcount.label", index.ToString(CultureInfo.InvariantCulture)));
        return items;
    }

    /// <summary>
    /// 采集逻辑磁盘。
    /// </summary>
    /// <returns>
    /// 逻辑磁盘条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadLogicalDisks()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_LogicalDisk", "DeviceID", "VolumeName", "VolumeSerialNumber", "FileSystem", "Size", "FreeSpace", "DriveType", "ProviderName"))
        {
            var prefix = Text(row, "DeviceID") + " ";
            Add(items, prefix + "ui.text.volumelabel.label", Text(row, "VolumeName"));
            Add(items, prefix + "ui.text.hostvolumeserial.label", Text(row, "VolumeSerialNumber"), true);
            Add(items, prefix + "ui.text.filesystem.label", Text(row, "FileSystem"));
            Add(items, prefix + "ui.text.hostcapacity.label", Bytes(row, "Size"));
            Add(items, prefix + "ui.text.hostfreespace.label", Bytes(row, "FreeSpace"));
            Add(items, prefix + "ui.text.hostdrivetype.label", DriveKind(row));
            Add(items, prefix + "ui.text.hostprovider.label", Text(row, "ProviderName"));
        }
        return items;
    }

    /// <summary>
    /// 采集磁盘分区。
    /// </summary>
    /// <returns>
    /// 分区条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPartitions()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_DiskPartition", "Name", "Size", "Type", "Bootable", "PrimaryPartition"))
        {
            var prefix = Text(row, "Name") + " ";
            Add(items, prefix + "ui.text.hostcapacity.label", Bytes(row, "Size"));
            Add(items, prefix + "ui.text.type.label", Text(row, "Type"));
            Add(items, prefix + "ui.text.hostbootable.label", YesNo(row, "Bootable"));
            Add(items, prefix + "ui.text.hostprimarypartition.label", YesNo(row, "PrimaryPartition"));
        }
        return items;
    }

    /// <summary>
    /// 采集光驱。
    /// </summary>
    /// <returns>
    /// 光驱条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadOpticalDrives()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_CDROMDrive", "Name", "Drive", "Manufacturer", "MediaLoaded", "Status"))
        {
            index++;
            var prefix = "ui.text.opticaldrive.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.name.label", Text(row, "Name"));
            Add(items, prefix + "ui.text.driveletter.label", Text(row, "Drive"));
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, prefix + "ui.text.hostmedialoaded.label", YesNo(row, "MediaLoaded"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
        }
        return items;
    }

    /// <summary>
    /// 采集显卡。
    /// </summary>
    /// <returns>
    /// 显卡条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadVideoControllers()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_VideoController", "Name", "AdapterCompatibility", "VideoProcessor", "DriverVersion", "DriverDate", "AdapterRAM", "CurrentHorizontalResolution", "CurrentVerticalResolution", "CurrentRefreshRate", "Status", "PNPDeviceID"))
        {
            index++;
            var prefix = "GPU " + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.hostmodel.label", Text(row, "Name"));
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "AdapterCompatibility"));
            Add(items, prefix + "ui.text.videoprocessor.label", Text(row, "VideoProcessor"));
            Add(items, prefix + "ui.text.driverversion.label", Text(row, "DriverVersion"));
            Add(items, prefix + "ui.text.hostdriverdate.label", When(row, "DriverDate"));
            Add(items, prefix + "ui.text.videomemory.label", Bytes(row, "AdapterRAM"));
            var width = Text(row, "CurrentHorizontalResolution");
            var height = Text(row, "CurrentVerticalResolution");
            if (!TaktStringHelper.IsNullOrWhiteSpace(width) && !TaktStringHelper.IsNullOrWhiteSpace(height))
                Add(items, prefix + "ui.text.resolution.label", width + "×" + height);
            Add(items, prefix + "ui.text.hostrefresh.label", Text(row, "CurrentRefreshRate"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
            Add(items, prefix + "ui.text.hostdeviceid.label", Text(row, "PNPDeviceID"), true);
        }
        items.Insert(0, Item("ui.text.hostgpucount.label", index.ToString(CultureInfo.InvariantCulture)));
        return items;
    }

    /// <summary>
    /// 采集显示器。
    /// </summary>
    /// <returns>
    /// 显示器条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadMonitors()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_DesktopMonitor", "Name", "MonitorManufacturer", "ScreenWidth", "ScreenHeight", "PNPDeviceID", "Status"))
        {
            index++;
            var prefix = "ui.text.monitor.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.name.label", Text(row, "Name"));
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "MonitorManufacturer"));
            var width = Text(row, "ScreenWidth");
            var height = Text(row, "ScreenHeight");
            if (!TaktStringHelper.IsNullOrWhiteSpace(width) && !TaktStringHelper.IsNullOrWhiteSpace(height))
                Add(items, prefix + "ui.text.resolution.label", width + "×" + height);
            Add(items, prefix + "ui.text.hostdeviceid.label", Text(row, "PNPDeviceID"), true);
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
        }
        foreach (var row in Query(@"root\wmi", "WmiMonitorID", "ManufacturerName", "UserFriendlyName", "SerialNumberID", "YearOfManufacture"))
        {
            Add(items, "ui.text.hostmonitormanufacturer.label", Decode(row, "ManufacturerName"));
            Add(items, "ui.text.hostmonitorname.label", Decode(row, "UserFriendlyName"));
            Add(items, "ui.text.hostmonitorserial.label", Decode(row, "SerialNumberID"), true);
            Add(items, "ui.text.hostyear.label", Text(row, "YearOfManufacture"));
        }
        return items;
    }

    /// <summary>
    /// 采集网卡。
    /// </summary>
    /// <returns>
    /// 网卡条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadNetworkAdapters()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in QueryCim("Win32_NetworkAdapter", "Name", "Manufacturer", "MACAddress", "NetEnabled", "Speed", "AdapterType", "PhysicalAdapter", "NetConnectionStatus"))
        {
            var mac = Text(row, "MACAddress");
            if (TaktStringHelper.IsNullOrWhiteSpace(mac) && Text(row, "PhysicalAdapter") != "True")
                continue;
            index++;
            var prefix = "ui.text.networkadapter.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.name.label", Text(row, "Name"));
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, prefix + "MAC", mac, true);
            Add(items, prefix + "ui.text.hostenabled.label", YesNo(row, "NetEnabled"));
            Add(items, prefix + "ui.text.hostrate.label", Text(row, "Speed"));
            Add(items, prefix + "ui.text.type.label", Text(row, "AdapterType"));
            Add(items, prefix + "ui.text.hostphysicalnic.label", YesNo(row, "PhysicalAdapter"));
            Add(items, prefix + "ui.text.hostlinkstatus.label", Text(row, "NetConnectionStatus"));
        }
        foreach (var row in QueryCim("Win32_NetworkAdapterConfiguration", "Description", "MACAddress", "IPAddress", "DefaultIPGateway", "DNSServerSearchOrder", "DHCPEnabled", "IPEnabled"))
        {
            if (row.TryGetValue("IPEnabled", out var enabled) && enabled is not true)
                continue;
            var prefix = Text(row, "Description") + " ";
            Add(items, prefix + "MAC", Text(row, "MACAddress"), true);
            Add(items, prefix + "IP", Join(row, "IPAddress"), true);
            Add(items, prefix + "ui.text.hostgateway.label", Join(row, "DefaultIPGateway"), true);
            Add(items, prefix + "DNS", Join(row, "DNSServerSearchOrder"), true);
            Add(items, prefix + "DHCP", YesNo(row, "DHCPEnabled"));
        }
        return items;
    }

    /// <summary>
    /// 采集声卡。
    /// </summary>
    /// <returns>
    /// 声卡条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadSoundDevices()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_SoundDevice", "Name", "Manufacturer", "Status"))
        {
            var prefix = Text(row, "Name") + " ";
            Add(items, prefix + "ui.text.hostmanufacturer.label", Text(row, "Manufacturer"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
        }
        return items;
    }

    /// <summary>
    /// 采集 USB 控制器与集线器。
    /// </summary>
    /// <returns>
    /// USB 条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadUsb()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_USBController", "Name", "Manufacturer", "Status"))
            Add(items, "ui.text.hostcontroller.label", Text(row, "Name") + " " + Text(row, "Manufacturer"));
        foreach (var row in QueryCim("Win32_USBHub", "Name", "Status"))
            Add(items, "ui.text.hosthub.label", Text(row, "Name"));
        return items;
    }

    /// <summary>
    /// 采集电池。
    /// </summary>
    /// <returns>
    /// 电池条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadBatteries()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Battery", "Name", "EstimatedChargeRemaining", "BatteryStatus", "DesignVoltage", "Status"))
        {
            var prefix = Text(row, "Name") + " ";
            Add(items, prefix + "ui.text.hostcharge.label", Text(row, "EstimatedChargeRemaining"));
            Add(items, prefix + "ui.text.hostbatterystatus.label", Text(row, "BatteryStatus"));
            Add(items, prefix + "ui.text.hostdesignvoltage.label", Text(row, "DesignVoltage"));
            Add(items, prefix + "ui.text.status.label", Text(row, "Status"));
        }
        return items;
    }

    /// <summary>
    /// 采集键盘和鼠标。
    /// </summary>
    /// <returns>
    /// 输入设备条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadInputDevices()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Keyboard", "Name", "Description", "Layout"))
            Add(items, "ui.text.hostkeyboard.label", JoinParts(Text(row, "Name"), Text(row, "Layout")));
        foreach (var row in QueryCim("Win32_PointingDevice", "Name", "Manufacturer", "NumberOfButtons"))
            Add(items, "ui.text.hostmouse.label", JoinParts(Text(row, "Name"), Text(row, "Manufacturer"), Text(row, "NumberOfButtons")));
        return items;
    }

    /// <summary>
    /// 采集端口与插槽。
    /// </summary>
    /// <returns>
    /// 端口条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPorts()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_SerialPort", "Name", "DeviceID", "ProviderType"))
            Add(items, "ui.text.hostserialport.label", JoinParts(Text(row, "Name"), Text(row, "DeviceID"), Text(row, "ProviderType")));
        foreach (var row in QueryCim("Win32_ParallelPort", "Name", "DeviceID"))
            Add(items, "ui.text.hostparallelport.label", JoinParts(Text(row, "Name"), Text(row, "DeviceID")));
        foreach (var row in QueryCim("Win32_SystemSlot", "SlotDesignation", "CurrentUsage", "MaxDataWidth"))
            Add(items, "ui.text.hostsocket.label", JoinParts(Text(row, "SlotDesignation"), Text(row, "CurrentUsage"), Text(row, "MaxDataWidth")));
        foreach (var row in QueryCim("Win32_PortConnector", "ExternalReferenceDesignator", "InternalReferenceDesignator", "ConnectorType"))
            Add(items, "ui.text.port.label", JoinParts(Text(row, "ExternalReferenceDesignator"), Text(row, "InternalReferenceDesignator")));
        foreach (var row in QueryCim("Win32_SCSIController", "Name", "Manufacturer"))
            Add(items, "SCSI", JoinParts(Text(row, "Name"), Text(row, "Manufacturer")));
        foreach (var row in QueryCim("Win32_IDEController", "Name", "Manufacturer"))
            Add(items, "IDE", JoinParts(Text(row, "Name"), Text(row, "Manufacturer")));
        return items;
    }

    /// <summary>
    /// 采集风扇、温度和电压。
    /// </summary>
    /// <returns>
    /// 传感器条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadSensors()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Fan", "Name", "Status", "DesiredSpeed"))
            Add(items, "ui.text.hostfan.label", JoinParts(Text(row, "Name"), Text(row, "DesiredSpeed"), Text(row, "Status")));
        foreach (var row in QueryCim("Win32_TemperatureProbe", "Name", "CurrentReading", "Status"))
            Add(items, "ui.text.hosttempprobe.label", JoinParts(Text(row, "CurrentReading"), Text(row, "Status")));
        foreach (var row in QueryCim("Win32_VoltageProbe", "Name", "CurrentReading", "Status"))
            Add(items, "ui.text.hostvoltageprobe.label", JoinParts(Text(row, "CurrentReading"), Text(row, "Status")));
        foreach (var row in Query(@"root\wmi", "MSAcpi_ThermalZoneTemperature", "InstanceName", "CurrentTemperature"))
        {
            var raw = ToLong(Value(row, "CurrentTemperature"));
            var celsius = raw > 0 ? ((raw / 10d) - 273.15).ToString("0.0", CultureInfo.InvariantCulture) + " °C" : string.Empty;
            Add(items, "ui.text.hosttemperature.label", JoinParts(Text(row, "InstanceName"), celsius));
        }
        return items;
    }

    /// <summary>
    /// 采集 TPM。
    /// </summary>
    /// <returns>
    /// TPM 条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadTpm()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in Query(@"root\cimv2\Security\MicrosoftTpm", "Win32_Tpm", "ManufacturerIdTxt", "ManufacturerVersion", "SpecVersion", "IsEnabled_InitialValue", "IsActivated_InitialValue"))
        {
            Add(items, "ui.text.hostmanufacturer.label", Text(row, "ManufacturerIdTxt"));
            Add(items, "ui.text.hostmanufacturerversion.label", Text(row, "ManufacturerVersion"));
            Add(items, "ui.text.hostspec.label", Text(row, "SpecVersion"));
            Add(items, "ui.text.hostenabled.label", YesNo(row, "IsEnabled_InitialValue"));
            Add(items, "ui.text.hostactivated.label", YesNo(row, "IsActivated_InitialValue"));
        }
        return items;
    }

    /// <summary>
    /// 采集打印机。
    /// </summary>
    /// <returns>
    /// 打印机条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPrinterInventory()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Printer", "Name", "DriverName", "PortName", "Default"))
            Add(items, Text(row, "Name"), JoinParts(Text(row, "DriverName"), Text(row, "PortName")));
        return items;
    }

    /// <summary>
    /// 采集时区。
    /// </summary>
    /// <returns>
    /// 时区条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadTimeZone()
    {
        var items = new List<TaktHostInventoryItem>();
        Add(items, "ui.text.hosttimezone.label", TimeZoneInfo.Local.DisplayName);
        Add(items, "ui.text.hosttimezoneid.label", TimeZoneInfo.Local.Id);
        return items;
    }

    /// <summary>
    /// 采集用户账户。
    /// </summary>
    /// <returns>
    /// 账户条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadAccounts()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_UserAccount", "Name", "FullName", "Disabled", "LocalAccount"))
            Add(items, "ui.text.hostaccountname.label", JoinParts(Text(row, "Name"), Text(row, "FullName")), true);
        return items;
    }

    /// <summary>
    /// 采集系统补丁。
    /// </summary>
    /// <returns>
    /// 补丁条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadHotfixes()
    {
        var items = new List<TaktHostInventoryItem>();
        var count = 0;
        foreach (var row in QueryCim("Win32_QuickFixEngineering", "HotFixID", "Description", "InstalledOn"))
        {
            count++;
            Add(items, Text(row, "HotFixID"), JoinParts(Text(row, "Description"), Text(row, "InstalledOn")));
        }
        if (count > 0)
            items.Insert(0, Item("ui.text.hosthotfixcount.label", count.ToString(CultureInfo.InvariantCulture)));
        return items;
    }

    /// <summary>
    /// 采集启动项。
    /// </summary>
    /// <returns>
    /// 启动项条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadStartup()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_StartupCommand", "Name", "Command", "Location"))
            Add(items, Text(row, "Name"), JoinParts(Text(row, "Command"), Text(row, "Location")));
        return items;
    }

    /// <summary>
    /// 采集共享。
    /// </summary>
    /// <returns>
    /// 共享条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadShares()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Share", "Name", "Path", "Description"))
            Add(items, Text(row, "Name"), JoinParts(Text(row, "Path"), Text(row, "Description")), true);
        return items;
    }

    /// <summary>
    /// 采集已安装程序。
    /// </summary>
    /// <returns>
    /// 已安装程序条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadInstalledPrograms()
    {
        var names = new SortedSet<string>(StringComparer.CurrentCultureIgnoreCase);
        foreach (var path in new[]
        {
            @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
            @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
        })
        {
            try
            {
                using var key = Registry.LocalMachine.OpenSubKey(path);
                if (key is null)
                    continue;
                foreach (var subName in key.GetSubKeyNames())
                {
                    using var sub = key.OpenSubKey(subName);
                    var name = sub?.GetValue("DisplayName") as string;
                    if (TaktStringHelper.IsNullOrWhiteSpace(name))
                        continue;
                    var version = sub?.GetValue("DisplayVersion") as string;
                    names.Add(JoinParts(name.Trim(), version?.Trim() ?? string.Empty));
                }
            }
            catch
            {
                // 注册表不可读时跳过。
            }
        }

        var items = new List<TaktHostInventoryItem>();
        foreach (var name in names)
            Add(items, "ui.text.hostprogram.label", name);
        if (items.Count > 0)
            items.Insert(0, Item("ui.text.hostprogramcount.label", names.Count.ToString(CultureInfo.InvariantCulture)));
        return items;
    }

    /// <summary>
    /// 采集即插即用设备。
    /// </summary>
    /// <returns>
    /// 设备条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadPnP()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_PnPEntity", "Name", "PNPClass", "Manufacturer", "Status"))
        {
            var name = Text(row, "Name");
            if (TaktStringHelper.IsNullOrWhiteSpace(name))
                continue;
            Add(items, TaktStringHelper.IsNullOrWhiteSpace(Text(row, "PNPClass")) ? "ui.text.hostdevice.label" : Text(row, "PNPClass"), JoinParts(name, Text(row, "Manufacturer"), Text(row, "Status")));
        }
        return items;
    }


    /// <summary>
    /// 采集 Windows 服务。
    /// </summary>
    /// <returns>
    /// 服务条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadServices()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var row in QueryCim("Win32_Service", "Name", "DisplayName", "State", "StartMode"))
            Add(items, Text(row, "DisplayName"), JoinParts(Text(row, "Name"), Text(row, "State"), Text(row, "StartMode")));
        return items;
    }

    /// <summary>
    /// 采集当前进程。
    /// </summary>
    /// <returns>
    /// 进程条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadProcesses()
    {
        var items = new List<TaktHostInventoryItem>();
        try
        {
            var processes = System.Diagnostics.Process.GetProcesses()
                .Select(process =>
                {
                    using (process)
                    {
                        var memory = 0L;
                        try { memory = process.WorkingSet64; } catch { memory = 0; }
                        return (Name: process.ProcessName, Id: process.Id, Memory: memory);
                    }
                })
                .OrderBy(process => process.Name, StringComparer.OrdinalIgnoreCase)
                .ToList();
            Add(items, "ui.text.hostprocesscount.label", processes.Count.ToString(CultureInfo.InvariantCulture));
            foreach (var process in processes)
                Add(items, process.Name, "PID " + process.Id.ToString(CultureInfo.InvariantCulture) + " " + TaktStringHelper.FormatBytes(process.Memory));
        }
        catch
        {
            // 进程列表不可读时跳过。
        }
        return items;
    }

    /// <summary>
    /// 采集环境变量。
    /// </summary>
    /// <returns>
    /// 环境变量条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadEnvironment()
    {
        var items = new List<TaktHostInventoryItem>();
        foreach (var target in new[] { EnvironmentVariableTarget.Machine, EnvironmentVariableTarget.User })
        {
            try
            {
                var values = Environment.GetEnvironmentVariables(target);
                foreach (System.Collections.DictionaryEntry entry in values)
                {
                    var name = Convert.ToString(entry.Key, CultureInfo.InvariantCulture) ?? string.Empty;
                    var value = Convert.ToString(entry.Value, CultureInfo.InvariantCulture) ?? string.Empty;
                    var sensitive = name.Contains("PASSWORD", StringComparison.OrdinalIgnoreCase)
                        || name.Contains("TOKEN", StringComparison.OrdinalIgnoreCase)
                        || name.Contains("SECRET", StringComparison.OrdinalIgnoreCase);
                    if (sensitive)
                        continue;
                    Add(items, name, value, true);
                }
            }
            catch
            {
                // 环境变量不可读时跳过。
            }
        }
        return items;
    }

    /// <summary>
    /// 采集存储物理磁盘与可靠性。
    /// </summary>
    /// <returns>
    /// 存储条目。
    /// </returns>
    private static List<TaktHostInventoryItem> ReadStorageMedia()
    {
        var items = new List<TaktHostInventoryItem>();
        var index = 0;
        foreach (var row in Query(@"root\Microsoft\Windows\Storage", "MSFT_PhysicalDisk", "FriendlyName", "SerialNumber", "MediaType", "BusType", "Size", "HealthStatus", "FirmwareVersion"))
        {
            index++;
            var prefix = "ui.text.physicaldisk.label" + index.ToString(CultureInfo.InvariantCulture) + " ";
            Add(items, prefix + "ui.text.name.label", Text(row, "FriendlyName"));
            Add(items, prefix + "ui.text.serialnumber.message", Text(row, "SerialNumber"), true);
            Add(items, prefix + "ui.text.hostmedia.label", MediaKind(row));
            Add(items, prefix + "ui.text.hostbus.label", BusKind(row));
            Add(items, prefix + "ui.text.hostcapacity.label", Bytes(row, "Size"));
            Add(items, prefix + "ui.text.hosthealth.label", HealthKind(row));
            Add(items, prefix + "ui.text.hostfirmware.label", Text(row, "FirmwareVersion"));
        }
        foreach (var row in QueryCim("Win32_CodecFile", "Caption", "FileName", "Manufacturer"))
            Add(items, "ui.text.hostcodec.label", JoinParts(Text(row, "Caption"), Text(row, "FileName"), Text(row, "Manufacturer")));
        return items;
    }

    /// <summary>
    /// 查询默认命名空间中的 WMI 类。
    /// </summary>
    /// <param name="wmiClass">
    /// WMI 类名。
    /// </param>
    /// <param name="properties">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 属性字典列表。
    /// </returns>
    private static List<Dictionary<string, object?>> QueryCim(string wmiClass, params string[] properties)
        => Query(@"root\cimv2", wmiClass, properties);

    /// <summary>
    /// 查询默认命名空间中的全部 WMI 属性。
    /// </summary>
    /// <param name="wmiClass">
    /// WMI 类名。
    /// </param>
    /// <returns>
    /// 属性字典列表。
    /// </returns>
    private static List<Dictionary<string, object?>> QueryAllCim(string wmiClass)
        => Query(@"root\cimv2", wmiClass);

    /// <summary>
    /// 查询指定命名空间中的 WMI 类。
    /// </summary>
    /// <param name="scope">
    /// WMI 命名空间。
    /// </param>
    /// <param name="wmiClass">
    /// WMI 类名。
    /// </param>
    /// <param name="properties">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 属性字典列表。
    /// </returns>
    private static List<Dictionary<string, object?>> Query(string scope, string wmiClass, params string[] properties)
    {
        var rows = new List<Dictionary<string, object?>>();
        if (!OperatingSystem.IsWindows())
            return rows;
        try
        {
            var sql = properties.Length == 0
                ? "SELECT * FROM " + wmiClass
                : "SELECT " + string.Join(", ", properties) + " FROM " + wmiClass;
            using var searcher = new ManagementObjectSearcher(scope, sql);
            using var collection = searcher.Get();
            foreach (ManagementBaseObject item in collection)
            {
                using (item)
                {
                    var row = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
                    if (properties.Length == 0)
                    {
                        foreach (var property in item.Properties)
                        {
                            try
                            {
                                row[property.Name] = property.Value;
                            }
                            catch
                            {
                                row[property.Name] = null;
                            }
                        }
                    }
                    else
                    {
                        foreach (var property in properties)
                        {
                            try
                            {
                                row[property] = item[property];
                            }
                            catch
                            {
                                row[property] = null;
                            }
                        }
                    }
                    rows.Add(row);
                }
            }
        }
        catch
        {
            // 当前系统不支持该类时返回已读结果。
        }
        return rows;
    }

    /// <summary>
    /// 读取 WMI 属性。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 属性值。
    /// </returns>
    private static object? Value(Dictionary<string, object?> row, string name)
        => row.TryGetValue(name, out var value) ? value : null;

    /// <summary>
    /// 读取文本。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 文本。
    /// </returns>
    private static string Text(Dictionary<string, object?> row, string name)
        => Convert.ToString(Value(row, name), CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;

    /// <summary>
    /// 读取布尔文本。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 是或否。
    /// </returns>
    private static string YesNo(Dictionary<string, object?> row, string name)
        => Value(row, name) switch
        {
            bool flag => flag ? "是" : "否",
            _ => string.Empty
        };

    /// <summary>
    /// 读取字节容量。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 容量文本。
    /// </returns>
    private static string Bytes(Dictionary<string, object?> row, string name)
    {
        var value = ToLong(Value(row, name));
        return value <= 0 ? string.Empty : TaktStringHelper.FormatBytes(value);
    }

    /// <summary>
    /// 读取千字节容量。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 容量文本。
    /// </returns>
    private static string Kilobytes(Dictionary<string, object?> row, string name)
    {
        var value = ToLong(Value(row, name));
        return value <= 0 ? string.Empty : TaktStringHelper.FormatBytes(value * 1024);
    }

    /// <summary>
    /// 读取兆字节容量。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 容量文本。
    /// </returns>
    private static string Megabytes(Dictionary<string, object?> row, string name)
    {
        var value = ToLong(Value(row, name));
        return value <= 0 ? string.Empty : TaktStringHelper.FormatBytes(value * 1024 * 1024);
    }

    /// <summary>
    /// 读取兆赫频率。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 频率文本。
    /// </returns>
    private static string Clock(Dictionary<string, object?> row, string name)
    {
        var value = ToLong(Value(row, name));
        return value <= 0 ? string.Empty : value.ToString(CultureInfo.InvariantCulture) + " MHz";
    }

    /// <summary>
    /// 读取 WMI 时间。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 时间文本。
    /// </returns>
    private static string When(Dictionary<string, object?> row, string name)
    {
        var text = Text(row, name);
        if (TaktStringHelper.GetLength(text) < 8)
            return text;
        try
        {
            return TaktDateHelper.FormatDateTime(ManagementDateTimeConverter.ToDateTime(text));
        }
        catch
        {
            return text;
        }
    }

    /// <summary>
    /// 拼接数组属性。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 拼接文本。
    /// </returns>
    private static string Join(Dictionary<string, object?> row, string name)
    {
        var value = Value(row, name);
        if (value is Array array)
        {
            var parts = new List<string>();
            foreach (var item in array)
            {
                var text = Convert.ToString(item, CultureInfo.InvariantCulture)?.Trim();
                if (!TaktStringHelper.IsNullOrWhiteSpace(text))
                    parts.Add(text);
            }
            return string.Join(", ", parts);
        }
        return Text(row, name);
    }

    /// <summary>
    /// 解码 WMI 字符数组。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <param name="name">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 解码文本。
    /// </returns>
    private static string Decode(Dictionary<string, object?> row, string name)
    {
        if (Value(row, name) is not Array array)
            return Text(row, name);
        var chars = new List<char>();
        foreach (var item in array)
        {
            var code = ToInt(item);
            if (code <= 0)
                continue;
            chars.Add((char)code);
        }
        return new string(chars.ToArray()).Trim();
    }

    /// <summary>
    /// 拼接非空片段。
    /// </summary>
    /// <param name="parts">
    /// 片段。
    /// </param>
    /// <returns>
    /// 拼接文本。
    /// </returns>
    private static string JoinParts(params string[] parts)
        => string.Join(" ", parts.Where(part => !TaktStringHelper.IsNullOrWhiteSpace(part)));

    /// <summary>
    /// 追加一条非空信息。
    /// </summary>
    /// <param name="items">
    /// 条目列表。
    /// </param>
    /// <param name="name">
    /// 名称。
    /// </param>
    /// <param name="value">
    /// 内容。
    /// </param>
    /// <param name="sensitive">
    /// 是否为标识信息。
    /// </param>
    private static void Add(List<TaktHostInventoryItem> items, string name, string value, bool sensitive = false)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return;
        items.Add(Item(name, value, sensitive));
    }

    /// <summary>
    /// 创建一条信息。
    /// </summary>
    /// <param name="name">
    /// 名称。
    /// </param>
    /// <param name="value">
    /// 内容。
    /// </param>
    /// <param name="sensitive">
    /// 是否为标识信息。
    /// </param>
    /// <returns>
    /// 信息条目。
    /// </returns>
    private static TaktHostInventoryItem Item(string name, string value, bool sensitive = false)
        => new() { Name = name.Trim(), Value = value.Trim(), IsSensitive = sensitive };


    /// <summary>
    /// 读取机箱类型。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <returns>
    /// 机箱类型文本。
    /// </returns>
    private static string Chassis(Dictionary<string, object?> row)
    {
        var code = ToInt(Value(row, "ChassisTypes") is Array array && array.Length > 0 ? array.GetValue(0) : Value(row, "ChassisTypes"));
        return code switch
        {
            3 => "ui.text.hostdesktop.label",
            8 => "ui.text.hostportable.label",
            9 => "ui.text.hostlaptop.label",
            10 => "ui.text.hostlaptop.label",
            1 => "ui.text.text29c075ce.label",
            2 => "ui.text.unknown.message",
            0 => string.Empty,
            _ => code.ToString(CultureInfo.InvariantCulture)
        };
    }

    /// <summary>
    /// 读取逻辑磁盘类型。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <returns>
    /// 驱动器类型文本。
    /// </returns>
    private static string DriveKind(Dictionary<string, object?> row)
        => ToInt(Value(row, "DriveType")) switch
        {
            2 => "ui.text.hostremovable.label",
            3 => "ui.text.hostlocaldisk.label",
            4 => "ui.text.hostnetwork.label",
            5 => "ui.text.hostcd.label",
            6 => "ui.text.hostramdisk.label",
            0 => string.Empty,
            var code => code.ToString(CultureInfo.InvariantCulture)
        };

    /// <summary>
    /// 读取物理磁盘介质。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <returns>
    /// 介质文本。
    /// </returns>
    private static string MediaKind(Dictionary<string, object?> row)
        => ToInt(Value(row, "MediaType")) switch
        {
            3 => "HDD",
            4 => "SSD",
            5 => "SCM",
            0 => "ui.text.unknown.message",
            var code => code.ToString(CultureInfo.InvariantCulture)
        };

    /// <summary>
    /// 读取物理磁盘总线。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <returns>
    /// 总线文本。
    /// </returns>
    private static string BusKind(Dictionary<string, object?> row)
        => ToInt(Value(row, "BusType")) switch
        {
            1 => "SCSI",
            3 => "ATA",
            7 => "USB",
            8 => "RAID",
            9 => "iSCSI",
            10 => "SAS",
            11 => "SATA",
            17 => "NVMe",
            0 => "ui.text.unknown.message",
            var code => code.ToString(CultureInfo.InvariantCulture)
        };

    /// <summary>
    /// 读取物理磁盘健康状态。
    /// </summary>
    /// <param name="row">
    /// WMI 行。
    /// </param>
    /// <returns>
    /// 健康状态文本。
    /// </returns>
    private static string HealthKind(Dictionary<string, object?> row)
        => ToInt(Value(row, "HealthStatus")) switch
        {
            0 => "ui.text.hosthealthy.label",
            1 => "ui.text.hostwarning.label",
            2 => "ui.text.hostunhealthy.label",
            5 => "ui.text.unknown.message",
            var code => code.ToString(CultureInfo.InvariantCulture)
        };

    /// <summary>
    /// 读取一类 WMI 属性的全部文本。
    /// </summary>
    /// <param name="wmiClass">
    /// WMI 类名。
    /// </param>
    /// <param name="property">
    /// 属性名。
    /// </param>
    /// <returns>
    /// 以逗号分隔的文本。
    /// </returns>
    private static string ReadHardwareText(string wmiClass, string property)
    {
        var values = QueryCim(wmiClass, property)
            .Select(row => Text(row, property))
            .Where(value => !TaktStringHelper.IsNullOrWhiteSpace(value))
            .Distinct(StringComparer.OrdinalIgnoreCase);
        return string.Join(", ", values);
    }

    /// <summary>
    /// 读取一类 WMI 实例数量。
    /// </summary>
    /// <param name="wmiClass">
    /// WMI 类名。
    /// </param>
    /// <returns>
    /// 数量文本。
    /// </returns>
    private static string ReadHardwareCount(string wmiClass)
        => QueryCim(wmiClass, "Name").Count.ToString(CultureInfo.InvariantCulture);

    /// <summary>
    /// 读取 CPU 序列号。
    /// </summary>
    /// <returns>
    /// CPU 序列号。
    /// </returns>
    private static string ReadCpuSerial()
    {
        var serial = ReadHardwareText("Win32_Processor", "SerialNumber");
        return TaktStringHelper.IsNullOrWhiteSpace(serial) ? ReadHardwareText("Win32_Processor", "ProcessorId") : serial;
    }

    /// <summary>
    /// 读取系统运行时间。
    /// </summary>
    /// <returns>
    /// 运行时间文本。
    /// </returns>
    private static string FormatUptime()
    {
        var uptime = TimeSpan.FromMilliseconds(Environment.TickCount64);
        return ((int)uptime.TotalDays).ToString(CultureInfo.InvariantCulture) + "ui.text.text3bef42bf.label" + uptime.Hours.ToString(CultureInfo.InvariantCulture) + "ui.text.hours.label" + uptime.Minutes.ToString(CultureInfo.InvariantCulture) + "ui.text.text6bf599d4.label";
    }
}
