// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktCultureSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：语言信息初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 语言信息初始化种子。
/// </summary>
/// <remarks>
/// 种子语言按 CultureCode 字母序：en-US、ja-JP、zh-CN、zh-HK。
/// 运行时默认语言按系统界面语言选定。种子 IsDefault 仅标记语言信息行。
/// </remarks>
public static class TaktCultureSeed
{
    /// <summary>
    /// 生成默认语言种子。
    /// </summary>
    /// <returns>
    /// 语言实体行。
    /// </returns>
    public static IReadOnlyList<TaktSerialTxtCulture> Rows() =>
    [
        new() { CultureCode = "en-US", CultureName = "English", NativeName = "English", CultureIcon = "🇺🇸", DateFormat = "M/d/yyyy", CurrencyCode = "USD", Calendar = "GregorianCalendar", IsDefault = 1, IsBuiltin = 1, IsEnabled = 1, SortOrder = 1 },
        new() { CultureCode = "ja-JP", CultureName = "日本語", NativeName = "日本語", CultureIcon = "🇯🇵", DateFormat = "yyyy/MM/dd", CurrencyCode = "JPY", Calendar = "GregorianCalendar", IsDefault = 0, IsBuiltin = 1, IsEnabled = 1, SortOrder = 2 },
        new() { CultureCode = "zh-CN", CultureName = "简体中文", NativeName = "简体中文", CultureIcon = "🇨🇳", DateFormat = "yyyy/M/d", CurrencyCode = "CNY", Calendar = "GregorianCalendar", IsDefault = 0, IsBuiltin = 1, IsEnabled = 1, SortOrder = 3 },
        new() { CultureCode = "zh-HK", CultureName = "繁體中文", NativeName = "繁體中文", CultureIcon = "🇭🇰", DateFormat = "d/M/yyyy", CurrencyCode = "HKD", Calendar = "GregorianCalendar", IsDefault = 0, IsBuiltin = 1, IsEnabled = 1, SortOrder = 4 }
    ];
}
