// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktSelectedRows.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：从表格已选行快照取出指定类型的行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.Controls;

/// <summary>
/// 已选行读取。
/// </summary>
/// <remarks>
/// 多选删除按表格回写的已选行快照执行。
/// </remarks>
internal static class TaktSelectedRows
{
    /// <summary>
    /// 取出指定类型的已选行。
    /// </summary>
    /// <typeparam name="T">
    /// 行类型。
    /// </typeparam>
    /// <param name="items">
    /// 已选行快照。
    /// </param>
    /// <returns>
    /// 该类型的已选行，保持原顺序。
    /// </returns>
    public static List<T> OfType<T>(IReadOnlyList<object>? items)
        where T : class
    {
        var rows = new List<T>();
        if (items is null)
            return rows;

        foreach (var item in items)
        {
            if (item is T row)
                rows.Add(row);
        }

        return rows;
    }
}