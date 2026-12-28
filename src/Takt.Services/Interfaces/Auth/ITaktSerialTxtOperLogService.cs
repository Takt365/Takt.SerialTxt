// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtOperLogService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：操作日志写入接口（Serilog + Takt_Wpf_SerialTxt_OperLog）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 操作日志服务。
/// </summary>
public interface ITaktSerialTxtOperLogService
{
    /// <summary>
    /// 写入操作日志。
    /// </summary>
    /// <param name="operType">
    /// 操作类型。
    /// </param>
    /// <param name="operMethod">
    /// 操作方法。
    /// </param>
    /// <param name="requestParam">
    /// 入参摘要。
    /// </param>
    /// <param name="jsonResult">
    /// 结果摘要。
    /// </param>
    /// <param name="errorMsg">
    /// 错误消息。
    /// </param>
    /// <param name="success">
    /// 是否成功。
    /// </param>
    /// <param name="elapsedMs">
    /// 耗时毫秒。
    /// </param>
    /// <param name="persist">
    /// 是否写入数据库。false 时仅写 Serilog。
    /// </param>
    /// <param name="initDb">
    /// 落库前是否执行 InitDb。
    /// </param>
    /// <param name="exception">
    /// 失败时的异常；非空则 Serilog 写入完整堆栈。
    /// </param>
    void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        bool persist = false,
        bool initDb = true,
        Exception? exception = null);

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtOperLogDto>> GetSerialTxtOperLogListAsync(TaktSerialTxtOperLogQueryDto? query);

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktSerialTxtOperLogDto?> GetSerialTxtOperLogByIdAsync(long id);

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktSerialTxtOperLogDto> CreateSerialTxtOperLogAsync(TaktSerialTxtOperLogCreateDto dto);

    /// <summary>
    /// 更新。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktSerialTxtOperLogDto> UpdateSerialTxtOperLogAsync(TaktSerialTxtOperLogUpdateDto dto);

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    Task DeleteSerialTxtOperLogAsync(long id);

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
    Task<(string fileName, byte[] content)> GetSerialTxtOperLogTemplateAsync(string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 从 Excel 导入。
    /// </summary>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtOperLogAsync(Stream fileStream, string? sheetName = null);

    /// <summary>
    /// 导出 Excel。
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
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtOperLogAsync(TaktSerialTxtOperLogQueryDto? query = null, string? sheetName = null, string? fileName = null);}
