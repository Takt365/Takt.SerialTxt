// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktXamlGuard.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：XAML 注入防护。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;
using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// XAML 注入防护。
/// </summary>
/// <remarks>
/// 动态加载只允许受信 DataTemplate。
/// 禁止 DTD、外部实体、x:Class、事件属性和危险标签。
/// </remarks>
public static partial class TaktXamlGuard
{
    /// <summary>
    /// 校验即将加载的 XAML 模板。
    /// </summary>
    /// <param name="xaml">
    /// XAML 文本。
    /// </param>
    /// <returns>
    /// 通过校验的 XAML。
    /// </returns>
    public static string RequireTrustedMarkup(string? xaml)
    {
        var text = xaml ?? string.Empty;
        if (!TaktSecurityRuntime.Current.XamlInjectionProtection)
            return text;
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("XAML 不能为空。");
        if (HasDangerousMarkup(text))
            throw new InvalidOperationException("XAML 包含不允许的标记。");
        if (!TrustedRootRegex().IsMatch(text))
            throw new InvalidOperationException("只允许加载 DataTemplate。");
        foreach (Match match in TagNameRegex().Matches(text))
        {
            var name = match.Groups[1].Value;
            if (!IsAllowedTag(name))
                throw new InvalidOperationException("XAML 包含不允许的标签：" + name);
        }

        return text;
    }

    /// <summary>
    /// 拒绝用户输入中的 XAML 注入片段。
    /// </summary>
    /// <param name="text">
    /// 输入文本。
    /// </param>
    /// <param name="fieldName">
    /// 字段名称。
    /// </param>
    public static void EnsureSafeInput(string? text, string fieldName)
    {
        if (!TaktSecurityRuntime.Current.XamlInjectionProtection)
            return;
        if (HasInjection(text))
            throw new InvalidOperationException(Takt.Models.Common.TaktUiRuntime.Fill("ui.text.inputuimarkup.invalid", ("field", fieldName)));
    }

    /// <summary>
    /// 判断文本是否含 XAML 注入片段。
    /// </summary>
    /// <param name="text">
    /// 输入文本。
    /// </param>
    /// <returns>
    /// 含注入片段时为 true。
    /// </returns>
    public static bool HasInjection(string? text)
    {
        if (!TaktSecurityRuntime.Current.XamlInjectionProtection)
            return false;
        if (TaktStringHelper.IsNullOrEmpty(text))
            return false;
        return InjectionRegex().IsMatch(text);
    }

    /// <summary>
    /// 判断模板是否含危险标记。
    /// </summary>
    /// <param name="text">
    /// XAML 文本。
    /// </param>
    /// <returns>
    /// 含危险标记时为 true。
    /// </returns>
    private static bool HasDangerousMarkup(string text)
    {
        if (text.Contains('\0'))
            return true;
        if (text.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
            || text.Contains("<!ENTITY", StringComparison.OrdinalIgnoreCase)
            || text.Contains("SYSTEM", StringComparison.OrdinalIgnoreCase)
            || text.Contains("PUBLIC", StringComparison.OrdinalIgnoreCase))
            return true;
        if (text.Contains("x:Class", StringComparison.OrdinalIgnoreCase)
            || text.Contains("x:Code", StringComparison.OrdinalIgnoreCase))
            return true;
        return EventAttrRegex().IsMatch(text);
    }

    /// <summary>
    /// 判断标签是否允许出现在受信模板中。
    /// </summary>
    /// <param name="name">
    /// 标签名。
    /// </param>
    /// <returns>
    /// 允许时为 true。
    /// </returns>
    private static bool IsAllowedTag(string name)
        => name is "DataTemplate"
            or "Grid"
            or "Grid.ColumnDefinitions"
            or "ColumnDefinition"
            or "CheckBox"
            or "TextBlock"
            or "Button"
            or "FontIcon"
            or "controls:TaktOperationCell";

    /// <summary>
    /// 受信模板根节点。
    /// </summary>
    [GeneratedRegex("^\\s*<\\s*DataTemplate\\b", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex TrustedRootRegex();

    /// <summary>
    /// 标签名。
    /// </summary>
    [GeneratedRegex("<\\s*/?\\s*([A-Za-z_][\\w:.]*)", RegexOptions.CultureInvariant)]
    private static partial Regex TagNameRegex();

    /// <summary>
    /// XAML 事件属性。
    /// </summary>
    [GeneratedRegex("\\s(Click|Loaded|Tapped|PointerPressed|PointerReleased|KeyDown|KeyUp|GotFocus|LostFocus|Checked|Unchecked|SelectionChanged)\\s*=", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex EventAttrRegex();

    /// <summary>
    /// 用户输入中的 XAML 注入片段。
    /// </summary>
    [GeneratedRegex("<\\s*(DataTemplate|Page|Window|Application|ResourceDictionary)\\b|x:Class\\s*=|XamlReader", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex InjectionRegex();
}
