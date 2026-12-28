// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktTranslationLanguageRow.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译表未转置时的语言行，按翻译键取翻译值。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 翻译表语言行。
/// </summary>
/// <remarks>
/// 一行对应语言代码表中的一条语言。索引器按翻译键取当前页翻译值。
/// </remarks>
public sealed class TaktTranslationLanguageRow
{
    private readonly Dictionary<string, string> _values;

    /// <summary>
    /// 构造语言行。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码，例如 zh-CN。
    /// </param>
    /// <param name="values">
    /// 翻译键到翻译值。
    /// </param>
    public TaktTranslationLanguageRow(string languageCode, IReadOnlyDictionary<string, string> values)
    {
        LanguageCode = languageCode;
        _values = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 语言代码。
    /// </summary>
    public string LanguageCode { get; }

    /// <summary>
    /// 按翻译键取翻译值。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 翻译值；没有则为空字符串。
    /// </returns>
    public string this[string transKey]
        => _values.TryGetValue(transKey, out var value) ? value : string.Empty;

    /// <summary>
    /// 读取指定翻译键的翻译值。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 翻译值；没有则为空字符串。
    /// </returns>
    public string GetValue(string transKey) => this[transKey];
}
