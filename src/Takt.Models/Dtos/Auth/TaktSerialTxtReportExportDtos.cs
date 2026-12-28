// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtReportExportDtos.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：序号报表下载行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 序号报表下载行。
/// </summary>
/// <remarks>
/// 仅包含 sndta layout 九列：日付、出荷伝票番号、明細番号、品目コード、合計数量、シリアルNO、箱の入り数、仕入先、品番テキスト。
/// </remarks>
public sealed class TaktSerialTxtReportExportDto
{
    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。
    /// </remarks>
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。
    /// </remarks>
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。
    /// </remarks>
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。
    /// </remarks>
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。
    /// </remarks>
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。
    /// </remarks>
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。
    /// </remarks>
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。
    /// </remarks>
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。
    /// </remarks>
    public string MaterialDescription { get; set; } = string.Empty;
}
