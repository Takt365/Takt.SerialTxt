// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktLogGuard.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：日志注入防护。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text;
using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// 日志注入防护。
/// </summary>
/// <remarks>
/// 去掉伪造日志行用的换行和控制字符。
/// 异常堆栈续行保持原样。
/// </remarks>
public static class TaktLogGuard
{
    /// <summary>
    /// 清理一段日志文本。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 清理后的文本。
    /// </returns>
    public static string Sanitize(string? text)
    {
        if (!TaktSecurityRuntime.Current.LogInjectionProtection)
            return text ?? string.Empty;
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;

        var builder = new StringBuilder(text.Length);
        foreach (var ch in text)
        {
            if (ch is '\r' or '\n' or '\u0085' or '\u2028' or '\u2029')
            {
                builder.Append(' ');
                continue;
            }

            if (ch == '\0' || (char.IsControl(ch) && ch != '\t'))
                continue;
            builder.Append(ch);
        }

        return builder.ToString();
    }

    /// <summary>
    /// 清理已格式化的整条日志。
    /// </summary>
    /// <param name="text">
    /// 格式化后的日志。
    /// </param>
    /// <returns>
    /// 清理后的日志。
    /// </returns>
    /// <remarks>
    /// 首行去掉伪造换行。以空白或异常类型开头的续行视为堆栈并保留。
    /// 格式化记录末尾的换行保留，保证一条日志一行，时间戳在前。
    /// </remarks>
    public static string SanitizeFormatted(string? text)
    {
        if (!TaktSecurityRuntime.Current.LogInjectionProtection)
            return text ?? string.Empty;
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;

        var normalized = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
        var endsWithNewLine = normalized.EndsWith('\n');
        var lines = normalized.Split('\n');
        if (lines.Length == 1)
            return Sanitize(text);

        var builder = new StringBuilder(text.Length);
        builder.Append(Sanitize(lines[0]));
        for (var i = 1; i < lines.Length; i++)
        {
            var line = lines[i];
            if (line.Length == 0)
                continue;
            if (IsExceptionContinuation(line))
            {
                builder.Append(Environment.NewLine);
                builder.Append(SanitizeKeepLeading(line));
                continue;
            }

            builder.Append(' ');
            builder.Append(Sanitize(line));
        }

        if (endsWithNewLine)
            builder.Append(Environment.NewLine);

        return builder.ToString();
    }

    /// <summary>
    /// 判断是否为异常堆栈续行。
    /// </summary>
    /// <param name="line">
    /// 日志行。
    /// </param>
    /// <returns>
    /// 堆栈续行时为 true。
    /// </returns>
    private static bool IsExceptionContinuation(string line)
    {
        if (line.StartsWith(' ') || line.StartsWith('\t'))
            return true;
        return line.StartsWith("at ", StringComparison.Ordinal)
            || line.StartsWith("--->", StringComparison.Ordinal)
            || line.StartsWith("System.", StringComparison.Ordinal)
            || line.StartsWith("Microsoft.", StringComparison.Ordinal)
            || line.StartsWith("Takt.", StringComparison.Ordinal);
    }

    /// <summary>
    /// 保留行首空白并清理其余控制字符。
    /// </summary>
    /// <param name="line">
    /// 堆栈续行。
    /// </param>
    /// <returns>
    /// 清理后的续行。
    /// </returns>
    private static string SanitizeKeepLeading(string line)
    {
        var index = 0;
        while (index < line.Length && (line[index] == ' ' || line[index] == '\t'))
            index++;
        return line[..index] + Sanitize(line[index..]);
    }
}
