// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktTranslationKeyRow.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按翻译键汇总全部语言翻译值的表格行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.ViewModels;

/// <summary>
/// 翻译键汇总行。
/// </summary>
/// <remarks>
/// 一行对应一个 TransKey。索引器按语言代码取翻译值。
/// </remarks>
public sealed class TaktTranslationKeyRow
{
    private readonly Dictionary<string, string> _values;

    /// <summary>
    /// 构造翻译键汇总行。
    /// </summary>
    /// <param name="id">
    /// 主键 Id。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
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
    /// <param name="values">
    /// 语言代码到翻译值。
    /// </param>
    public TaktTranslationKeyRow(
        long id,
        string transKey,
        string module,
        string? description,
        int sortOrder,
        IReadOnlyDictionary<string, string> values)
    {
        Id = id;
        TransKey = transKey;
        Module = module;
        Description = description;
        SortOrder = sortOrder;
        _values = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; }

    /// <summary>
    /// 翻译键。
    /// </summary>
    public string TransKey { get; }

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

    /// <summary>
    /// 按语言代码取翻译值。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 翻译值；没有则为空字符串。
    /// </returns>
    public string this[string cultureCode]
        => _values.TryGetValue(cultureCode, out var value) ? value : string.Empty;

    /// <summary>
    /// 读取指定语言的翻译值。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 翻译值；没有则为空字符串。
    /// </returns>
    public string GetValue(string cultureCode) => this[cultureCode];
}
