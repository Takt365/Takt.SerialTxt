// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktSystemInfoViewModel.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：系统信息页：使用率卡片、主机与程序信息、硬盘显卡打印机表格。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Collections.ObjectModel;
using System.Reflection;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Takt.Models.Constants;
using Takt.Models.Options;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Serial.Composition;
using Takt.Serial.Services;
using Takt.Serial.Localization;
using Takt.Models.Helpers;

namespace Takt.Serial.ViewModels;

/// <summary>
/// 系统信息页视图模型。
/// </summary>
public sealed partial class TaktSystemInfoViewModel : ObservableObject
{
    /// <summary>
    /// 本机信息采集服务。
    /// </summary>
    private readonly ITaktHostInfoService _hostInfo;

    /// <summary>
    /// 权限服务。
    /// </summary>
    private readonly ITaktRbacService _rbac;

    /// <summary>
    /// 状态栏服务。
    /// </summary>
    private readonly ITaktAppStatusService _appStatus;

    /// <summary>
    /// 最近一次身份快照。
    /// </summary>
    private TaktHostInfo? _identity;

    /// <summary>
    /// 最近一次使用率快照。
    /// </summary>
    private TaktHostUsage? _usage;

    /// <summary>
    /// 最近一次设备清单。
    /// </summary>
    private TaktHostDevices? _devices;

    /// <summary>
    /// 刷新进行中，避免重入。
    /// </summary>
    private int _refreshing;

    /// <summary>
    /// 程序信息行。
    /// </summary>
    public ObservableCollection<TaktInfoPair> AppRows { get; } = [];

    /// <summary>
    /// 主机信息行。
    /// </summary>
    public ObservableCollection<TaktInfoPair> HostRows { get; } = [];


    /// <summary>
    /// 硬盘表格。
    /// </summary>
    public ObservableCollection<TaktDiskRow> DiskRows { get; } = [];

    /// <summary>
    /// 显卡表格。
    /// </summary>
    public ObservableCollection<TaktGpuRow> GpuRows { get; } = [];

    /// <summary>
    /// 打印机表格。
    /// </summary>
    public ObservableCollection<TaktPrinterRow> PrinterRows { get; } = [];

    /// <summary>
    /// 主机清单分类。
    /// </summary>
    public ObservableCollection<TaktHostInventorySectionRow> InventorySections { get; } = [];

    /// <summary>
    /// 最近一次主机清单。
    /// </summary>
    private TaktHostInventory? _inventory;

    /// <summary>
    /// 主机清单采集中。
    /// </summary>
    private int _inventoryLoading;


    /// <summary>
    /// 构造系统信息视图模型。
    /// </summary>
    /// <param name="hostInfo">
    /// 本机信息采集服务。
    /// </param>
    /// <param name="rbac">
    /// 权限服务。
    /// </param>
    /// <param name="appStatus">
    /// 状态栏服务。
    /// </param>
    public TaktSystemInfoViewModel(
        ITaktHostInfoService hostInfo,
        ITaktRbacService? rbac = null,
        ITaktAppStatusService? appStatus = null)
    {
        _hostInfo = hostInfo;
        _rbac = rbac ?? throw new ArgumentNullException(nameof(rbac));
        _appStatus = appStatus ?? throw new ArgumentNullException(nameof(appStatus));
        RebuildStaticRows();
    }

    /// <summary>
    /// CPU 使用率。
    /// </summary>
    [ObservableProperty]
    public partial double CpuUsagePercent { get; set; }

    /// <summary>
    /// 内存使用率。
    /// </summary>
    [ObservableProperty]
    public partial double MemoryUsagePercent { get; set; }

    /// <summary>
    /// 硬盘使用率。
    /// </summary>
    [ObservableProperty]
    public partial double DiskUsagePercent { get; set; }

    /// <summary>
    /// CPU 使用率文本。
    /// </summary>
    [ObservableProperty]
    public partial string CpuUsageText { get; set; } = "—";

    /// <summary>
    /// 内存使用率文本。
    /// </summary>
    [ObservableProperty]
    public partial string MemoryUsageText { get; set; } = "—";

