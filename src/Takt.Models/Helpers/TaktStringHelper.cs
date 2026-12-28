// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Helpers
// 文件名称：TaktStringHelper.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：字串处理的纯技术静态工具。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Takt.Models.Helpers;

/// <summary>
/// 字串处理工具。
/// </summary>
/// <remarks>
/// 只做字串清洗、截取、补齐和格式化，不保存状态，不包含业务规则。
/// 序列扫描用 NormalizeScan 清洗条码。
/// </remarks>
public static class TaktStringHelper
{
    /// <summary>
    /// 获取字串长度。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 字符数。空值为 0。
    /// </returns>
    public static int GetLength(string? text)
        => text?.Length ?? 0;

    /// <summary>
    /// 判断字串是否为空或 null。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 为空或 null 时为 true。
    /// </returns>
    public static bool IsNullOrEmpty([NotNullWhen(false)] string? text)
        => string.IsNullOrEmpty(text);

    /// <summary>
    /// 判断字串是否为空、null 或仅含空白。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 为空、null 或仅含空白时为 true。
    /// </returns>
    public static bool IsNullOrWhiteSpace([NotNullWhen(false)] string? text)
        => string.IsNullOrWhiteSpace(text);

    /// <summary>
    /// 判断字串是否包含指定文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 包含时为 true。
    /// </returns>
    public static bool Contains(string? text, string? value, StringComparison comparison = StringComparison.Ordinal)
        => text is not null && value is not null && text.Contains(value, comparison);

    /// <summary>
    /// 判断字串是否包含指定字符。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的字符。
    /// </param>
    /// <returns>
    /// 包含时为 true。
    /// </returns>
    public static bool Contains(string? text, char value)
        => text is not null && text.Contains(value);

    /// <summary>
    /// 判断字串是否以指定文本开头。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 开头文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 以指定文本开头时为 true。
    /// </returns>
    public static bool StartsWith(string? text, string? value, StringComparison comparison = StringComparison.CurrentCulture)
        => text is not null && value is not null && text.StartsWith(value, comparison);

    /// <summary>
    /// 判断字串是否以指定字符开头。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 开头字符。
    /// </param>
    /// <returns>
    /// 以指定字符开头时为 true。
    /// </returns>
    public static bool StartsWith(string? text, char value)
        => text is not null && text.StartsWith(value);

    /// <summary>
    /// 判断字串是否以指定文本结尾。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 结尾文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 以指定文本结尾时为 true。
    /// </returns>
    public static bool EndsWith(string? text, string? value, StringComparison comparison = StringComparison.CurrentCulture)
        => text is not null && value is not null && text.EndsWith(value, comparison);

    /// <summary>
    /// 判断字串是否以指定字符结尾。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 结尾字符。
    /// </param>
    /// <returns>
    /// 以指定字符结尾时为 true。
    /// </returns>
    public static bool EndsWith(string? text, char value)
        => text is not null && text.EndsWith(value);

    /// <summary>
    /// 查找指定文本第一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int IndexOf(string? text, string? value, StringComparison comparison = StringComparison.Ordinal)
        => text is null || value is null ? -1 : text.IndexOf(value, comparison);

    /// <summary>
    /// 从指定位置查找指定文本第一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的文本。
    /// </param>
    /// <param name="startIndex">
    /// 起始位置。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int IndexOf(string? text, string? value, int startIndex, StringComparison comparison = StringComparison.Ordinal)
    {
        if (text is null || value is null || startIndex < 0 || startIndex > text.Length)
            return -1;
        return text.IndexOf(value, startIndex, comparison);
    }

    /// <summary>
    /// 查找指定字符第一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的字符。
    /// </param>
    /// <param name="startIndex">
    /// 起始位置。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int IndexOf(string? text, char value, int startIndex = 0)
    {
        if (text is null || startIndex < 0 || startIndex > text.Length)
            return -1;
        return text.IndexOf(value, startIndex);
    }

    /// <summary>
    /// 查找指定文本最后一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int LastIndexOf(string? text, string? value, StringComparison comparison = StringComparison.Ordinal)
        => text is null || value is null ? -1 : text.LastIndexOf(value, comparison);

    /// <summary>
    /// 查找指定字符最后一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="value">
    /// 要查找的字符。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int LastIndexOf(string? text, char value)
        => text is null ? -1 : text.LastIndexOf(value);

    /// <summary>
    /// 查找任一指定字符第一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="anyOf">
    /// 字符集合。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int IndexOfAny(string? text, char[] anyOf)
        => text is null || anyOf is null ? -1 : text.IndexOfAny(anyOf);

