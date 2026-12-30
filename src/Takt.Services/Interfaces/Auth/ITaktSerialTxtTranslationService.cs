// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtTranslationService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译加载、取值与维护。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 翻译服务。
/// </summary>
public interface ITaktSerialTxtTranslationService
{
    /// <summary>
    /// 登录前装入翻译种子缓存。
    /// </summary>
    /// <remarks>
    /// 数据库尚未加载时使用 TaktTranslationSeed。
    /// 登录后 EnsureAndLoad 使用数据库行；非简体且仍为原文的库值保留种子译文。
    /// </remarks>
    void PrepareLocalCatalog();

    /// <summary>
    /// 建表并加载翻译缓存。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    void EnsureAndLoad(string userName);

    /// <summary>
    /// 翻译表是否已在登录后装入。
    /// </summary>
    /// <remarks>
    /// EnsureAndLoad 成功进入后为 true。登录前为 false，界面读取登录前资源文件。
    /// </remarks>
    bool IsDatabaseLoaded { get; }

    /// <summary>
    /// 按已选定语言直接取译文。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="fallback">
    /// 缺省原文。
    /// </param>
    /// <returns>
    /// 翻译值或 fallback。
    /// </returns>
    string GetText(string transKey, string fallback);

    /// <summary>
    /// 按指定语言取文案。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="fallback">
    /// 缺省原文。
    /// </param>
    /// <returns>
    /// 翻译值或 fallback。
    /// </returns>
    string GetText(string cultureCode, string transKey, string fallback);

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtTranslationDto>> GetSerialTxtTranslationListAsync(TaktSerialTxtTranslationQueryDto? query);

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktSerialTxtTranslationDto?> GetSerialTxtTranslationByIdAsync(long id);

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktSerialTxtTranslationDto> CreateSerialTxtTranslationAsync(TaktSerialTxtTranslationCreateDto dto);

    /// <summary>
    /// 更新。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktSerialTxtTranslationDto> UpdateSerialTxtTranslationAsync(TaktSerialTxtTranslationUpdateDto dto);

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    Task DeleteSerialTxtTranslationAsync(long id);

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
    Task<(string fileName, byte[] content)> GetSerialTxtTranslationTemplateAsync(string? sheetName = null, string? fileName = null);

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
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtTranslationAsync(Stream fileStream, string? sheetName = null);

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
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtTranslationAsync(TaktSerialTxtTranslationQueryDto? query = null, string? sheetName = null, string? fileName = null);}
