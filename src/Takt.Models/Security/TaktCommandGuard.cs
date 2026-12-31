// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktCommandGuard.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：命令注入防护。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// 命令注入防护。
/// </summary>
/// <remarks>
/// 拒绝命令替换、命令分隔符和常见解释器调用片段。
/// 本应用不启动外部进程；文件名、路径和配置值仍按同一规则校验。
/// </remarks>
public static class TaktCommandGuard
{
    /// <summary>
    /// 拒绝含命令注入片段的文本。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <param name="fieldName">
    /// 字段名称。
    /// </param>
    public static void EnsureSafeText(string? text, string fieldName)
    {
        if (!TaktSecurityRuntime.Current.CommandInjectionProtection)
            return;
        if (HasInjection(text))
            throw new InvalidOperationException(Takt.Models.Common.TaktUiRuntime.Fill("ui.text.inputcommand.invalid", ("field", fieldName)));
    }

    /// <summary>
    /// 判断文本是否含命令注入片段。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 含注入片段时为 true。
    /// </returns>
    public static bool HasInjection(string? text)
    {
        if (!TaktSecurityRuntime.Current.CommandInjectionProtection)
            return false;
        if (TaktStringHelper.IsNullOrEmpty(text))
            return false;

        var value = text;
        if (value.Contains('\0') || value.Contains('\r') || value.Contains('\n'))
            return true;
        if (value.Contains("${", StringComparison.Ordinal) || value.Contains("$(", StringComparison.Ordinal))
            return true;
        if (value.Contains('`') || value.Contains('|') || value.Contains(';'))
            return true;
        if (value.Contains("&&", StringComparison.Ordinal) || value.Contains("||", StringComparison.Ordinal))
            return true;
        if (value.Contains("cmd.exe", StringComparison.OrdinalIgnoreCase)
            || value.Contains("powershell", StringComparison.OrdinalIgnoreCase)
            || value.Contains("pwsh", StringComparison.OrdinalIgnoreCase))
            return true;
        return false;
    }

    /// <summary>
    /// 校验可作为命令参数的文本。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <param name="fieldName">
    /// 字段名称。
    /// </param>
    /// <returns>
    /// 去掉首尾空白后的文本。
    /// </returns>
    public static string RequireSafeArgument(string? text, string fieldName)
    {
        var value = (text ?? string.Empty).Trim();
        if (value.Length == 0)
            throw new InvalidOperationException(Takt.Models.Common.TaktUiRuntime.Fill("ui.text.inputempty.required", ("field", fieldName)));
        EnsureSafeText(value, fieldName);
        return value;
    }
}
