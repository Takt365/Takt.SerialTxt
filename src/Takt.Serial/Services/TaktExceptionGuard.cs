// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktExceptionGuard.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：捕获界面、任务与进程未处理异常，写入日志并更新状态栏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Serial.Services;

namespace Takt.Serial.Services;

/// <summary>
/// 统一捕获异常。调用方不得把异常再抛成未捕获。
/// </summary>
/// <remarks>
/// 界面 Application.UnhandledException 标记 Handled=true，进程继续运行。
/// AppDomain.UnhandledException 无法阻止进程退出，只写日志。
/// TaskScheduler.UnobservedTaskException 调用 SetObserved。
/// 状态栏短文案不超过 40 字。
/// </remarks>
public static class TaktExceptionGuard
{
    /// <summary>
    /// 状态栏写入。
    /// </summary>
    private static Action<string, string?>? _setStatus;

    /// <summary>
    /// 进程与任务处理器已注册。
    /// </summary>
    private static bool _domainRegistered;

    /// <summary>
    /// 绑定状态栏服务。
    /// </summary>
    /// <param name="status">
    /// 状态栏服务。null 时只写日志。
    /// </param>
    public static void BindStatus(ITaktAppStatusService? status)
        => _setStatus = status is null ? null : status.Set;

    /// <summary>
    /// 注册 AppDomain 与未观察任务异常。
    /// </summary>
    public static void RegisterDomainHandlers()
    {
        if (_domainRegistered)
            return;

        _domainRegistered = true;
        AppDomain.CurrentDomain.UnhandledException += OnDomainUnhandledException;
        TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
    }

    /// <summary>
    /// 处理 WinUI 未捕获异常，并标记已处理。
    /// </summary>
    /// <param name="e">
    /// 异常参数。
    /// </param>
    public static void HandleUi(Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        Catch(e.Exception, "ui.text.interfacenotcaptured.message");
        e.Handled = true;
    }

    /// <summary>
    /// 记录异常并更新状态栏。资源耗尽时回收内存。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <param name="source">
    /// 捕获位置。
    /// </param>
    public static void Catch(Exception ex, string source)
    {
        try
        {
            Serilog.Log.Error(ex, "异常已捕获 Source={Source}", source);
            if (TaktMemoryGuard.IsResourceExhausted(ex))
            {
                TaktMemoryGuard.ReleasePressure();
                var exhausted = TaktMemoryGuard.IsStackExhausted(ex) ? "ui.text.stackexhausted.message" : "ui.text.outofmemory.message";
                _setStatus?.Invoke(exhausted, TaktMemoryGuard.UserMessageFor(ex));
                return;
            }

            var detail = TaktStringHelper.IsNullOrWhiteSpace(ex.Message) ? source : ex.Message;
            _setStatus?.Invoke(ShortStatus("ui.text.operationfailed.error"), detail);
        }
        catch (Exception inner)
        {
            try
            {
                Serilog.Log.Warning(inner, "捕获异常时二次失败 Source={Source}", source);
            }
            catch
            {
                // 日志也失败时保持进程继续。
            }
        }
    }

    /// <summary>
    /// 执行同步操作并捕获异常。
    /// </summary>
    /// <param name="action">
    /// 操作。
    /// </param>
    /// <param name="source">
    /// 捕获位置。
    /// </param>
    public static void Run(Action action, string source)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            Catch(ex, source);
        }
    }

    /// <summary>
    /// 执行异步操作并捕获异常。
    /// </summary>
    /// <param name="action">
    /// 异步操作。
    /// </param>
    /// <param name="source">
    /// 捕获位置。
    /// </param>
    /// <returns>
    /// 操作完成的任务。
    /// </returns>
    public static async Task RunAsync(Func<Task> action, string source)
    {
        try
        {
            await action().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Catch(ex, source);
        }
    }

    /// <summary>
    /// 进程级未处理异常。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 异常参数。
    /// </param>
    private static void OnDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            Catch(ex, "AppDomain");
        else
            Serilog.Log.Error("进程未处理异常 IsTerminating={IsTerminating} Object={Object}", e.IsTerminating, e.ExceptionObject);
    }

    /// <summary>
    /// 未观察任务异常。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 任务异常。
    /// </param>
    private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
    {
        Catch(e.Exception, "UnobservedTask");
        e.SetObserved();
    }

    /// <summary>
    /// 状态栏短文案截到 40 字。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 不超过 40 字的文案。
    /// </returns>
    private static string ShortStatus(string text)
        => text.Length <= 40 ? text : text[..40];
}