    /// <summary>
    /// 从指定位置查找任一指定字符第一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="anyOf">
    /// 字符集合。
    /// </param>
    /// <param name="startIndex">
    /// 起始位置。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int IndexOfAny(string? text, char[] anyOf, int startIndex)
    {
        if (text is null || anyOf is null || startIndex < 0 || startIndex > text.Length)
            return -1;
        return text.IndexOfAny(anyOf, startIndex);
    }

    /// <summary>
    /// 查找任一指定字符最后一次出现的位置。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="anyOf">
    /// 字符集合。
    /// </param>
    /// <returns>
    /// 位置。未找到为 -1。
    /// </returns>
    public static int LastIndexOfAny(string? text, char[] anyOf)
        => text is null || anyOf is null ? -1 : text.LastIndexOfAny(anyOf);

    /// <summary>
    /// 判断字串是否匹配正则。
    /// </summary>
    /// <param name="text">
    /// 原文。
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
        => TaktRegexHelper.IsMatch(text, pattern, options);

    /// <summary>
    /// 判断字串是否匹配通配符。
    /// </summary>
    /// <remarks>
    /// 空模式或单独的 * 视为匹配全部。
    /// </remarks>
    /// <param name="text">
    /// 原文。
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
        => TaktRegexHelper.MatchesWildcard(text, pattern, options);

    /// <summary>
    /// 从指定位置截取到末尾。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="startIndex">
    /// 起始位置。
    /// </param>
    /// <returns>
    /// 截取后的字串。空值或起点越界时为空字符串。
    /// </returns>
    public static string Substring(string? text, int startIndex)
    {
        if (text is null || startIndex < 0 || startIndex >= text.Length)
            return string.Empty;
        return text.Substring(startIndex);
    }

    /// <summary>
    /// 从指定位置截取指定长度。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="startIndex">
    /// 起始位置。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 截取后的字串。空值或起点越界时为空字符串。
    /// </returns>
    public static string Substring(string? text, int startIndex, int length)
        => Mid(text, startIndex, length);

    /// <summary>
    /// 按范围截取字串。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="range">
    /// 范围，例如 1..^1。
    /// </param>
    /// <returns>
    /// 范围内的字串。空值时为空字符串。
    /// </returns>
    public static string Substring(string? text, Range range)
    {
        if (text is null)
            return string.Empty;
        var (offset, length) = range.GetOffsetAndLength(text.Length);
        return text.Substring(offset, length);
    }

    /// <summary>
    /// 替换指定文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="oldValue">
    /// 被替换文本。
    /// </param>
    /// <param name="newValue">
    /// 新文本。
    /// </param>
    /// <param name="comparison">
    /// 比较方式。
    /// </param>
    /// <returns>
    /// 替换后的字串。空值为空字符串。
    /// </returns>
    public static string Replace(string? text, string oldValue, string? newValue, StringComparison comparison = StringComparison.Ordinal)
    {
        if (text is null)
            return string.Empty;
        if (string.IsNullOrEmpty(oldValue))
            return text;
        return text.Replace(oldValue, newValue ?? string.Empty, comparison);
    }

    /// <summary>
    /// 替换指定字符。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="oldChar">
    /// 被替换字符。
    /// </param>
    /// <param name="newChar">
    /// 新字符。
    /// </param>
    /// <returns>
    /// 替换后的字串。空值为空字符串。
    /// </returns>
    public static string Replace(string? text, char oldChar, char newChar)
        => text is null ? string.Empty : text.Replace(oldChar, newChar);

