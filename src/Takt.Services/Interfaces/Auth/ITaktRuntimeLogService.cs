// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktRuntimeLogService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：运行日志服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 运行日志服务。
/// </summary>
/// <remarks>
/// 对应 TaktRuntimeLogDtos。来源为本机 logs 目录。
/// </remarks>
public interface ITaktRuntimeLogService
{
    /// <summary>
    /// 分页查询运行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果，新记录在前。
    /// </returns>
    Task<TaktPagedResult<TaktRuntimeLogDto>> GetRuntimeLogListAsync(TaktRuntimeLogQueryDto? query);

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    Task<(string fileName, byte[] content)> GetRuntimeLogTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入运行日志。
    /// </summary>
    /// <param name="fileStream">
    /// 日志文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。运行日志按文本读取，此参数不使用。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    Task<(int success, int fail, List<string> errors)> ImportRuntimeLogAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出运行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    Task<(string fileName, byte[] fileContent)> ExportRuntimeLogAsync(TaktRuntimeLogQueryDto? query = null, string? sheetName = null, string? fileName = null);
}
