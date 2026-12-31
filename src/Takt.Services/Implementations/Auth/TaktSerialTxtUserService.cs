// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtUserService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：用户信息 服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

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
/// 用户信息 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSerialTxtUserDtos。
/// </remarks>
public sealed class TaktSerialTxtUserService : ITaktSerialTxtUserService
{
    private readonly ITaktRepository<TaktSerialTxtUser> _serialTxtUserRepository;
    private readonly TaktSerialTxtMenuService _perm;

    /// <summary>
    /// 构造用户信息 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="perm">
    /// 权限会话与授权规则。
    /// </param>
    public TaktSerialTxtUserService(ITaktRepository<TaktSerialTxtUser> repository, TaktSerialTxtMenuService perm)
    {
        _perm = perm ?? throw new ArgumentNullException(nameof(perm));
        _serialTxtUserRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询用户信息。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtUserDto>> GetSerialTxtUserListAsync(TaktSerialTxtUserQueryDto? query)
    {
        query ??= new TaktSerialTxtUserQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _serialTxtUserRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSerialTxtUserDto>
        {
            Items = data.Adapt<List<TaktSerialTxtUserDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条用户信息。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSerialTxtUserDto?> GetSerialTxtUserByIdAsync(long id)
    {
        var entity = await _serialTxtUserRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtUserDto>();
    }

    /// <summary>
    /// 新增用户信息。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public Task<TaktSerialTxtUserDto> CreateSerialTxtUserAsync(TaktSerialTxtUserCreateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            _perm.CreateUser(dto.UserCode, dto.UserName, dto.NickName, dto.Email, dto.UserType, dto.Avatar, dto.IsEnabled);
            StoreFormFields(x => string.Equals(x.UserCode, (dto.UserCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), dto);
            return FindByUserCode(dto.UserCode);
        });

    /// <summary>
    /// 更新用户信息。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public Task<TaktSerialTxtUserDto> UpdateSerialTxtUserAsync(TaktSerialTxtUserUpdateDto dto)
        => Task.Run(() =>
        {
            TaktDtoValidator.EnsureValid(dto);
            _perm.SaveUser(dto.Id, dto.UserName, dto.NickName, dto.Email, dto.UserType, dto.Avatar, dto.IsEnabled);
            StoreFormFields(x => x.Id == dto.Id, dto);
            return (_serialTxtUserRepository.GetByIdAsync(dto.Id).GetAwaiter().GetResult())?.Adapt<TaktSerialTxtUserDto>() ?? throw new InvalidOperationException("ui.text.userdoesnotexist.message");
        });

    /// <summary>
    /// 删除用户信息。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public Task DeleteSerialTxtUserAsync(long id)
        => Task.Run(() => _perm.DeleteUser(id));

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
    public Task<(string fileName, byte[] content)> GetSerialTxtUserTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtUserImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtUserAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtUserImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid,
            row =>
            {
                var existing = _serialTxtUserRepository.GetAllAsync().ConfigureAwait(false).GetAwaiter().GetResult().FirstOrDefault(x => string.Equals(x.UserCode, row.UserCode?.Trim(), StringComparison.OrdinalIgnoreCase));
                if (existing is null)
                    _perm.CreateUser(row.UserCode, row.UserName, row.NickName, row.Email, row.UserType, row.Avatar, row.IsEnabled);
                else
                    _perm.SaveUser(existing.Id, row.UserName, row.NickName, row.Email, row.UserType, row.Avatar, row.IsEnabled);
                StoreBaseFields(x => string.Equals(x.UserCode, (row.UserCode ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase), row.ExtField, row.Remark);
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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtUserAsync(TaktSerialTxtUserQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtUserRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtUserExportDto>>(), sheetName, fileName);
    }

    /// <summary>
    /// 按用户名读取刚写入的用户。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 用户传输对象。
    /// </returns>
    private TaktSerialTxtUserDto FindByUserCode(string userName)
    {
        var name = (userName ?? string.Empty).Trim();
        var entity = _serialTxtUserRepository.GetAllAsync().ConfigureAwait(false).GetAwaiter().GetResult().FirstOrDefault(x => string.Equals(x.UserCode, name, StringComparison.OrdinalIgnoreCase))
            ?? throw new InvalidOperationException("ui.text.userdoesnotexist2.message" + name);
        return entity.Adapt<TaktSerialTxtUserDto>();
    }

    /// <summary>
    /// 写入新增、编辑窗体补充的字段。
    /// </summary>
    /// <param name="match">
    /// 定位已保存行的条件。
    /// </param>
    /// <param name="dto">
    /// 窗体提交的内容。
    /// </param>
    /// <remarks>
    /// 排序号大于 0 时采用录入值，否则保留自动编号。
    /// </remarks>
    private void StoreFormFields(Func<TaktSerialTxtUser, bool> match, TaktSerialTxtUserCreateDto dto)
    {
        var entity = _serialTxtUserRepository.GetListAsync(x => true, true).GetAwaiter().GetResult().FirstOrDefault(match);
        if (entity is null)
            return;

        if (dto.SortOrder > 0)
            entity.SortOrder = dto.SortOrder;
        entity.ApplyBaseFields(dto.ExtField, dto.Remark);
        _serialTxtUserRepository.UpdateAsync(entity).GetAwaiter().GetResult();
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
    private void StoreBaseFields(Func<TaktSerialTxtUser, bool> match, string? extField, string? remark)
    {
        if (extField is null && remark is null)
            return;

        var entity = _serialTxtUserRepository.GetListAsync(x => true, true).GetAwaiter().GetResult().FirstOrDefault(match);
        if (entity is null)
            return;

        entity.ApplyBaseFields(extField, remark);
        _serialTxtUserRepository.UpdateAsync(entity).GetAwaiter().GetResult();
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
    private static Expression<Func<TaktSerialTxtUser, bool>> QueryExpression(TaktSerialTxtUserQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtUserQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtUser>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.UserCode != null && x.UserCode.Contains(keyword)) ||
                (x.UserName != null && x.UserName.Contains(keyword)) ||
                (x.NickName != null && x.NickName.Contains(keyword)) ||
                (x.Email != null && x.Email.Contains(keyword)) ||
                (x.UserType != null && x.UserType.Contains(keyword)) ||
                (x.Avatar != null && x.Avatar.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UserCode))
            exp = exp.And(x => x.UserCode != null && x.UserCode.Contains(queryDto.UserCode.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.UserName))
            exp = exp.And(x => x.UserName != null && x.UserName.Contains(queryDto.UserName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.NickName))
            exp = exp.And(x => x.NickName != null && x.NickName.Contains(queryDto.NickName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Email))
            exp = exp.And(x => x.Email != null && x.Email.Contains(queryDto.Email.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.UserType))
            exp = exp.And(x => x.UserType != null && x.UserType.Contains(queryDto.UserType.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.Avatar))
            exp = exp.And(x => x.Avatar != null && x.Avatar.Contains(queryDto.Avatar.Trim()));

        if (queryDto.IsBuiltin is not null)
            exp = exp.And(x => x.IsBuiltin == queryDto.IsBuiltin.Value);

        if (queryDto.IsEnabled is not null)
            exp = exp.And(x => x.IsEnabled == queryDto.IsEnabled.Value);

        if (queryDto.SortOrder is not null)
            exp = exp.And(x => x.SortOrder == queryDto.SortOrder.Value);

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