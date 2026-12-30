// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktRuntimeLogDtos.cs
// 创建时间：2026-12-22
// 创建人：Takt365(Cursor AI)
// 功能描述：运行日志 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 运行日志。
/// </summary>
/// <remarks>
/// 来源为本机 logs 目录下的 Serilog 滚动文件。
/// </remarks>
public sealed class TaktRuntimeLogDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// 列表主键。
    /// </remarks>
    public long Id { get; set; } = 0;


    /// <summary>
    /// 日志文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文件内行号。
    /// </summary>
    public int LineNo { get; set; } = 0;

    /// <summary>
    /// 记录时间。
    /// </summary>
    public string LoggedAt { get; set; } = string.Empty;

    /// <summary>
    /// 日志级别。
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 运行日志查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的对象字段。空值表示该字段不过滤。
/// LineNo 为空则不过滤行号。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktRuntimeLogQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 日志文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文件内行号。
    /// </summary>
    public int? LineNo { get; set; }

    /// <summary>
    /// 记录时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public string? LoggedAtStart { get; set; }

    /// <summary>
    /// 记录时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public string? LoggedAtEnd { get; set; }

    /// <summary>
    /// 日志级别。
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 运行日志新增。
/// </summary>
public class TaktRuntimeLogCreateDto
{
    /// <summary>
    /// 日志级别。
    /// </summary>
    public string Level { get; set; } = "INF";

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string Message { get; set; } = string.Empty;
}

/// <summary>
/// 运行日志更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按文件名与行号定位。
/// </remarks>
public sealed class TaktRuntimeLogUpdateDto : TaktRuntimeLogCreateDto
{
    /// <summary>
    /// 日志文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文件内行号。
    /// </summary>
    public int LineNo { get; set; } = 0;
}

/// <summary>
/// 运行日志导入。
/// </summary>
public sealed class TaktRuntimeLogImportDto
{
    /// <summary>
    /// 源日志路径。
    /// </summary>
    public string FilePath { get; set; } = string.Empty;
}

/// <summary>
/// 运行日志导出。
/// </summary>
public sealed class TaktRuntimeLogExportDto
{
    /// <summary>
    /// 日志文件名。
    /// </summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>
    /// 文件内行号。
    /// </summary>
    public int LineNo { get; set; } = 0;

    /// <summary>
    /// 记录时间。
    /// </summary>
    public string LoggedAt { get; set; } = string.Empty;

    /// <summary>
    /// 日志级别。
    /// </summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>
    /// 日志内容。
    /// </summary>
    public string Message { get; set; } = string.Empty;
}
