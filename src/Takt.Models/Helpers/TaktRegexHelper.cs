// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Helpers
// 文件名称：TaktRegexHelper.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：正则表达式的纯技术静态工具。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;

namespace Takt.Models.Helpers;

/// <summary>
/// 正则表达式工具。
/// </summary>
/// <remarks>
/// 只封装 .NET 基础类库中的正则操作，不保存状态。
/// 用户、权限、角色和语言字段的格式正则也集中在这里。
/// </remarks>
public static class TaktRegexHelper
{
    /// <summary>
    /// 转义正则特殊字符。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 可直接放入正则的文本。
    /// </returns>
    public static string Escape(string? text)
        => Regex.Escape(text ?? string.Empty);

    /// <summary>
    /// 判断文本是否匹配正则。
    /// </summary>
    /// <param name="text">
    /// 待匹配文本。
    /// </param>
    /// <param name="pattern">
    /// 正则表达式。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 匹配时为 true。
    /// </returns>
    public static bool IsMatch(string? text, string pattern, RegexOptions options = RegexOptions.None)
        => Regex.IsMatch(text ?? string.Empty, pattern, options);

    /// <summary>
    /// 查找第一个匹配。
    /// </summary>
    /// <param name="text">
    /// 待匹配文本。
    /// </param>
    /// <param name="pattern">
    /// 正则表达式。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 匹配结果。
    /// </returns>
    public static Match Match(string? text, string pattern, RegexOptions options = RegexOptions.None)
        => Regex.Match(text ?? string.Empty, pattern, options);

    /// <summary>
    /// 按正则替换文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="pattern">
    /// 正则表达式。
    /// </param>
    /// <param name="replacement">
    /// 替换文本。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 替换后的文本。
    /// </returns>
    public static string Replace(string? text, string pattern, string replacement, RegexOptions options = RegexOptions.None)
        => Regex.Replace(text ?? string.Empty, pattern, replacement, options);

    /// <summary>
    /// 按正则和委托替换文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="pattern">
    /// 正则表达式。
    /// </param>
    /// <param name="evaluator">
    /// 根据匹配结果生成替换文本。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 替换后的文本。
    /// </returns>
    public static string Replace(string? text, string pattern, MatchEvaluator evaluator, RegexOptions options = RegexOptions.None)
        => Regex.Replace(text ?? string.Empty, pattern, evaluator, options);

