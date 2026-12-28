// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Services
// 文件名称：TaktMemoryGuard.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：UI 层内存/堆栈识别、预防入口与压力回收。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime;
using Serilog;
using Takt.Models.Security;

namespace Takt.Wpf.Services;

/// <summary>
/// UI 侧资源防护：转发 <see cref="TaktResourceGuard"/> 预防，并提供耗尽识别与回收。
/// </summary>
public static class TaktMemoryGuard
{
    /// <summary>
    /// 面向用户的内存不足说明。
    /// </summary>
    public const string UserMessage =
        "ui.text.insufficientmemoryoperationabortedpleaseb663a5.message";

    /// <summary>
    /// 面向用户的堆栈耗尽说明。
    /// </summary>
    public const string StackUserMessage =
        "ui.text.thecallstackwasexhaustedandtheoperationwf1e630.message";

    /// <summary>
    /// 判断异常链是否为内存耗尽。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 是则 true。
    /// </returns>
    public static bool IsMemoryExhausted(Exception ex)
    {
        for (Exception? e = ex; e is not null; e = e.InnerException)
        {
            if (e is OutOfMemoryException)
                return true;
        }

        return false;
    }

    /// <summary>
    /// 判断异常链是否为堆栈耗尽。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 是则 true。
    /// </returns>
    public static bool IsStackExhausted(Exception ex)
    {
        for (Exception? e = ex; e is not null; e = e.InnerException)
        {
            if (e is StackOverflowException or InsufficientExecutionStackException)
                return true;
        }

        return false;
    }

    /// <summary>
    /// 内存或堆栈耗尽。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 是则 true。
    /// </returns>
    public static bool IsResourceExhausted(Exception ex)
        => IsMemoryExhausted(ex) || IsStackExhausted(ex);

    /// <summary>
    /// 面向用户的资源耗尽说明。
    /// </summary>
    /// <param name="ex">
    /// 异常。
    /// </param>
    /// <returns>
    /// 用户可读文案。
    /// </returns>
    public static string UserMessageFor(Exception ex)
        => IsStackExhausted(ex) ? StackUserMessage : UserMessage;

    /// <summary>
    /// 大操作前预检托管栈。
    /// </summary>
    public static void EnsureExecutionStack()
        => TaktResourceGuard.EnsureExecutionStack();

    /// <summary>
    /// 大操作前按行数预留内存（导出等）。
    /// </summary>
    /// <param name="rowCount">
    /// 行数。
    /// </param>
    /// <param name="bytesPerRow">
    /// 粗估每行字节。
    /// </param>
    public static void EnsureFreeMemoryForRows(int rowCount, int bytesPerRow = 512)
        => TaktResourceGuard.EnsureFreeMemoryForRows(rowCount, bytesPerRow);

    /// <summary>
    /// 释放托管压力（先清空调用方大对象后再调用）。
    /// </summary>
    public static void ReleasePressure()
    {
        try
        {
            GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce;
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
            GC.WaitForPendingFinalizers();
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "TaktMemoryGuard.ReleasePressure 回收失败");
        }
    }
}
