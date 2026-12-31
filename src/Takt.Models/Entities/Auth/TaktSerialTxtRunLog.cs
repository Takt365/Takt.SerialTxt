// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtRunLog.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志表 Takt_Wpf_SerialTxt_RunLog。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 执行日志。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_RunLog。
/// LogLevel：VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
/// 仅保留最近一个月的记录。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_RunLog", "执行日志表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_RunLog_LoggedAt", nameof(LoggedAt), OrderByType.Desc, false)]
public class TaktSerialTxtRunLog : TaktAuditEntityBase
{
    /// <summary>
    /// 日志时间。
    /// </summary>
    [SugarColumn(ColumnName = "LoggedAt", ColumnDescription = "日志时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime LoggedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 日志级别。
    /// </summary>
    /// <remarks>
    /// VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
    /// </remarks>
    [SugarColumn(ColumnName = "LogLevel", ColumnDescription = "日志级别", Length = 10, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LogLevel { get; set; } = string.Empty;

    /// <summary>
    /// 日志来源。
    /// </summary>
    [SugarColumn(ColumnName = "LogSource", ColumnDescription = "日志来源", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LogSource { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    [SugarColumn(ColumnName = "LogMessage", ColumnDescription = "日志内容", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// 异常信息。
    /// </summary>
    [SugarColumn(ColumnName = "ExceptionText", ColumnDescription = "异常信息", Length = -1, ColumnDataType = "nvarchar", IsNullable = false)]
    public string ExceptionText { get; set; } = string.Empty;

    /// <summary>
    /// 登录用户。
    /// </summary>
    [SugarColumn(ColumnName = "UserCode", ColumnDescription = "登录用户", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    [SugarColumn(ColumnName = "SessionId", ColumnDescription = "会话标识", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 进程 ID。
    /// </summary>
    [SugarColumn(ColumnName = "ProcessId", ColumnDescription = "进程 ID", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ProcessId { get; set; } = 0;

    /// <summary>
    /// 线程 ID。
    /// </summary>
    [SugarColumn(ColumnName = "ThreadId", ColumnDescription = "线程 ID", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int ThreadId { get; set; } = 0;

    /// <summary>
    /// 本机 IP。
    /// </summary>
    [SugarColumn(ColumnName = "LogIp", ColumnDescription = "本机 IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string LogIp { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    [SugarColumn(ColumnName = "AppVersion", ColumnDescription = "程序版本", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string AppVersion { get; set; } = string.Empty;
}
