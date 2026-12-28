// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktXssGuard.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：清除 XSS 类脏数据。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text.RegularExpressions;

namespace Takt.Models.Security;

/// <summary>
/// XSS 脏数据清理。
/// </summary>
/// <remarks>
/// 去掉脚本、事件属性和 javascript 协议。普通文本保持原样。
/// </remarks>
public static partial class TaktXssGuard
{
    /// <summary>
    /// 清理 XSS 类脏数据。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 清理后的文本。
    /// </returns>
    public static string Clean(string? text)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;
        if (!TaktSecurityRuntime.Current.XssProtection)
            return text;
        var value = ScriptBlockRegex().Replace(text, string.Empty);
        value = DangerousTagRegex().Replace(value, string.Empty);
        value = EventAttrRegex().Replace(value, string.Empty);
        value = ScriptUrlRegex().Replace(value, string.Empty);
        return value;
    }

    /// <summary>
    /// 判断是否含 XSS 类脏数据。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 含脏数据时为 true。
    /// </returns>
    public static bool HasDirtyData(string? text)
        => TaktSecurityRuntime.Current.XssProtection
            && !TaktStringHelper.IsNullOrEmpty(text)
            && !string.Equals(Clean(text), text, StringComparison.Ordinal);

    /// <summary>
    /// script、style 等成对标签。
    /// </summary>
    [GeneratedRegex("<\\s*(script|style|iframe|object|embed|svg|math)\\b[^>]*>[\\s\\S]*?<\\s*/\\s*\\1\\s*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ScriptBlockRegex();

    /// <summary>
    /// 危险标签。
    /// </summary>
    [GeneratedRegex("<\\s*/?\\s*(script|style|iframe|object|embed|link|meta|base|form|svg|math)\\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DangerousTagRegex();

    /// <summary>
    /// 事件属性。
    /// </summary>
    [GeneratedRegex("\\son\\w+\\s*=\\s*(\"[^\"]*\"|'[^']*'|[^\\s>]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex EventAttrRegex();

    /// <summary>
    /// 脚本协议。
    /// </summary>
    [GeneratedRegex("(javascript|vbscript)\\s*:|data\\s*:\\s*text\\s*/\\s*html", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ScriptUrlRegex();
}
