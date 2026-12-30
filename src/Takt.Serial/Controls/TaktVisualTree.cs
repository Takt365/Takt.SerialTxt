// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktVisualTree.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：可视树先序遍历与查找，避免环与递归撑爆调用栈。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;

namespace Takt.Serial.Controls;

/// <summary>
/// 可视树遍历。
/// </summary>
/// <remarks>
/// 使用已访问集合切断环，使用显式栈代替递归。
/// </remarks>
internal static class TaktVisualTree
{
    /// <summary>
    /// 先序遍历根节点及其子孙。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="visit">
    /// 访问回调；返回 false 时停止整次遍历。
    /// </param>
    public static void Walk(DependencyObject? root, Func<DependencyObject, bool> visit)
    {
        ArgumentNullException.ThrowIfNull(visit);
        if (root is null)
            return;

        var visited = new HashSet<DependencyObject>();
        var stack = new Stack<DependencyObject>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            if (!visited.Add(node))
                continue;
            if (!visit(node))
                return;

            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = count - 1; i >= 0; i--)
                stack.Push(VisualTreeHelper.GetChild(node, i));
        }
    }

    /// <summary>
    /// 先序遍历逻辑子节点，并补上已生成的可视子节点。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="visit">
    /// 访问回调；返回 false 时停止整次遍历。
    /// </param>
    /// <remarks>
    /// 对话框尚未显示时可视树还没生成。逻辑子节点在创建时就存在，必须先译好。
    /// </remarks>
    public static void WalkContent(DependencyObject? root, Func<DependencyObject, bool> visit)
    {
        ArgumentNullException.ThrowIfNull(visit);
        if (root is null)
            return;

        var visited = new HashSet<DependencyObject>();
        var stack = new Stack<DependencyObject>();
        stack.Push(root);
        while (stack.Count > 0)
        {
            var node = stack.Pop();
            if (!visited.Add(node))
                continue;
            if (!visit(node))
                return;

            var count = VisualTreeHelper.GetChildrenCount(node);
            for (var i = count - 1; i >= 0; i--)
                stack.Push(VisualTreeHelper.GetChild(node, i));

            if (node is Panel panel)
            {
                for (var i = panel.Children.Count - 1; i >= 0; i--)
                    stack.Push(panel.Children[i]);
            }

            if (node is ContentControl { Content: DependencyObject content })
                stack.Push(content);
            if (node is UserControl { Content: DependencyObject userContent })
                stack.Push(userContent);
            if (node is ContentPresenter { Content: DependencyObject presenterContent })
                stack.Push(presenterContent);
            if (node is Border { Child: { } child })
                stack.Push(child);
            if (node is ItemsControl items)
            {
                for (var i = items.Items.Count - 1; i >= 0; i--)
                {
                    if (items.Items[i] is DependencyObject item)
                        stack.Push(item);
                }
            }
        }
    }

    /// <summary>
    /// 先序查找第一个命中节点。
    /// </summary>
    /// <typeparam name="TNode">
    /// 命中结果类型。
    /// </typeparam>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="selector">
    /// 命中时返回结果，未命中返回 null。
    /// </param>
    /// <returns>
    /// 第一个命中结果；没有则为 null。
    /// </returns>
    public static TNode? Find<TNode>(DependencyObject? root, Func<DependencyObject, TNode?> selector)
        where TNode : class
    {
        ArgumentNullException.ThrowIfNull(selector);
        TNode? found = null;
        Walk(root, node =>
        {
            found = selector(node);
            return found is null;
        });
        return found;
    }
}
