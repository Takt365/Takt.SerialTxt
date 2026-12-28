// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Biz
// 文件名称：TaktDtassetScannerUp.cs
// 创建时间：2026-12-18
// 创建人：Takt365(Cursor AI)
// 功能描述：出库上传表实体，对应 DTASSET_SCANNER_UP（既有库表，非 CodeFirst）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Common;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Entities.Biz;

namespace Takt.Models.Entities.Biz;

/// <summary>
/// 出库上传表。
/// </summary>
/// <remarks>
/// 表名：DTASSET_SCANNER_UP。既有库表，禁止 CodeFirst 建表。
/// 按日处理时由 DTASSET_SCANNER_ALL 出库行展开写入。
/// 库主键：ID identity。
/// </remarks>
[SugarTable("DTASSET_SCANNER_UP", "出库上传表")]
public class TaktDtassetScannerUp
{
    /// <summary>
    /// 主键。
    /// </summary>
    /// <remarks>
    /// 列 ID。外部表自增主键。
    /// </remarks>
    [SugarColumn(ColumnName = "ID", ColumnDescription = "主键", IsPrimaryKey = true, IsIdentity = true)]
    public int Id { get; set; }

    /// <summary>
    /// 出库日期。
    /// </summary>
    /// <remarks>
    /// 列 OUTS001。按日处理写入 SCANNER_ALL.OUTDATE，格式 yyyyMMdd。
    /// 库列 OUTS001 nvarchar(20) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS001", ColumnDescription = "出库日期", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs001 { get; set; }

    /// <summary>
    /// 出货单号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS002。按日处理写入 SCANNER_ALL.OUTINVOICE。
    /// 库列 OUTS002 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS002", ColumnDescription = "出货单号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs002 { get; set; }

    /// <summary>
    /// 仕向地。
    /// </summary>
    /// <remarks>
    /// 列 OUTS003。按日处理写入 SCANNER_ALL.OGION。
    /// 库列 OUTS003 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS003", ColumnDescription = "仕向地", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs003 { get; set; }

    /// <summary>
    /// 出库序号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS004。按日处理优先 SCANNER_ALL.OUTSERIAL，空则用 INSERIAL。
    /// 库列 OUTS004 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS004", ColumnDescription = "出库序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs004 { get; set; }

    /// <summary>
    /// 品号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS005。按日处理取出库序号前 10 位；不足 10 位则取整段序号。
    /// 库列 OUTS005 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS005", ColumnDescription = "品号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs005 { get; set; }

    /// <summary>
    /// 展开后的中间序号。
    /// </summary>
    /// <remarks>
    /// 列 OUTS006。按日处理由 TaktSerialExpandHelper.ExpandMiddleParts 展开。
    /// 库列 OUTS006 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS006", ColumnDescription = "展开后的中间序号", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs006 { get; set; }

    /// <summary>
    /// 出库目的地代码。
    /// </summary>
    /// <remarks>
    /// 列 OUTS007。按日处理写入 SCANNER_ALL.OUTDESC。
    /// 库列 OUTS007 nvarchar(50) NOT NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS007", ColumnDescription = "出库目的地代码", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string? Outs007 { get; set; }

    /// <summary>
    /// 出库数量。
    /// </summary>
    /// <remarks>
    /// 列 OUTS008。按日处理写入 1。
    /// 库列 OUTS008 int NULL，默认 0。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTS008", ColumnDescription = "出库数量", ColumnDataType = "int", IsNullable = true, DefaultValue = "0")]
    public int? Outs008 { get; set; } = null;

    /// <summary>
    /// 出库系统标识。
    /// </summary>
    /// <remarks>
    /// 按日处理写入 OutStock。
    /// 库列 OUTSYSUID nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTSYSUID", ColumnDescription = "出库系统标识", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutSysUid { get; set; }

    /// <summary>
    /// 出库主机名。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHNAME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHNAME", ColumnDescription = "出库主机名", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostName { get; set; }

    /// <summary>
    /// 出库主机 IP。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHIP nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHIP", ColumnDescription = "出库主机 IP", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostIp { get; set; }

    /// <summary>
    /// 出库主机 MAC。
    /// </summary>
    /// <remarks>
    /// 库列 OUTHMAC nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTHMAC", ColumnDescription = "出库主机 MAC", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutHostMac { get; set; }

    /// <summary>
    /// 出库用户。
    /// </summary>
    /// <remarks>
    /// 库列 OUTUSER nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTUSER", ColumnDescription = "出库用户", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutUser { get; set; }

    /// <summary>
    /// 出库时间。
    /// </summary>
    /// <remarks>
    /// 格式 yyyyMMddHHmmss。
    /// 库列 OUTDTIME nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "OUTDTIME", ColumnDescription = "出库时间", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? OutDateTime { get; set; }

    /// <summary>
    /// 扩展字符1。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar1 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar1", ColumnDescription = "扩展字符1", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar1 { get; set; }

    /// <summary>
    /// 扩展字符2。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar2 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar2", ColumnDescription = "扩展字符2", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar2 { get; set; }

    /// <summary>
    /// 扩展字符3。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar3 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar3", ColumnDescription = "扩展字符3", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar3 { get; set; }

    /// <summary>
    /// 扩展字符4。
    /// </summary>
    /// <remarks>
    /// 库列 studfchar4 nvarchar(20) NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfchar4", ColumnDescription = "扩展字符4", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? StudfChar4 { get; set; }

    /// <summary>
    /// 扩展整数1。
    /// </summary>
    /// <remarks>
    /// 库列 studfint1 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint1", ColumnDescription = "扩展整数1", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt1 { get; set; } = null;

    /// <summary>
    /// 扩展整数2。
    /// </summary>
    /// <remarks>
    /// 库列 studfint2 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint2", ColumnDescription = "扩展整数2", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt2 { get; set; } = null;

    /// <summary>
    /// 扩展整数3。
    /// </summary>
    /// <remarks>
    /// 库列 studfint3 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint3", ColumnDescription = "扩展整数3", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt3 { get; set; } = null;

    /// <summary>
    /// 扩展整数4。
    /// </summary>
    /// <remarks>
    /// 库列 studfint4 int NULL。
    /// </remarks>
    [SugarColumn(ColumnName = "studfint4", ColumnDescription = "扩展整数4", ColumnDataType = "int", IsNullable = true)]
    public int? StudfInt4 { get; set; } = null;
}
