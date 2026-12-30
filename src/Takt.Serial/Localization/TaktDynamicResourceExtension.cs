// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Localization
// 文件名称：TaktDynamicResourceExtension.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：WinUI 运行时语言 DynamicResource 标记扩展。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;

namespace Takt.Serial.Localization;

/// <summary>
/// 运行时语言资源标记。
/// </summary>
/// <remarks>
/// WinUI 没有 WPF 的 DynamicResource。
/// 本标记在解析时写入当前语言文案，语言字典替换后回写同一目标属性。
/// 可用于 DataGridColumn.Header 等非 FrameworkElement 属性。
/// </remarks>
[MarkupExtensionReturnType(ReturnType = typeof(string))]
public sealed class TaktDynamicResourceExtension : MarkupExtension
{
    /// <summary>
    /// 构造空标记，供 XAML 再设置 Key。
    /// </summary>
    public TaktDynamicResourceExtension()
    {
    }

    /// <summary>
    /// 按翻译键构造标记。
    /// </summary>
    /// <param name="key">
    /// 至少三段的全小写英文翻译键。
    /// </param>
    public TaktDynamicResourceExtension(string key)
    {
        Key = key;
    }

    /// <summary>
    /// 翻译键。
    /// </summary>
    /// <remarks>
    /// 键为 ui.text.* 这类英文标识，不含中文。
    /// </remarks>
    public string Key { get; set; } = string.Empty;

    /// <summary>
    /// 返回当前语言文案。
    /// </summary>
    /// <returns>
    /// 当前语言文案。
    /// </returns>
    protected override object ProvideValue()
        => TaktCultureDictionary.Get(Key);

    /// <summary>
    /// 登记目标属性并返回当前语言文案。
    /// </summary>
    /// <param name="serviceProvider">
    /// XAML 服务。
    /// </param>
    /// <returns>
    /// 当前语言文案。
    /// </returns>
    protected override object ProvideValue(IXamlServiceProvider serviceProvider)
    {
        var value = TaktCultureDictionary.Get(Key);
        if (serviceProvider.GetService(typeof(IProvideValueTarget)) is IProvideValueTarget target)
            TaktCultureDictionary.Bind(target.TargetObject, target.TargetProperty, Key);
        return value;
    }
}
