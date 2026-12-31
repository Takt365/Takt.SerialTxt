// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktSerialTxtLoginLogService.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：登录日志服务实现。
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
/// 登录日志服务实现。
/// </summary>
/// <remarks>
/// 对应 Takt_Wpf_SerialTxt_LoginLog。
/// </remarks>
public sealed class TaktSerialTxtLoginLogService : ITaktSerialTxtLoginLogService
{
    private readonly ITaktRepository<TaktSerialTxtLoginLog> _repository;
    private readonly ITaktHostInfoService _hostInfoService;
    private TaktSerialTxtLoginLog? _current;

    /// <summary>
    /// 创建登录日志服务。
    /// </summary>
    /// <param name="repository">
    /// 登录日志仓储。
    /// </param>
    /// <param name="hostInfoService">
    /// 本机信息服务。
    /// </param>
    public TaktSerialTxtLoginLogService(ITaktRepository<TaktSerialTxtLoginLog> repository, ITaktHostInfoService hostInfoService)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _hostInfoService = hostInfoService ?? throw new ArgumentNullException(nameof(hostInfoService));
    }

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
    public async void Write(string userCode, string loginType, bool success, string message, int elapsedMs)
    {
        var entity = Build(userCode, loginType, success, message, elapsedMs);
        if (success)
            Log.Information("{LoginType} 成功 UserCode={UserCode} {ElapsedMs}ms", loginType, userCode, elapsedMs);
        else
            Log.Warning("{LoginType} 失败 UserCode={UserCode} {ElapsedMs}ms {Message}", loginType, userCode, elapsedMs, entity.LoginMessage);
        var saved = Persist(() => _repository.CreateAsync(entity));
        if (success && saved is not null)
            _current = saved;
    }

    /// <summary>
    /// 记录退出登录并回填本次登录的退出时间。
    /// </summary>
    /// <param name="message">
    /// 退出消息。
    /// </param>
    /// <param name="elapsedMs">
    /// 会话时长毫秒。
    /// </param>
    public async void WriteLogout(string message, int elapsedMs)
    {
        if (_current is null)
            return;
        var current = _current;
        _current = null;
        var entity = Build(current.UserCode, "Logout", true, message, elapsedMs);
        entity.LoginAt = current.LoginAt;
        entity.LogoutAt = entity.CreatedAt;
        current.LogoutAt = entity.CreatedAt;
        Log.Information("Logout 成功 UserCode={UserCode} {ElapsedMs}ms", current.UserCode, elapsedMs);
        Persist(() => _repository.UpdateAsync(current));
        Persist(() => _repository.CreateAsync(entity));
    }

    /// <summary>
    /// 分页查询登录日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <returns>
    /// 分页结果。
    /// </returns>
    public async Task<TaktPagedResult<TaktSerialTxtLoginLogDto>> GetSerialTxtLoginLogListAsync(TaktSerialTxtLoginLogQueryDto? query)
    {
        query ??= new TaktSerialTxtLoginLogQueryDto();
        var (data, total) = await _repository.GetPagedAsync(query.PageIndex, query.PageSize, BuildPredicate(query)).ConfigureAwait(false);
        return new TaktPagedResult<TaktSerialTxtLoginLogDto>
        {
            Items = data.Select(Map).ToList(),
            PageIndex = query.PageSize <= 0 || query.PageIndex < 1 ? 1 : query.PageIndex,
            PageSize = query.PageSize <= 0 ? data.Count : query.PageSize,
            TotalCount = total
        };
    }

    /// <summary>
    /// 按主键读取登录日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 记录；不存在时为 null。
    /// </returns>
    public async Task<TaktSerialTxtLoginLogDto?> GetSerialTxtLoginLogByIdAsync(long id)
    {
        var entity = await _repository.GetByIdAsync(id).ConfigureAwait(false);
        return entity is null ? null : Map(entity);
    }

    /// <summary>
    /// 新增登录日志。
    /// </summary>
    /// <param name="dto">
    /// 新增内容。
    /// </param>
    /// <returns>
    /// 新增后的记录。
    /// </returns>
    public async Task<TaktSerialTxtLoginLogDto> CreateSerialTxtLoginLogAsync(TaktSerialTxtLoginLogCreateDto dto)
    {
        TaktDtoValidator.EnsureValid(dto);
        var entity = await _repository.CreateAsync(dto.Adapt<TaktSerialTxtLoginLog>()).ConfigureAwait(false);
        return Map(entity);
    }

    /// <summary>
    /// 更新登录日志。
    /// </summary>
    /// <param name="dto">
    /// 更新内容。
    /// </param>
    /// <returns>
    /// 更新后的记录。
    /// </returns>
    public async Task<TaktSerialTxtLoginLogDto> UpdateSerialTxtLoginLogAsync(TaktSerialTxtLoginLogUpdateDto dto)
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
        return Map(entity);
    }

    /// <summary>
    /// 删除登录日志。
    /// </summary>
    /// <param name="id">
    /// 主键。
    /// </param>
    /// <returns>
    /// 异步任务。
    /// </returns>
    public async Task DeleteSerialTxtLoginLogAsync(long id)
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
    public Task<(string fileName, byte[] content)> GetSerialTxtLoginLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktSerialTxtLoginLogImportDto), sheetName, fileName));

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
    public Task<(int success, int fail, List<string> errors)> ImportSerialTxtLoginLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() => TaktExcelHelper.ImportFile<TaktSerialTxtLoginLogImportDto>(fileStream, sheetName, TaktDtoValidator.EnsureValid, row => _repository.CreateAsync(row.Adapt<TaktSerialTxtLoginLog>()).GetAwaiter().GetResult()));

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
    public async Task<(string fileName, byte[] fileContent)> ExportSerialTxtLoginLogAsync(TaktSerialTxtLoginLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
    {
        var list = await _repository.GetListForExportAsync(BuildPredicate(query)).ConfigureAwait(false);
        var rows = list.Select(Map).ToList().Adapt<List<TaktSerialTxtLoginLogExportDto>>();
        foreach (var row in rows)
        {
            row.LoginType = TaktUiRuntime.T("ui.text.logtype." + row.LoginType.ToLowerInvariant() + ".label");
            row.LoginStatusText = TaktUiRuntime.T(row.LoginStatusText);
            row.LoginMessage = TaktUiRuntime.T(row.LoginMessage);
        }

        return TaktExcelHelper.BuildExport(rows, sheetName, fileName);
    }

    /// <summary>
    /// 组装登录日志实体。
    /// </summary>
    /// <param name="userCode">
    /// 登录用户。
    /// </param>
    /// <param name="loginType">
    /// 登录类型。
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
    /// <returns>
    /// 登录日志实体。
    /// </returns>
    private TaktSerialTxtLoginLog Build(string userCode, string loginType, bool success, string message, int elapsedMs)
    {
        var host = _hostInfoService.GetCurrent();
        var now = DateTime.Now;
        return new TaktSerialTxtLoginLog
        {
            UserCode = (userCode ?? string.Empty).Trim(),
            SystemUser = host.UserDisplayName,
            LoginType = loginType,
            LoginStatus = success ? 1 : 0,
            LoginMessage = TaktSecretSanitizer.Mask(TaktUiRuntime.T(message)),
            LoginIp = host.LocalIpv4Addresses,
            LoginAt = now,
            SessionId = TaktLogSession.SessionId,
            ElapsedMs = elapsedMs,
            HostName = host.HostName,
            MacAddr = host.MacAddress,
            CpuId = host.CpuId,
            MachineName = host.MachineName,
            SystemInfo = host.SystemInfo,
            OsUiCulture = host.OsUiCulture,
            Framework = host.FrameworkDescription,
            AppVersion = TaktLogSession.AppVersion,
            CreatedBy = TaktActor.Current,
            CreatedIpAddr = host.LocalIpv4Addresses,
            CreatedAt = now
        };
    }

    /// <summary>
    /// 同步写入数据库，失败时只记执行日志，不中断登录流程。
    /// </summary>
    /// <param name="work">
    /// 写入操作。
    /// </param>
    /// <returns>
    /// 写入结果；失败时为默认值。
    /// </returns>
    private static TResult? Persist<TResult>(Func<Task<TResult>> work)
    {
        try
        {
            return Task.Run(work).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_Wpf_SerialTxt_LoginLog 失败");
            return default;
        }
    }

    /// <summary>
    /// 转换为传输对象。
    /// </summary>
    /// <param name="entity">
    /// 登录日志实体。
    /// </param>
    /// <returns>
    /// 传输对象。
    /// </returns>
    private static TaktSerialTxtLoginLogDto Map(TaktSerialTxtLoginLog entity)
    {
        var dto = entity.Adapt<TaktSerialTxtLoginLogDto>();
        dto.LoginStatusText = TaktResultDict.DisplayName(entity.LoginStatus == 1);
        return dto;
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
    private static Expression<Func<TaktSerialTxtLoginLog, bool>> BuildPredicate(TaktSerialTxtLoginLogQueryDto? queryDto)
    {
        queryDto ??= new TaktSerialTxtLoginLogQueryDto();
        var exp = Expressionable.Create<TaktSerialTxtLoginLog>();

        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        if (keyword.Length > 0)
        {
            exp = exp.And(x =>
                (x.UserCode != null && x.UserCode.Contains(keyword)) ||
                (x.SystemUser != null && x.SystemUser.Contains(keyword)) ||
                (x.LoginType != null && x.LoginType.Contains(keyword)) ||
                (x.LoginMessage != null && x.LoginMessage.Contains(keyword)) ||
                (x.LoginIp != null && x.LoginIp.Contains(keyword)) ||
                (x.SessionId != null && x.SessionId.Contains(keyword)) ||
                (x.HostName != null && x.HostName.Contains(keyword)) ||
                (x.MacAddr != null && x.MacAddr.Contains(keyword)) ||
                (x.CpuId != null && x.CpuId.Contains(keyword)) ||
                (x.MachineName != null && x.MachineName.Contains(keyword)) ||
                (x.SystemInfo != null && x.SystemInfo.Contains(keyword)) ||
                (x.OsUiCulture != null && x.OsUiCulture.Contains(keyword)) ||
                (x.Framework != null && x.Framework.Contains(keyword)) ||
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

        if (!string.IsNullOrWhiteSpace(queryDto.UserCode))
        {
            var userCodeValue = queryDto.UserCode.Trim();
            exp = exp.And(x => x.UserCode != null && x.UserCode.Contains(userCodeValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SystemUser))
        {
            var systemUserValue = queryDto.SystemUser.Trim();
            exp = exp.And(x => x.SystemUser != null && x.SystemUser.Contains(systemUserValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LoginType))
        {
            var loginTypeValue = queryDto.LoginType.Trim();
            exp = exp.And(x => x.LoginType != null && x.LoginType.Contains(loginTypeValue));
        }

        if (queryDto.LoginStatus is not null)
        {
            var loginStatusValue = queryDto.LoginStatus.Value;
            exp = exp.And(x => x.LoginStatus == loginStatusValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LoginMessage))
        {
            var loginMessageValue = queryDto.LoginMessage.Trim();
            exp = exp.And(x => x.LoginMessage != null && x.LoginMessage.Contains(loginMessageValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.LoginIp))
        {
            var loginIpValue = queryDto.LoginIp.Trim();
            exp = exp.And(x => x.LoginIp != null && x.LoginIp.Contains(loginIpValue));
        }

        if (queryDto.LoginAtStart is not null)
        {
            var loginAtValueStart = queryDto.LoginAtStart.Value;
            exp = exp.And(x => x.LoginAt >= loginAtValueStart);
        }

        if (queryDto.LoginAtEnd is not null)
        {
            var loginAtValueEnd = queryDto.LoginAtEnd.Value;
            if (loginAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var loginAtValueNext = loginAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.LoginAt < loginAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.LoginAt <= loginAtValueEnd);
            }
        }

        if (queryDto.LogoutAtStart is not null)
        {
            var logoutAtValueStart = queryDto.LogoutAtStart.Value;
            exp = exp.And(x => x.LogoutAt >= logoutAtValueStart);
        }

        if (queryDto.LogoutAtEnd is not null)
        {
            var logoutAtValueEnd = queryDto.LogoutAtEnd.Value;
            if (logoutAtValueEnd.TimeOfDay == TimeSpan.Zero)
            {
                var logoutAtValueNext = logoutAtValueEnd.Date.AddDays(1);
                exp = exp.And(x => x.LogoutAt < logoutAtValueNext);
            }
            else
            {
                exp = exp.And(x => x.LogoutAt <= logoutAtValueEnd);
            }
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SessionId))
        {
            var sessionIdValue = queryDto.SessionId.Trim();
            exp = exp.And(x => x.SessionId != null && x.SessionId.Contains(sessionIdValue));
        }

        if (queryDto.ElapsedMs is not null)
        {
            var elapsedMsValue = queryDto.ElapsedMs.Value;
            exp = exp.And(x => x.ElapsedMs == elapsedMsValue);
        }

        if (!string.IsNullOrWhiteSpace(queryDto.HostName))
        {
            var hostNameValue = queryDto.HostName.Trim();
            exp = exp.And(x => x.HostName != null && x.HostName.Contains(hostNameValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.MacAddr))
        {
            var macAddrValue = queryDto.MacAddr.Trim();
            exp = exp.And(x => x.MacAddr != null && x.MacAddr.Contains(macAddrValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.CpuId))
        {
            var cpuIdValue = queryDto.CpuId.Trim();
            exp = exp.And(x => x.CpuId != null && x.CpuId.Contains(cpuIdValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.MachineName))
        {
            var machineNameValue = queryDto.MachineName.Trim();
            exp = exp.And(x => x.MachineName != null && x.MachineName.Contains(machineNameValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.SystemInfo))
        {
            var systemInfoValue = queryDto.SystemInfo.Trim();
            exp = exp.And(x => x.SystemInfo != null && x.SystemInfo.Contains(systemInfoValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.OsUiCulture))
        {
            var osUiCultureValue = queryDto.OsUiCulture.Trim();
            exp = exp.And(x => x.OsUiCulture != null && x.OsUiCulture.Contains(osUiCultureValue));
        }

        if (!string.IsNullOrWhiteSpace(queryDto.Framework))
        {
            var frameworkValue = queryDto.Framework.Trim();
            exp = exp.And(x => x.Framework != null && x.Framework.Contains(frameworkValue));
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
