// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Localization
// 文件名称：TaktDownloadName.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按当前语言生成下载与模板文件名，并校验导入表头。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Serial.Localization;

/// <summary>
/// 下载文件名与导入表头的当前语言处理。
/// </summary>
/// <remarks>
/// 文件名中的非法字符替换为下划线。
/// 导入表头同时接受简体原文、当前语言译文，以及可反查到同一原文的其他语言译文。
/// </remarks>
public static class TaktDownloadName
{
    /// <summary>
    /// 按当前语言翻译简体原文。
    /// </summary>
    /// <param name="zh">
    /// 简体中文原文、英文翻译键或其他语言译文。
    /// </param>
    /// <returns>
    /// 当前语言文案。
    /// </returns>
    public static string Text(string zh)
        => TaktLocalizer.T(zh);

    /// <summary>
    /// 生成“当前语言名称_yyyyMMddHHmmss”文件名，不含扩展名。
    /// </summary>
    /// <param name="zhName">
    /// 简体中文名称。
    /// </param>
    /// <returns>
    /// 已本地化并去掉非法字符的文件名。
    /// </returns>
    public static string Stamp(string zhName)
        => Safe(Text(zhName)) + "_" + TaktDateHelper.FormatStamp(DateTime.Now);

    /// <summary>
    /// 生成模板文件名：当前语言表名加“导入模板”。
    /// </summary>
    /// <param name="zhLabel">
    /// 简体中文表名。
    /// </param>
    /// <returns>
    /// 已本地化并去掉非法字符的模板文件名。
    /// </returns>
    public static string Template(string zhLabel)
        => Safe(Text(zhLabel) + Text("ui.text.importtemplate.message"));

    /// <summary>
    /// 生成带时间戳的模板文件名。
    /// </summary>
    /// <param name="zhName">
    /// 简体中文模板名称，例如语言模板。
    /// </param>
    /// <returns>
    /// 已本地化并追加时间戳的文件名。
    /// </returns>
    public static string TemplateStamp(string zhName)
        => Stamp(zhName);

    /// <summary>
    /// 当前语言下的 Excel 文件类型显示名。
    /// </summary>
    /// <returns>
    /// 本地化后的“Excel 工作簿”。
    /// </returns>
    public static string ExcelWorkbook()
        => Text("ui.text.excelworkbook.message");

    /// <summary>
    /// 判断导入表头是否对应期望的简体列名。
    /// </summary>
    /// <param name="actual">
    /// 文件中的表头。
    /// </param>
    /// <param name="expectedZh">
    /// 简体中文期望列名。
    /// </param>
    /// <returns>
    /// 原文、当前语言译文或可反查译文匹配时为 true。
    /// </returns>
    public static bool Matches(string? actual, string expectedZh)
    {
        var header = (actual ?? string.Empty).Trim();
        var expected = (expectedZh ?? string.Empty).Trim();
        if (string.Equals(header, expected, StringComparison.Ordinal))
            return true;

        var localized = Text(expected);
        if (string.Equals(header, localized, StringComparison.Ordinal))
            return true;

        return string.Equals(Text(header), localized, StringComparison.Ordinal);
    }

    /// <summary>
    /// 去掉文件名非法字符。
    /// </summary>
    /// <param name="name">
    /// 原始文件名。
    /// </param>
    /// <returns>
    /// 可写入保存对话框的文件名。
    /// </returns>
    private static string Safe(string name)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var chars = name.Trim().ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (invalid.Contains(chars[i]))
                chars[i] = '_';
        }

        var safe = new string(chars).Trim();
        return TaktStringHelper.IsNullOrWhiteSpace(safe) ? "download" : safe;
    }
}
