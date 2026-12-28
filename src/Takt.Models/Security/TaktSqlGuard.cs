// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktSqlGuard.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：SQL 防注入：标识符校验与只读脚本检查。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text.RegularExpressions;

namespace Takt.Models.Security;

/// <summary>
/// SQL 防注入。
/// </summary>
/// <remarks>
/// 业务查询使用参数化表达式。本类只拦截标识符和原始 SQL 中的危险片段。
/// </remarks>
public static partial class TaktSqlGuard
{
    /// <summary>
    /// 校验表名或列名。
    /// </summary>
    /// <param name="name">
    /// 标识符。
    /// </param>
    /// <returns>
    /// 去掉首尾空白后的标识符。
    /// </returns>
    /// <remarks>
    /// 只允许字母、数字和下划线，可用点分隔架构名。
    /// </remarks>
    public static string RequireIdentifier(string? name)
    {
        var value = (name ?? string.Empty).Trim();
        if (!TaktSecurityRuntime.Current.SqlInjectionProtection)
            return value;
        if (value.Length == 0 || !IdentifierRegex().IsMatch(value))
            throw new InvalidOperationException("数据库标识符不合法：" + value);
        return value;
    }

    /// <summary>
    /// 校验只读 SQL。
    /// </summary>
    /// <param name="sql">
    /// SQL 文本。
    /// </param>
    /// <returns>
    /// 去掉首尾空白后的 SQL。
    /// </returns>
    /// <remarks>
    /// 只允许单条 SELECT 或 WITH。禁止分号、注释和写入语句。
    /// </remarks>
    public static string RequireReadOnly(string? sql)
    {
        var text = (sql ?? string.Empty).Trim();
        if (!TaktSecurityRuntime.Current.SqlInjectionProtection)
            return text;
        if (!text.StartsWith("select", StringComparison.OrdinalIgnoreCase)
            && !text.StartsWith("with", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("只读查询只允许 SELECT。");
        if (text.Contains(';') || text.Contains("--", StringComparison.Ordinal) || text.Contains("/*", StringComparison.Ordinal))
            throw new InvalidOperationException("只读查询不允许分号或注释。");
        if (DangerousSqlRegex().IsMatch(text))
            throw new InvalidOperationException("只读查询包含不允许的语句。");
        return text;
    }

    /// <summary>
    /// 判断文本是否含有明显的 SQL 注入片段。
    /// </summary>
    /// <param name="text">
    /// 输入文本。
    /// </param>
    /// <returns>
    /// 含注入片段时为 true。
    /// </returns>
    public static bool HasInjection(string? text)
    {
        if (!TaktSecurityRuntime.Current.SqlInjectionProtection)
            return false;
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return false;
        return InjectionRegex().IsMatch(text);
    }

    /// <summary>
    /// 拒绝含 SQL 注入片段的输入。
    /// </summary>
    /// <param name="text">
    /// 输入文本。
    /// </param>
    /// <param name="fieldName">
    /// 字段名称。
    /// </param>
    public static void EnsureSafeInput(string? text, string fieldName)
    {
        if (HasInjection(text))
            throw new InvalidOperationException(fieldName + "包含不允许的数据库语句片段。");
    }

    /// <summary>
    /// 标识符规则。
    /// </summary>
    [GeneratedRegex("^[A-Za-z_][A-Za-z0-9_]*(\\.[A-Za-z_][A-Za-z0-9_]*)*$", RegexOptions.CultureInvariant)]
    private static partial Regex IdentifierRegex();

    /// <summary>
    /// 只读脚本中的危险语句。
    /// </summary>
    [GeneratedRegex("\\b(insert|update|delete|drop|alter|truncate|exec|execute|merge|grant|revoke|xp_cmdshell|into\\s+outfile)\\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex DangerousSqlRegex();

    /// <summary>
    /// 常见注入片段。
    /// </summary>
    [GeneratedRegex("('(\\s*)(or|and|union|select|drop|insert|update|delete)\\b|;\\s*(drop|delete|insert|update|exec)\\b|--|/\\*|\\*/|\\bunion\\s+(all\\s+)?select\\b|\\bxp_cmdshell\\b|\\bor\\s+1\\s*=\\s*1\\b)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex InjectionRegex();
}
