// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktDateFormatDict.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：日期格式字典。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 日期格式字典。
/// </summary>
/// <remarks>
/// 取值为 .NET 短日期格式，对应语言表 DateFormat。
/// </remarks>
public static class TaktDateFormatDict
{
    /// <summary>
    /// 字典项。
    /// </summary>
    /// <remarks>
    /// Value 与 Label 均为日期格式。
    /// </remarks>
    public static readonly IReadOnlyList<(string Value, string Label)> Options =
    [
        ("yyyy-MM-dd", "yyyy-MM-dd"),
        ("yyyy/MM/dd", "yyyy/MM/dd"),
        ("yyyy/M/d", "yyyy/M/d"),
        ("yyyy.MM.dd", "yyyy.MM.dd"),
        ("yyyyMMdd", "yyyyMMdd"),
        ("M/d/yyyy", "M/d/yyyy"),
        ("MM/dd/yyyy", "MM/dd/yyyy"),
        ("d/M/yyyy", "d/M/yyyy"),
        ("dd/MM/yyyy", "dd/MM/yyyy"),
        ("dd-MM-yyyy", "dd-MM-yyyy"),
        ("dd.MM.yyyy", "dd.MM.yyyy")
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