    /// <summary>
    /// 硬盘使用率文本。
    /// </summary>
    [ObservableProperty]
    public partial string DiskUsageText { get; set; } = "—";

    /// <summary>
    /// CPU 卡片说明。
    /// </summary>
    [ObservableProperty]
    public partial string CpuDetailText { get; set; } = "—";

    /// <summary>
    /// 内存卡片说明。
    /// </summary>
    [ObservableProperty]
    public partial string MemoryDetailText { get; set; } = "—";

    /// <summary>
    /// 硬盘卡片说明。
    /// </summary>
    [ObservableProperty]
    public partial string DiskDetailText { get; set; } = "—";

    /// <summary>
    /// 采集时间文本。
    /// </summary>
    [ObservableProperty]
    public partial string CapturedAtText { get; set; } = "—";

    /// <summary>
    /// 无硬盘提示可见性。
    /// </summary>
    [ObservableProperty]
    public partial Visibility DiskEmptyVisibility { get; set; } = Visibility.Collapsed;

    /// <summary>
    /// 无显卡提示可见性。
    /// </summary>
    [ObservableProperty]
    public partial Visibility GpuEmptyVisibility { get; set; } = Visibility.Collapsed;

    /// <summary>
    /// 无打印机提示可见性。
    /// </summary>
    [ObservableProperty]
    public partial Visibility PrinterEmptyVisibility { get; set; } = Visibility.Collapsed;

    /// <summary>
    /// 刷新使用率与设备清单。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    [RelayCommand(CanExecute = nameof(CanReload))]
    public async Task RefreshAsync()
    {
        if (!_rbac.TryDemand(TaktPermCodes.ActionSystemReload, out var deny))
        {
            _appStatus.Set("ui.text.insufficientPerms.message", deny);
            return;
        }

        await RefreshCoreAsync(includeDevices: true);
    }

    /// <summary>
    /// 进入页面时加载系统信息。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public Task LoadPageAsync() => RefreshCoreAsync(includeDevices: true);

    /// <summary>
    /// 是否允许刷新系统信息。
    /// </summary>
    /// <returns>
    /// 具备系统信息刷新权限时为 true。
    /// </returns>
    private bool CanReload() => _rbac.Has(TaktPermCodes.ActionSystemReload);

    /// <summary>
    /// 仅刷新使用率。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public Task RefreshUsageAsync() => RefreshCoreAsync(includeDevices: false);

    /// <summary>
    /// 生成当前页面展示的系统信息文本。
    /// </summary>
    /// <returns>
    /// 可复制的纯文本。
    /// </returns>
    public string BuildCopyText()
    {
        var builder = new StringBuilder();
        AppendLine(builder, TaktLocalizer.T("ui.text.systeminformation.menu"));
        AppendLine(builder, TaktLocalizer.T("ui.text.collectiontime.label") + "\t" + CapturedAtText);
        builder.AppendLine();
        AppendLine(builder, TaktLocalizer.T("ui.text.cpuusage.label") + "\t" + CpuUsageText + "\t" + CpuDetailText);
        AppendLine(builder, TaktLocalizer.T("ui.text.memoryusage.label") + "\t" + MemoryUsageText + "\t" + MemoryDetailText);
        AppendLine(builder, TaktLocalizer.T("ui.text.diskusage.label") + "\t" + DiskUsageText + "\t" + DiskDetailText);
        builder.AppendLine();
        AppendPairs(builder, TaktLocalizer.T("ui.text.applicationinfo.label"), AppRows);
        AppendPairs(builder, TaktLocalizer.T("ui.text.hostinfo.label"), HostRows);
        AppendDisks(builder);
        AppendGpus(builder);
        AppendPrinters(builder);
        foreach (var section in InventorySections)
            AppendPairs(builder, section.Title, section.Rows);
        return builder.ToString().TrimEnd();
    }

    /// <summary>
    /// 复制成功后回写状态栏。
    /// </summary>
    public void NotifyCopied()
        => _appStatus.Set("ui.text.systeminfocopied.success");

