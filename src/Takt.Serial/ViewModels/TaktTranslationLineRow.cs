// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktTranslationLineRow.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译普通表的一行，对应一条语言代码加翻译键。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.ViewModels;

/// <summary>
/// 翻译普通表行。
/// </summary>
/// <remarks>
/// 一行对应语言代码和翻译键的一条翻译记录。
/// </remarks>
public sealed class TaktTranslationLineRow
{
    /// <summary>
    /// 构造普通表行。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    public TaktTranslationLineRow(
        long id,
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string? description,
        int sortOrder)
    {
        Id = id;
        CultureCode = cultureCode;
        TransKey = transKey;
        TransValue = transValue;
        Module = module;
        Description = description;
        SortOrder = sortOrder;
    }

    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 语言代码。
    /// </summary>
    public string CultureCode { get; }

    /// <summary>
    /// 翻译键。
    /// </summary>
    public string TransKey { get; }

    /// <summary>
    /// 翻译值。
    /// </summary>
    public string TransValue { get; }

    /// <summary>
    /// 模块。
    /// </summary>
    public string Module { get; }

    /// <summary>
    /// 说明。
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; }
}
