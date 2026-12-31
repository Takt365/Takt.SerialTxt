// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktContentDialogHelper.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：ContentDialog 串行显示：同一时刻只打开一个对话框。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime.InteropServices;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Models.Helpers;
using Takt.Serial.Controls;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// ContentDialog 显示入口。
/// </summary>
/// <remarks>
/// WinUI 同一时刻只允许一个 ContentDialog。HResult 0x80000019 表示异步操作未正常启动。
/// 后续请求排队等待当前对话框关闭后再显示。
/// 统一消息框以外的对话框在显示前挂上右上角标题栏关闭，并去掉文案为关闭的底部命令按钮。
/// </remarks>
public static class TaktContentDialogHelper
{
    /// <summary>
    /// 单对话框冲突的 HRESULT。
    /// </summary>
    /// <remarks>
    /// 对应 0x80000019。消息含 Only a single ContentDialog can be open at any time。
    /// </remarks>
    private const int SingleDialogHResult = unchecked((int)0x80000019);

    /// <summary>
    /// 等待上一个对话框从可视树移除的轮询次数。
    /// </summary>
    private const int CloseWaitAttempts = 40;

    /// <summary>
    /// 每次轮询间隔毫秒。
    /// </summary>
    private const int CloseWaitDelayMs = 25;

    private static readonly SemaphoreSlim Gate = new(1, 1);

    /// <summary>
    /// 已挂钩打开后再翻译的对话框。
    /// </summary>
    private static readonly HashSet<ContentDialog> OpenedLocalized = [];

    /// <summary>
    /// 串行显示对话框。
    /// </summary>
    /// <param name="dialog">
    /// 待显示的对话框。
    /// </param>
    /// <returns>
    /// 用户选择结果。显示失败时返回 None。
    /// </returns>
    /// <remarks>
    /// 先等待当前已打开的 ContentDialog 关闭。冲突时再等一帧并重试一次。
    /// 显示前按当前语言刷新标题、按钮和正文，避免首帧仍是简体原文。
    /// </remarks>
    public static async Task<ContentDialogResult> ShowAsync(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        LocalizeBeforeShow(dialog);
        TaktButtonIcons.PrepareForShow(dialog);
        TaktContentDialogChrome.Attach(dialog);
        await Gate.WaitAsync();
        try
        {
            await WaitUntilIdleAsync(dialog.XamlRoot);
            try
            {
                LocalizeBeforeShow(dialog);
                TaktButtonIcons.PrepareForShow(dialog);
                return await dialog.ShowAsync();
            }
            catch (Exception ex) when (IsSingleDialogConflict(ex))
            {
                Log.Warning(ex, "ContentDialog 正忙，等待关闭后重试");
                await WaitUntilIdleAsync(dialog.XamlRoot);
                try
                {
                    LocalizeBeforeShow(dialog);
                    TaktButtonIcons.PrepareForShow(dialog);
                    return await dialog.ShowAsync();
                }
                catch (Exception retryEx) when (IsSingleDialogConflict(retryEx))
                {
                    Log.Warning(retryEx, "ContentDialog 重试仍失败，本次显示取消");
                    return ContentDialogResult.None;
                }
            }
        }
        finally
        {
            Gate.Release();
        }
    }

