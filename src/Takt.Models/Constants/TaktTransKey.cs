// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktTransKey.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译键格式：至少三段、全小写。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text;

namespace Takt.Models.Constants;

/// <summary>
/// 翻译键格式。
/// </summary>
/// <remarks>
/// 合法键至少三段，例如 ui.text.refresh.label、entity.table.takt_wpf_serialscan_user。
/// 界面键使用 ui.text.{名称}.{后缀}。提示用 hint，占位用 placeholder，必填用 required，无效用 invalid。
/// 每段只含小写字母、数字和下划线。
/// </remarks>
public static class TaktTransKey
{
    /// <summary>
    /// 界面文案键前缀。
    /// </summary>
    public const string UiPrefix = "ui.text.";

    /// <summary>
    /// 生成表名翻译键。
    /// </summary>
    /// <param name="tableName">
    /// 表名。
    /// </param>
    /// <returns>
    /// entity.table.{表名}。
    /// </returns>
    public static string Table(string tableName)
        => "entity.table." + Segment(tableName);

    /// <summary>
    /// 生成字段翻译键。
    /// </summary>
    /// <param name="tableName">
    /// 表名。
    /// </param>
    /// <param name="columnName">
    /// 列名。
    /// </param>
    /// <returns>
    /// entity.field.{表名}.{列名}。
    /// </returns>
    public static string Field(string tableName, string columnName)
        => "entity.field." + Segment(tableName) + "." + Segment(columnName);

    /// <summary>
    /// 生成用户显示名称翻译键。
    /// </summary>
    /// <param name="userName">
    /// 用户名。
    /// </param>
    /// <returns>
    /// entity.user.{用户名}。
    /// </returns>
    public static string User(string userName)
        => "entity.user." + Segment(userName);

    /// <summary>
    /// 生成角色名称翻译键。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// entity.role.{角色编码}。
    /// </returns>
    public static string Role(string roleCode)
        => "entity.role." + Segment(roleCode);

    /// <summary>
    /// 生成权限名称翻译键。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// entity.perm. 加权限编码各段。
    /// </returns>
    /// <remarks>
    /// 冒号分隔的权限编码拆成多段。
    /// </remarks>
    public static string Perm(string permCode)
    {
        var parts = (permCode ?? string.Empty)
            .Split([':', '.'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(Segment)
            .Where(x => x.Length > 0)
            .ToArray();
        if (parts.Length == 0)
            return "entity.perm.item";
        return "entity.perm." + string.Join(".", parts);
    }

    /// <summary>
    /// 生成用户类型字典翻译键。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// dict.usertype.{角色编码}。
    /// </returns>
    public static string DictUserType(string roleCode)
        => "dict.usertype." + Segment(roleCode);

    /// <summary>
    /// 生成权限类型字典翻译键。
    /// </summary>
    /// <param name="permType">
    /// 权限类型。
    /// </param>
    /// <returns>
    /// dict.permtype.{类型}。
    /// </returns>
    public static string DictPermType(string permType)
        => "dict.permtype." + Segment(permType);

    /// <summary>
    /// 生成语言名称翻译键。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// language.name.{语言代码}。
    /// </returns>
    public static string Language(string languageCode)
        => "language.name." + Segment(languageCode);

    /// <summary>
    /// 判断翻译键是否合法。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 至少三段且全小写时为 true。
    /// </returns>
    public static bool IsValid(string? key)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return false;
        if (TaktRegexHelper.IsTransKey(key))
            return true;
        var parts = key.Split('.');
        if (parts.Length < 3)
            return false;
        foreach (var part in parts)
        {
            if (part.Length == 0)
                return false;
            foreach (var ch in part)
            {
                if (ch is >= 'a' and <= 'z' or >= '0' and <= '9' or '_')
                    continue;
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// 把一段标识收成小写键段。
    /// </summary>
    /// <param name="value">
    /// 原始标识。
    /// </param>
    /// <returns>
    /// 小写键段。
    /// </returns>
    public static string Segment(string? value)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return "item";
        var text = new StringBuilder(value.Length);
        foreach (var ch in value.Trim().ToLowerInvariant())
        {
            if (ch is >= 'a' and <= 'z' or >= '0' and <= '9')
                text.Append(ch);
            else if (ch is '_' or '-' or ':' or ' ')
                text.Append('_');
        }

        return text.Length == 0 ? "item" : text.ToString();
    }
}
