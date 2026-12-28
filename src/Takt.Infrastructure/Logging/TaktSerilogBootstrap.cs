// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Logging
// 文件名称：TaktSerilogBootstrap.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Serilog：控制台 + 按日滚动文件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;
using Takt.Models.Security;

namespace Takt.Infrastructure.Logging;

/// <summary>
/// Serilog：控制台 + 按日滚动文件。
/// </summary>
public static class TaktSerilogBootstrap
{
    /// <summary>
    /// 根据配置初始化全局日志。
    /// </summary>
    /// <param name="configuration">
    /// 应用配置。
    /// </param>
    public static void Initialize(IConfiguration configuration)
    {
        var logsDir = Path.Combine(AppContext.BaseDirectory, "Logs");
        Directory.CreateDirectory(logsDir);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(new TaktSanitizingLogFormatter("[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}"))
            .WriteTo.File(
                new TaktSanitizingLogFormatter("{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"),
                path: Path.Combine(logsDir, "takt-serialtxt-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 30,
                shared: true)
            .CreateLogger();

        Log.Information(
            "Serilog 已启动 | Machine={Machine} | User={User}",
            Environment.MachineName,
            Environment.UserName);
    }

    /// <summary>
    /// 刷新并关闭全局日志。
    /// </summary>
    public static void Close() => Log.CloseAndFlush();

    /// <summary>
    /// 写出前脱敏日志。
    /// </summary>
    private sealed class TaktSanitizingLogFormatter : ITextFormatter
    {
        private readonly MessageTemplateTextFormatter _inner;

        /// <summary>
        /// 构造脱敏日志格式。
        /// </summary>
        /// <param name="outputTemplate">
        /// 输出模板。
        /// </param>
        public TaktSanitizingLogFormatter(string outputTemplate)
        {
            _inner = new MessageTemplateTextFormatter(outputTemplate);
        }

        /// <summary>
        /// 格式化并脱敏一条日志。
        /// </summary>
        /// <param name="logEvent">
        /// 日志事件。
        /// </param>
        /// <param name="output">
        /// 输出。
        /// </param>
        public void Format(LogEvent logEvent, TextWriter output)
        {
            using var buffer = new StringWriter();
            _inner.Format(logEvent, buffer);
            output.Write(TaktLogGuard.SanitizeFormatted(TaktSecretSanitizer.Mask(buffer.ToString())));
        }
    }
}
