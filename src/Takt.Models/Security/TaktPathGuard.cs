// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktPathGuard.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：文件与路径穿越防护。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Security;

/// <summary>
/// 文件与路径防护。
/// </summary>
public static class TaktPathGuard
{
    /// <summary>
    /// 规范化本地路径，并拒绝路径穿越。
    /// </summary>
    /// <param name="path">
    /// 原始路径。
    /// </param>
    /// <returns>
    /// 绝对路径。
    /// </returns>
    /// <remarks>
    /// 拒绝空字节、.. 段和设备路径。
    /// </remarks>
    public static string RequireLocalPath(string? path)
    {
        var value = (path ?? string.Empty).Trim();
        if (value.Length == 0)
            throw new InvalidOperationException("路径不能为空。");
        if (value.Contains('\0'))
            throw new InvalidOperationException("路径包含非法字符。");
        TaktCommandGuard.EnsureSafeText(value, "路径");
        if (value.StartsWith(@"\\?\", StringComparison.Ordinal) || value.StartsWith(@"\\.\", StringComparison.Ordinal))
            throw new InvalidOperationException("不允许使用设备路径。");
        var segments = value.Split(['\\', '/'], StringSplitOptions.RemoveEmptyEntries);
        if (segments.Any(x => x == ".."))
            throw new InvalidOperationException("路径不允许包含 ..。");
        return Path.GetFullPath(value);
    }

    /// <summary>
    /// 在根目录内组合相对路径。
    /// </summary>
    /// <param name="root">
    /// 根目录。
    /// </param>
    /// <param name="relative">
    /// 相对路径或文件名。
    /// </param>
    /// <returns>
    /// 位于根目录内的绝对路径。
    /// </returns>
    public static string CombineInside(string root, string relative)
    {
        var basePath = RequireLocalPath(root);
        var child = (relative ?? string.Empty).Trim();
        if (child.Length == 0)
            throw new InvalidOperationException("相对路径不能为空。");
        if (Path.IsPathRooted(child))
            throw new InvalidOperationException("不允许使用绝对相对路径。");
        var combined = RequireLocalPath(Path.Combine(basePath, child));
        var prefix = basePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
        if (!combined.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            && !string.Equals(combined, basePath.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("路径超出允许目录。");
        return combined;
    }

    /// <summary>
    /// 校验文件名。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 安全文件名。
    /// </returns>
    public static string RequireFileName(string? fileName)
    {
        var value = (fileName ?? string.Empty).Trim();
        if (value.Length == 0)
            throw new InvalidOperationException("文件名不能为空。");
        if (value.Contains('\0') || value.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || value is "." or "..")
            throw new InvalidOperationException("文件名不合法：" + value);
        if (!string.Equals(Path.GetFileName(value), value, StringComparison.Ordinal))
            throw new InvalidOperationException("文件名不能包含目录。");
        TaktCommandGuard.EnsureSafeText(value, "文件名");
        return value;
    }

    /// <summary>
    /// 校验扩展名。
    /// </summary>
    /// <param name="path">
    /// 文件路径。
    /// </param>
    /// <param name="extensions">
    /// 允许的扩展名，含点。
    /// </param>
    /// <returns>
    /// 绝对路径。
    /// </returns>
    public static string RequireExtension(string? path, params string[] extensions)
    {
        var full = RequireLocalPath(path);
        var ext = Path.GetExtension(full);
        if (!extensions.Any(x => string.Equals(x, ext, StringComparison.OrdinalIgnoreCase)))
            throw new InvalidOperationException("不允许的文件类型：" + ext);
        return full;
    }
}
