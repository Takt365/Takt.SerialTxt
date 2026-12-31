// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtRunLogService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志服务实现。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using Mapster;
using Serilog;
using SqlSugar;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Entities.Auth;
using Takt.Models.Helpers;
using Takt.Models.Repositories;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Validators;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 执行日志服务实现。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_RunLog。
/// </remarks>
public sealed class TaktSerialTxtRunLogService : ITaktSerialTxtRunLogService
{
    /// <summary>
    /// 单批写入条数。
    /// </summary>
    private const int BatchSize = 200;

    private readonly ITaktRepository<TaktSerialTxtRunLog> _repository;
    private readonly SemaphoreSlim _gate = new(1, 1);

    /// <summary>
    /// 创建执行日志服务。
    /// </summary>
    /// <param name="repository">
    /// 执行日志仓储。
    /// </param>
    public TaktSerialTxtRunLogService(ITaktRepository<TaktSerialTxtRunLog> repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    /// <summary>
    /// 把缓冲中的执行日志写入数据库。
    /// </summary>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public async Task FlushAsync()
    {
        await _gate.WaitAsync().ConfigureAwait(false);
        try
        {
            while (true)
            {
                var batch = TaktRunLogBuffer.Dequeue(BatchSize);
                if (batch.Count == 0)
                    return;
                await _repository.CreateRangeAsync(batch).ConfigureAwait(false);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// 分页查询执行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtRunLogDto>> GetSerialTxtRunLogListAsync(TaktSerialTxtRunLogQueryDto? query)
    {
        query ??= new TaktSerialTxtRunLogQueryDto();
        await FlushAsync().ConfigureAwait(false);
        var (data, total) = await _repository.GetPagedAsync(query.PageIndex, query.PageSize, BuildPredicate(query)).ConfigureAwait(false);
        return new TaktPagedResult<TaktSerialTxtRunLogDto>
        {
            Items = data.Adapt<List<TaktSerialTxtRunLogDto>>(),
            PageIndex = query.PageSize <= 0 || query.PageIndex < 1 ? 1 : query.PageIndex,
            PageSize = query.PageSize <= 0 ? data.Count : query.PageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 按主键读取执行日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 记录；不存在时为 null。
    /// </returns>
    public async Task<TaktSerialTxtRunLogDto?> GetSerialTxtRunLogByIdAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id).ConfigureAwait(false);
        return entity is null ? null : entity.Adapt<TaktSerialTxtRunLogDto>();
    }

    /// <summary>
    /// 新增执行日志。
    /// </summary>
    /// <param name="dto">
    /// 新增内容。
    /// </param>
    /// <returns>
    /// 新增后的记录。
    /// </returns>
    public async Task<TaktSerialTxtRunLogDto> CreateSerialTxtRunLogAsync(TaktSerialTxtRunLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _repository.CreateAsync(dto.Adapt<TaktSerialTxtRunLog>()).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtRunLogDto>();
    }

    /// <summary>
    /// 更新执行日志。
    /// </summary>
    /// <param name="dto">
    /// 更新内容。
    /// </param>
    /// <returns>
    /// 更新后的记录。
    /// </returns>
    public async Task<TaktSerialTxtRunLogDto> UpdateSerialTxtRunLogAsync(TaktSerialTxtRunLogUpdateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _repository.GetByIdAsync(dto.Id).ConfigureAwait(false)
            ?? throw new InvalidOperationException("ui.text.recorddoesnotexist.message");
        var keptExtField = entity.ExtField;
        var keptRemark = entity.Remark;
        dto.Adapt(entity);
        entity.ExtField ??= keptExtField;
        entity.Remark ??= keptRemark;
        await _repository.UpdateAsync(entity).ConfigureAwait(false);
        return entity.Adapt<TaktSerialTxtRunLogDto>();
    }

    /// <summary>
    /// 删除执行日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public async Task DeleteSerialTxtRunLogAsync(long id)
    {
        await _repository.DeleteAsync(id).ConfigureAwait(false);
    }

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
    public Task<(string fileName, byte[] content)> GetSerialTxtRunLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtRunLogImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtRunLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtRunLogImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _repository.CreateAsync(row.Adapt<TaktSerialTxtRunLog>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtRunLogAsync(TaktSerialTxtRunLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        await FlushAsync().ConfigureAwait(false);
        var list = await _repository.GetListForExportAsync(BuildPredicate(query)).ConfigureAwait(false);
        var rows = list.Adapt<List<TaktSerialTxtRunLogDto>>().Adapt<List<TaktSerialTxtRunLogExportDto>>();
        foreach (var row in rows)
        {
            row.LogMessage = TaktUiRuntime.T(row.LogMessage);
        }

        return TaktExcelHelper.BuildExport(rows, sheetName, fileName);
    }

    /// <summary>
    /// 组装查询条件。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 查询表达式。
    /// </returns>
    private static Expression<Func<TaktSerialTxtRunLog, bool>> BuildPredicate(TaktSerialTxtRunLogQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtRunLogQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtRunLog>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.LogLevel != null && x.LogLevel.Contains(keyword)) ||
                (x.LogSource != null && x.LogSource.Contains(keyword)) ||
                (x.LogMessage != null && x.LogMessage.Contains(keyword)) ||
                (x.ExceptionText != null && x.ExceptionText.Contains(keyword)) ||
                (x.UserCode != null && x.UserCode.Contains(keyword)) ||
                (x.SessionId != null && x.SessionId.Contains(keyword)) ||
                (x.LogIp != null && x.LogIp.Contains(keyword)) ||
                (x.MachineName != null && x.MachineName.Contains(keyword)) ||
                (x.AppVersion != null && x.AppVersion.Contains(keyword)) ||
                (x.ExtField != null && x.ExtField.Contains(keyword)) ||
                (x.Remark != null && x.Remark.Contains(keyword)) ||
                (x.CreatedBy != null && x.CreatedBy.Contains(keyword)) ||
                (x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(keyword)) ||
                (x.UpdatedBy != null && x.UpdatedBy.Contains(keyword)) ||
                (x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(keyword)) ||
                (x.DeletedBy != null && x.DeletedBy.Contains(keyword)) ||
                (x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(keyword)));
        }

        if (queryDto.LoggedAtStart is not null)
        {
            var loggedAtValueStart = queryDto.LoggedAtStart.Value;
            exp = exp.And(x => x.LoggedAt >= loggedAtValueStart);
        }

        if (queryDto.LoggedAtEnd is not null)
        {
            var loggedAtValueEnd = queryDto.LoggedAtEnd.Value;
            if (loggedAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var loggedAtValueNext = loggedAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.LoggedAt < loggedAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.LoggedAt <= loggedAtValueEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LogLevel))
        {
            var logLevelValue = queryDto.LogLevel.Trim();
            exp = exp.And(x => x.LogLevel != null && x.LogLevel.Contains(logLevelValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LogSource))
        {
            var logSourceValue = queryDto.LogSource.Trim();
            exp = exp.And(x => x.LogSource != null && x.LogSource.Contains(logSourceValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LogMessage))
        {
            var logMessageValue = queryDto.LogMessage.Trim();
            exp = exp.And(x => x.LogMessage != null && x.LogMessage.Contains(logMessageValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExceptionText))
        {
            var exceptionTextValue = queryDto.ExceptionText.Trim();
            exp = exp.And(x => x.ExceptionText != null && x.ExceptionText.Contains(exceptionTextValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UserCode))
        {
            var userCodeValue = queryDto.UserCode.Trim();
            exp = exp.And(x => x.UserCode != null && x.UserCode.Contains(userCodeValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SessionId))
        {
            var sessionIdValue = queryDto.SessionId.Trim();
            exp = exp.And(x => x.SessionId != null && x.SessionId.Contains(sessionIdValue));
        }

        if (queryDto.ProcessId is not null)
        {
            var processIdValue = queryDto.ProcessId.Value;
            exp = exp.And(x => x.ProcessId == processIdValue);
        }

        if (queryDto.ThreadId is not null)
        {
            var threadIdValue = queryDto.ThreadId.Value;
            exp = exp.And(x => x.ThreadId == threadIdValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LogIp))
        {
            var logIpValue = queryDto.LogIp.Trim();
            exp = exp.And(x => x.LogIp != null && x.LogIp.Contains(logIpValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.MachineName))
        {
            var machineNameValue = queryDto.MachineName.Trim();
            exp = exp.And(x => x.MachineName != null && x.MachineName.Contains(machineNameValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.AppVersion))
        {
            var appVersionValue = queryDto.AppVersion.Trim();
            exp = exp.And(x => x.AppVersion != null && x.AppVersion.Contains(appVersionValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.ExtField))
        {
            var extFieldValue = queryDto.ExtField.Trim();
            exp = exp.And(x => x.ExtField != null && x.ExtField.Contains(extFieldValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Remark))
        {
            var remarkValue = queryDto.Remark.Trim();
            exp = exp.And(x => x.Remark != null && x.Remark.Contains(remarkValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedBy))
        {
            var createdByValue = queryDto.CreatedBy.Trim();
            exp = exp.And(x => x.CreatedBy != null && x.CreatedBy.Contains(createdByValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CreatedIpAddr))
        {
            var createdIpAddrValue = queryDto.CreatedIpAddr.Trim();
            exp = exp.And(x => x.CreatedIpAddr != null && x.CreatedIpAddr.Contains(createdIpAddrValue));
        }

        if (queryDto.CreatedAtStart is not null)
        {
            var createdAtValueStart = queryDto.CreatedAtStart.Value;
            exp = exp.And(x => x.CreatedAt >= createdAtValueStart);
        }

        if (queryDto.CreatedAtEnd is not null)
        {
            var createdAtValueEnd = queryDto.CreatedAtEnd.Value;
            if (createdAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var createdAtValueNext = createdAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.CreatedAt < createdAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.CreatedAt <= createdAtValueEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedBy))
        {
            var updatedByValue = queryDto.UpdatedBy.Trim();
            exp = exp.And(x => x.UpdatedBy != null && x.UpdatedBy.Contains(updatedByValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.UpdatedIpAddr))
        {
            var updatedIpAddrValue = queryDto.UpdatedIpAddr.Trim();
            exp = exp.And(x => x.UpdatedIpAddr != null && x.UpdatedIpAddr.Contains(updatedIpAddrValue));
        }

        if (queryDto.UpdatedAtStart is not null)
        {
            var updatedAtValueStart = queryDto.UpdatedAtStart.Value;
            exp = exp.And(x => x.UpdatedAt >= updatedAtValueStart);
        }

        if (queryDto.UpdatedAtEnd is not null)
        {
            var updatedAtValueEnd = queryDto.UpdatedAtEnd.Value;
            if (updatedAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var updatedAtValueNext = updatedAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.UpdatedAt < updatedAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.UpdatedAt <= updatedAtValueEnd);
            }
        }

        if (queryDto.IsDeleted is not null)
        {
            var isDeletedValue = queryDto.IsDeleted.Value;
            exp = exp.And(x => x.IsDeleted == isDeletedValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedBy))
        {
            var deletedByValue = queryDto.DeletedBy.Trim();
            exp = exp.And(x => x.DeletedBy != null && x.DeletedBy.Contains(deletedByValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.DeletedIpAddr))
        {
            var deletedIpAddrValue = queryDto.DeletedIpAddr.Trim();
            exp = exp.And(x => x.DeletedIpAddr != null && x.DeletedIpAddr.Contains(deletedIpAddrValue));
        }

        if (queryDto.DeletedAtStart is not null)
        {
            var deletedAtValueStart = queryDto.DeletedAtStart.Value;
            exp = exp.And(x => x.DeletedAt >= deletedAtValueStart);
        }

        if (queryDto.DeletedAtEnd is not null)
        {
            var deletedAtValueEnd = queryDto.DeletedAtEnd.Value;
            if (deletedAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var deletedAtValueNext = deletedAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.DeletedAt < deletedAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.DeletedAt <= deletedAtValueEnd);
            }
        }

        return exp.ToExpression();
    }
}
