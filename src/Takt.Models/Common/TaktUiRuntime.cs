// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktUiRuntime.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：服务层按当前语言取界面文案，由 Wpf 在启动时接入翻译入口。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Constants;
using Takt.Models.Helpers;

namespace Takt.Models.Common;

/// <summary>
/// 服务层界面文案入口。
/// </summary>
/// <remarks>
/// Wpf 启动后把 Translate 接到当前语言翻译。未接入时回落键对应的英文原文。
/// </remarks>
public static class TaktUiRuntime
{
    /// <summary>
    /// 当前语言翻译函数。
    /// </summary>
    public static Func<string, string>? Translate { get; set; }

    /// <summary>
    /// 按当前语言翻译简体原文或翻译键。
    /// </summary>
    /// <param name="text">
    /// 简体原文、翻译键或已显示译文。
    /// </param>
    /// <returns>
    /// 当前语言文案。
    /// </returns>
    public static string T(string? text)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;
        if (Translate is not null)
            return Translate(text);
        return TaktTranslationSeed.Text("en-US", text);
    }

    /// <summary>
    /// 翻译模板并替换占位符。
    /// </summary>
    /// <param name="template">
    /// 翻译键或含占位符的模板。
    /// </param>
    /// <param name="values">
    /// 占位符名称与替换值。
    /// </param>
    /// <returns>
    /// 替换后的当前语言文案。
    /// </returns>
    /// <remarks>
    /// 替换值为空时按空字符串处理。替换值里若仍含翻译键，先按当前语言展开，避免界面拼出键名。
    /// </remarks>
    public static string Fill(string template, params (string Name, string? Value)[] values)
    {
        var text = T(template);
        foreach (var (name, value) in values)
        {
            var replacement = value ?? string.Empty;
            if (replacement.Contains("ui.text.", StringComparison.Ordinal))
                replacement = T(replacement);
            text = text.Replace("{" + name + "}", replacement, StringComparison.Ordinal);
        }

        return text;
    }
}
