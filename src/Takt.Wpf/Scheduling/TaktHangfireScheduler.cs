// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Scheduling
// 文件名称：TaktHangfireScheduler.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：进程内 Hangfire。使用内存存储，不在 LeanSerial 建 Hangfire 表。 处理：每天 12:00:00 与 22:00:00；压缩：每月 1 日 00:00:00。由界面「定时」按钮启停。 WorkerCount=1，处理与压缩串行，不会并行争用 BackFile；若遇忙则延后重试。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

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
    /// <summary>
    /// 处理任务标识。
    /// </summary>
    public const string JobId = "takt-SerialTxt-download-upload";
    /// <summary>
    /// 处理任务 Cron。
    /// </summary>
    public const string Cron = "0 12,22 * * *";
    /// <summary>
    /// 处理任务显示文本。
    /// </summary>
    public const string DisplayText = "ui.text.everyday.message";
    /// <summary>
    /// 压缩任务标识。
    /// </summary>

    public const string CompressJobId = "takt-SerialTxt-backup-compress";
    /// <summary>
    /// 压缩任务 Cron。
    /// </summary>
    public const string CompressCron = "0 0 1 * *";
    /// <summary>
    /// 压缩任务显示文本。
    /// </summary>
    public const string CompressDisplayText = "ui.text.stofeverymonth.message";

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
    /// <summary>
    /// 是否已启动。
    /// </summary>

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
                "ui.text.hangfiretiminghasbeenstartedcroncroncomp1a99b5.message",
                Cron,
                CompressCron,
                TimeZoneInfo.Local.Id);

            _started = true;
            _status.Set(
                "ui.text.timerhasbeenstarted.message",
                "ui.text.timinghasbeenstartedsuccessandfailureare3078df.error");
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Hangfire 启动失败 Cron={Cron}", Cron);
            _status.Set("ui.text.scheduledstartfailed.error", "ui.text.thescheduledstartfailedandscheduledproce6887b0.error");
            Stop();
            throw;
        }
    }

    /// <summary>
    /// 处理任务因忙未执行时延后重试。
    /// </summary>
    public void RescheduleProcess(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktSerialJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 处理任务已延后 Delay={Delay}", delay);
    }

    /// <summary>
    /// 压缩任务因忙未执行时延后重试（避免等到下月）。
    /// </summary>
    public void RescheduleCompress(TimeSpan delay)
    {
        if (!_started)
            return;

        EnsureServer();
        BackgroundJob.Schedule<TaktBackupCompressJob>(job => job.Run(), DateTimeOffset.Now.Add(delay));
        Log.Information("Hangfire 压缩任务已延后 Delay={Delay}", delay);
    }
    /// <summary>
    /// 停止。
    /// </summary>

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
        _status.Set("ui.text.timerhasstopped.message", "ui.text.timinghasstoppedmanualexecutionortestftp9167f1.message");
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
