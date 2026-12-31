// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktCurrencyDict.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：货币字典。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 货币字典。
/// </summary>
/// <remarks>
/// 取值为 ISO 4217 三字母货币代码，对应语言表 CurrencyCode。
/// </remarks>
public static class TaktCurrencyDict
{
    /// <summary>
    /// 字典项。
    /// </summary>
    /// <remarks>
    /// Value 为库内取值，Label 为翻译键 dict.currency.*。
    /// </remarks>
    public static readonly IReadOnlyList<(string Value, string Label)> Options =
    [
        ("USD", "dict.currency.usd"),
        ("CNY", "dict.currency.cny"),
        ("JPY", "dict.currency.jpy"),
        ("HKD", "dict.currency.hkd"),
        ("EUR", "dict.currency.eur"),
        ("GBP", "dict.currency.gbp"),
        ("TWD", "dict.currency.twd"),
        ("MOP", "dict.currency.mop"),
        ("KRW", "dict.currency.krw"),
        ("SGD", "dict.currency.sgd"),
        ("THB", "dict.currency.thb"),
        ("MYR", "dict.currency.myr"),
        ("VND", "dict.currency.vnd"),
        ("IDR", "dict.currency.idr"),
        ("PHP", "dict.currency.php"),
        ("INR", "dict.currency.inr"),
        ("AUD", "dict.currency.aud"),
        ("CAD", "dict.currency.cad"),
        ("CHF", "dict.currency.chf")
    ];

    /// <summary>
    /// 判断取值是否在字典内。
    /// </summary>
    /// <param name="value">
    /// 待判断的取值。
    /// </param>
    /// <returns>
    /// 在字典内时为 true。
    /// </returns>
    /// <remarks>
    /// 按原样比较，区分大小写。
    /// </remarks>
    public static bool Contains(string? value)
        => Options.Any(option => string.Equals(option.Value, value, StringComparison.Ordinal));
}
