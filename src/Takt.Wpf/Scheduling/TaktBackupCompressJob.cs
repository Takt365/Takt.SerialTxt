using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using Serilog;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// Hangfire 备份压缩入口。每月 1 日 00:00:00 执行，压缩早于当月的散备份。
/// 与处理任务互斥：遇忙则延后重试，不丢弃本月压缩。
/// </summary>
public sealed class TaktBackupCompressJob
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly ITaktSerialService _serialService;
    private readonly TaktSerialViewModel _page;
    private readonly ITaktOperLogService _operLogService;
    private readonly TaktUiDispatch _ui;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;

    public TaktBackupCompressJob(
        ITaktSerialService serialService,
        TaktSerialViewModel page,
        ITaktOperLogService operLogService,
        TaktUiDispatch ui,
        TaktRuntimeSettings runtime,
        TaktHangfireScheduler scheduler)
    {
        _serialService = serialService;
        _page = page;
        _operLogService = operLogService;
        _ui = ui;
        _runtime = runtime;
        _scheduler = scheduler;
    }

    private static object TaskLog()
        => new
        {
            trigger = "hangfire-compress",
            cron = TaktHangfireScheduler.CompressCron,
            times = TaktHangfireScheduler.CompressDisplayText
        };

    public void Run()
    {
        if (_serialService.IsRunning)
        {
            DeferBusy("已有成品序号处理在执行，本次定时压缩延后 "
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。");
            return;
        }

        var watch = Stopwatch.StartNew();
        using (var begun = new ManualResetEventSlim(false))
        {
            _ui.Post(() =>
            {
                _page.BeginScheduledCompress();
                begun.Set();
            });
            begun.Wait();
        }

        try
        {
            var result = _serialService.CompressScheduled(_page.AppendExecutionLog);
            if (result.Skipped)
            {
                DeferBusy(result.Message.TrimEnd('。') + "，延后 "
                    + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            _operLogService.Write(
                "compress",
                nameof(TaktBackupCompressJob),
                JsonSerializer.Serialize(TaskLog(), JsonOptions),
                JsonSerializer.Serialize(result.ZipFiles, JsonOptions),
                string.Empty,
                true,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);

            _ui.Post(() => _page.ShowScheduledCompress(result.Message + "（已写 OperLog）"));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "定时备份压缩失败");
            _operLogService.Write(
                "compress",
                nameof(TaktBackupCompressJob),
                JsonSerializer.Serialize(TaskLog(), JsonOptions),
                string.Empty,
                ex.ToString(),
                false,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb,
                ex);
            _ui.Post(() => _page.ShowScheduledSkip(TaktSecretSanitizer.Mask(ex.Message) + "（已写 OperLog；完整异常见本地日志）"));
        }
    }

    private void DeferBusy(string message, int elapsedMs = 0)
    {
        Log.Warning(message);
        _scheduler.RescheduleCompress(TaktHangfireScheduler.BusyRetryDelay);
        _operLogService.Write(
            "compress",
            nameof(TaktBackupCompressJob),
            JsonSerializer.Serialize(new
            {
                task = TaskLog(),
                outcome = "busy-defer",
                retryMinutes = (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes
            }, JsonOptions),
            string.Empty,
            message,
            false,
            elapsedMs,
            _runtime.ConnectionString,
            _runtime.InitDb);
        _ui.Post(() => _page.ShowScheduledSkip(message + "（已写 OperLog）"));
    }
}
