// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.ViewModels
// 文件名称：TaktTranslationMatrixRow.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译表按语言代码转置后的字段行。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Wpf.ViewModels;

/// <summary>
/// 翻译表按语言代码转置后的字段行。
/// </summary>
/// <remarks>
/// FieldName 为语言代码、翻译键、翻译值、模块或说明。
/// 索引器按语言代码取该字段在对应语言下的文本。
/// </remarks>
public sealed class TaktTranslationMatrixRow
{
    private readonly Dictionary<string, string> _values;

    /// <summary>
    /// 构造转置字段行。
    /// </summary>
    /// <param name="transKey">
    /// 本行所属翻译键。
    /// </param>
    /// <param name="fieldName">
    /// 字段标题。
    /// </param>
    /// <param name="values">
    /// 语言代码到字段文本。
    /// </param>
    public TaktTranslationMatrixRow(string transKey, string fieldName, IReadOnlyDictionary<string, string> values)
    {
        TransKey = transKey;
        FieldName = fieldName;
        _values = new Dictionary<string, string>(values, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 本行所属翻译键。
    /// </summary>
    public string TransKey { get; }

    /// <summary>
    /// 字段标题。
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// 按语言代码取字段文本。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 字段文本；没有则为空字符串。
    /// </returns>
    public string this[string languageCode]
        => _values.TryGetValue(languageCode, out var value) ? value : string.Empty;

    /// <summary>
    /// 读取指定语言的字段文本。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 字段文本；没有则为空字符串。
    /// </returns>
    public string GetValue(string languageCode) => this[languageCode];
}
