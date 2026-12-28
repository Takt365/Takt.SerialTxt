// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtRoleMenuService.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：角色菜单 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Constants;
using Mapster;
using Takt.Services.Validators;
using SqlSugar;
using System.Linq.Expressions;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Common;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 角色菜单 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSerialTxtRoleMenuDtos。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuService : ITaktSerialTxtRoleMenuService
{
    private readonly ITaktRepository<TaktSerialTxtRoleMenu> _serialTxtRolePermRepository;
    private readonly TaktSerialTxtMenuService _perm;

    /// <summary>
    /// 构造角色菜单 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="perm">
    /// 权限会话与授权规则。
    /// </param>
    public TaktSerialTxtRoleMenuService(ITaktRepository<TaktSerialTxtRoleMenu> repository, TaktSerialTxtMenuService perm)
    {
        _perm = perm ?? throw new ArgumentNullException(nameof(perm));
        _serialTxtRolePermRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询角色菜单。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtRoleMenuDto>> GetSerialTxtRoleMenuListAsync(TaktSerialTxtRoleMenuQueryDto? query)
    {
        query ??= new TaktSerialTxtRoleMenuQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _serialTxtRolePermRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        _perm.FillRoleNames(data);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSerialTxtRoleMenuDto>
        {
            Items = data.Adapt<List<TaktSerialTxtRoleMenuDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条角色菜单。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSerialTxtRoleMenuDto?> GetSerialTxtRoleMenuByIdAsync(long id)
    {
        var entity = await _serialTxtRolePermRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtRoleMenuDto>();
    }

    /// <summary>
    /// 新增角色菜单。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktSerialTxtRoleMenuDto> CreateSerialTxtRoleMenuAsync(TaktSerialTxtRoleMenuCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            _perm.SaveGrant(dto.RoleCode, dto.MenuCode, dto.IsGranted != 0);
            StoreBaseFields(x => string.Equals(x.RoleCode, (dto.RoleCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(x.MenuCode, (dto.MenuCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), dto.ExtField, dto.Remark);
            return FindPair(dto.RoleCode, dto.MenuCode);
        });

    /// <summary>
    /// 更新角色菜单。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktSerialTxtRoleMenuDto> UpdateSerialTxtRoleMenuAsync(TaktSerialTxtRoleMenuUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            _perm.SaveGrant(dto.RoleCode, dto.MenuCode, dto.IsGranted != 0);
            StoreBaseFields(x => string.Equals(x.RoleCode, (dto.RoleCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(x.MenuCode, (dto.MenuCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), dto.ExtField, dto.Remark);
            return FindPair(dto.RoleCode, dto.MenuCode);
        });

    /// <summary>
    /// 删除角色菜单。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtRoleMenuAsync(long id)
        => Task.Run(() => _perm.DeleteGrant(id));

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
    public Task<(string fileName, byte[] content)> GetSerialTxtRoleMenuTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtRoleMenuImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtRoleMenuAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtRoleMenuImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid,
            row =>
            {
                _perm.SaveGrant(row.RoleCode, row.MenuCode, row.IsGranted != 0);
                StoreBaseFields(x => string.Equals(x.RoleCode, (row.RoleCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase) && string.Equals(x.MenuCode, (row.MenuCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), row.ExtField, row.Remark);
            }));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtRoleMenuAsync(TaktSerialTxtRoleMenuQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtRolePermRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtRoleMenuExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 替换一个角色的权限集合。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="menuCodes">
    /// 已选中菜单编码。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public Task ReplaceSerialTxtRoleMenuByRoleAsync(string roleCode, IReadOnlyList<string> menuCodes)
        => Task.Run(() => _perm.SaveRoleGrants(roleCode, menuCodes));

    /// <summary>
    /// 按角色编码和菜单编码读取授权。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <returns>
    /// 角色菜单传输对象。
    /// </returns>
    private TaktSerialTxtRoleMenuDto FindPair(string roleCode, string menuCode)
    {
        var role = (roleCode ?? string.Empty).Trim();
        var perm = (menuCode ?? string.Empty).Trim();
        var entity = _perm.FillRoleNames(_serialTxtRolePermRepository.GetAllAsync().ConfigureAwait(false).GetAwaiter().GetResult()).FirstOrDefault(x =>
                string.Equals(x.RoleCode, role, StringComparison.OrdinalIgnoreCase)
                && string.Equals(x.MenuCode, perm, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("ui.text.rolepermissionsdonotexist.message");
        return entity.Adapt<TaktSerialTxtRoleMenuDto>();
    }

    /// <summary>
    /// 保存扩展字段和备注。
    /// </summary>
    /// <remarks>
    /// 扩展字段和备注都为空时不改动已有值。
    /// </remarks>
    /// <param name="match">
    /// 定位已保存行。
    /// </param>
    /// <param name="extField">
    /// 扩展字段。
    /// </param>
    /// <param name="remark">
    /// 备注。
    /// </param>
    private void StoreBaseFields(Func<TaktSerialTxtRoleMenu, bool> match, string? extField, string? remark)
    {
        if (extField is null && remark is null)
            return;

        var entity = _serialTxtRolePermRepository.GetListAsync(x => true, true).GetAwaiter().GetResult().FirstOrDefault(match);
        if (entity is null)
            return;

        entity.ApplyBaseFields(extField, remark);
        _serialTxtRolePermRepository.UpdateAsync(entity).GetAwaiter().GetResult();
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 实体查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配字符串字段。日期条件使用 Start、End 后缀。未指定删除标记时排除已删除行。
    /// </remarks>
    private static Expression<Func<TaktSerialTxtRoleMenu, bool>> QueryExpression(TaktSerialTxtRoleMenuQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtRoleMenuQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtRoleMenu>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.RoleCode != null && x.RoleCode.Contains(keyword)) ||
                (x.MenuCode != null && x.MenuCode.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.RoleCode))
            exp = exp.And(x => x.RoleCode != null && x.RoleCode.Contains(queryDto.RoleCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.MenuCode))
            exp = exp.And(x => x.MenuCode != null && x.MenuCode.Contains(queryDto.MenuCode.Trim()));

        if (queryDto.IsGranted is not null)
            exp = exp.And(x => x.IsGranted == queryDto.IsGranted.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(queryDto.CreatedBy.Trim()));

        if (queryDto.CreatedAtStart is not null)
            exp = exp.And(x => x.CreatedAt >= queryDto.CreatedAtStart.Value);

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtNext = createdAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedBy))
            exp = exp.And(x => x.UpdatedBy != null && x.UpdatedBy.Contains(queryDto.UpdatedBy.Trim()));

        if (queryDto.UpdatedAtStart is not null)
            exp = exp.And(x => x.UpdatedAt >= queryDto.UpdatedAtStart.Value);

        if (queryDto.UpdatedAtEnd is not null)
        {
            var updatedAtEnd = queryDto.UpdatedAtEnd.Value;
            if (updatedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var updatedAtNext = updatedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.UpdatedAt < updatedAtNext);
            }
            else
            {
                exp = exp.And(x => x.UpdatedAt <= updatedAtEnd);
            }
        }

        if (queryDto.IsDeleted is not null)
            exp = exp.And(x => x.IsDeleted == queryDto.IsDeleted.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedBy))
            exp = exp.And(x => x.DeletedBy != null && x.DeletedBy.Contains(queryDto.DeletedBy.Trim()));

        if (queryDto.DeletedAtStart is not null)
            exp = exp.And(x => x.DeletedAt >= queryDto.DeletedAtStart.Value);

        if (queryDto.DeletedAtEnd is not null)
        {
            var deletedAtEnd = queryDto.DeletedAtEnd.Value;
            if (deletedAtEnd.TimeOfDay == TimeSpan.Zero)
            {
                var deletedAtNext = deletedAtEnd.Date.AddDays(1);
                exp = exp.And(x => x.DeletedAt < deletedAtNext);
            }
            else
            {
                exp = exp.And(x => x.DeletedAt <= deletedAtEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(queryDto.ExtField.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(queryDto.Remark.Trim()));

        return exp.ToExpression();
    }
}