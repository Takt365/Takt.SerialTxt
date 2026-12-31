// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtLoginLog.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：登录日志表 Takt_Wpf_SerialTxt_LoginLog。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 登录日志。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_LoginLog。
/// LoginType：Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
/// LoginStatus：1=成功，0=失败。
/// 仅保留最近一个月的记录。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_LoginLog", "登录日志表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_LoginLog_LoginAt", nameof(LoginAt), OrderByType.Desc, false)]
public class TaktSerialTxtLoginLog : TaktAuditEntityBase
{
    /// <summary>
    /// 登录用户。
    /// </summary>
    [SugarColumn(ColumnName = "UserCode", ColumnDescription = "登录用户", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户。
    /// </summary>
    [SugarColumn(ColumnName = "SystemUser", ColumnDescription = "系统用户", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemUser { get; set; } = string.Empty;

    /// <summary>
    /// 登录类型。
    /// </summary>
    /// <remarks>
    /// Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
    /// </remarks>
    [SugarColumn(ColumnName = "LoginType", ColumnDescription = "登录类型", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LoginType { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    /// <remarks>
    /// 1=成功，0=失败。
    /// </remarks>
    [SugarColumn(ColumnName = "LoginStatus", ColumnDescription = "登录结果", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int LoginStatus { get; set; } = 0;

    /// <summary>
    /// 登录消息。
    /// </summary>
    [SugarColumn(ColumnName = "LoginMessage", ColumnDescription = "登录消息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LoginMessage { get; set; } = string.Empty;

    /// <summary>
    /// 登录 IP。
    /// </summary>
    [SugarColumn(ColumnName = "LoginIp", ColumnDescription = "登录 IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LoginIp { get; set; } = string.Empty;

    /// <summary>
    /// 登录时间。
    /// </summary>
    [SugarColumn(ColumnName = "LoginAt", ColumnDescription = "登录时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime LoginAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 退出时间。
    /// </summary>
    [SugarColumn(ColumnName = "LogoutAt", ColumnDescription = "退出时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? LogoutAt { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    [SugarColumn(ColumnName = "SessionId", ColumnDescription = "会话标识", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 主机名。
    /// </summary>
    [SugarColumn(ColumnName = "HostName", ColumnDescription = "主机名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// MAC 地址。
    /// </summary>
    [SugarColumn(ColumnName = "MacAddr", ColumnDescription = "MAC 地址", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// CPUID。
    /// </summary>
    [SugarColumn(ColumnName = "CpuId", ColumnDescription = "CPUID", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统。
    /// </summary>
    [SugarColumn(ColumnName = "SystemInfo", ColumnDescription = "操作系统", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统语言。
    /// </summary>
    [SugarColumn(ColumnName = "OsUiCulture", ColumnDescription = "系统语言", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// 运行框架。
    /// </summary>
    [SugarColumn(ColumnName = "Framework", ColumnDescription = "运行框架", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Framework { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    [SugarColumn(ColumnName = "AppVersion", ColumnDescription = "程序版本", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string AppVersion { get; set; } = string.Empty;
}