    /// <summary>
    /// 复制失败后回写状态栏。
    /// </summary>
    public void NotifyCopyFailed()
        => _appStatus.Set("ui.text.systeminfocopyfailed.error");

    /// <summary>
    /// 语言切换后重绘文案。
    /// </summary>
    public void Relocalize()
    {
        RebuildStaticRows();
        if (_usage is not null)
            ApplyUsage(_usage);
        if (_devices is not null)
            ApplyDevices(_devices);
        if (_inventory is not null)
            ApplyInventory(_inventory);
    }

    /// <summary>
    /// 后台采集并回写界面。
    /// </summary>
    /// <param name="includeDevices">
    /// 为 true 时同时采集显卡与打印机。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private async Task RefreshCoreAsync(bool includeDevices)
    {
        if (Interlocked.Exchange(ref _refreshing, 1) == 1)
            return;

        try
        {
            var identity = _identity ?? await Task.Run(_hostInfo.GetCurrent).ConfigureAwait(true);
            var usage = await Task.Run(_hostInfo.GetUsage).ConfigureAwait(true);
            var devices = includeDevices || _devices is null
                ? await Task.Run(_hostInfo.GetDevices).ConfigureAwait(true)
                : _devices;

            _identity = identity;
            _usage = usage;
            _devices = devices;
            RebuildStaticRows();
            ApplyUsage(usage);
            ApplyDevices(devices);
            if (_inventory is null)
                _ = LoadInventoryAsync();
        }
        finally
        {
            Interlocked.Exchange(ref _refreshing, 0);
        }
    }

    /// <summary>
    /// 重建程序与主机键值行。
    /// </summary>
    private void RebuildStaticRows()
    {
        if (_identity is null)
            return;

        var host = _identity;
        var installPath = MaskPath(AppContext.BaseDirectory);
        var processPath = MaskPath(Environment.ProcessPath ?? string.Empty);

        Replace(AppRows,
        [
            Pair("ui.text.product.message", TaktBrand.ProductName),
            Pair("ui.text.version.message", ReadVersion()),
            Pair("ui.text.installlocation.message", installPath),
            Pair("ui.text.programpath.message", processPath),
            Pair("ui.text.runtime.label", Display(host.FrameworkDescription)),
            Pair("ui.text.architecture.label", Display(host.ProcessArchitecture))
        ]);

        var hostRows = new List<TaktInfoPair>
        {
            Pair("ui.text.computername.label", MaskHost(host.MachineName)),
            Pair("ui.text.hostname.label", MaskHost(host.HostName)),
            Pair("ui.text.systemuser.label", MaskUser(host.UserDisplayName)),
            Pair("ui.text.system.label", Display(host.SystemInfo)),
            Pair("ui.text.culture.label", Display(TaktStringHelper.IsNullOrWhiteSpace(host.OsUiCultureDisplayName) ? host.OsUiCulture : $"{host.OsUiCultureDisplayName} ({host.OsUiCulture})")),
            Pair("CPU", Display(host.CpuName)),
            Pair("ui.text.hostpackages.label", DisplayCount(host.CpuPackageCount)),
            Pair("ui.text.hostphysicalcores.label", DisplayCount(host.CpuCoreCount))
        };
        if (host.CpuEfficiencyCoreCount > 0)
        {
            hostRows.Add(Pair("ui.text.hostperformancecores.label", DisplayCount(host.CpuPerformanceCoreCount)));
            hostRows.Add(Pair("ui.text.hostefficiencycores.label", DisplayCount(host.CpuEfficiencyCoreCount)));
        }
        hostRows.Add(Pair("ui.text.hostlogicalprocessors.label", DisplayCount(host.CpuLogicalCount)));
        if (host.CpuCoreCount > 0 && host.CpuLogicalCount >= host.CpuCoreCount && host.CpuLogicalCount % host.CpuCoreCount == 0)
            hostRows.Add(Pair("ui.text.hostthreadspercore.label", DisplayCount(host.CpuLogicalCount / host.CpuCoreCount)));
        hostRows.AddRange(
        [
            Pair("CPU ID", MaskHost(host.CpuId)),
            Pair("ui.text.hostcpumanufacturer.label", Display(host.CpuManufacturer)),
            Pair("ui.text.hostcpuserial.label", MaskHost(host.CpuSerialNumber)),
            Pair("ui.text.hostboardmanufacturer.label", Display(host.BoardManufacturer)),
            Pair("ui.text.hostboardmodel.label", Display(host.BoardModel)),
            Pair("ui.text.hostboardnumber.label", MaskHost(host.BoardSerialNumber)),
            Pair("ui.text.hostbiosmanufacturer.label", Display(host.BiosManufacturer)),
            Pair("ui.text.hostbiosversion.label", Display(host.BiosVersion)),
            Pair("ui.text.hostbiosserial.label", MaskHost(host.BiosSerialNumber)),
            Pair("ui.text.hostgpucount.label", Display(host.GpuCount)),
            Pair("ui.text.hostgpumodel.label", Display(host.GpuNames)),
            Pair("ui.text.hostdiskname.label", Display(host.DiskNames)),
            Pair("ui.text.hostdiskserial.label", MaskHost(host.DiskSerialNumbers)),
            Pair("IPv4", MaskHost(host.LocalIpv4Addresses)),
            Pair("MAC", MaskHost(TaktStringHelper.IsNullOrWhiteSpace(host.MacAddresses) ? host.MacAddress : host.MacAddresses)),
            Pair("ui.text.architecture.label", Display(host.OsArchitecture))
        ]);
        Replace(HostRows, hostRows);


    }

