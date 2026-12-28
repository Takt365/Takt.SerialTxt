// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktKeyword.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：关键字查询的半角转换、大小写自动转换与无关匹配。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 关键字匹配。
/// </summary>
/// <remarks>
/// 查询前去掉首尾空白，并把全角字母、数字、符号转成半角。
/// 含数字的关键字转大写，例如 09sl92Sg54 转为 09SL92SG54。
/// 不含数字但含英文字母的关键字转小写，例如 ADMIN 转为 admin。
/// 匹配时忽略大小写。
/// </remarks>
public static class TaktKeyword
{
    /// <summary>
    /// 规范化关键字。
    /// </summary>
    /// <param name="text">
    /// 原始关键字。
    /// </param>
    /// <returns>
    /// 去掉首尾空白并转为半角后的文本。空值返回空字符串。
    /// </returns>
    /// <remarks>
    /// 全角空格转为半角空格。全角 ASCII 区 U+FF01 到 U+FF5E 减去 0xFEE0。
    /// </remarks>
    public static string Normalize(string? text)
    {
        var value = Takt.Models.Security.TaktInputGuard.Clean((text ?? string.Empty).Trim(), "关键字", 200);
        if (value.Length == 0)
            return string.Empty;

        return TaktStringHelper.ToHalfWidth(value).Trim();
    }

    /// <summary>
    /// 规范化并按业务大小写自动转换。
    /// </summary>
    /// <param name="text">
    /// 原始关键字。
    /// </param>
    /// <returns>
    /// 半角转换后再按大小写规则整理的文本。空值返回空字符串。
    /// </returns>
    /// <remarks>
    /// 含 0-9 时转大写。不含数字但含 A-Z 或 a-z 时转小写。中文等其他文本保持原样。
    /// </remarks>
    public static string Canonical(string? text)
    {
        var value = Normalize(text);
        if (value.Length == 0)
            return string.Empty;

        var hasDigit = false;
        var hasLetter = false;
        foreach (var ch in value)
        {
            if (ch is >= '0' and <= '9')
                hasDigit = true;
            else if (ch is (>= 'A' and <= 'Z') or (>= 'a' and <= 'z'))
                hasLetter = true;
        }

        if (hasDigit)
            return value.ToUpperInvariant();
        if (hasLetter)
            return value.ToLowerInvariant();
        return value;
    }

    /// <summary>
    /// 转成大小写无关比较用的关键字。
    /// </summary>
    /// <param name="text">
    /// 原始关键字。
    /// </param>
    /// <returns>
    /// 规范化后再转为大写的文本。
    /// </returns>
    /// <remarks>
    /// 供数据库 Contains 查询使用，两侧都转大写后比较。
    /// </remarks>
    public static string Fold(string? text)
        => Normalize(text).ToUpperInvariant();

    /// <summary>
    /// 判断文本是否包含关键字。
    /// </summary>
    /// <param name="value">
    /// 被查找文本。
    /// </param>
    /// <param name="keyword">
    /// 关键字。
    /// </param>
    /// <returns>
    /// 关键字为空时为 true；否则忽略大小写且按半角比较后包含时为 true。
    /// </returns>
    /// <remarks>
    /// 比较前对两侧都做半角转换。
    /// </remarks>
    public static bool Contains(string? value, string? keyword)
    {
        var key = Normalize(keyword);
        if (key.Length == 0)
            return true;
        var source = Normalize(value);
        return source.Length > 0
            && source.Contains(key, StringComparison.OrdinalIgnoreCase);
    }
}
