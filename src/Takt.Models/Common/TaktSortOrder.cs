// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktSortOrder.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：保存时自动计算排序号。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================


namespace Takt.Models.Common;

/// <summary>
/// 排序号通用处理。
/// </summary>
/// <remarks>
/// 取当前表全部行的最大排序号加 1，已删除行也计入。
/// 录入正数排序号时采用录入值；未录入时，编辑保持已有正数排序号，新增取下一号。
/// 实体需有 SortOrder。
/// </remarks>
public static class TaktSortOrder
{
    /// <summary>
    /// 取下一排序号。
    /// </summary>
    /// <param name="currentMax">
    /// 当前表的最大排序号。没有数据时为 0。
    /// </param>
    /// <returns>
    /// 当前最大排序号加 1。最大排序号小于 0 时返回 1。
    /// </returns>
    public static int Next(int currentMax)
        => currentMax < 0 ? 1 : currentMax + 1;

    /// <summary>
    /// 保留已有正数排序号，否则改用下一号。
    /// </summary>
    /// <param name="sortOrder">
    /// 当前排序号。
    /// </param>
    /// <param name="currentMax">
    /// 当前表的最大排序号。
    /// </param>
    /// <returns>
    /// 大于 0 时返回原排序号，否则返回下一排序号。
    /// </returns>
    public static int KeepOrNext(int sortOrder, int currentMax)
        => sortOrder > 0 ? sortOrder : Next(currentMax);

    /// <summary>
    /// 排序号录入格式。
    /// </summary>
    /// <remarks>
    /// 0 到 999999999 的整数。0 表示自动编号。
    /// </remarks>
    public const string Pattern = @"^[0-9]{1,9}$";

    /// <summary>
    /// 解析录入的排序号。
    /// </summary>
    /// <param name="text">
    /// 录入文本。
    /// </param>
    /// <returns>
    /// 排序号；留空时为 0。
    /// </returns>
    /// <remarks>
    /// 不是非负整数时抛出 InvalidOperationException。
    /// </remarks>
    public static int Parse(string? text)
    {
        var value = (text ?? string.Empty).Trim();
        if (value.Length == 0)
            return 0;
        if (int.TryParse(value, out var sortOrder) && sortOrder >= 0)
            return sortOrder;
        throw new InvalidOperationException("ui.text.sortorder.invalid");
    }
}