    /// <summary>
    /// 显示前把对话框标题、按钮和正文换成当前语言。
    /// </summary>
    /// <param name="dialog">
    /// 待显示对话框。
    /// </param>
    /// <remarks>
    /// 正文按逻辑树翻译。对话框尚未打开时可视树还没有子节点。
    /// </remarks>
    private static void LocalizeBeforeShow(ContentDialog dialog)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.PrimaryButtonText))
            dialog.PrimaryButtonText = TaktLocalizer.T(dialog.PrimaryButtonText);
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.SecondaryButtonText))
            dialog.SecondaryButtonText = TaktLocalizer.T(dialog.SecondaryButtonText);
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.CloseButtonText))
            dialog.CloseButtonText = TaktLocalizer.T(dialog.CloseButtonText);
        if (dialog.Title is string title)
            dialog.Title = TaktLocalizer.T(title);
        else if (dialog.Title is DependencyObject titleNode)
            TaktUiLocalizer.Apply(titleNode);
        if (dialog.Content is string body)
            dialog.Content = TaktLocalizer.T(body);
        else if (dialog.Content is DependencyObject content)
            TaktUiLocalizer.Apply(content);
        AttachOpenedLocalize(dialog);
    }

    /// <summary>
    /// 对话框打开后再按可视树翻译一次。
    /// </summary>
    /// <param name="dialog">
    /// 待显示对话框。
    /// </param>
    /// <remarks>
    /// RadioButtons 等选项在打开后才生成子控件，必须再刷一遍。
    /// </remarks>
    private static void AttachOpenedLocalize(ContentDialog dialog)
    {
        if (!OpenedLocalized.Add(dialog))
            return;

        dialog.Opened += OnDialogOpened;
        dialog.Closed += OnDialogClosed;
    }

    /// <summary>
    /// 对话框打开后翻译标题与正文。
    /// </summary>
    /// <param name="sender">
    /// 已打开对话框。
    /// </param>
    /// <param name="args">
    /// 打开参数。
    /// </param>
    private static void OnDialogOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        if (sender.Title is DependencyObject titleNode)
            TaktUiLocalizer.Apply(titleNode);
        if (sender.Content is DependencyObject content)
            TaktUiLocalizer.Apply(content);
    }

    /// <summary>
    /// 对话框关闭后去掉打开翻译挂钩。
    /// </summary>
    /// <param name="sender">
    /// 已关闭对话框。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private static void OnDialogClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
    {
        OpenedLocalized.Remove(sender);
        sender.Opened -= OnDialogOpened;
        sender.Closed -= OnDialogClosed;
    }

    /// <summary>
    /// 判断是否为单对话框冲突。
    /// </summary>
    /// <param name="ex">
    /// 显示过程抛出的异常。
    /// </param>
    /// <returns>
    /// 是单对话框冲突时为 true。
    /// </returns>
    public static bool IsSingleDialogConflict(Exception ex)
    {
        for (var current = ex; current is not null; current = current.InnerException)
        {
            if (current is COMException com && com.HResult == SingleDialogHResult)
                return true;

            var message = current.Message ?? string.Empty;
            if (message.Contains("single ContentDialog", StringComparison.OrdinalIgnoreCase)
                || message.Contains("ui.text.anasynchronousoperationdidnotstartcorrec.message", StringComparison.Ordinal))
                return true;
        }

        return false;
    }

    /// <summary>
    /// 等待当前 XamlRoot 上没有打开的 ContentDialog。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属根。为空时只让出一帧。
    /// </param>
    /// <returns>
    /// 空闲后完成的任务。
    /// </returns>
    private static async Task WaitUntilIdleAsync(XamlRoot? xamlRoot)
    {
        await YieldUiAsync(xamlRoot);
        if (xamlRoot is null)
            return;

        for (var i = 0; i < CloseWaitAttempts; i++)
        {
            if (!HasOpenContentDialog(xamlRoot))
                return;

            await Task.Delay(CloseWaitDelayMs);
        }
    }

    /// <summary>
    /// 让出当前 UI 帧，等待上一个对话框完成关闭动画。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属根。
    /// </param>
    /// <returns>
    /// 下一帧完成后的任务。
    /// </returns>
    private static Task YieldUiAsync(XamlRoot? xamlRoot)
    {
        var queue = xamlRoot?.Content is FrameworkElement element
            ? element.DispatcherQueue
            : DispatcherQueue.GetForCurrentThread();
        if (queue is null)
            return Task.CompletedTask;

        var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        if (!queue.TryEnqueue(DispatcherQueuePriority.Low, () => tcs.TrySetResult()))
            tcs.TrySetResult();
        return tcs.Task;
    }

    /// <summary>
    /// 检查 XamlRoot 上是否已有打开的 ContentDialog。
    /// </summary>
    /// <param name="xamlRoot">
    /// 对话框所属根。
    /// </param>
    /// <returns>
    /// 已有打开对话框时为 true。
    /// </returns>
    private static bool HasOpenContentDialog(XamlRoot xamlRoot)
    {
        try
        {
            foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(xamlRoot))
            {
                if (FindContentDialog(popup.Child) is not null)
                    return true;
            }
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "枚举 ContentDialog Popup 失败");
        }

        return false;
    }

    /// <summary>
    /// 在可视树中查找 ContentDialog。
    /// </summary>
    /// <param name="node">
    /// 起始节点。
    /// </param>
    /// <returns>
    /// 找到的对话框；没有则为 null。
    /// </returns>
    private static ContentDialog? FindContentDialog(DependencyObject? node)
        => TaktVisualTree.Find<ContentDialog>(node, current => current as ContentDialog);
}
