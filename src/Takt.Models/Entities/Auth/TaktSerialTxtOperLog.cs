// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtOperLog.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志表 Takt_Wpf_SerialTxt_OperLog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 操作日志表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_OperLog。
/// InitDb 开启时与 Takt_Wpf_SerialTxt、文件日志、权限表、多语言表一起 CodeFirst。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_OperLog", "操作日志表")]
public class TaktSerialTxtOperLog : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 操作类型。
    /// </summary>
    /// <remarks>
    /// 如 login、exit、schedule、serial、compress、ftp-test。
    /// </remarks>
    [SugarColumn(ColumnName = "OperType", ColumnDescription = "操作类型", Length = 40, ColumnDataType = "varchar", IsNullable = false)]
    public string OperType { get; set; } = string.Empty;

    /// <summary>
    /// 操作方法。
    /// </summary>
    [SugarColumn(ColumnName = "OperMethod", ColumnDescription = "操作方法", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OperMethod { get; set; } = string.Empty;

    /// <summary>
    /// 入参摘要。
    /// </summary>
    [SugarColumn(ColumnName = "RequestParam", ColumnDescription = "请求参数", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RequestParam { get; set; } = string.Empty;

    /// <summary>
    /// 结果摘要。
    /// </summary>
    [SugarColumn(ColumnName = "JsonResult", ColumnDescription = "返回结果", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string JsonResult { get; set; } = string.Empty;

    /// <summary>
    /// 错误消息。
    /// </summary>
    [SugarColumn(ColumnName = "ErrorMsg", ColumnDescription = "错误消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string ErrorMsg { get; set; } = string.Empty;

    /// <summary>
    /// 操作状态。
    /// </summary>
    /// <remarks>
    /// 0=失败，1=成功。
    /// </remarks>
    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int OperStatus { get; set; } = 0;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 机器名。
    /// </summary>
    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 系统信息（产品名 + 显示版本）。
    /// </summary>
    [SugarColumn(ColumnName = "SystemInfo", ColumnDescription = "系统", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统 UI 语言（如 zh-CN）。
    /// </summary>
    [SugarColumn(ColumnName = "OsUiLanguage", ColumnDescription = "语言", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OsUiLanguage { get; set; } = string.Empty;

    /// <summary>
    /// CPU ID（WMI ProcessorId）。
    /// </summary>
    [SugarColumn(ColumnName = "CpuId", ColumnDescription = "CPUID", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CpuId { get; set; } = string.Empty;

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
