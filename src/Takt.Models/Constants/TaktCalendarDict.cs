// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktCalendarDict.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：历法字典。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 历法字典。
/// </summary>
/// <remarks>
/// 取值为 .NET 历法类型名，对应语言表 Calendar。
/// 历法只在该语言支持时生效，例如 JapaneseCalendar 用于 ja-JP。
/// </remarks>
public static class TaktCalendarDict
{
    /// <summary>
    /// 字典项。
    /// </summary>
    /// <remarks>
    /// Value 为库内取值，Label 为翻译键 dict.calendar.*。
    /// </remarks>
    public static readonly IReadOnlyList<(string Value, string Label)> Options =
    [
        ("GregorianCalendar", "dict.calendar.gregorian"),
        ("JapaneseCalendar", "dict.calendar.japanese"),
        ("KoreanCalendar", "dict.calendar.korean"),
        ("ThaiBuddhistCalendar", "dict.calendar.thaibuddhist"),
        ("HijriCalendar", "dict.calendar.hijri"),
        ("UmAlQuraCalendar", "dict.calendar.umalqura"),
        ("PersianCalendar", "dict.calendar.persian"),
        ("HebrewCalendar", "dict.calendar.hebrew")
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
