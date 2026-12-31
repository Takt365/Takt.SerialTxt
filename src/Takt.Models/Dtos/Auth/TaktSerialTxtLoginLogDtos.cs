// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtLoginLogDtos.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：登录日志传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 登录日志。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_LoginLog。
/// </remarks>
public sealed class TaktSerialTxtLoginLogDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户。
    /// </summary>
    public string SystemUser { get; set; } = string.Empty;

    /// <summary>
    /// 登录类型。
    /// </summary>
    /// <remarks>
    /// Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
    /// </remarks>
    public string LoginType { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    /// <remarks>
    /// 1=成功，0=失败。
    /// </remarks>
    public int LoginStatus { get; set; } = 0;

    /// <summary>
    /// 登录消息。
    /// </summary>
    public string LoginMessage { get; set; } = string.Empty;

    /// <summary>
    /// 登录 IP。
    /// </summary>
    public string LoginIp { get; set; } = string.Empty;

    /// <summary>
    /// 登录时间。
    /// </summary>
    public DateTime LoginAt { get; set; }

    /// <summary>
    /// 退出时间。
    /// </summary>
    public DateTime? LogoutAt { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 主机名。
    /// </summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// MAC 地址。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// CPUID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// 运行框架。
    /// </summary>
    public string Framework { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    public string LoginStatusText { get; set; } = string.Empty;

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
/// 登录日志查询条件。
/// </summary>
public sealed class TaktSerialTxtLoginLogQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 登录用户。
    /// </summary>
    public string? UserCode { get; set; }

    /// <summary>
    /// 系统用户。
    /// </summary>
    public string? SystemUser { get; set; }

    /// <summary>
    /// 登录类型。
    /// </summary>
    public string? LoginType { get; set; }

    /// <summary>
    /// 登录结果。
    /// </summary>
    /// <remarks>
    /// 1=成功，0=失败。
    /// </remarks>
    public int? LoginStatus { get; set; }

    /// <summary>
    /// 登录消息。
    /// </summary>
    public string? LoginMessage { get; set; }

    /// <summary>
    /// 登录 IP。
    /// </summary>
    public string? LoginIp { get; set; }

    /// <summary>
    /// 登录时间起。
    /// </summary>
    public DateTime? LoginAtStart { get; set; }

    /// <summary>
    /// 登录时间止。
    /// </summary>
    public DateTime? LoginAtEnd { get; set; }

    /// <summary>
    /// 退出时间起。
    /// </summary>
    public DateTime? LogoutAtStart { get; set; }

    /// <summary>
    /// 退出时间止。
    /// </summary>
    public DateTime? LogoutAtEnd { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int? ElapsedMs { get; set; }

    /// <summary>
    /// 主机名。
    /// </summary>
    public string? HostName { get; set; }

    /// <summary>
    /// MAC 地址。
    /// </summary>
    public string? MacAddr { get; set; }

    /// <summary>
    /// CPUID。
    /// </summary>
    public string? CpuId { get; set; }

    /// <summary>
    /// 机器名。
    /// </summary>
    public string? MachineName { get; set; }

    /// <summary>
    /// 操作系统。
    /// </summary>
    public string? SystemInfo { get; set; }

    /// <summary>
    /// 系统语言。
    /// </summary>
    public string? OsUiCulture { get; set; }

    /// <summary>
    /// 运行框架。
    /// </summary>
    public string? Framework { get; set; }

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
/// 新增登录日志。
/// </summary>
public class TaktSerialTxtLoginLogCreateDto
{
    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户。
    /// </summary>
    public string SystemUser { get; set; } = string.Empty;

    /// <summary>
    /// 登录类型。
    /// </summary>
    /// <remarks>
    /// Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
    /// </remarks>
    public string LoginType { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    /// <remarks>
    /// 1=成功，0=失败。
    /// </remarks>
    public int LoginStatus { get; set; } = 0;

    /// <summary>
    /// 登录消息。
    /// </summary>
    public string LoginMessage { get; set; } = string.Empty;

    /// <summary>
    /// 登录 IP。
    /// </summary>
    public string LoginIp { get; set; } = string.Empty;

    /// <summary>
    /// 登录时间。
    /// </summary>
    public DateTime LoginAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 退出时间。
    /// </summary>
    public DateTime? LogoutAt { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 主机名。
    /// </summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// MAC 地址。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// CPUID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// 运行框架。
    /// </summary>
    public string Framework { get; set; } = string.Empty;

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
/// 更新登录日志。
/// </summary>
public sealed class TaktSerialTxtLoginLogUpdateDto : TaktSerialTxtLoginLogCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 导入登录日志。
/// </summary>
public sealed class TaktSerialTxtLoginLogImportDto
{
    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 系统用户。
    /// </summary>
    public string SystemUser { get; set; } = string.Empty;

    /// <summary>
    /// 登录类型。
    /// </summary>
    /// <remarks>
    /// Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
    /// </remarks>
    public string LoginType { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    /// <remarks>
    /// 1=成功，0=失败。
    /// </remarks>
    public int LoginStatus { get; set; } = 0;

    /// <summary>
    /// 登录消息。
    /// </summary>
    public string LoginMessage { get; set; } = string.Empty;

    /// <summary>
    /// 登录 IP。
    /// </summary>
    public string LoginIp { get; set; } = string.Empty;

    /// <summary>
    /// 登录时间。
    /// </summary>
    public DateTime LoginAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 退出时间。
    /// </summary>
    public DateTime? LogoutAt { get; set; }

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 主机名。
    /// </summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// MAC 地址。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// CPUID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// 运行框架。
    /// </summary>
    public string Framework { get; set; } = string.Empty;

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
/// 导出登录日志。
/// </summary>
public sealed class TaktSerialTxtLoginLogExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 登录时间。
    /// </summary>
    public DateTime LoginAt { get; set; }

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 登录类型。
    /// </summary>
    /// <remarks>
    /// Login=登录，Cancel=取消登录，Abort=关闭登录窗口，Logout=退出登录。
    /// </remarks>
    public string LoginType { get; set; } = string.Empty;

    /// <summary>
    /// 登录结果。
    /// </summary>
    public string LoginStatusText { get; set; } = string.Empty;

    /// <summary>
    /// 登录消息。
    /// </summary>
    public string LoginMessage { get; set; } = string.Empty;

    /// <summary>
    /// 登录 IP。
    /// </summary>
    public string LoginIp { get; set; } = string.Empty;

    /// <summary>
    /// 退出时间。
    /// </summary>
    public DateTime? LogoutAt { get; set; }

    /// <summary>
    /// 耗时毫秒。
    /// </summary>
    public int ElapsedMs { get; set; } = 0;

    /// <summary>
    /// 系统用户。
    /// </summary>
    public string SystemUser { get; set; } = string.Empty;

    /// <summary>
    /// 机器名。
    /// </summary>
    public string MachineName { get; set; } = string.Empty;

    /// <summary>
    /// 主机名。
    /// </summary>
    public string HostName { get; set; } = string.Empty;

    /// <summary>
    /// MAC 地址。
    /// </summary>
    public string MacAddr { get; set; } = string.Empty;

    /// <summary>
    /// 操作系统。
    /// </summary>
    public string SystemInfo { get; set; } = string.Empty;

    /// <summary>
    /// 系统语言。
    /// </summary>
    public string OsUiCulture { get; set; } = string.Empty;

    /// <summary>
    /// CPUID。
    /// </summary>
    public string CpuId { get; set; } = string.Empty;

    /// <summary>
    /// 运行框架。
    /// </summary>
    public string Framework { get; set; } = string.Empty;

    /// <summary>
    /// 程序版本。
    /// </summary>
    public string AppVersion { get; set; } = string.Empty;

    /// <summary>
    /// 会话标识。
    /// </summary>
    public string SessionId { get; set; } = string.Empty;
}
