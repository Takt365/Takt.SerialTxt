using Hangfire;
using Hangfire.InMemory;
using Serilog;
using Takt.Wpf.Services;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// 进程内 Hangfire。使用内存存储，不在 LeanSerial 建 Hangfire 表。
/// 处理：每天 12:00:00 与 22:00:00；压缩：每月 1 日 00:00:00。由界面「定时」按钮启停。
/// WorkerCount=1，处理与压缩串行，不会并行争用 BackFile；若遇忙则延后重试。
/// </summary>
public sealed class TaktHangfireScheduler : IDisposable
{
    public const string JobId = "takt-SerialTxt-download-upload";
    public const string Cron = "0 12,22 * * *";
    public const string DisplayText = "每天 12:00:00、22:00:00";

    public const string CompressJobId = "takt-SerialTxt-backup-compress";
    public const string CompressCron = "0 0 1 * *";
    public const string CompressDisplayText = "每月 1日 00:00:00";

    public static readonly TimeSpan BusyRetryDelay = TimeSpan.FromMinutes(10);

    private readonly IServiceProvider _services;
    private readonly ITaktAppStatusService _status;
    private BackgroundJobServer? _server;
    private bool _configured;
    private bool _started;

    public TaktHangfireScheduler(IServiceProvider services, ITaktAppStatusService status)
    {
        _services = services;
        _status = status;
    }

    public bool IsStarted => _started;

    public void Start()
    {
        if (_started)
            return;

        try
        {
            EnsureServer();
            RecurringJob.AddOrUpdate<TaktSerialJob>(
                JobId,
                job => job.Run(),
                Cron,
                new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
            RecurringJob.AddOrUpdate<TaktBackupCompressJob>(
                CompressJobId,
                job => job.Run(),
                CompressCron,
                new RecurringJobOptions { TimeZone = TimeZoneInfo.Local });
            Log.Information(
                "Hangfire 定时已启动 Cron={Cron} CompressCron={CompressCron} 时区={Zone}",
                Cron,
                CompressCron,
                TimeZoneInfo.Local.Id);

            _started = true;
            _status.Set(
                "定时已启动",
                "定时已启动；成功与失败均写 OperLog、FileLog、本地日志");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Hangfire 启动失败 Cron={Cron}", Cron);
            _status.Set("定时启动失败", "定时启动失败，未启动定时处理。");
            Stop();
            throw;
        }
    }

    /// <summary>处理任务因忙未执行时延后重试。</summary>
    public void RescheduleProcess(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktSerialJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 处理任务已延后 Delay={Delay}", delay);
    }

    /// <summary>压缩任务因忙未执行时延后重试（避免等到下月）。</summary>
    public void RescheduleCompress(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktBackupCompressJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 压缩任务已延后 Delay={Delay}", delay);
    }

    public void Stop()
    {
        if (!_started && _server is null)
            return;

        try
        {
            if (_configured)
            {
                RecurringJob.RemoveIfExists(JobId);
                RecurringJob.RemoveIfExists(CompressJobId);
            }
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "移除 Hangfire 任务失败");
        }

        if (_server is not null)
        {
            _server.SendStop();
            _server.Dispose();
            _server = null;
        }

        _started = false;
        Log.Information("Hangfire 定时已停止");
        _status.Set("定时已停止", "定时已停止；可使用手工执行或测试 FTP");
    }

    public void Dispose() => Stop();

    private void EnsureServer()
    {
        if (!_configured)
        {
            GlobalConfiguration.Configuration
                .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
                .UseSimpleAssemblyNameTypeSerializer()
                .UseRecommendedSerializerSettings()
                .UseInMemoryStorage()
                .UseActivator(new TaktHangfireJobActivator(_services));
            _configured = true;
        }

        if (_server is not null)
            return;

        // 单 Worker：处理与压缩排队串行，不会并行争用 BackFile。
        _server = new BackgroundJobServer(new BackgroundJobServerOptions
        {
            WorkerCount = 1,
            ServerName = Environment.MachineName + ":Takt.SerialTxt"
        });
    }
}
