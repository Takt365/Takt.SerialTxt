// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Composition
// 文件名称：TaktAppCopyright.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：从程序集读取版本，并按当前语言生成版权声明，供各窗体页脚统一显示。
//
// 版权信息：Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using Takt.Models.Helpers;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Composition;

/// <summary>
/// 应用程序版本与当前语言版权声明。
/// </summary>
public static class TaktAppCopyright
{
    private static readonly Assembly Asm = typeof(TaktAppCopyright).Assembly;

    /// <summary>
    /// 版本号（优先 InformationalVersion，其次 FileVersion / AssemblyVersion）。
    /// </summary>
    public static string Version { get; } = ResolveVersion();

    /// <summary>
    /// 页脚展示用版本行，如「版本 0.1.0.0」。
    /// </summary>
    public static string VersionText
        => TaktLocalizer.Format("ui.text.versionversion.message", "Version", Version);

    /// <summary>
    /// 当前语言的版权声明全文。
    /// </summary>
    /// <remarks>
    /// 页脚与关于页都按翻译键取值，避免程序集简体版权在其他语言下原样显示。
    /// </remarks>
    public static string Text => ResolveCopyright();

    /// <summary>
    /// 读取程序集版本号。
    /// </summary>
    /// <returns>
    /// 版本号。
    /// </returns>
    private static string ResolveVersion()
    {
        var informational = Asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?.Trim();
        if (!TaktStringHelper.IsNullOrEmpty(informational))
        {
            var plus = informational.IndexOf('+', StringComparison.Ordinal);
            return plus >= 0 ? informational[..plus] : informational;
        }

        var file = Asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version?.Trim();
        if (!TaktStringHelper.IsNullOrEmpty(file))
            return file;

        return Asm.GetName().Version?.ToString() ?? "0.0.0.0";
    }

    /// <summary>
    /// 按当前语言生成已替换年份的版权声明。
    /// </summary>
    /// <returns>
    /// 当前语言版权文案。
    /// </returns>
    private static string ResolveCopyright()
        => TaktLocalizer.T("ui.text.copyrightcdatetimenowyyyybeattechnologycd625c5.message")
            .Replace("{DateTime.Now:yyyy}", TaktDateHelper.FormatYear(DateTime.Now), StringComparison.Ordinal);
}
