// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktCultureFormat.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：按 Culture 的日期格式、货币与历法生成并套用区域格式。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// Culture 区域格式。
/// </summary>
/// <remarks>
/// DateFormat 对应 DateTimeFormat.ShortDatePattern。
/// CurrencyCode 为 ISO 4217 三字母货币代码。
/// Calendar 为历法类型名，如 GregorianCalendar、JapaneseCalendar。
/// </remarks>
public static class TaktCultureFormat
{
    /// <summary>
    /// 按 Culture 代码与自定义格式生成可写的 CultureInfo。
    /// </summary>
    /// <param name="cultureCode">
    /// Culture 代码，如 en-US、ja-JP、zh-CN、zh-HK。
    /// </param>
    /// <param name="dateFormat">
    /// 日期格式。空值时使用该 Culture 的短日期格式。
    /// </param>
    /// <param name="currencyCode">
    /// 货币代码。空值时使用该 Culture 的货币。
    /// </param>
    /// <param name="calendar">
    /// 历法名称。空值时使用该 Culture 的默认历法。
    /// </param>
    /// <returns>
    /// 已套用日期格式、货币与历法的 CultureInfo。
    /// </returns>
    public static CultureInfo Create(string cultureCode, string? dateFormat, string? currencyCode, string? calendar)
    {
        var culture = (CultureInfo)CultureInfo.GetCultureInfo(cultureCode).Clone();
        ApplyDateFormat(culture, dateFormat);
        ApplyCalendar(culture, calendar);
        ApplyCurrency(culture, currencyCode);
        return culture;
    }

    /// <summary>
    /// 把 Culture 的日期格式、货币与历法套用到当前线程与默认线程。
    /// </summary>
    /// <param name="cultureCode">
    /// Culture 代码。
    /// </param>
    /// <param name="dateFormat">
    /// 日期格式。空值时使用该 Culture 的短日期格式。
    /// </param>
    /// <param name="currencyCode">
    /// 货币代码。空值时使用该 Culture 的货币。
    /// </param>
    /// <param name="calendar">
    /// 历法名称。空值时使用该 Culture 的默认历法。
    /// </param>
    public static void Apply(string cultureCode, string? dateFormat, string? currencyCode, string? calendar)
    {
        var culture = Create(cultureCode, dateFormat, currencyCode, calendar);
        CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.DefaultThreadCurrentUICulture = culture;
        CultureInfo.CurrentCulture = culture;
        CultureInfo.CurrentUICulture = culture;
    }

    /// <summary>
    /// 当前 Culture 的短日期格式。
    /// </summary>
    public static string DateFormat
        => CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern;

    /// <summary>
    /// 当前 Culture 对应的 WinUI CalendarDatePicker.DateFormat。
    /// </summary>
    public static string WinUiDateFormat
        => ToWinUiDateFormat(DateFormat);

