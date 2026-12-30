// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtFileLogService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：文件日志 服务实现。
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
using Takt.Models.Options;
using Takt.Models.Repositories;
using Takt.Models;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 文件日志 服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktSerialTxtFileLogDtos。
/// </remarks>
public sealed class TaktSerialTxtFileLogService : ITaktSerialTxtFileLogService
{
    private readonly ITaktRepository<TaktSerialTxtFileLog> _serialTxtFileLogRepository;

    /// <summary>
    /// 构造文件日志 服务。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbOptions">
    /// 数据库配置。
    /// </param>
    public TaktSerialTxtFileLogService(ITaktRepository<TaktSerialTxtFileLog> repository, TaktDbOptions dbOptions)
    {
        var options = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
        _serialTxtFileLogRepository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 分页查询文件日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtFileLogDto>> GetSerialTxtFileLogListAsync(TaktSerialTxtFileLogQueryDto? query)
    {
        query ??= new TaktSerialTxtFileLogQueryDto();
        var predicate = QueryExpression(query);
        var (data, total) = await _serialTxtFileLogRepository.GetPagedAsync(query.PageIndex, query.PageSize, predicate).ConfigureAwait(false);
        var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
        var pageSize = query.PageSize;
        return new TaktPagedResult<TaktSerialTxtFileLogDto>
        {
            Items = data.Adapt<List<TaktSerialTxtFileLogDto>>(),
            PageIndex = pageSize <= 0 ? 1 : pageIndex,
            PageSize = pageSize <= 0 ? data.Count : pageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 读取一条文件日志。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <returns>
    /// 找到的行；没有时为 null。
    /// </returns>
    public async Task<TaktSerialTxtFileLogDto?> GetSerialTxtFileLogByIdAsync(long id)
    {
        var entity = await _serialTxtFileLogRepository.GetByIdAsync(id).ConfigureAwait(false);
        return entity?.Adapt<TaktSerialTxtFileLogDto>();
    }

    /// <summary>
    /// 新增文件日志。
    /// </summary>
    /// <param name="dto">
    /// 新增传输对象。
    /// </param>
    /// <returns>
    /// 新增后的行。
    /// </returns>
    public async Task<TaktSerialTxtFileLogDto> CreateSerialTxtFileLogAsync(TaktSerialTxtFileLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = dto.Adapt<TaktSerialTxtFileLog>();
        entity = await _serialTxtFileLogRepository.CreateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtFileLogDto>();
    }

    /// <summary>
    /// 更新文件日志。
    /// </summary>
    /// <param name="dto">
    /// 更新传输对象。
    /// </param>
    /// <returns>
    /// 更新后的行。
    /// </returns>
    public async Task<TaktSerialTxtFileLogDto> UpdateSerialTxtFileLogAsync(TaktSerialTxtFileLogUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _serialTxtFileLogRepository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _serialTxtFileLogRepository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtFileLogDto>();
    }

    /// <summary>
    /// 删除文件日志。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    public async Task DeleteSerialTxtFileLogAsync(long id)
    {
        await _serialTxtFileLogRepository.DeleteAsync(id).ConfigureAwait(false);
    }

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
    public Task<(string fileName, byte[] content)> GetSerialTxtFileLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtFileLogImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtFileLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtFileLogImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _serialTxtFileLogRepository.CreateAsync(row.Adapt<TaktSerialTxtFileLog>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtFileLogAsync(TaktSerialTxtFileLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var predicate = QueryExpression(query);
        var list = await _serialTxtFileLogRepository.GetListForExportAsync(predicate).ConfigureAwait(false);
        return TaktExcelHelper.BuildExport(list.Adapt<List<TaktSerialTxtFileLogExportDto>>(), sheetName, fileName);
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
    private static Expression<Func<TaktSerialTxtFileLog, bool>> QueryExpression(TaktSerialTxtFileLogQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtFileLogQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtFileLog>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.RemoteFileName != null && x.RemoteFileName.Contains(keyword)) ||
                (x.BackupFileName != null && x.BackupFileName.Contains(keyword)) ||
                (x.BackupPath != null && x.BackupPath.Contains(keyword)) ||
                (x.TargetTable != null && x.TargetTable.Contains(keyword)) ||
                (x.Message != null && x.Message.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.RemoteFileName))
            exp = exp.And(x => x.RemoteFileName != null && x.RemoteFileName.Contains(queryDto.RemoteFileName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.BackupFileName))
            exp = exp.And(x => x.BackupFileName != null && x.BackupFileName.Contains(queryDto.BackupFileName.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.BackupPath))
            exp = exp.And(x => x.BackupPath != null && x.BackupPath.Contains(queryDto.BackupPath.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.TargetTable))
            exp = exp.And(x => x.TargetTable != null && x.TargetTable.Contains(queryDto.TargetTable.Trim()));

        if (queryDto.RowCount is not null)
            exp = exp.And(x => x.RowCount == queryDto.RowCount.Value);

        if (queryDto.Inserted is not null)
            exp = exp.And(x => x.Inserted == queryDto.Inserted.Value);

        if (queryDto.Updated is not null)
            exp = exp.And(x => x.Updated == queryDto.Updated.Value);

        if (queryDto.ElapsedMs is not null)
            exp = exp.And(x => x.ElapsedMs == queryDto.ElapsedMs.Value);

        if (queryDto.OperStatus is not null)
            exp = exp.And(x => x.OperStatus == queryDto.OperStatus.Value);

        if (!string.IsNullOrWhiteSpace(queryDto.Message))
            exp = exp.And(x => x.Message != null && x.Message.Contains(queryDto.Message.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(queryDto.CreatedBy.Trim()));

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedIpAddr))
            exp = exp.And(x => x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(queryDto.CreatedIpAddr.Trim()));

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

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedIpAddr))
            exp = exp.And(x => x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(queryDto.UpdatedIpAddr.Trim()));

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

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedIpAddr))
            exp = exp.And(x => x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(queryDto.DeletedIpAddr.Trim()));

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