    /// <summary>
    /// 回写使用率卡片与硬盘表。
    /// </summary>
    /// <param name="usage">
    /// 使用率快照。
    /// </param>
    private void ApplyUsage(TaktHostUsage usage)
    {
        CpuUsagePercent = usage.CpuUsagePercent;
        MemoryUsagePercent = usage.MemoryUsedPercent;
        CpuUsageText = TaktStringHelper.FormatPercent(usage.CpuUsagePercent);
        MemoryUsageText = TaktStringHelper.FormatPercent(usage.MemoryUsedPercent);
        CpuDetailText = FormatCpuDetail(_identity);
        MemoryDetailText = usage.MemoryTotalBytes <= 0
            ? "—"
            : $"{TaktStringHelper.FormatBytes(usage.MemoryTotalBytes - usage.MemoryAvailableBytes)} / {TaktStringHelper.FormatBytes(usage.MemoryTotalBytes)}";

        var focus = PickFocusDisk(usage.Disks);
        DiskUsagePercent = focus?.UsedPercent ?? 0;
        DiskUsageText = focus is null ? "—" : TaktStringHelper.FormatPercent(focus.UsedPercent);
        DiskDetailText = focus is null
            ? "—"
            : $"{focus.Name}  {TaktStringHelper.FormatBytes(focus.TotalBytes - focus.FreeBytes)} / {TaktStringHelper.FormatBytes(focus.TotalBytes)}";

        Replace(DiskRows, usage.Disks.Select(d => new TaktDiskRow
        {
            Name = d.Name,
            VolumeLabel = Display(d.VolumeLabel),
            FileSystem = Display(d.FileSystem),
            TotalText = TaktStringHelper.FormatBytes(d.TotalBytes),
            FreeText = TaktStringHelper.FormatBytes(d.FreeBytes),
            UsedText = TaktStringHelper.FormatPercent(d.UsedPercent)
        }));
        DiskEmptyVisibility = DiskRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        CapturedAtText = TaktDateHelper.FormatDateTime(usage.CapturedAt);
    }

