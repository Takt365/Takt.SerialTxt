using Serilog;
using Takt.Infrastructure.Db;
using Takt.Models.Entities;
using Takt.Models.Security;
using Takt.Services.Interfaces;

namespace Takt.Services;

public sealed class TaktOperLogService : ITaktOperLogService
{
    private readonly ITaktHostInfoService _hostInfoService;

    public TaktOperLogService(ITaktHostInfoService hostInfoService)
    {
        _hostInfoService = hostInfoService;
    }

    public void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        string? connectionString = null,
        bool initDb = true,
        Exception? exception = null)
    {
        var host = _hostInfoService.GetCurrent();
        var resolvedError = !success && exception is not null
            ? exception.ToString()
            : errorMsg ?? string.Empty;
        var entity = new TaktOperLog
        {
            OperType = operType,
            OperMethod = operMethod,
            RequestParam = TaktSecretSanitizer.Mask(requestParam),
            JsonResult = TaktSecretSanitizer.Mask(jsonResult),
            ErrorMsg = TaktSecretSanitizer.Mask(resolvedError),
            OperStatus = success ? 1 : 0,
            ElapsedMs = elapsedMs,
            MachineName = host.MachineName,
            SystemInfo = host.SystemInfo,
            OsUiLanguage = host.OsUiLanguage,
            CpuId = host.CpuId,
            CreatedBy = host.UserDisplayName,
            CreatedIpAddr = host.LocalIpv4Addresses,
            CreatedAt = DateTime.Now,
            IsDeleted = 0
        };

        if (success)
        {
            Log.Information(
                "{OperType} {OperMethod} 成功 {ElapsedMs}ms\nRequest:\n{Request}\nResult:\n{Result}",
                entity.OperType, entity.OperMethod, entity.ElapsedMs, entity.RequestParam, entity.JsonResult);
        }
        else if (exception is not null)
        {
            Log.Error(exception, "{OperType} {OperMethod} 失败 {ElapsedMs}ms {Error}", entity.OperType, entity.OperMethod, entity.ElapsedMs, exception.Message);
        }
        else
        {
            Log.Error("{OperType} {OperMethod} 失败 {ElapsedMs}ms {Error}", entity.OperType, entity.OperMethod, entity.ElapsedMs, entity.ErrorMsg);
        }

        if (string.IsNullOrWhiteSpace(connectionString))
            return;

        try
        {
            using var db = new TaktDbContext(connectionString);
            db.InitDb(initDb);
            db.EnsureLogTables();
            db.Client.Insertable(entity).ExecuteCommand();
        }
        catch (Exception ex)
        {
            Log.Error(ex, "写入 Takt_SerialTxt_OperLog 失败");
        }
    }
}
