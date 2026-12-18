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
/// Hangfire 定时入口。每天 12:00 与 22:00 执行，时段按当时时刻选择上午或下午窗口。
/// 与压缩任务互斥：遇忙则延后重试。
/// </summary>
public sealed class TaktSerialJob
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

    public TaktSerialJob(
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
            trigger = "hangfire",
            cron = TaktHangfireScheduler.Cron,
            times = TaktHangfireScheduler.DisplayText
        };

    public void Run()
    {
        if (_serialService.IsRunning)
        {
            DeferBusy("已有成品序号处理或压缩在执行，本次定时延后 "
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。");
            return;
        }

        var watch = Stopwatch.StartNew();
        using (var begun = new ManualResetEventSlim(false))
        {
            _ui.Post(() =>
            {
                _page.BeginScheduled();
                begun.Set();
            });
            begun.Wait();
        }

        try
        {
            var result = _serialService.Run(_page.AppendExecutionLog);
            if (result.Skipped)
            {
                DeferBusy(result.Message.TrimEnd('。') + "，延后 "
                    + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + " 分钟重试。",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            var failed = result.Files.Any(x => x.Status == "失败");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write(
                "serial",
                nameof(TaktSerialJob),
                JsonSerializer.Serialize(TaskLog(), JsonOptions),
                JsonSerializer.Serialize(summaries, JsonOptions),
                failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "失败")) : string.Empty,
                !failed,
                (int)watch.ElapsedMilliseconds,
                _runtime.ConnectionString,
                _runtime.InitDb);

            result.Message += failed
                ? "（已写 OperLog、FileLog；失败详情见日志与库表）"
                : "（已写 OperLog、FileLog）";
            _ui.Post(() => _page.ShowScheduled(result));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "定时成品序号处理失败");
            _operLogService.Write(
                "serial",
                nameof(TaktSerialJob),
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
        _scheduler.RescheduleProcess(TaktHangfireScheduler.BusyRetryDelay);
        _operLogService.Write(
            "serial",
            nameof(TaktSerialJob),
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
