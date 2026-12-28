// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Scheduling
// 文件名称：TaktBackupCompressJob.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Hangfire 备份压缩入口。每月 1 日 00:00:00 执行，压缩早于当月的散备份。 与处理任务互斥：遇忙则延后重试，不丢弃本月压缩。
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
/// Hangfire 备份压缩入口。每月 1 日 00:00:00 执行，压缩早于当月的散备份。
/// 与处理任务互斥：遇忙则延后重试，不丢弃本月压缩。
/// </summary>
public sealed class TaktBackupCompressJob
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

    public TaktBackupCompressJob(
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
            trigger = "hangfire-compress",
            cron = TaktHangfireScheduler.CompressCron,
            times = TaktHangfireScheduler.CompressDisplayText
        };
    /// <summary>
    /// 执行处理。
    /// </summary>

    public void Run()
    {
        if (_serialService.IsRunning)
        {
            DeferBusy("ui.text.thefinishedproductserialnumberprocessingbdf50c.message"
                + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment");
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
                DeferBusy(result.Message.TrimEnd('。') + "ui.text.postpone.fragment"
                    + (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes + "ui.text.minutestotryagain.fragment",
                    (int)watch.ElapsedMilliseconds);
                return;
            }

            _operLogService.Write("compress", nameof(TaktBackupCompressJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), JsonConvert.SerializeObject(result.ZipFiles, JsonOptions), string.Empty, true, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb);

            _ui.Post(() => _page.ShowScheduledCompress(result.Message + "ui.text.operloghasbeenwritten.message"));
        }
        catch (Exception ex)
        {
            Log.Error(ex, "定时备份压缩失败");
            _operLogService.Write("compress", nameof(TaktBackupCompressJob), JsonConvert.SerializeObject(TaskLog(), JsonOptions), string.Empty, ex.ToString(), false, (int)watch.ElapsedMilliseconds, true, _runtime.InitDb, ex);
            _ui.Post(() => _page.ShowScheduledSkip(TaktSecretSanitizer.Mask(ex.Message) + "ui.text.operloghasbeenwrittencompleteexceptionscbfec7b.message"));
        }
    }

    private void DeferBusy(string message, int elapsedMs = 0)
    {
        Log.Warning(message);
        _scheduler.RescheduleCompress(TaktHangfireScheduler.BusyRetryDelay);
        _operLogService.Write("compress", nameof(TaktBackupCompressJob), JsonConvert.SerializeObject(new { task = TaskLog(), outcome = "busy-defer", retryMinutes = (int)TaktHangfireScheduler.BusyRetryDelay.TotalMinutes }, JsonOptions), string.Empty, message, false, elapsedMs, true, _runtime.InitDb);
        _ui.Post(() => _page.ShowScheduledSkip(message + "ui.text.operloghasbeenwritten.message"));
    }
}
