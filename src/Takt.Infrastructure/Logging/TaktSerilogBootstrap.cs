using Microsoft.Extensions.Configuration;
using Serilog;

namespace Takt.Infrastructure.Logging;

/// <summary>
/// Serilog：控制台 + 按日滚动文件。
/// </summary>
public static class TaktSerilogBootstrap
{
    public static void Initialize(IConfiguration configuration)
    {
        var logsDir = Path.Combine(AppContext.BaseDirectory, "logs");
        Directory.CreateDirectory(logsDir);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(
                outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(
                path: Path.Combine(logsDir, "takt-MesAccdb-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true,
                outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
            .CreateLogger();

        Log.Information(
            "Serilog 已启动 | Machine={Machine} | User={User}",
            Environment.MachineName,
            Environment.UserName);
    }

    public static void Close() => Log.CloseAndFlush();
}