    /// <summary>
    /// 回写显卡与打印机表格。
    /// </summary>
    /// <param name="devices">
    /// 设备清单。
    /// </param>
    private void ApplyDevices(TaktHostDevices devices)
    {
        Replace(GpuRows, devices.Gpus.Select(g => new TaktGpuRow
        {
            Name = Display(g.Name),
            DriverVersion = Display(g.DriverVersion),
            VideoProcessor = Display(g.VideoProcessor),
            MemoryText = g.AdapterRamBytes > 0 ? TaktStringHelper.FormatBytes(g.AdapterRamBytes) : "—",
            Resolution = Display(g.Resolution)
        }));
        Replace(PrinterRows, devices.Printers.Select(p => new TaktPrinterRow
        {
            Name = Display(p.Name),
            DriverName = Display(p.DriverName),
            PortName = Display(p.PortName),
            DefaultText = TaktLocalizer.T(p.IsDefault ? "ui.text.yes.message" : "ui.text.no2.message"),
            Status = TaktLocalizer.T(p.Status)
        }));
        GpuEmptyVisibility = GpuRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
        PrinterEmptyVisibility = PrinterRows.Count == 0 ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 后台采集主机清单并回写界面。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    private async Task LoadInventoryAsync()
    {
        if (Interlocked.Exchange(ref _inventoryLoading, 1) == 1)
            return;
        try
        {
            var inventory = await Task.Run(_hostInfo.GetInventory).ConfigureAwait(true);
            _inventory = inventory;
            ApplyInventory(inventory);
        }
        catch
        {
            // 清单采集失败时保持空分类。
        }
        finally
        {
            Interlocked.Exchange(ref _inventoryLoading, 0);
        }
    }

    /// <summary>
    /// 回写主机清单分类。
    /// </summary>
    /// <param name="inventory">
    /// 主机清单。
    /// </param>
    private void ApplyInventory(TaktHostInventory inventory)
    {
        Replace(InventorySections, inventory.Sections.Select(section => new TaktHostInventorySectionRow
        {
            Title = TranslateInventoryName(section.Title),
            Rows = section.Items.Select(item => new TaktInfoPair
            {
                Name = TranslateInventoryName(item.Name),
                Value = item.IsSensitive ? MaskHost(item.Value) : Display(TranslateInventoryValue(item.Value))
            }).ToList()
        }));
    }

    /// <summary>
    /// 翻译主机清单条目名称。
    /// </summary>
    /// <param name="name">
    /// 条目名称。
    /// </param>
    /// <returns>
    /// 当前语言的条目名称。
    /// </returns>
    /// <remarks>
    /// 仅翻译 ui.text. 键。进程名、服务名、设备名等采集原文保持原样。
    /// </remarks>
    private static string TranslateInventoryName(string name)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(name) || !name.Contains("ui.text.", StringComparison.Ordinal))
            return name;
        return TaktLocalizer.T(name);
    }

    /// <summary>
    /// 翻译主机清单中的是/否与翻译键。
    /// </summary>
    /// <param name="value">
    /// 条目内容。
    /// </param>
    /// <returns>
    /// 是/否或翻译键按当前语言展开；采集原文保持原样。
    /// </returns>
    /// <remarks>
    /// 采集服务把布尔值写成「是」「否」。主机、设备原文不随界面语言改写。
    /// </remarks>
    private static string TranslateInventoryValue(string value)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return value;
        if (value.Contains("ui.text.", StringComparison.Ordinal)
            || string.Equals(value, "是", StringComparison.Ordinal)
            || string.Equals(value, "否", StringComparison.Ordinal))
            return TaktLocalizer.T(value);
        return value;
    }

    /// <summary>
    /// 选择安装盘或首块就绪磁盘。
    /// </summary>
    /// <param name="disks">
    /// 磁盘列表。
    /// </param>
    /// <returns>
    /// 用于卡片展示的磁盘；没有时为 null。
    /// </returns>
    private static TaktDiskInfo? PickFocusDisk(IReadOnlyList<TaktDiskInfo> disks)
    {
        if (disks.Count == 0)
            return null;

        var root = Path.GetPathRoot(AppContext.BaseDirectory);
        if (!TaktStringHelper.IsNullOrWhiteSpace(root))
        {
            var match = disks.FirstOrDefault(d => string.Equals(d.Name, root, StringComparison.OrdinalIgnoreCase));
            if (match is not null)
                return match;
        }

        return disks[0];
    }

    /// <summary>
    /// 读取程序集版本。
    /// </summary>
    /// <returns>
    /// 信息版本或文件版本。
    /// </returns>
    private static string ReadVersion()
    {
        var asm = typeof(TaktBrand).Assembly;
        var informational = asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion?.Trim();
        if (!TaktStringHelper.IsNullOrWhiteSpace(informational))
            return informational;

        var file = asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version?.Trim();
        if (!TaktStringHelper.IsNullOrWhiteSpace(file))
            return file;

        return asm.GetName().Version?.ToString() ?? "—";
    }

    /// <summary>
    /// 构造已翻译的键值行。
    /// </summary>
    /// <param name="name">
    /// 简体名称。
    /// </param>
    /// <param name="value">
    /// 右侧内容。
    /// </param>
    /// <returns>
    /// 键值行。
    /// </returns>
    private static TaktInfoPair Pair(string name, string value)
        => new() { Name = TaktLocalizer.T(name), Value = Display(value) };

    /// <summary>
    /// 空白显示为破折号。
    /// </summary>
    /// <param name="value">
    /// 原文。
    /// </param>
    /// <returns>
    /// 展示文本。
    /// </returns>
    private static string Display(string? value)
        => TaktStringHelper.IsNullOrWhiteSpace(value) ? "—" : value.Trim();

    /// <summary>
    /// 把计数显示为文本。
    /// </summary>
    /// <param name="value">
    /// 颗数、核心数或逻辑处理器数。
    /// </param>
    /// <returns>
    /// 大于 0 的数字；否则为 "—".
    /// </returns>
    private static string DisplayCount(int value)
        => value > 0 ? value.ToString() : "—";

    /// <summary>
    /// 生成 CPU 卡片上的名称与核心摘要。
    /// </summary>
    /// <param name="host">
    /// 本机快照。
    /// </param>
    /// <returns>
    /// CPU 名称、物理核心与逻辑处理器。
    /// </returns>
    private static string FormatCpuDetail(TaktHostInfo? host)
    {
        if (host is null)
            return "—";

        var name = Display(host.CpuName);
        var cores = DisplayCount(host.CpuCoreCount);
        var logical = DisplayCount(host.CpuLogicalCount);
        return name + " · " + TaktLocalizer.T("ui.text.hostphysicalcores.label") + " " + cores
            + " · " + TaktLocalizer.T("ui.text.hostlogicalprocessors.label") + " " + logical;
    }

    /// <summary>
    /// 截图模式下掩码路径。
    /// </summary>
    /// <param name="path">
    /// 原始路径。
    /// </param>
    /// <returns>
    /// 展示路径。
    /// </returns>
    private static string MaskPath(string path)
        => TaktDocsScreenshotMode.Enabled ? @"C:\***" : Display(path);

    /// <summary>
    /// 截图模式下掩码主机字段。
    /// </summary>
    /// <param name="value">
    /// 原始值。
    /// </param>
    /// <returns>
    /// 展示值。
    /// </returns>
    private static string MaskHost(string? value)
        => TaktDocsScreenshotMode.Enabled ? "***" : Display(value);

    /// <summary>
    /// 截图模式下掩码用户。
    /// </summary>
    /// <param name="value">
    /// 原始用户。
    /// </param>
    /// <returns>
    /// 展示用户。
    /// </returns>
    private static string MaskUser(string? value)
        => TaktDocsScreenshotMode.Enabled ? TaktDocsScreenshotMode.MaskUser : Display(value);

    /// <summary>
    /// 追加一行文本。
    /// </summary>
    /// <param name="builder">
    /// 文本缓冲。
    /// </param>
    /// <param name="line">
    /// 行内容。
    /// </param>
    private static void AppendLine(StringBuilder builder, string line)
        => builder.AppendLine(line);

    /// <summary>
    /// 追加键值分类。
    /// </summary>
    /// <param name="builder">
    /// 文本缓冲。
    /// </param>
    /// <param name="title">
    /// 分类标题。
    /// </param>
    /// <param name="rows">
    /// 键值行。
    /// </param>
    private static void AppendPairs(StringBuilder builder, string title, IEnumerable<TaktInfoPair> rows)
    {
        AppendLine(builder, title);
        foreach (var row in rows)
            AppendLine(builder, row.Name + "\t" + row.Value);
        builder.AppendLine();
    }

    /// <summary>
    /// 追加硬盘表格。
    /// </summary>
    /// <param name="builder">
    /// 文本缓冲。
    /// </param>
    private void AppendDisks(StringBuilder builder)
    {
        AppendLine(builder, TaktLocalizer.T("ui.text.diskinfo.label"));
        if (DiskRows.Count == 0)
        {
            AppendLine(builder, TaktLocalizer.T("ui.text.nodiskdetected.label"));
            builder.AppendLine();
            return;
        }

        AppendLine(builder, string.Join("\t",
            TaktLocalizer.T("ui.text.driveletter.label"),
            TaktLocalizer.T("ui.text.volumelabel.label"),
            TaktLocalizer.T("ui.text.filesystem.label"),
            TaktLocalizer.T("ui.text.totalcapacity.label"),
            TaktLocalizer.T("ui.text.freecapacity.label"),
            TaktLocalizer.T("ui.text.diskusage.label")));
        foreach (var row in DiskRows)
            AppendLine(builder, string.Join("\t", row.Name, row.VolumeLabel, row.FileSystem, row.TotalText, row.FreeText, row.UsedText));
        builder.AppendLine();
    }

    /// <summary>
    /// 追加显卡表格。
    /// </summary>
    /// <param name="builder">
    /// 文本缓冲。
    /// </param>
    private void AppendGpus(StringBuilder builder)
    {
        AppendLine(builder, TaktLocalizer.T("ui.text.gpuinfo.label"));
        if (GpuRows.Count == 0)
        {
            AppendLine(builder, TaktLocalizer.T("ui.text.nogpudetected.label"));
            builder.AppendLine();
            return;
        }

        AppendLine(builder, string.Join("\t",
            TaktLocalizer.T("ui.text.name.label"),
            TaktLocalizer.T("ui.text.driverversion.label"),
            TaktLocalizer.T("ui.text.videoprocessor.label"),
            TaktLocalizer.T("ui.text.videomemory.label"),
            TaktLocalizer.T("ui.text.resolution.label")));
        foreach (var row in GpuRows)
            AppendLine(builder, string.Join("\t", row.Name, row.DriverVersion, row.VideoProcessor, row.MemoryText, row.Resolution));
        builder.AppendLine();
    }

    /// <summary>
    /// 追加打印机表格。
    /// </summary>
    /// <param name="builder">
    /// 文本缓冲。
    /// </param>
    private void AppendPrinters(StringBuilder builder)
    {
        AppendLine(builder, TaktLocalizer.T("ui.text.printerinfo.label"));
        if (PrinterRows.Count == 0)
        {
            AppendLine(builder, TaktLocalizer.T("ui.text.noprinterdetected.label"));
            builder.AppendLine();
            return;
        }

        AppendLine(builder, string.Join("\t",
            TaktLocalizer.T("ui.text.name.label"),
            TaktLocalizer.T("ui.text.drivername.label"),
            TaktLocalizer.T("ui.text.port.label"),
            TaktLocalizer.T("ui.text.defaultprinter.label"),
            TaktLocalizer.T("ui.text.status.label")));
        foreach (var row in PrinterRows)
            AppendLine(builder, string.Join("\t", row.Name, row.DriverName, row.PortName, row.DefaultText, row.Status));
        builder.AppendLine();
    }

    /// <summary>
    /// 替换集合内容。
    /// </summary>
    /// <typeparam name="T">
    /// 行类型。
    /// </typeparam>
    /// <param name="target">
    /// 目标集合。
    /// </param>
    /// <param name="items">
    /// 新内容。
    /// </param>
    private static void Replace<T>(ObservableCollection<T> target, IEnumerable<T> items)
    {
        target.Clear();
        foreach (var item in items)
            target.Add(item);
    }
}

