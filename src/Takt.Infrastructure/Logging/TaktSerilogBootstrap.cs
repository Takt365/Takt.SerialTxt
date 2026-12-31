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
using Serilog.Core;
using Takt.Models.Common;
using Takt.Models.Entities.Auth;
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
        var logsDir = TaktLogRetention.LogDirectory;
        Directory.CreateDirectory(logsDir);
        TaktLogRetention.DeleteExpiredFiles(DateTime.Now);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console(new TaktSanitizingLogFormatter("[{Timestamp:yyyy-MM-dd HH:mm:ss.fff} {Level:u3}] {Message:lj}{NewLine}{Exception}"))
            .WriteTo.File(
                new TaktSanitizingLogFormatter("{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}"),
                path: Path.Combine(logsDir, "takt-serialtxt-.log"),
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: null,
                shared: true)
            .WriteTo.Sink(new TaktRunLogSink())
            .CreateLogger();

        var ipAddr = TaktActor.CurrentIp;
        Log.Information(
            "Serilog 已启动 | Machine={Machine} | User={User} | IpAddr={IpAddr}",
            Environment.MachineName,
            Environment.UserName,
            ipAddr.Length == 0 ? "-" : ipAddr);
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
            output.Write(TaktLogGuard.SanitizeFormatted(TaktSecretSanitizer.MaskLog(buffer.ToString())));
        }
    }

    /// <summary>
    /// 把执行日志放入入库缓冲的 Serilog 接收器。
    /// </summary>
    /// <remarks>
    /// 内容与本地日志文件使用相同的脱敏规则。
    /// </remarks>
    private sealed class TaktRunLogSink : ILogEventSink
    {
        private readonly MessageTemplateTextFormatter _message = new("{Message:lj}");
        private readonly string _ipAddr = TaktActor.CurrentIp;

        /// <summary>
        /// 接收一条日志事件。
        /// </summary>
        /// <param name="logEvent">
        /// 日志事件。
        /// </param>
        public void Emit(LogEvent logEvent)
        {
            using var buffer = new StringWriter();
            _message.Format(logEvent, buffer);
            var at = logEvent.Timestamp.LocalDateTime;
            TaktRunLogBuffer.Enqueue(new TaktSerialTxtRunLog
            {
                LoggedAt = at,
                LogLevel = logEvent.Level switch
                {
                    LogEventLevel.Verbose => "VRB",
                    LogEventLevel.Debug => "DBG",
                    LogEventLevel.Information => "INF",
                    LogEventLevel.Warning => "WRN",
                    LogEventLevel.Error => "ERR",
                    _ => "FTL"
                },
                LogSource = TaktLogSession.ResolveCaller(nameof(TaktRunLogSink)),
                LogMessage = Protect(buffer.ToString()),
                ExceptionText = logEvent.Exception is null ? string.Empty : Protect(logEvent.Exception.ToString()),
                UserCode = TaktActor.AppUser,
                SessionId = TaktLogSession.SessionId,
                ProcessId = Environment.ProcessId,
                ThreadId = Environment.CurrentManagedThreadId,
                LogIp = _ipAddr,
                MachineName = Environment.MachineName,
                AppVersion = TaktLogSession.AppVersion,
                CreatedBy = TaktActor.Current,
                CreatedIpAddr = _ipAddr,
                CreatedAt = at
            });
        }

        /// <summary>
        /// 脱敏并清理日志文本。
        /// </summary>
        /// <param name="text">
        /// 原始文本。
        /// </param>
        /// <returns>
        /// 处理后的文本。
        /// </returns>
        private static string Protect(string text)
            => TaktLogGuard.SanitizeFormatted(TaktSecretSanitizer.MaskLog(text)).TrimEnd();
    }
}
