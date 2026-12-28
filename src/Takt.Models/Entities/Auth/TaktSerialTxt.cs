// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxt.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：成品序号上传行，对应数据表 Takt_Wpf_SerialTxt。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 成品序号上传行。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt。字段顺序与宽度与 sndta.txt 相同。
/// 拼接顺序与宽度：日付 8、出荷伝票番号 9、明細番号 3、品目コード 10、合計数量 7、シリアルNO 7、箱の入り数 3、仕入先 20、品番テキスト 40。一行 107 个字符。
/// InitDb 开启时与日志表、权限表、多语言表一起 CodeFirst。不包含 DTASSET_* 业务表。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt", "成品序号")]
public class TaktSerialTxt : TaktEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// layout：日付，宽度 8。来源 DTASSET_SCANNER_UP.OUTS001。
    /// </remarks>
    [SugarColumn(ColumnName = "OutboundDate", ColumnDescription = "出库日期", Length = 8, ColumnDataType = "nchar", IsNullable = false)]
    public string OutboundDate { get; set; } = string.Empty;

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// layout：出荷伝票番号，宽度 9。来源 DTASSET_SCANNER_UP.OUTS002。
    /// </remarks>
    [SugarColumn(ColumnName = "DeliveryNo", ColumnDescription = "出货单号", Length = 9, ColumnDataType = "nchar", IsNullable = false)]
    public string DeliveryNo { get; set; } = string.Empty;

    /// <summary>
    /// 行号。
    /// </summary>
    /// <remarks>
    /// layout：明細番号，宽度 3。取 OUTS006 右侧 3 位，不补零。
    /// </remarks>
    [SugarColumn(ColumnName = "LineNumber", ColumnDescription = "行号", Length = 3, ColumnDataType = "nchar", IsNullable = false)]
    public string LineNumber { get; set; } = string.Empty;

    /// <summary>
    /// 物料编码。
    /// </summary>
    /// <remarks>
    /// layout：品目コード，宽度 10。来源 DTASSET_SCANNER_UP.OUTS005。
    /// </remarks>
    [SugarColumn(ColumnName = "MaterialCode", ColumnDescription = "物料编码", Length = 10, ColumnDataType = "nchar", IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    /// <summary>
    /// 合计数量。
    /// </summary>
    /// <remarks>
    /// layout：合計数量，宽度 7。由 OUTS004 末两位换算后左补零。
    /// </remarks>
    [SugarColumn(ColumnName = "TotalQuantity", ColumnDescription = "合计数量", Length = 7, ColumnDataType = "nchar", IsNullable = false)]
    public string TotalQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 序列号。
    /// </summary>
    /// <remarks>
    /// layout：シリアルNO，宽度 7。来源 OUTS006 左补零。
    /// </remarks>
    [SugarColumn(ColumnName = "SerialCode", ColumnDescription = "序列号", Length = 7, ColumnDataType = "nchar", IsNullable = false)]
    public string SerialCode { get; set; } = string.Empty;

    /// <summary>
    /// 装箱数量。
    /// </summary>
    /// <remarks>
    /// layout：箱の入り数，宽度 3。查询写入固定值 001。
    /// </remarks>
    [SugarColumn(ColumnName = "PackingQuantity", ColumnDescription = "装箱数量", Length = 3, ColumnDataType = "nchar", IsNullable = false)]
    public string PackingQuantity { get; set; } = string.Empty;

    /// <summary>
    /// 运输方式。
    /// </summary>
    /// <remarks>
    /// layout：仕入先，宽度 20。来源 DTASSET_SCANNER_UP.OUTS007。
    /// </remarks>
    [SugarColumn(ColumnName = "TransportMode", ColumnDescription = "运输方式", Length = 20, ColumnDataType = "nchar", IsNullable = false)]
    public string TransportMode { get; set; } = string.Empty;

    /// <summary>
    /// 物料描述。
    /// </summary>
    /// <remarks>
    /// layout：品番テキスト，宽度 40。来源 DTASSET_INVMB.MB002，去掉空格。
    /// </remarks>
    [SugarColumn(ColumnName = "MaterialDescription", ColumnDescription = "物料描述", Length = 40, ColumnDataType = "nchar", IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>
    /// 按 sndta.txt layout 拼接一行。
    /// </summary>
    /// <returns>
    /// 九个字段按 layout 顺序直接拼接的定长文本。
    /// </returns>
    public string ToLine()
        => OutboundDate + DeliveryNo + LineNumber + MaterialCode + TotalQuantity + SerialCode + PackingQuantity + TransportMode + MaterialDescription;
}
