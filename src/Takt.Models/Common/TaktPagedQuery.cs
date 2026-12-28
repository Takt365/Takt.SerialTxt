// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktPagedQuery.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：分页查询参数。不是实体传输对象。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 分页查询参数。
/// </summary>
/// <remarks>
/// PageIndex 从 1 起。
/// PageSize 为每页行数，缺省 50。小于等于 0 时返回全部匹配行。
/// Keyword 为普通查询条件，为空则不过滤。
/// </remarks>
public class TaktPagedQuery
{
    /// <summary>
    /// 页码。
    /// </summary>
    /// <remarks>
    /// 从 1 起。
    /// </remarks>
    public int PageIndex { get; set; } = 1;

    /// <summary>
    /// 每页行数。
    /// </summary>
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// 关键字。
    /// </summary>
    /// <remarks>
    /// 普通查询条件。为空则不过滤。
    /// </remarks>
    public string Keyword { get; set; } = string.Empty;
}