    /// <summary>
    /// 按分隔符分割字串。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="separator">
    /// 分隔符。
    /// </param>
    /// <param name="options">
    /// 分割选项。默认为 RemoveEmptyEntries。
    /// </param>
    /// <returns>
    /// 分割后的字串。
    /// </returns>
    public static string[] Split(string? text, char separator, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
        => text is null ? [] : text.Split(separator, options);

    /// <summary>
    /// 按分隔符集合分割字串。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="separators">
    /// 分隔符集合。
    /// </param>
    /// <param name="options">
    /// 分割选项。默认为 RemoveEmptyEntries。
    /// </param>
    /// <returns>
    /// 分割后的字串。
    /// </returns>
    public static string[] Split(string? text, char[] separators, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
    {
        if (text is null)
            return [];
        return text.Split(separators, options);
    }

    /// <summary>
    /// 按分隔文本分割字串。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="separator">
    /// 分隔文本。
    /// </param>
    /// <param name="options">
    /// 分割选项。默认为 RemoveEmptyEntries。
    /// </param>
    /// <returns>
    /// 分割后的字串。
    /// </returns>
    public static string[] Split(string? text, string separator, StringSplitOptions options = StringSplitOptions.RemoveEmptyEntries)
        => text is null ? [] : text.Split(separator, options);

    /// <summary>
    /// 按行拆分字串。
    /// </summary>
    /// <remarks>
    /// 同时识别 \r\n、\n 和 \r。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="options">
    /// 分割选项。
    /// </param>
    /// <returns>
    /// 各行文本。
    /// </returns>
    public static string[] SplitLines(string? text, StringSplitOptions options = StringSplitOptions.None)
        => text is null ? [] : text.Replace("\r\n", "\n", StringComparison.Ordinal).Split(['\n', '\r'], options);

    /// <summary>
    /// 逐行读取字串。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 逐行文本。
    /// </returns>
    public static IEnumerable<string> ReadLines(string? text)
    {
        if (text is null)
            yield break;
        using var reader = new StringReader(text);
        while (reader.ReadLine() is { } line)
            yield return line;
    }

    /// <summary>
    /// 全角字母、数字、符号和全角空格转为半角。
    /// </summary>
    /// <remarks>
    /// 全角空格 U+3000 转为空格。全角 ASCII 区 U+FF01 到 U+FF5E 减去 0xFEE0。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 半角文本。空值为空字符串。
    /// </returns>
    public static string ToHalfWidth(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? string.Empty;

        var chars = text.ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] == '\u3000')
                chars[i] = ' ';
            else if (chars[i] >= '\uFF01' && chars[i] <= '\uFF5E')
                chars[i] = (char)(chars[i] - 0xFEE0);
        }

