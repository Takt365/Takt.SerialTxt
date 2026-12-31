// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktRunLogBuffer.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：执行日志入库前的内存缓冲。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities.Auth;

namespace Takt.Models.Common;

/// <summary>
/// 执行日志入库缓冲。
/// </summary>
/// <remarks>
/// 数据库就绪前产生的日志先暂存在这里，就绪后批量写入 Takt_Wpf_SerialTxt_RunLog。
/// </remarks>
public static class TaktRunLogBuffer
{
    /// <summary>
    /// 缓冲上限。
    /// </summary>
    /// <remarks>
    /// 超过 5000 条时丢弃最早的一条。
    /// </remarks>
    private const int Capacity = 5000;

    private static readonly Queue<TaktSerialTxtRunLog> Pending = new();

    /// <summary>
    /// 加入一条待入库日志。
    /// </summary>
    /// <param name="entry">
    /// 执行日志。
    /// </param>
    public static void Enqueue(TaktSerialTxtRunLog entry)
    {
        lock (Pending)
        {
            if (Pending.Count >= Capacity)
                Pending.Dequeue();
            Pending.Enqueue(entry);
        }
    }

    /// <summary>
    /// 取出一批待入库日志。
    /// </summary>
    /// <param name="max">
    /// 单批最大条数。
    /// </param>
    /// <returns>
    /// 待入库日志。
    /// </returns>
    public static List<TaktSerialTxtRunLog> Dequeue(int max)
    {
        var batch = new List<TaktSerialTxtRunLog>();
        lock (Pending)
        {
            while (batch.Count < max && Pending.Count > 0)
                batch.Add(Pending.Dequeue());
        }

        return batch;
    }

    /// <summary>
    /// 清空缓冲。
    /// </summary>
    public static void Clear()
    {
        lock (Pending)
            Pending.Clear();
    }
}
