// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktResourceGuard.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：内存/堆栈耗尽预防（MemoryFailPoint + 栈预检）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime;
using System.Runtime.CompilerServices;
using Takt.Models.Common;

namespace Takt.Models.Security;

/// <summary>
/// 资源耗尽预防：大分配前预留内存、深调用前预检托管栈。
/// </summary>
/// <remarks>
/// <see cref="StackOverflowException"/> 在 .NET 上通常不可捕获；必须靠迭代算法 +
/// <see cref="EnsureExecutionStack"/> 预防。<see cref="EnsureFreeMemoryMiB"/> 在不足时
/// 抛出可处理的 <see cref="OutOfMemoryException"/>，避免硬撑到进程崩溃。
/// </remarks>
public static class TaktResourceGuard
{
    /// <summary>
    /// 预检托管执行栈；不足抛 <see cref="InsufficientExecutionStackException"/>。
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnsureExecutionStack()
        => RuntimeHelpers.EnsureSufficientExecutionStack();

    /// <summary>
    /// 按行号周期性预检栈（迭代长循环防栈耗尽）。
    /// </summary>
    /// <param name="lineNo">
    /// 当前行号（1 起）。
    /// </param>
    /// <param name="interval">
    /// 间隔；默认每 256 行。
    /// </param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void EnsureExecutionStackEvery(int lineNo, int interval = 256)
    {
        if (interval <= 0 || lineNo <= 0)
            return;
        if ((lineNo % interval) == 0)
            EnsureExecutionStack();
    }

    /// <summary>
    /// 大分配前用 <see cref="MemoryFailPoint"/> 预留内存；不足则转为 <see cref="OutOfMemoryException"/>。
    /// </summary>
    /// <param name="megabytes">
    /// 需预留的兆字节数。
    /// </param>
    /// <exception cref="OutOfMemoryException">可用内存不足。</exception>
    public static void EnsureFreeMemoryMiB(int megabytes)
    {
        if (megabytes <= 0)
            return;

        try
        {
            using (new MemoryFailPoint(megabytes))
            {
                // 仅探测；离开 using 即释放预留点
            }
        }
        catch (InsufficientMemoryException ex)
        {
            throw new OutOfMemoryException(
                TaktUiRuntime.Fill(
                    "ui.text.insufficientmemoryavailablepreflightrequ2f6e9a.message",
                    ("megabytes", megabytes.ToString())),
                ex);
        }
        catch (OutOfMemoryException)
        {
            throw;
        }
    }

    /// <summary>
    /// 按即将读入的文件字节估算预留 MiB（含解析对象开销系数），并执行内存预检。
    /// </summary>
    /// <param name="fileBytes">
    /// 文件字节数。
    /// </param>
    /// <param name="overheadFactor">
    /// 相对文件大小的倍数；默认 4。
    /// </param>
    /// <param name="baseMiB">
    /// 固定附加预留。
    /// </param>
    /// <param name="capMiB">
    /// 单次预检上限，避免 MemoryFailPoint 参数过大。
    /// </param>
    public static void EnsureFreeMemoryForFile(
        long fileBytes,
        int overheadFactor = 4,
        int baseMiB = 32,
        int capMiB = 2048)
    {
        if (fileBytes < 0)
            fileBytes = 0;

        var factor = overheadFactor < 1 ? 1 : overheadFactor;
        var estimated = (fileBytes * factor) / (1024L * 1024L) + baseMiB;
        var miB = (int)Math.Clamp(estimated, baseMiB, capMiB);
        EnsureFreeMemoryMiB(miB);
    }

    /// <summary>
    /// 按行数估算导出/序列化预留，并执行内存预检。
    /// </summary>
    /// <param name="rowCount">
    /// 行数。
    /// </param>
    /// <param name="bytesPerRow">
    /// 粗估每行字节。
    /// </param>
    /// <param name="baseMiB">
    /// 固定附加预留。
    /// </param>
    /// <param name="capMiB">
    /// 上限。
    /// </param>
    public static void EnsureFreeMemoryForRows(
        int rowCount,
        int bytesPerRow = 512,
        int baseMiB = 32,
        int capMiB = 2048)
    {
        if (rowCount <= 0)
            return;

        var perRow = bytesPerRow < 64 ? 64 : bytesPerRow;
        var estimated = (rowCount * (long)perRow) / (1024L * 1024L) + baseMiB;
        var miB = (int)Math.Clamp(estimated, baseMiB, capMiB);
        EnsureFreeMemoryMiB(miB);
    }
}
