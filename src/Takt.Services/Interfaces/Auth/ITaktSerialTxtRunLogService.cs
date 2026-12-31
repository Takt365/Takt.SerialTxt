// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtRunLogService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 执行日志服务。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_RunLog。
/// </remarks>
public interface ITaktSerialTxtRunLogService
{
    /// <summary>
    /// 把缓冲中的执行日志写入数据库。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task FlushAsync();

    /// <summary>
    /// 分页查询执行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtRunLogDto>> GetSerialTxtRunLogListAsync(TaktSerialTxtRunLogQueryDto? query);

    /// <summary>
    /// 按主键读取执行日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 记录；不存在时为 null。
    /// </returns>
    Task<TaktSerialTxtRunLogDto?> GetSerialTxtRunLogByIdAsync(long id);

    /// <summary>
    /// 新增执行日志。
    /// </summary>
    /// <param name="dto">
    /// 新增内容。
    /// </param>
    /// <returns>
    /// 新增后的记录。
    /// </returns>
    Task<TaktSerialTxtRunLogDto> CreateSerialTxtRunLogAsync(TaktSerialTxtRunLogCreateDto dto);

    /// <summary>
    /// 更新执行日志。
    /// </summary>
    /// <param name="dto">
    /// 更新内容。
    /// </param>
    /// <returns>
    /// 更新后的记录。
    /// </returns>
    Task<TaktSerialTxtRunLogDto> UpdateSerialTxtRunLogAsync(TaktSerialTxtRunLogUpdateDto dto);

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task DeleteSerialTxtRunLogAsync(long id);

    /// <summary>
    /// 生成导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 模板文件。
    /// </returns>
    Task<(string fileName, byte[] content)> GetSerialTxtRunLogTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入执行日志。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误列表。
    /// </returns>
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtRunLogAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出执行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 导出文件。
    /// </returns>
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtRunLogAsync(TaktSerialTxtRunLogQueryDto? query = null, string? sheetName = null, string? fileName = null);
}
