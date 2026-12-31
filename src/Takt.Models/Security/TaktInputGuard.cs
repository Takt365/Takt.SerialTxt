// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktInputGuard.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：输入合法性校验。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using System.Text;
using SqlSugar;

namespace Takt.Models.Security;

/// <summary>
/// 输入合法性。
/// </summary>
/// <remarks>
/// 去掉控制字符和 XSS 脏数据，并拒绝 SQL 注入和 XAML 注入片段。
/// </remarks>
public static class TaktInputGuard
{
    /// <summary>
    /// 默认文本长度上限。
    /// </summary>
    public const int DefaultMaxLength = 4000;

    /// <summary>
    /// 清理并校验一段输入。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <param name="fieldName">
    /// 字段名称。
    /// </param>
    /// <param name="maxLength">
    /// 最大长度。小于等于 0 时使用默认上限。
    /// </param>
    /// <returns>
    /// 清理后的文本。
    /// </returns>
    public static string Clean(string? text, string fieldName, int maxLength = DefaultMaxLength)
    {
        if (text is null)
            return string.Empty;
        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (ch == '\0')
                continue;
            if (char.IsControl(ch) && ch is not '\r' and not '\n' and not '\t')
                continue;
            builder.Append(ch);
        }

        var value = TaktXssGuard.Clean(builder.ToString());
        TaktSqlGuard.EnsureSafeInput(value, fieldName);
        TaktXamlGuard.EnsureSafeInput(value, fieldName);
        var limit = maxLength > 0 ? maxLength : DefaultMaxLength;
        if (value.Length > limit)
            throw new InvalidOperationException(Takt.Models.Common.TaktUiRuntime.Fill("ui.text.inputtoolong.invalid", ("field", fieldName), ("limit", limit.ToString())));
        return value;
    }

    /// <summary>
    /// 清理实体上的字符串字段。
    /// </summary>
    /// <typeparam name="TEntity">
    /// 实体类型。
    /// </typeparam>
    /// <param name="entity">
    /// 实体。
    /// </param>
    /// <remarks>
    /// 日志载荷和密码哈希只去掉控制字符，不按注入片段拒绝，避免误伤已记录的原文。
    /// </remarks>
    public static void CleanEntity<TEntity>(TEntity entity)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var isLogEntity = typeof(TEntity) == typeof(Takt.Models.Entities.Auth.TaktSerialTxtLoginLog)
            || typeof(TEntity) == typeof(Takt.Models.Entities.Auth.TaktSerialTxtRunLog);
        foreach (var prop in typeof(TEntity).GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (prop.PropertyType != typeof(string) || !prop.CanRead || !prop.CanWrite)
                continue;
            var column = prop.GetCustomAttribute<SugarColumn>();
            if (column is { IsIgnore: true })
                continue;
            var current = (string?)prop.GetValue(entity);
            if (current is null)
                continue;
            var limit = column is { Length: > 0 } ? column.Length : int.MaxValue;
            string cleaned;
            if (isLogEntity || prop.Name is "RequestParam" or "JsonResult" or "ErrorMsg" or "PasswordHash")
            {
                cleaned = StripControls(current);
                if (cleaned.Length > limit)
                    cleaned = cleaned[..limit];
            }
            else
            {
                cleaned = Clean(current, BuildFieldName(prop.Name, column?.ColumnDescription), limit);
            }

            if (!string.Equals(cleaned, current, StringComparison.Ordinal))
                prop.SetValue(entity, cleaned);
        }
    }

    /// <summary>
    /// 拼出错误提示用的字段名。
    /// </summary>
    /// <param name="propertyName">
    /// 属性名。
    /// </param>
    /// <param name="columnDescription">
    /// 列中文说明。
    /// </param>
    /// <returns>
    /// 有中文说明时写成「设变内容（SourceEcContent）」，否则只用属性名。
    /// </returns>
    private static string BuildFieldName(string propertyName, string? columnDescription)
    {
        if (string.IsNullOrWhiteSpace(columnDescription))
            return propertyName;
        return columnDescription.Trim() + "（" + propertyName + "）";
    }

    /// <summary>
    /// 去掉控制字符。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 清理后的文本。
    /// </returns>
    private static string StripControls(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (ch == '\0')
                continue;
            if (char.IsControl(ch) && ch is not '\r' and not '\n' and not '\t')
                continue;
            builder.Append(ch);
        }

        return builder.ToString();
    }
}