    /// <summary>
    /// 当前 Culture 是否使用 12 小时制。
    /// </summary>
    public static bool IsTwelveHourClock
        => CultureInfo.CurrentCulture.DateTimeFormat.ShortTimePattern.Contains("tt", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 把 .NET 日期格式转成 WinUI CalendarDatePicker.DateFormat。
    /// </summary>
    /// <param name="dateFormat">
    /// .NET 日期格式。
    /// </param>
    /// <returns>
    /// WinUI 日期格式。
    /// </returns>
    public static string ToWinUiDateFormat(string? dateFormat)
    {
        var pattern = TaktStringHelper.IsNullOrWhiteSpace(dateFormat)
            ? CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern
            : dateFormat.Trim();
        var result = new System.Text.StringBuilder(pattern.Length * 2);
        for (var i = 0; i < pattern.Length;)
        {
            var ch = pattern[i];
            if (ch is '\'' or '"')
            {
                var quote = ch;
                i++;
                while (i < pattern.Length && pattern[i] != quote)
                {
                    result.Append(pattern[i]);
                    i++;
                }

                if (i < pattern.Length)
                    i++;
                continue;
            }

            if (ch is 'y' or 'M' or 'd')
            {
                var start = i;
                while (i < pattern.Length && pattern[i] == ch)
                    i++;
                var count = i - start;
                result.Append(ch switch
                {
                    'y' => count <= 2 ? "{year.abbreviated}" : "{year.full}",
                    'M' => count switch
                    {
                        1 => "{month.integer}",
                        2 => "{month.integer(2)}",
                        3 => "{month.abbreviated}",
                        _ => "{month.full}"
                    },
                    _ => count <= 1 ? "{day.integer}" : "{day.integer(2)}"
                });
                continue;
            }

            result.Append(ch);
            i++;
        }

        return result.Length == 0 ? "{year.full}/{month.integer(2)}/{day.integer(2)}" : result.ToString();
    }

    /// <summary>
    /// 按当前 Culture 格式化日期。
    /// </summary>
    /// <param name="value">
    /// 日期。
    /// </param>
    /// <returns>
    /// 当前 Culture 的日期文本。
    /// </returns>
    public static string FormatDate(DateTime value)
        => value.ToString("d", CultureInfo.CurrentCulture);

    /// <summary>
    /// 按当前 Culture 格式化日期时间。
    /// </summary>
    /// <param name="value">
    /// 日期时间。
    /// </param>
    /// <returns>
    /// 当前 Culture 的日期时间文本。
    /// </returns>
    public static string FormatDateTime(DateTime value)
        => value.ToString("G", CultureInfo.CurrentCulture);

    /// <summary>
    /// 按当前 Culture 格式化货币。
    /// </summary>
    /// <param name="value">
    /// 金额。
    /// </param>
    /// <returns>
    /// 当前 Culture 的货币文本。
    /// </returns>
    public static string FormatCurrency(decimal value)
        => value.ToString("C", CultureInfo.CurrentCulture);

    /// <summary>
    /// 套用日期格式。
    /// </summary>
    /// <param name="culture">
    /// 可写 CultureInfo。
    /// </param>
    /// <param name="dateFormat">
    /// 日期格式。
    /// </param>
    private static void ApplyDateFormat(CultureInfo culture, string? dateFormat)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(dateFormat))
            return;

        var pattern = dateFormat.Trim();
        culture.DateTimeFormat.ShortDatePattern = pattern;
        culture.DateTimeFormat.FullDateTimePattern = pattern + " " + culture.DateTimeFormat.LongTimePattern;
    }

    /// <summary>
    /// 套用历法。
    /// </summary>
    /// <param name="culture">
    /// 可写 CultureInfo。
    /// </param>
    /// <param name="calendar">
    /// 历法名称。
    /// </param>
    private static void ApplyCalendar(CultureInfo culture, string? calendar)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(calendar))
            return;

        var name = calendar.Trim();
        foreach (var item in culture.OptionalCalendars)
        {
            if (!string.Equals(item.GetType().Name, name, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(item.GetType().Name.Replace("Calendar", string.Empty, StringComparison.OrdinalIgnoreCase), name, StringComparison.OrdinalIgnoreCase))
                continue;

            culture.DateTimeFormat.Calendar = item;
            return;
        }
    }

    /// <summary>
    /// 套用货币。
    /// </summary>
    /// <param name="culture">
    /// 可写 CultureInfo。
    /// </param>
    /// <param name="currencyCode">
    /// 货币代码。
    /// </param>
    private static void ApplyCurrency(CultureInfo culture, string? currencyCode)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(currencyCode))
            return;

        var code = currencyCode.Trim().ToUpperInvariant();
        try
        {
            var region = new RegionInfo(culture.Name);
            if (string.Equals(region.ISOCurrencySymbol, code, StringComparison.OrdinalIgnoreCase))
            {
                culture.NumberFormat.CurrencySymbol = region.CurrencySymbol;
                return;
            }
        }
        catch (ArgumentException)
        {
        }

        foreach (var item in CultureInfo.GetCultures(CultureTypes.SpecificCultures))
        {
            try
            {
                var region = new RegionInfo(item.Name);
                if (!string.Equals(region.ISOCurrencySymbol, code, StringComparison.OrdinalIgnoreCase))
                    continue;
                culture.NumberFormat.CurrencySymbol = region.CurrencySymbol;
                culture.NumberFormat.CurrencyDecimalDigits = item.NumberFormat.CurrencyDecimalDigits;
                return;
            }
            catch (ArgumentException)
            {
            }
        }

        culture.NumberFormat.CurrencySymbol = code;
    }
}
