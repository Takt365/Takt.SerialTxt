// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktPagedResult.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：分页查询结果。不是实体传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 分页查询结果。
/// </summary>
/// <typeparam name="T">
/// 当前页行类型。
/// </typeparam>
/// <remarks>
/// PageIndex 从 1 起。
/// PageSize 为每页行数。
/// TotalCount 为过滤后的全量条数。
/// </remarks>
public sealed class TaktPagedResult<T>
{
    /// <summary>
    /// 当前页行。
    /// </summary>
    public IReadOnlyList<T> Items { get; set; } = [];

    /// <summary>
    /// 页码。
    /// </summary>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页行数。
    /// </summary>
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// 过滤后的全量条数。
    /// </summary>
    public int TotalCount { get; set; } = 0;

    /// <summary>
    /// 总页数。
    /// </summary>
    /// <remarks>
    /// TotalCount 为 0 时返回 1。
    /// </remarks>
    public int PageCount
    {
        get
        {
            var size = PageSize <= 0 ? 50 : PageSize;
            if (TotalCount <= 0)
                return 1;
            return (int)Math.Ceiling(TotalCount / (double)size);
        }
    }
}
