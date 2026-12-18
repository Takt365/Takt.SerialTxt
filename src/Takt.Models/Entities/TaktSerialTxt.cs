using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 成品序号上传行。表 Takt_SerialTxt。字段顺序与宽度与 sndta.txt 相同。
/// 明細番号为行号，品目コード为物料编码，品番テキスト为物料描述。
/// InitDb 开启时与两张日志表一起 CodeFirst。不包含 DTASSET_* 业务表。
/// </summary>
[SugarTable("Takt_SerialTxt", "成品序号")]
public class TaktSerialTxt
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true, ColumnDataType = "bigint")]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "OutboundDate", ColumnDescription = "出库日期", Length = 8, ColumnDataType = "nchar", IsNullable = false)]
    public string OutboundDate { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "DeliveryNo", ColumnDescription = "出货单号", Length = 9, ColumnDataType = "nchar", IsNullable = false)]
    public string DeliveryNo { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "LineNumber", ColumnDescription = "行号", Length = 3, ColumnDataType = "nchar", IsNullable = false)]
    public string LineNumber { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "MaterialCode", ColumnDescription = "物料编码", Length = 10, ColumnDataType = "nchar", IsNullable = false)]
    public string MaterialCode { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "TotalQuantity", ColumnDescription = "合计数量", Length = 7, ColumnDataType = "nchar", IsNullable = false)]
    public string TotalQuantity { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "SerialCode", ColumnDescription = "序列号", Length = 7, ColumnDataType = "nchar", IsNullable = false)]
    public string SerialCode { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "PackingQuantity", ColumnDescription = "装箱数量", Length = 3, ColumnDataType = "nchar", IsNullable = false)]
    public string PackingQuantity { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "TransportMode", ColumnDescription = "运输方式", Length = 20, ColumnDataType = "nchar", IsNullable = false)]
    public string TransportMode { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "MaterialDescription", ColumnDescription = "物料描述", Length = 40, ColumnDataType = "nchar", IsNullable = false)]
    public string MaterialDescription { get; set; } = string.Empty;

    /// <summary>与 sndta.txt 同一行：九个字段按 layout 顺序直接拼接。</summary>
    public string ToLine()
        => OutboundDate + DeliveryNo + LineNumber + MaterialCode + TotalQuantity + SerialCode + PackingQuantity + TransportMode + MaterialDescription;
}
