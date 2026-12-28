// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtFileLog.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：sndta.txt 处理日志，对应数据表 Takt_Wpf_SerialTxt_FileLog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// sndta.txt 处理日志（SerialTxtFileLog）。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_FileLog。
/// InitDb 开启时与 Takt_Wpf_SerialTxt、Takt_Wpf_SerialTxt_OperLog、权限表、多语言表一起 CodeFirst。
/// DTASSET_SCANNER_ALL、DTASSET_SCANNER_UP、DTASSET_INVMB 不参与建表。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_FileLog", "成品序号文件日志")]
public class TaktSerialTxtFileLog : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 远程文件名。
    /// </summary>
    [SugarColumn(ColumnName = "RemoteFileName", ColumnDescription = "远程文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RemoteFileName { get; set; } = string.Empty;

    /// <summary>
    /// 备份文件名。
    /// </summary>
    [SugarColumn(ColumnName = "BackupFileName", ColumnDescription = "备份文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupFileName { get; set; } = string.Empty;

    /// <summary>
    /// 备份路径。
    /// </summary>
    [SugarColumn(ColumnName = "BackupPath", ColumnDescription = "备份路径", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupPath { get; set; } = string.Empty;

    /// <summary>
    /// 目标表。
    /// </summary>
    /// <remarks>
    /// 写入值为 DTASSET_SCANNER_UP。
    /// </remarks>
    [SugarColumn(ColumnName = "TargetTable", ColumnDescription = "目标表", Length = 80, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TargetTable { get; set; } = string.Empty;

    /// <summary>
    /// 行数。
    /// </summary>
    [SugarColumn(ColumnName = "RowCount", ColumnDescription = "行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int RowCount { get; set; } = 0;

    /// <summary>
    /// 新增行数。
    /// </summary>
    [SugarColumn(ColumnName = "Inserted", ColumnDescription = "新增行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int Inserted { get; set; } = 0;

    /// <summary>
    /// 更新行数。
    /// </summary>
    [SugarColumn(ColumnName = "Updated", ColumnDescription = "更新行数", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int Updated { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 操作状态。
    /// </summary>
    /// <remarks>
    /// 0=失败，1=成功。
    /// </remarks>
    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 处理消息。
    /// </summary>
    [SugarColumn(ColumnName = "Message", ColumnDescription = "处理消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

}
