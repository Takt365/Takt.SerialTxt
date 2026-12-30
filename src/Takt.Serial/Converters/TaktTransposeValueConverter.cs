// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Converters
// 文件名称：TaktTransposeValueConverter.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按转置列键读取转置行的单元格文本。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml.Data;
using Takt.Serial.ViewModels;

namespace Takt.Serial.Converters;

/// <summary>
/// 转置行到指定转置列文本的转换。
/// </summary>
/// <remarks>
/// ConverterParameter 为转置列键，例如 C0。
/// </remarks>
public sealed class TaktTransposeValueConverter : IValueConverter
{
    /// <summary>
    /// 读取指定转置列的单元格文本。
    /// </summary>
    /// <param name="value">
    /// 转置行。
    /// </param>
    /// <param name="targetType">
    /// 目标类型。
    /// </param>
    /// <param name="parameter">
    /// 转置列键。
    /// </param>
    /// <param name="culture">
    /// 语言。
    /// </param>
    /// <returns>
    /// 单元格文本；没有则为空字符串。
    /// </returns>
    public object Convert(object value, Type targetType, object parameter, string culture)
    {
        if (value is TaktTransposeRow row && parameter is string key)
            return row.GetValue(key);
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
