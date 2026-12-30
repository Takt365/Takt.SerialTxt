// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktBoundCount.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：把表格已选行数写回 TwoWay 绑定源。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Reflection;
using Microsoft.UI.Xaml;
using Takt.Models.Helpers;

namespace Takt.Serial.Controls;

/// <summary>
/// 已选行数回写。
/// </summary>
/// <remarks>
/// WinUI 的 SetValue 会拆掉 TwoWay 绑定。表格内部改行数时必须写绑定源，不能直接 SetValue。
/// </remarks>
internal static class TaktBoundCount
{
    /// <summary>
    /// 把已选行数写回绑定源。
    /// </summary>
    /// <param name="target">
    /// 表格控件。
    /// </param>
    /// <param name="property">
    /// 已选行数依赖属性。
    /// </param>
    /// <param name="count">
    /// 当前已选行数。
    /// </param>
    /// <remarks>
    /// 有 TwoWay 绑定时只改 ViewModel 属性，由绑定把行数送回表格。
    /// 没有绑定或找不到可写整型属性时，才写依赖属性本地值。
    /// </remarks>
    public static void Push(FrameworkElement target, DependencyProperty property, int count)
    {
        var expression = target.GetBindingExpression(property);
        var path = expression?.ParentBinding?.Path?.Path;
        if (!TaktStringHelper.IsNullOrWhiteSpace(path) && target.DataContext is not null)
        {
            var info = target.DataContext.GetType().GetProperty(path, BindingFlags.Instance | BindingFlags.Public);
            if (info is not null && info.CanWrite && info.PropertyType == typeof(int))
            {
                if (!Equals(info.GetValue(target.DataContext), count))
                    info.SetValue(target.DataContext, count);
                return;
            }
        }

        if ((int)target.GetValue(property) != count)
            target.SetValue(property, count);
    }

    /// <summary>
    /// 把已选行写回绑定源。
    /// </summary>
    /// <param name="target">
    /// 表格控件。
    /// </param>
    /// <param name="property">
    /// 已选行依赖属性。
    /// </param>
    /// <param name="items">
    /// 当前已选行。
    /// </param>
    /// <remarks>
    /// 有 TwoWay 绑定时只改 ViewModel 属性，由绑定把已选行送回表格。
    /// 没有绑定或找不到可写列表属性时，才写依赖属性本地值。
    /// </remarks>
    public static void PushItems(FrameworkElement target, DependencyProperty property, IReadOnlyList<object> items)
    {
        var expression = target.GetBindingExpression(property);
        var path = expression?.ParentBinding?.Path?.Path;
        if (!TaktStringHelper.IsNullOrWhiteSpace(path) && target.DataContext is not null)
        {
            var info = target.DataContext.GetType().GetProperty(path, BindingFlags.Instance | BindingFlags.Public);
            if (info is not null && info.CanWrite)
            {
                info.SetValue(target.DataContext, Snapshot(items));
                return;
            }
        }

        target.SetValue(property, Snapshot(items));
    }

    /// <summary>
    /// 复制为 List，避免 object[] 无法写回 IVectorView 绑定。
    /// </summary>
    /// <param name="items">
    /// 当前已选行。
    /// </param>
    /// <returns>
    /// 可绑定的列表快照。
    /// </returns>
    private static List<object> Snapshot(IReadOnlyList<object> items)
        => items as List<object> ?? [.. items];
}
