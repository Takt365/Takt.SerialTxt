// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktSerialTxtUserRoleService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：角色用户 服务接口。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 角色用户 服务。
/// </summary>
/// <remarks>
/// 对应 TaktSerialTxtUserRoleDtos。查询、新增、更新、导入、导出均使用该文件中的传输对象。
/// </remarks>
public interface ITaktSerialTxtUserRoleService
{
    /// <summary>
    /// 分页查询角色用户。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    Task<TaktPagedResult<TaktSerialTxtUserRoleDto>> GetSerialTxtUserRoleListAsync(TaktSerialTxtUserRoleQueryDto? query);

    /// <summary>
    /// 读取一条角色用户。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    Task<TaktSerialTxtUserRoleDto?> GetSerialTxtUserRoleByIdAsync(long id);

    /// <summary>
    /// 新增角色用户。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    Task<TaktSerialTxtUserRoleDto> CreateSerialTxtUserRoleAsync(TaktSerialTxtUserRoleCreateDto dto);

    /// <summary>
    /// 更新角色用户。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    Task<TaktSerialTxtUserRoleDto> UpdateSerialTxtUserRoleAsync(TaktSerialTxtUserRoleUpdateDto dto);

    /// <summary>
    /// 删除角色用户。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    Task DeleteSerialTxtUserRoleAsync(long id);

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
    Task<(string fileName, byte[] content)> GetSerialTxtUserRoleTemplateAsync(string? sheetName = null, string? fileName = null);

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
    Task<(int success, int fail, List<string> errors)> ImportSerialTxtUserRoleAsync(Stream fileStream, string? sheetName = null);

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
    Task<(string fileName, byte[] fileContent)> ExportSerialTxtUserRoleAsync(TaktSerialTxtUserRoleQueryDto? query = null, string? sheetName = null, string? fileName = null);

    /// <summary>
    /// 替换一个用户的角色集合。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <param name="roleCodes">
    /// 已选中角色编码。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task ReplaceSerialTxtUserRoleByUserAsync(string userName, IReadOnlyList<string> roleCodes);

    /// <summary>
    /// 替换一个角色下的用户集合。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="userNames">
    /// 已选中用户名。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    Task ReplaceSerialTxtUserRoleByRoleAsync(string roleCode, IReadOnlyList<string> userNames);
}