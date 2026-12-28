// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Helpers
// 文件名称：TaktDateHelper.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：日期时间格式化的纯技术静态工具。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;

namespace Takt.Models.Helpers;

/// <summary>
/// 日期时间格式化工具。
/// </summary>
/// <remarks>
/// 只做日期、时间和时刻的文本格式化，不保存状态，不包含业务规则。
/// </remarks>
public static class TaktDateHelper
{
    /// <summary>
    /// 年份格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyy。
    /// </remarks>
    public const string YearPattern = "yyyy";

    /// <summary>
    /// 日期时间格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyy-MM-dd HH:mm:ss。
    /// </remarks>
    public const string DateTimePattern = "yyyy-MM-dd HH:mm:ss";

    /// <summary>
    /// 精确到分钟的日期时间格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyy-MM-dd HH:mm。
    /// </remarks>
    public const string DateMinutePattern = "yyyy-MM-dd HH:mm";

    /// <summary>
    /// 日期格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyy-MM-dd。
    /// </remarks>
    public const string DatePattern = "yyyy-MM-dd";

    /// <summary>
    /// 年月格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyy-MM。
    /// </remarks>
    public const string MonthPattern = "yyyy-MM";

    /// <summary>
    /// 紧凑时间戳格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyyMMddHHmmss。
    /// </remarks>
    public const string StampPattern = "yyyyMMddHHmmss";

    /// <summary>
    /// 精确到分钟的紧凑时间戳格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyyMMddHHmm。
    /// </remarks>
    public const string StampMinutePattern = "yyyyMMddHHmm";

    /// <summary>
    /// 日期与时间以下划线分隔的时间戳格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyyMMdd_HHmmss。
    /// </remarks>
    public const string StampSeparatedPattern = "yyyyMMdd_HHmmss";

    /// <summary>
    /// 紧凑日期格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyyMMdd。
    /// </remarks>
    public const string CompactDatePattern = "yyyyMMdd";

    /// <summary>
    /// 紧凑年月格式。
    /// </summary>
    /// <remarks>
    /// 格式：yyyyMM。
    /// </remarks>
    public const string CompactMonthPattern = "yyyyMM";

