namespace Takt.Services.Interfaces;

public interface ITaktOperLogService
{
    void Write(
        string operType,
        string operMethod,
        string requestParam,
        string jsonResult,
        string errorMsg,
        bool success,
        int elapsedMs,
        string? connectionString = null,
        bool initDb = true,
        Exception? exception = null);
}
