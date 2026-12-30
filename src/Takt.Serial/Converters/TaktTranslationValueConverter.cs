// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Converters
// 文件名称：TaktTranslationValueConverter.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按语言代码读取翻译键汇总行的翻译值。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Data;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Converters;

/// <summary>
/// 翻译键汇总行到指定语言翻译值的转换。
/// </summary>
/// <remarks>
/// ConverterParameter 为语言代码，例如 zh-CN。
/// </remarks>
public sealed class TaktTranslationValueConverter : IValueConverter
{
    /// <summary>
    /// 读取指定语言的翻译值。
    /// </summary>
    /// <param name="value">
    /// 翻译键汇总行。
    /// </param>
    /// <param name="targetType">
    /// 目标类型。
    /// </param>
    /// <param name="parameter">
    /// 语言代码。
    /// </param>
    /// <param name="culture">
    /// 语言。
    /// </param>
    /// <returns>
    /// 翻译值；没有则为空字符串。
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, string culture)
    {
        if (value is TaktTranslationKeyRow row && parameter is string code)
            return row.GetValue(code);
        return string.Empty;
    }

    /// <summary>
    /// 不支持回写。
    /// </summary>
    /// <param name="value">
    /// 显示值。
    /// </param>
    /// <param name="targetType">
    /// 目标类型。
    /// </param>
    /// <param name="parameter">
    /// 转换参数。
    /// </param>
    /// <param name="culture">
    /// 语言。
    /// </param>
    /// <returns>
    /// 始终抛出。
    /// </returns>
    public object ConvertBack(object value, Type targetType, object parameter, string culture)
        => throw new NotSupportedException();
}
