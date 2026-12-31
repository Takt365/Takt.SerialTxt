// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtLoginLogService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：登录日志服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;
using Takt.Models.Dtos.Auth;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 登录日志服务。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_LoginLog。
/// </remarks>
public interface ITaktSerialTxtLoginLogService
{
    /// <summary>
    /// 写入一条登录日志。
    /// </summary>
    /// <param name="userCode">
    /// 登录用户。
    /// </param>
    /// <param name="loginType">
    /// 登录类型：Login、Cancel、Abort。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="message">
    /// 登录消息。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    void Write(string userCode, string loginType, bool success, string message, int elapsedMs);

    /// <summary>
    /// 记录退出登录并回填本次登录的退出时间。
    /// </summary>
    /// <param name="message">
    /// 退出消息。
    /// </param>
    /// <param name="elapsedMs">
    /// 会话时长毫秒。
    /// </param>
    void WriteLogout(string message, int elapsedMs);

    /// <summary>
    /// 分页查询登录日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtLoginLogDto>> GetSerialTxtLoginLogListAsync(TaktSerialTxtLoginLogQueryDto? query);

    /// <summary>
    /// 按主键读取登录日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 记录；不存在时为 null。
    /// </returns>
    Task<TaktSerialTxtLoginLogDto?> GetSerialTxtLoginLogByIdAsync(long id);

    /// <summary>
    /// 新增登录日志。
    /// </summary>
    /// <param name="dto">
    /// 新增内容。
    /// </param>
    /// <returns>
    /// 新增后的记录。
    /// </returns>
    Task<TaktSerialTxtLoginLogDto> CreateSerialTxtLoginLogAsync(TaktSerialTxtLoginLogCreateDto dto);

    /// <summary>
    /// 更新登录日志。
    /// </summary>
    /// <param name="dto">
    /// 更新内容。
    /// </param>
    /// <returns>
    /// 更新后的记录。
    /// </returns>
    Task<TaktSerialTxtLoginLogDto> UpdateSerialTxtLoginLogAsync(TaktSerialTxtLoginLogUpdateDto dto);

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task DeleteSerialTxtLoginLogAsync(long id);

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
    Task<(string fileName, byte[] content)> GetSerialTxtLoginLogTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 导入登录日志。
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
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtLoginLogAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出登录日志。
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
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtLoginLogAsync(TaktSerialTxtLoginLogQueryDto? query = null, string? sheetName = null, string? fileName = null);
}
