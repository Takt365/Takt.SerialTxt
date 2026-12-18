// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Helpers
// 文件名称：TaktAppCopyright.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：从程序集读取版本与版权，供各窗体页脚统一显示。
//
// 版权信息：Copyright (c) 2025-2026 节拍科技有限公司。保留所有权利。
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;

namespace Takt.Wpf.Helpers;

/// <summary>
/// 应用程序版本与版权（与 <c>Directory.Build.props</c> 一致）。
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
    public static string VersionText { get; } = $"版本 {Version}";

    /// <summary>
    /// 版权声明全文；程序集无特性时回落为公司默认文案。
    /// </summary>
    public static string Text { get; } = ResolveCopyright();

    private static string ResolveVersion()
    {
        var informational = Asm.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
            ?.InformationalVersion
            ?.Trim();
        if (!string.IsNullOrEmpty(informational))
        {
            // 去掉可能附带的 +git 元数据
            var plus = informational.IndexOf('+', StringComparison.Ordinal);
            return plus >= 0 ? informational[..plus] : informational;
        }

        var file = Asm.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version?.Trim();
        if (!string.IsNullOrEmpty(file))
            return file;

        return Asm.GetName().Version?.ToString() ?? "0.0.0.0";
    }

    private static string ResolveCopyright()
    {
        var fromAsm = Asm.GetCustomAttribute<AssemblyCopyrightAttribute>()
            ?.Copyright
            ?.Trim();

        if (!string.IsNullOrEmpty(fromAsm))
            return fromAsm;

        return $"Copyright (c) 2025-{DateTime.Now:yyyy} 节拍科技有限公司。保留所有权利。";
    }
}
