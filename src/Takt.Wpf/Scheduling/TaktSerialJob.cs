// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Scheduling
// 文件名称：TaktSerialJob.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Hangfire 定时入口。每天 12:00 与 22:00 执行，时段按当时时刻选择上午或下午窗口。 与压缩任务互斥：遇忙则延后重试。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using Newtonsoft.Json;
using Serilog;
using Takt.Models.Options;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Wpf.Services;
using Takt.Wpf.ViewModels;

namespace Takt.Wpf.Scheduling;

/// <summary>
/// Hangfire 定时入口。每天 12:00 与 22:00 执行，时段按当时时刻选择上午或下午窗口。
/// 与压缩任务互斥：遇忙则延后重试。
/// </summary>
public sealed class TaktSerialJob
{
    private static readonly JsonSerializerSettings JsonOptions = new()
    {
        StringEscapeHandling = StringEscapeHandling.Default
    };

    private readonly ITaktSerialService _serialService;
    private readonly TaktSerialViewModel _page;
    private readonly ITaktSerialTxtOperLogService _operLogService;
    private readonly TaktUiDispatch _ui;
    private readonly TaktRuntimeSettings _runtime;
    private readonly TaktHangfireScheduler _scheduler;

    public TaktSerialJob(
        ITaktSerialService serialService,
        TaktSerialViewModel page,
        ITaktSerialTxtOperLogService operLogService,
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
    /// <summary>
    /// 执行处理。
    /// </summary>

    public void Run()
    {
        if (_serialService.IsRunning)
        {
            DeferBusy("ui.text.finishedproductserialnumberprocessingorc2cd167.message"
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment");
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
                DeferBusy(result.Message.TrimEnd('。') + "ui.text.postpone.fragment"
                    + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            var failed = result.Files.Any(x => x.Status == "ui.text.failed.error");
            var summaries = result.Files.Select(x => x.Summary).ToArray();
            _operLogService.Write("serial", nameof(TaktSerialJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), JsonConvert.SerializeObject(summaries, JsonOptions), failed ? string.Join(Environment.NewLine, summaries.Where((_, i) => result.Files[i].Status == "ui.text.failed.error")) : string.Empty, !failed, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);

            result.Message += failed
                ? "ui.text.operlogandfileloghavebeenwrittenseetheloe9b07a.error"
                : "ui.text.operlogandfileloghavebeenwritten.message";
            _ui.Post(() => _page.ShowScheduled(result));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "定时成品序号处理失败");
            _operLogService.Write("serial", nameof(TaktSerialJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), string.Empty, ex.ToString(), false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
            _ui.Post(() => _page.ShowScheduledSkip(TaktSecretSanitizer.Mask(ex.Message) + "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message"));
        }
    }

    private void DeferBusy(string message, int elapsedMs = 0)
    {
        Log.Warning(message);
        _scheduler.RescheduleProcess(TaktHangfireScheduler.BusyRetryDelay);
        _operLogService.Write("serial", nameof(TaktSerialJob), JsonConvert.SerializeObject(new { task = TaskLog(), outcome = "busy-defer", retryMinutes = (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes }, JsonOptions), string.Empty, message, false, elapsedMs, true, _runtime.InitDb);
        _ui.Post(() => _page.ShowScheduledSkip(message + "ui.text.operloghasbeenwritten.message"));
    }
}
