// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtRunLogDtos.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 执行日志。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_RunLog。
/// </remarks>
public sealed class TaktSerialTxtRunLogDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 日志时间。
    /// </summary>
    public DateTime LoggedAt { get; set; }

    /// <summary>
    /// 日志级别。
    /// </summary>
    /// <remarks>
    /// VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
    /// </remarks>
    public string LogLevel { get; set; } = string.Empty;

    /// <summary>
    /// 日志来源。
    /// </summary>
    public string LogSource { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// 异常信息。
    /// </summary>
    public string ExceptionText { get; set; } = string.Empty;

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 进程 ID。
    /// </summary>
    public int ProcessId { get; set; } = 0;

    /// <summary>
    /// 线程 ID。
    /// </summary>
    public int ThreadId { get; set; } = 0;

    /// <summary>
    /// 本机 IP。
    /// </summary>
    public string LogIp { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP。
    /// </summary>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP。
    /// </summary>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    public DateTime? DeletedAt { get; set; }
}

/// <summary>
/// 执行日志查询条件。
/// </summary>
public sealed class TaktSerialTxtRunLogQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 日志时间起。
    /// </summary>
    public DateTime? LoggedAtStart { get; set; }

    /// <summary>
    /// 日志时间止。
    /// </summary>
    public DateTime? LoggedAtEnd { get; set; }

    /// <summary>
    /// 日志级别。
    /// </summary>
    public string? LogLevel { get; set; }

    /// <summary>
    /// 日志来源。
    /// </summary>
    public string? LogSource { get; set; }

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string? LogMessage { get; set; }

    /// <summary>
    /// 异常信息。
    /// </summary>
    public string? ExceptionText { get; set; }

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string? UserCode { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>
    /// 进程 ID。
    /// </summary>
    public int? ProcessId { get; set; }

    /// <summary>
    /// 线程 ID。
    /// </summary>
    public int? ThreadId { get; set; }

    /// <summary>
    /// 本机 IP。
    /// </summary>
    public string? LogIp { get; set; }

    /// <summary>
    /// 机器名。
    /// </summary>
    public string? MachineName { get; set; }

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string? AppVersion { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 创建人。
    /// </summary>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// 创建 IP。
    /// </summary>
    public string? CreatedIpAddr { get; set; }

    /// <summary>
    /// 创建时间起。
    /// </summary>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间止。
    /// </summary>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP。
    /// </summary>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间起。
    /// </summary>
    public DateTime? UpdatedAtStart { get; set; }

    /// <summary>
    /// 更新时间止。
    /// </summary>
    public DateTime? UpdatedAtEnd { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    public int? IsDeleted { get; set; }

    /// <summary>
    /// 删除人。
    /// </summary>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP。
    /// </summary>
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间起。
    /// </summary>
    public DateTime? DeletedAtStart { get; set; }

    /// <summary>
    /// 删除时间止。
    /// </summary>
    public DateTime? DeletedAtEnd { get; set; }
}

/// <summary>
/// 新增执行日志。
/// </summary>
public class TaktSerialTxtRunLogCreateDto
{
    /// <summary>
    /// 日志时间。
    /// </summary>
    public DateTime LoggedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 日志级别。
    /// </summary>
    /// <remarks>
    /// VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
    /// </remarks>
    public string LogLevel { get; set; } = string.Empty;

    /// <summary>
    /// 日志来源。
    /// </summary>
    public string LogSource { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// 异常信息。
    /// </summary>
    public string ExceptionText { get; set; } = string.Empty;

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 进程 ID。
    /// </summary>
    public int ProcessId { get; set; } = 0;

    /// <summary>
    /// 线程 ID。
    /// </summary>
    public int ThreadId { get; set; } = 0;

    /// <summary>
    /// 本机 IP。
    /// </summary>
    public string LogIp { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 更新执行日志。
/// </summary>
public sealed class TaktSerialTxtRunLogUpdateDto : TaktSerialTxtRunLogCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 导入执行日志。
/// </summary>
public sealed class TaktSerialTxtRunLogImportDto
{
    /// <summary>
    /// 日志时间。
    /// </summary>
    public DateTime LoggedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 日志级别。
    /// </summary>
    /// <remarks>
    /// VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
    /// </remarks>
    public string LogLevel { get; set; } = string.Empty;

    /// <summary>
    /// 日志来源。
    /// </summary>
    public string LogSource { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// 异常信息。
    /// </summary>
    public string ExceptionText { get; set; } = string.Empty;

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 进程 ID。
    /// </summary>
    public int ProcessId { get; set; } = 0;

    /// <summary>
    /// 线程 ID。
    /// </summary>
    public int ThreadId { get; set; } = 0;

    /// <summary>
    /// 本机 IP。
    /// </summary>
    public string LogIp { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    public string? Remark { get; set; }
}

/// <summary>
/// 导出执行日志。
/// </summary>
public sealed class TaktSerialTxtRunLogExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 日志时间。
    /// </summary>
    public DateTime LoggedAt { get; set; }

    /// <summary>
    /// 日志级别。
    /// </summary>
    /// <remarks>
    /// VRB=详细，DBG=调试，INF=信息，WRN=警告，ERR=错误，FTL=致命。
    /// </remarks>
    public string LogLevel { get; set; } = string.Empty;

    /// <summary>
    /// 日志来源。
    /// </summary>
    public string LogSource { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string LogMessage { get; set; } = string.Empty;

    /// <summary>
    /// 异常信息。
    /// </summary>
    public string ExceptionText { get; set; } = string.Empty;

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 本机 IP。
    /// </summary>
    public string LogIp { get; set; } = string.Empty;

    /// <summary>
    /// 进程 ID。
    /// </summary>
    public int ProcessId { get; set; } = 0;

    /// <summary>
    /// 线程 ID。
    /// </summary>
    public int ThreadId { get; set; } = 0;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;
}