    /// <summary>
    /// 按通配符判断文本是否匹配。
    /// </summary>
    /// <remarks>
    /// 空模式或单独的 * 视为匹配全部。
    /// </remarks>
    /// <param name="text">
    /// 待匹配文本。
    /// </param>
    /// <param name="pattern">
    /// 通配符模式。* 表示任意长度，? 表示单个字符。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 匹配时为 true。
    /// </returns>
    public static bool MatchesWildcard(string? text, string? pattern, RegexOptions options = RegexOptions.None)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(pattern) || pattern.Trim() == "*")
            return true;

        var escaped = Escape(pattern.Trim())
            .Replace("\\*", ".*", StringComparison.Ordinal)
            .Replace("\\?", ".", StringComparison.Ordinal);
        return IsMatch(text, "^" + escaped + "$", options);
    }

    /// <summary>
    /// 读取分号分隔的键值对。
    /// </summary>
    /// <remarks>
    /// 键值形式为 key=value，取值到下一个分号为止。
    /// </remarks>
    /// <param name="text">
    /// 键值文本。
    /// </param>
    /// <param name="key">
    /// 键名。
    /// </param>
    /// <param name="options">
    /// 匹配选项。
    /// </param>
    /// <returns>
    /// 命中的取值；未命中为 null。
    /// </returns>
    public static string? ReadPair(string? text, string key, RegexOptions options = RegexOptions.None)
    {
        var match = Match(
            text,
            $"(?:^|;)\\s*{Escape(key)}\\s*=\\s*([^;]*)",
            options);
        return match.Success ? match.Groups[1].Value : null;
    }

    /// <summary>
    /// 用户名正则。
    /// </summary>
    /// <remarks>
    /// 只允许字母和数字，长度 1–20。
    /// </remarks>
    public const string UserNamePattern = @"^[A-Za-z0-9]{1,20}$";

    /// <summary>
    /// 判断用户名是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 用户名。
    /// </param>
    /// <returns>
    /// 符合 UserNamePattern 时为 true。
    /// </returns>
    public static bool IsUserName(string? text)
        => IsMatch(text, UserNamePattern);

    /// <summary>
    /// 显示名称正则。
    /// </summary>
    /// <remarks>
    /// 不含控制字符，两端不为空白，长度 1–100。
    /// </remarks>
    public const string DisplayNamePattern = @"^[^\s\p{C}](?:[^\p{C}]{0,98}[^\s\p{C}])?$";

    /// <summary>
    /// 判断显示名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 显示名称。
    /// </param>
    /// <returns>
    /// 符合 DisplayNamePattern 时为 true。
    /// </returns>
    public static bool IsDisplayName(string? text)
        => IsMatch(text, DisplayNamePattern);

    /// <summary>
    /// 昵称正则。
    /// </summary>
    /// <remarks>
    /// 不含控制字符，两端不为空白，长度 1–40。
    /// </remarks>
    public const string NickNamePattern = @"^[^\s\p{C}](?:[^\p{C}]{0,38}[^\s\p{C}])?$";

    /// <summary>
    /// 判断昵称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 昵称。
    /// </param>
    /// <returns>
    /// 符合 NickNamePattern 时为 true。
    /// </returns>
    public static bool IsNickName(string? text)
        => IsMatch(text, NickNamePattern);

    /// <summary>
    /// 邮件地址正则。
    /// </summary>
    /// <remarks>
    /// 长度 1–200，必须包含 @ 与域名。
    /// </remarks>
    public const string EmailPattern = @"^[^@\s]{1,64}@[^@\s]{1,190}\.[^@\s]{1,63}$";

    /// <summary>
    /// 判断邮件地址是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 邮件地址。
    /// </param>
    /// <returns>
    /// 符合 EmailPattern 时为 true。
    /// </returns>
    public static bool IsEmail(string? text)
        => IsMatch(text, EmailPattern) && (text ?? string.Empty).Trim().Length <= 200;

    /// <summary>
    /// 权限编码正则。
    /// </summary>
    /// <remarks>
    /// 以 dir:、menu:、btn: 开头的小写冒号分段。
    /// </remarks>
    public const string PermCodePattern = @"^(?:dir|menu|btn):[a-z0-9_-]+(?::[a-z0-9_-]+)+$";

    /// <summary>
    /// 判断权限编码是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 符合 PermCodePattern 时为 true。
    /// </returns>
    public static bool IsPermCode(string? text)
        => IsMatch(text, PermCodePattern);

    /// <summary>
    /// 菜单编码正则。
    /// </summary>
    /// <remarks>
    /// 目录 DIR_、菜单 MENU_、按钮 BTN_ 开头，其后为大写字母、数字或下划线。
    /// </remarks>
    public const string MenuCodePattern = @"^(?:DIR|MENU|BTN)_[A-Z0-9_]+$";

    /// <summary>
    /// 判断菜单编码是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 菜单编码。
    /// </param>
    /// <returns>
    /// 符合 MenuCodePattern 时为 true。
    /// </returns>
    public static bool IsMenuCode(string? text)
        => IsMatch(text, MenuCodePattern);

    /// <summary>
    /// 权限名称正则。
    /// </summary>
    /// <remarks>
    /// 不含控制字符，两端不为空白，长度 1–100。
    /// </remarks>
    public const string PermNamePattern = @"^[^\s\p{C}](?:[^\p{C}]{0,98}[^\s\p{C}])?$";

    /// <summary>
    /// 菜单名称正则。
    /// </summary>
    /// <remarks>
    /// 与权限名称同一规则。
    /// </remarks>
    public const string MenuNamePattern = PermNamePattern;

    /// <summary>
    /// 判断菜单名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 菜单名称。
    /// </param>
    /// <returns>
    /// 符合 MenuNamePattern 时为 true。
    /// </returns>
    public static bool IsMenuName(string? text)
        => IsMatch(text, MenuNamePattern);

    /// <summary>
    /// 判断权限名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 权限名称。
    /// </param>
    /// <returns>
    /// 符合 PermNamePattern 时为 true。
    /// </returns>
    public static bool IsPermName(string? text)
        => IsMatch(text, PermNamePattern);

    /// <summary>
    /// 角色编码正则。
    /// </summary>
    /// <remarks>
    /// 只允许字母和数字，长度 1–20。
    /// </remarks>
    public const string RoleCodePattern = @"^[A-Za-z0-9]{1,20}$";

    /// <summary>
    /// 判断角色编码是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// 符合 RoleCodePattern 时为 true。
    /// </returns>
    public static bool IsRoleCode(string? text)
        => IsMatch(text, RoleCodePattern);

    /// <summary>
    /// 角色名称正则。
    /// </summary>
    /// <remarks>
    /// 不含控制字符，两端不为空白，长度 1–50。
    /// </remarks>
    public const string RoleNamePattern = @"^[^\s\p{C}](?:[^\p{C}]{0,48}[^\s\p{C}])?$";

    /// <summary>
    /// 判断角色名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 角色名称。
    /// </param>
    /// <returns>
    /// 符合 RoleNamePattern 时为 true。
    /// </returns>
    public static bool IsRoleName(string? text)
        => IsMatch(text, RoleNamePattern);

    /// <summary>
    /// 语言代码正则。
    /// </summary>
    /// <remarks>
    /// 语言代码，如 zh-CN、en-US、ja-JP、zh-HK。
    /// </remarks>
    public const string CultureCodePattern = @"^[a-z]{2,3}(?:-[A-Za-z0-9]{2,8})?$";

    /// <summary>
    /// 判断语言代码是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 符合 CultureCodePattern 时为 true。
    /// </returns>
    public static bool IsCultureCode(string? text)
        => IsMatch(text, CultureCodePattern);

    /// <summary>
    /// 语言名称正则。
    /// </summary>
    /// <remarks>
    /// 不含控制字符，两端不为空白，长度 1–50。
    /// </remarks>
    public const string CultureNamePattern = @"^[^\s\p{C}](?:[^\p{C}]{0,48}[^\s\p{C}])?$";

    /// <summary>
    /// 判断语言名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 语言名称。
    /// </param>
    /// <returns>
    /// 符合 CultureNamePattern 时为 true。
    /// </returns>
    public static bool IsCultureName(string? text)
        => IsMatch(text, CultureNamePattern);
    /// <summary>
    /// 日期格式正则。
    /// </summary>
    /// <remarks>
    /// 允许日期格式记号、分隔符与引号，长度 1–50。
    /// </remarks>
    public const string DateFormatPattern = @"^[yMd/\-\.\s':,]{1,50}$";

    /// <summary>
    /// 判断日期格式是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 日期格式。
    /// </param>
    /// <returns>
    /// 符合 DateFormatPattern 时为 true。
    /// </returns>
    public static bool IsDateFormat(string? text)
        => IsMatch(text, DateFormatPattern);

    /// <summary>
    /// 货币代码正则。
    /// </summary>
    /// <remarks>
    /// ISO 4217 三字母大写代码。
    /// </remarks>
    public const string CurrencyCodePattern = @"^[A-Z]{3}$";

    /// <summary>
    /// 判断货币代码是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 货币代码。
    /// </param>
    /// <returns>
    /// 符合 CurrencyCodePattern 时为 true。
    /// </returns>
    public static bool IsCurrencyCode(string? text)
        => IsMatch(text, CurrencyCodePattern);

    /// <summary>
    /// 历法名称正则。
    /// </summary>
    /// <remarks>
    /// 历法类型名，长度 1–50。
    /// </remarks>
    public const string CalendarPattern = @"^[A-Za-z]{1,50}$";

    /// <summary>
    /// 判断历法名称是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 历法名称。
    /// </param>
    /// <returns>
    /// 符合 CalendarPattern 时为 true。
    /// </returns>
    public static bool IsCalendar(string? text)
        => IsMatch(text, CalendarPattern);


    /// <summary>
    /// 翻译键正则。
    /// </summary>
    /// <remarks>
    /// 全小写。界面键为 ui.text.{名称}.{后缀}，至少四段；实体、字典、语言键以 entity.、dict.、culture. 开头，至少三段。
    /// </remarks>
    public const string TransKeyPattern = @"^(?:ui\.text\.[a-z0-9]+(?:\.[a-z0-9_]+)+|(?:entity|dict|culture)(?:\.[a-z0-9_]+){2,})$";

    /// <summary>
    /// 判断翻译键是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 符合 TransKeyPattern 时为 true。
    /// </returns>
    public static bool IsTransKey(string? text)
        => IsMatch(text, TransKeyPattern);

    /// <summary>
    /// 翻译值正则。
    /// </summary>
    /// <remarks>
    /// 允许空值和换行，不含其他控制字符，长度不超过 2000。
    /// </remarks>
    public const string TransValuePattern = @"^(?:[^\x00-\x08\x0B\x0C\x0E-\x1F\x7F]{0,2000})$";

    /// <summary>
    /// 判断翻译值是否符合正则。
    /// </summary>
    /// <param name="text">
    /// 翻译值。
    /// </param>
    /// <returns>
    /// 符合 TransValuePattern 时为 true。
    /// </returns>
    public static bool IsTransValue(string? text)
        => IsMatch(text, TransValuePattern);
}