    /// <summary>
    /// 时钟格式。
    /// </summary>
    /// <remarks>
    /// 格式：hh\:mm\:ss。
    /// </remarks>
    public const string ClockPattern = @"hh\:mm\:ss";

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateTime(DateTime value, IFormatProvider? provider = null)
        => value.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateTime(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateTime(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateTime(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateTime(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateTime(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(DateTimePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateMinute(DateTime value, IFormatProvider? provider = null)
        => value.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateMinute(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateMinute(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateMinute(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDateMinute(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的日期时间。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDateMinute(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(DateMinutePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDate(DateTime value, IFormatProvider? provider = null)
        => value.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDate(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDate(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDate(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatDate(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为日期。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatDate(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(DatePattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatMonth(DateTime value, IFormatProvider? provider = null)
        => value.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatMonth(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatMonth(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatMonth(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatMonth(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为年月。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatMonth(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(MonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStamp(DateTime value, IFormatProvider? provider = null)
        => value.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStamp(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStamp(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStamp(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStamp(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStamp(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(StampPattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampMinute(DateTime value, IFormatProvider? provider = null)
        => value.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampMinute(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampMinute(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampMinute(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampMinute(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为精确到分钟的紧凑时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampMinute(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(StampMinutePattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampSeparated(DateTime value, IFormatProvider? provider = null)
        => value.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampSeparated(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampSeparated(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampSeparated(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatStampSeparated(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为以下划线分隔的时间戳。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatStampSeparated(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(StampSeparatedPattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactDate(DateTime value, IFormatProvider? provider = null)
        => value.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactDate(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactDate(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactDate(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactDate(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑日期。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactDate(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(CompactDatePattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactMonth(DateTime value, IFormatProvider? provider = null)
        => value.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 可空日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactMonth(DateTime? value, IFormatProvider? provider = null)
        => value?.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 带偏移的日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactMonth(DateTimeOffset value, IFormatProvider? provider = null)
        => value.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 可空的带偏移日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactMonth(DateTimeOffset? value, IFormatProvider? provider = null)
        => value?.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。
    /// </returns>
    public static string FormatCompactMonth(DateOnly value, IFormatProvider? provider = null)
        => value.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为紧凑年月。
    /// </summary>
    /// <param name="value">
    /// 可空日期。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 格式化后的文本。空值为 null。
    /// </returns>
    public static string? FormatCompactMonth(DateOnly? value, IFormatProvider? provider = null)
        => value?.ToString(CompactMonthPattern, provider);

    /// <summary>
    /// 格式化为时钟文本。
    /// </summary>
    /// <param name="value">
    /// 时间间隔。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 时分秒文本。
    /// </returns>
    public static string FormatClock(TimeSpan value, IFormatProvider? provider = null)
        => value.ToString(ClockPattern, provider);

    /// <summary>
    /// 格式化为时钟文本。
    /// </summary>
    /// <param name="value">
    /// 可空时间间隔。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 时分秒文本。空值为 null。
    /// </returns>
    public static string? FormatClock(TimeSpan? value, IFormatProvider? provider = null)
        => value?.ToString(ClockPattern, provider);

    /// <summary>
    /// 格式化为时钟文本。
    /// </summary>
    /// <param name="value">
    /// 时刻。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 时分秒文本。
    /// </returns>
    public static string FormatClock(TimeOnly value, IFormatProvider? provider = null)
        => value.ToString(ClockPattern, provider);

    /// <summary>
    /// 格式化为时钟文本。
    /// </summary>
    /// <param name="value">
    /// 可空时刻。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 时分秒文本。空值为 null。
    /// </returns>
    public static string? FormatClock(TimeOnly? value, IFormatProvider? provider = null)
        => value?.ToString(ClockPattern, provider);

    /// <summary>
    /// 格式化为年份。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 四位年份。
    /// </returns>
    public static string FormatYear(DateTime value, IFormatProvider? provider = null)
        => value.ToString(YearPattern, provider);

    /// <summary>
    /// 按指定格式解析日期时间。
    /// </summary>
    /// <param name="text">
    /// 日期文本。
    /// </param>
    /// <param name="pattern">
    /// 日期格式。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <param name="value">
    /// 解析结果。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    public static bool TryParse(string? text, string pattern, IFormatProvider? provider, out DateTime value)
        => DateTime.TryParseExact(text, pattern, provider, DateTimeStyles.None, out value);

    /// <summary>
    /// 按指定格式解析日期时间。
    /// </summary>
    /// <param name="text">
    /// 日期文本。
    /// </param>
    /// <param name="pattern">
    /// 日期格式。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <returns>
    /// 解析结果。
    /// </returns>
    public static DateTime Parse(string text, string pattern, IFormatProvider? provider = null)
        => DateTime.ParseExact(text, pattern, provider);

    /// <summary>
    /// 按指定格式和样式解析日期时间。
    /// </summary>
    /// <param name="text">
    /// 日期文本。
    /// </param>
    /// <param name="pattern">
    /// 日期格式。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <param name="styles">
    /// 解析样式。
    /// </param>
    /// <param name="value">
    /// 解析结果。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    public static bool TryParse(string? text, string pattern, IFormatProvider? provider, DateTimeStyles styles, out DateTime value)
        => DateTime.TryParseExact(text, pattern, provider, styles, out value);

    /// <summary>
    /// 按时钟格式解析时间间隔。
    /// </summary>
    /// <param name="text">
    /// 时钟文本。
    /// </param>
    /// <param name="value">
    /// 解析结果。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    public static bool TryParseClock(string? text, out TimeSpan value)
        => TimeSpan.TryParseExact(text, ClockPattern, null, out value);

    /// <summary>
    /// 按指定格式和样式解析日期时间片段。
    /// </summary>
    /// <param name="text">
    /// 日期文本片段。
    /// </param>
    /// <param name="pattern">
    /// 日期格式。
    /// </param>
    /// <param name="provider">
    /// 格式提供程序。为空时使用当前区域。
    /// </param>
    /// <param name="styles">
    /// 解析样式。
    /// </param>
    /// <param name="value">
    /// 解析结果。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    public static bool TryParse(ReadOnlySpan<char> text, ReadOnlySpan<char> pattern, IFormatProvider? provider, DateTimeStyles styles, out DateTime value)
        => DateTime.TryParseExact(text, pattern, provider, styles, out value);

}
