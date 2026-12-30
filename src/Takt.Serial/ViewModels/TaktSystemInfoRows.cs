// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktSystemInfoRows.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：系统信息页的键值行与设备表格行。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.ViewModels;

/// <summary>
/// 系统信息键值行。
/// </summary>
public sealed class TaktInfoPair
{
    /// <summary>
    /// 左侧名称。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 右侧内容。
    /// </summary>
    public string Value { get; init; } = string.Empty;
}

/// <summary>
/// 硬盘表格行。
/// </summary>
public sealed class TaktDiskRow
{
    /// <summary>
    /// 盘符。
    /// </summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>
    /// 卷标。
    /// </summary>
    public string VolumeLabel { get; init; } = string.Empty;

    /// <summary>
    /// 文件系统。
    /// </summary>
    public string FileSystem { get; init; } = string.Empty;

    /// <summary>
    /// 总容量文本。
    /// </summary>
    public string TotalText { get; init; } = string.Empty;

    /// <summary>
    /// 可用容量文本。
    /// </summary>
    public string FreeText { get; init; } = string.Empty;

    /// <summary>
    /// 使用率文本。
    /// </summary>
    public string UsedText { get; init; } = string.Empty;
}

/// <summary>
/// 显卡表格行。
/// </summary>
public sealed class TaktGpuRow
{
    /// <summary>
    /// 显卡名称。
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
    /// 显存文本。
    /// </summary>
    public string MemoryText { get; init; } = string.Empty;

    /// <summary>
    /// 当前分辨率。
    /// </summary>
    public string Resolution { get; init; } = string.Empty;
}

/// <summary>
/// 打印机表格行。
/// </summary>
public sealed class TaktPrinterRow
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
    /// 端口。
    /// </summary>
    public string PortName { get; init; } = string.Empty;

    /// <summary>
    /// 是否默认打印机。
    /// </summary>
    public string DefaultText { get; init; } = string.Empty;

    /// <summary>
    /// 状态。
    /// </summary>
    public string Status { get; init; } = string.Empty;
}

/// <summary>
/// 主机清单分类行。
/// </summary>
public sealed class TaktHostInventorySectionRow
{
    /// <summary>
    /// 分类标题。
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// 分类键值行。
    /// </summary>
    public IReadOnlyList<TaktInfoPair> Rows { get; set; } = [];
}