        return new string(chars);
    }

    /// <summary>
    /// 去除两端空白，包括全角空格。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 去空白后的文本。空值为空字符串。
    /// </returns>
    public static string TrimAll(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        return text.Trim().Trim('\u3000').Trim();
    }

    /// <summary>
    /// 去除全部空白字符。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 不含空白的文本。空值为空字符串。
    /// </returns>
    public static string RemoveWhitespace(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (!char.IsWhiteSpace(c))
                builder.Append(c);
        }
        return builder.ToString();
    }

    /// <summary>
    /// 去除控制字符。
    /// </summary>
    /// <remarks>
    /// 扫描枪常带入回车、换行和制表符。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 不含控制字符的文本。空值为空字符串。
    /// </returns>
    public static string RemoveControlChars(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        var builder = new StringBuilder(text.Length);
        foreach (var c in text)
        {
            if (!char.IsControl(c))
                builder.Append(c);
        }
        return builder.ToString();
    }

    /// <summary>
    /// 只保留字母、数字和下划线。
    /// </summary>
    /// <remarks>
    /// 保留规则与正则 \w 一致。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 过滤后的文本。空值为空字符串。
    /// </returns>
    public static string KeepWordChars(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        return TaktRegexHelper.Replace(text, @"[^\w]", string.Empty);
    }

    /// <summary>
    /// 清洗扫描条码。
    /// </summary>
    /// <remarks>
    /// 先转半角，再去掉控制字符，只保留字母、数字和下划线，并转为大写。
    /// </remarks>
    /// <param name="text">
    /// 扫描原文。
    /// </param>
    /// <returns>
    /// 清洗后的条码。空值为空字符串。
    /// </returns>
    public static string NormalizeScan(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        var half = ToHalfWidth(text);
        var cleaned = KeepWordChars(RemoveControlChars(half));
        return cleaned.ToUpperInvariant();
    }

    /// <summary>
    /// 判断文本是否全部为数字。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <returns>
    /// 非空且全部为 0-9 时为 true。
    /// </returns>
    public static bool IsDigits(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return false;
        foreach (var c in text)
        {
            if (c is < '0' or > '9')
                return false;
        }
        return true;
    }

    /// <summary>
    /// 取左侧文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 左侧文本。原文较短时返回原文。
    /// </returns>
    public static string Left(string? text, int length)
    {
        if (string.IsNullOrEmpty(text) || length <= 0)
            return string.Empty;
        return text.Length <= length ? text : text[..length];
    }

    /// <summary>
    /// 取左侧文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 左侧文本。原文较短时返回原文。
    /// </returns>
    public static string Left(ReadOnlySpan<char> text, int length)
    {
        if (text.IsEmpty || length <= 0)
            return string.Empty;
        return text.Length <= length ? text.ToString() : text[..length].ToString();
    }

    /// <summary>
    /// 取右侧文本。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 右侧文本。原文较短时返回原文。
    /// </returns>
    public static string Right(string? text, int length)
    {
        if (string.IsNullOrEmpty(text) || length <= 0)
            return string.Empty;
        return text.Length <= length ? text : text[^length..];
    }

    /// <summary>
    /// 取中间文本。
    /// </summary>
    /// <remarks>
    /// 起点从 0 开始。超出范围时返回空字符串或剩余部分。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="start">
    /// 起点。
    /// </param>
    /// <param name="length">
    /// 长度。
    /// </param>
    /// <returns>
    /// 中间文本。
    /// </returns>
    public static string Mid(string? text, int start, int length)
    {
        if (string.IsNullOrEmpty(text) || length <= 0 || start >= text.Length)
            return string.Empty;
        if (start < 0)
        {
            length += start;
            start = 0;
            if (length <= 0)
                return string.Empty;
        }
        var available = text.Length - start;
        return text.Substring(start, Math.Min(length, available));
    }

    /// <summary>
    /// 去掉末尾指定长度。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="length">
    /// 去掉的长度。
    /// </param>
    /// <returns>
    /// 去掉末尾后的文本。原文不长于去掉长度时返回原文。
    /// </returns>
    public static string TrimEndLength(string? text, int length)
    {
        if (string.IsNullOrEmpty(text))
            return string.Empty;
        if (length <= 0 || text.Length <= length)
            return text;
        return text[..^length];
    }

    /// <summary>
    /// 右侧补空格到指定宽度。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="width">
    /// 宽度。
    /// </param>
    /// <returns>
    /// 补齐后的文本。原文已达到宽度时返回原文。
    /// </returns>
    public static string PadRight(string? text, int width)
    {
        var value = text ?? string.Empty;
        return value.Length >= width ? value : value.PadRight(width);
    }

    /// <summary>
    /// 生成定宽文本。
    /// </summary>
    /// <remarks>
    /// 不足时右侧补空格，超出时截取左侧。
    /// </remarks>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="width">
    /// 宽度。
    /// </param>
    /// <returns>
    /// 定宽文本。
    /// </returns>
    public static string FitWidth(string? text, int width)
    {
        if (width <= 0)
            return string.Empty;
        return Left(PadRight(text, width), width);
    }

    /// <summary>
    /// 把数字补齐到指定宽度。
    /// </summary>
    /// <remarks>
    /// 数字位数已等于宽度时原样返回；否则左侧补 0。
    /// </remarks>
    /// <param name="value">
    /// 数字。
    /// </param>
    /// <param name="width">
    /// 宽度。
    /// </param>
    /// <returns>
    /// 补齐后的数字文本。
    /// </returns>
    public static string PadDigits(long value, int width)
    {
        var text = value.ToString(CultureInfo.InvariantCulture);
        if (width <= 0 || text.Length == width)
            return text;
        return value.ToString("D" + width.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 按分隔符拆分并去掉空白项。
    /// </summary>
    /// <param name="text">
    /// 原文。
    /// </param>
    /// <param name="separators">
    /// 分隔符。为空时使用逗号。
    /// </param>
    /// <returns>
    /// 拆分后的文本。
    /// </returns>
    public static string[] SplitAndTrim(string? text, params char[] separators)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];
        if (separators is null || separators.Length == 0)
            separators = [','];
        return text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
            .Select(TrimAll)
            .Where(part => part.Length > 0)
            .ToArray();
    }

    /// <summary>
    /// 格式化百分比。
    /// </summary>
    /// <param name="value">
    /// 0–100 的数值。
    /// </param>
    /// <returns>
    /// 一位小数百分比。
    /// </returns>
    public static string FormatPercent(double value) => $"{value:0.0}%";

    /// <summary>
    /// 格式化字节容量。
    /// </summary>
    /// <remarks>
    /// 小于 1024 时显示 B，之后依次使用 KB、MB、GB、TB。负数按 0 处理。
    /// </remarks>
    /// <param name="bytes">
    /// 字节数。
    /// </param>
    /// <returns>
    /// 带单位的容量。
    /// </returns>
    public static string FormatBytes(long bytes)
    {
        if (bytes < 0)
            bytes = 0;
        if (bytes < 1024)
            return $"{bytes} B";

        double value = bytes;
        string[] units = ["KB", "MB", "GB", "TB"];
        var index = -1;
        do
        {
            value /= 1024;
            index++;
        }
        while (value >= 1024 && index < units.Length - 1);

        return $"{value:0.0} {units[index]}";
    }

    /// <summary>
    /// 把任意值格式化为显示文本。
    /// </summary>
    /// <remarks>
    /// 可格式化值使用当前区域。
    /// </remarks>
    /// <param name="value">
    /// 原始值。
    /// </param>
    /// <returns>
    /// 显示文本；空值为空字符串。
    /// </returns>
    public static string FormatValue(object? value)
    {
        if (value is null)
            return string.Empty;
        if (value is string text)
            return text;
        if (value is IFormattable formattable)
            return formattable.ToString(null, CultureInfo.CurrentCulture) ?? string.Empty;
        return value.ToString() ?? string.Empty;
    }
}
