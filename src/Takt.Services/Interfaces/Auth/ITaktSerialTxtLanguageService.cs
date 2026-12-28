// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtLanguageService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：语言信息加载、查询与维护。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 语言服务。
/// </summary>
public interface ITaktSerialTxtLanguageService
{
    /// <summary>
    /// 当前语言代码。
    /// </summary>
    string CurrentLanguage { get; }

    /// <summary>
    /// 当前语言变更。
    /// </summary>
    /// <remarks>
    /// SetCurrentLanguage 成功且代码变化后触发。
    /// </remarks>
    event EventHandler? LanguageChanged;

    /// <summary>
    /// 登录前加载内置语言信息，并按当前系统界面语言选定当前语言。
    /// </summary>
    /// <remarks>
    /// 仅在语言信息尚未从数据库加载时使用种子 en-US / ja-JP / zh-CN / zh-HK。
    /// osUiLanguage 来自本机信息 OsUiLanguage，对应 CultureInfo.InstalledUICulture。
    /// 用户尚未在本次进程切换语言时，每次调用都重新核对系统界面语言。
    /// 登录页选定的语言在随后 EnsureAndLoad 中保留。
    /// </remarks>
    /// <param name="osUiLanguage">
    /// 操作系统界面语言。
    /// </param>
    void PrepareLocalCatalog(string? osUiLanguage);

    /// <summary>
    /// 建表、加载语言信息；已选定且仍是否启用的语言保留，否则按系统界面语言选定。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="osUiLanguage">
    /// 操作系统界面语言。
    /// </param>
    void EnsureAndLoad(string userName, string? osUiLanguage);

    /// <summary>
    /// 切换当前语言。代码必须是已是否启用语言。
    /// </summary>
    /// <remarks>
    /// 切换成功后写入运行目录 TaktLanguage.xml，并标记为用户选择。
    /// </remarks>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    void SetCurrentLanguage(string languageCode);

    /// <summary>
    /// 分页查询。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtLanguageDto>> GetSerialTxtLanguageListAsync(TaktSerialTxtLanguageQueryDto? query);

    /// <summary>
    /// 按主键读取。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktSerialTxtLanguageDto?> GetSerialTxtLanguageByIdAsync(long id);

    /// <summary>
    /// 新增。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktSerialTxtLanguageDto> CreateSerialTxtLanguageAsync(TaktSerialTxtLanguageCreateDto dto);

    /// <summary>
    /// 更新。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktSerialTxtLanguageDto> UpdateSerialTxtLanguageAsync(TaktSerialTxtLanguageUpdateDto dto);

    /// <summary>
    /// 删除。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    Task DeleteSerialTxtLanguageAsync(long id);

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
    Task<(string fileName, byte[] content)> GetSerialTxtLanguageTemplateAsync(string? sheetName = null, string? fileName = null);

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
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtLanguageAsync(Stream fileStream, string? sheetName = null);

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
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtLanguageAsync(TaktSerialTxtLanguageQueryDto? query = null, string? sheetName = null, string? fileName = null);}
