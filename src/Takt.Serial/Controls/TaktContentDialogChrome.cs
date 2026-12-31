// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktContentDialogChrome.cs
// 创建时间：2026-12-24
// 创建人：Takt365(Cursor AI)
// 功能描述：ContentDialog 标题栏：标题靠左，关闭靠右，同一行 48×48。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Helpers;
using Takt.Serial.Localization;
using Windows.Foundation;

namespace Takt.Serial.Controls;

/// <summary>
/// ContentDialog 标题栏关闭。
/// </summary>
/// <remarks>
/// 统一消息框以外的对话框共用高级查询同一套关闭：紧靠右上角，48×48，距上边 0，距右边 0。
/// 标题与关闭同一行，标题靠左，关闭靠右。默认透明，滑过才是红色。文案为关闭的底部命令按钮去掉，取消按钮保留。
/// </remarks>
internal static class TaktContentDialogChrome
{
    /// <summary>
    /// 主窗体系统关闭按钮边长。
    /// </summary>
    /// <remarks>
    /// 与 Tall 标题栏高度一致，单位像素。
    /// </remarks>
    private const double CaptionCloseSize = 48;

    /// <summary>
    /// 标题栏关闭按钮距对话框右上角的右边距。
    /// </summary>
    /// <remarks>
    /// 紧靠右上角，距右边 0。
    /// </remarks>
    private const double CaptionCloseRightInset = 0;

    /// <summary>
    /// 内容区默认内边距。
    /// </summary>
    private const double ContentPadding = 24;

    /// <summary>
    /// 标题栏关闭按钮名称。
    /// </summary>
    private const string CaptionCloseName = "btnContentDialogClose";

    /// <summary>
    /// 是否已挂钩标题栏关闭。
    /// </summary>
    private static readonly DependencyProperty AttachedProperty =
        DependencyProperty.RegisterAttached(
            "Attached",
            typeof(bool),
            typeof(TaktContentDialogChrome),
            new PropertyMetadata(false));

    /// <summary>
    /// 布局回调，关闭时用于取消挂钩。
    /// </summary>
    private static readonly DependencyProperty LayoutHandlerProperty =
        DependencyProperty.RegisterAttached(
            "LayoutHandler",
            typeof(EventHandler<object>),
            typeof(TaktContentDialogChrome),
            new PropertyMetadata(null));

    /// <summary>
    /// 是否不使用标题栏关闭。
    /// </summary>
    private static readonly DependencyProperty ExcludedProperty =
        DependencyProperty.RegisterAttached(
            "Excluded",
            typeof(bool),
            typeof(TaktContentDialogChrome),
            new PropertyMetadata(false));

    /// <summary>
    /// 标记对话框不使用右上角关闭。
    /// </summary>
    /// <param name="dialog">
    /// 统一消息框。
    /// </param>
    /// <remarks>
    /// 须在套用主题与显示之前调用。
    /// </remarks>
    public static void Exclude(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        dialog.SetValue(ExcludedProperty, true);
    }

    /// <summary>
    /// 给对话框挂上右上角关闭，并去掉单独的底部关闭按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    public static void Attach(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        if (dialog.GetValue(ExcludedProperty) is true)
            return;

        HideStandaloneCloseButton(dialog);
        if (dialog.GetValue(AttachedProperty) is true)
            return;

        EventHandler<object> layoutHandler = (_, _) => ApplyChrome(dialog);
        dialog.SetValue(AttachedProperty, true);
        dialog.SetValue(LayoutHandlerProperty, layoutHandler);
        dialog.Opened += OnDialogOpened;
        dialog.LayoutUpdated += layoutHandler;
        dialog.SizeChanged += OnDialogSizeChanged;
        dialog.Closed += OnDialogClosed;
    }

    /// <summary>
    /// 对话框打开后放置关闭按钮。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="args">
    /// 打开参数。
    /// </param>
    private static void OnDialogOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        ApplyChrome(sender);
        sender.DispatcherQueue?.TryEnqueue(DispatcherQueuePriority.Low, () => ApplyChrome(sender));
    }

    /// <summary>
    /// 对话框尺寸变化后重新对齐关闭按钮。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="e">
    /// 尺寸参数。
    /// </param>
    private static void OnDialogSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is ContentDialog dialog)
            ApplyChrome(dialog);
    }

    /// <summary>
    /// 对话框关闭后取消挂钩。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private static void OnDialogClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
    {
        sender.Opened -= OnDialogOpened;
        sender.SizeChanged -= OnDialogSizeChanged;
        sender.Closed -= OnDialogClosed;
        if (sender.GetValue(LayoutHandlerProperty) is EventHandler<object> layoutHandler)
            sender.LayoutUpdated -= layoutHandler;

        sender.ClearValue(LayoutHandlerProperty);
        sender.SetValue(AttachedProperty, false);
    }

    /// <summary>
    /// 套用标题栏关闭、内容上边距，并再次去掉底部关闭按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    private static void ApplyChrome(ContentDialog dialog)
    {
        try
        {
            HideStandaloneCloseButton(dialog);
            ReserveCaptionCloseSpace(dialog);
            PlaceCaptionClose(dialog);
        }
        catch (Exception)
        {
        }
    }

    /// <summary>
    /// 去掉文案为关闭的底部命令按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 取消仍留在命令栏。关闭改由右上角标题栏按钮完成。
    /// </remarks>
    private static void HideStandaloneCloseButton(ContentDialog dialog)
    {
        if (!IsCloseLabel(dialog.CloseButtonText))
            return;

        dialog.CloseButtonText = string.Empty;
        if (dialog.DefaultButton != ContentDialogButton.Close)
            return;

        dialog.DefaultButton = TaktStringHelper.IsNullOrWhiteSpace(dialog.PrimaryButtonText)
            ? ContentDialogButton.None
            : ContentDialogButton.Primary;
    }

    /// <summary>
    /// 判断关闭按钮文案是否为关闭。
    /// </summary>
    /// <param name="text">
    /// 关闭按钮文案。
    /// </param>
    /// <returns>
    /// 原文、译文或关闭时为 true。取消返回 false。
    /// </returns>
    private static bool IsCloseLabel(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return false;

        var value = text.Trim();
        if (string.Equals(value, "ui.text.close.message", StringComparison.Ordinal)
            || string.Equals(value, "ui.text.close.label", StringComparison.Ordinal)
            || string.Equals(value, "Close", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "ui.text.close.label", StringComparison.Ordinal))
        {
            return true;
        }

        var translated = TaktLocalizer.T("ui.text.close.message");
        if (string.Equals(value, translated, StringComparison.Ordinal))
            return true;

        var keyed = TaktLocalizer.Key("ui.text.close.message");
        return string.Equals(value, keyed, StringComparison.Ordinal);
    }

    /// <summary>
    /// 让标题与右上角关闭同一行，标题靠左，关闭靠右。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 内容区上边距为 0，标题行高 48，与关闭按钮平齐。左右下内边距保持 24。
    /// </remarks>
    private static void ReserveCaptionCloseSpace(ContentDialog dialog)
    {
        var scroller = FindNamedPart(dialog, root => FindNamedScrollViewer(root, "ContentScrollViewer"));
        if (scroller?.Content is not Grid contentGrid)
            return;

        var padding = contentGrid.Padding;
        if (padding.Top != 0
            || padding.Left != ContentPadding
            || padding.Right != ContentPadding
            || padding.Bottom != ContentPadding)
        {
            contentGrid.Padding = new Thickness(ContentPadding, 0, ContentPadding, ContentPadding);
        }

        var title = FindNamedPart(dialog, root => FindNamedContentControl(root, "Title"));
        if (title is null)
            return;

        title.HorizontalAlignment = HorizontalAlignment.Left;
        title.VerticalAlignment = VerticalAlignment.Center;
        title.VerticalContentAlignment = VerticalAlignment.Center;
        title.MinHeight = CaptionCloseSize;
        title.Margin = new Thickness(0, 0, CaptionCloseSize, 0);
    }

    /// <summary>
    /// 把关闭按钮放到对话框窗体右上角，与主窗体系统关闭同一位置。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 关闭按钮挂在 LayoutRoot 上，按对话框卡片 BackgroundElement 的右上角定位。
    /// 尺寸 48×48，距上边 0，距右边 0。CaptionCloseButtonStyle 默认透明，滑过才是红色。
    /// </remarks>
    private static void PlaceCaptionClose(ContentDialog dialog)
    {
        var layout = FindLayoutRoot(dialog);
        var card = FindBackgroundElement(dialog);
        if (layout is null || card is null)
            return;
        if (layout.ActualWidth <= 0 || card.ActualWidth <= 0 || card.ActualHeight <= 0)
            return;

        var close = FindCaptionClose(layout);
        if (close is null)
        {
            close = CreateCaptionClose(dialog);
            layout.Children.Add(close);
        }

        Point origin;
        try
        {
            origin = card.TransformToVisual(layout).TransformPoint(new Point(0, 0));
        }
        catch (Exception)
        {
            return;
        }

        close.HorizontalAlignment = HorizontalAlignment.Left;
        close.VerticalAlignment = VerticalAlignment.Top;
        close.Margin = new Thickness(
            origin.X + card.ActualWidth - CaptionCloseSize - CaptionCloseRightInset,
            origin.Y,
            0,
            0);
        Canvas.SetZIndex(close, 100);
    }

    /// <summary>
    /// 创建标题栏关闭按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <returns>
    /// 标题栏关闭按钮。
    /// </returns>
    /// <remarks>
    /// 默认透明，滑过才是红色。
    /// </remarks>
    private static Button CreateCaptionClose(ContentDialog dialog)
    {
        var close = new Button
        {
            Name = CaptionCloseName,
            MinWidth = CaptionCloseSize,
            MinHeight = CaptionCloseSize,
            Width = CaptionCloseSize,
            Height = CaptionCloseSize,
            Padding = new Thickness(0)
        };
        if (Application.Current?.Resources.TryGetValue("CaptionCloseButtonStyle", out var styleObj) == true
            && styleObj is Style style)
        {
            close.Style = style;
        }

        close.Padding = new Thickness(0);
        close.HorizontalAlignment = HorizontalAlignment.Left;
        close.VerticalAlignment = VerticalAlignment.Top;
        close.Content = new FontIcon
        {
            Glyph = "\uE711",
            FontSize = 16
        };
        ToolTipService.SetToolTip(close, TaktLocalizer.Key("ui.text.close.message"));
        close.Click += (_, _) => dialog.Hide();
        return close;
    }

    /// <summary>
    /// 在对话框窗体上查找已放置的关闭按钮。
    /// </summary>
    /// <param name="host">
    /// 对话框 LayoutRoot。
    /// </param>
    /// <returns>
    /// 关闭按钮；尚未放置时为 null。
    /// </returns>
    private static Button? FindCaptionClose(Grid host)
    {
        foreach (var child in host.Children)
        {
            if (child is Button button && string.Equals(button.Name, CaptionCloseName, StringComparison.Ordinal))
                return button;
        }

        return null;
    }

    /// <summary>
    /// 查找对话框弹出层 LayoutRoot。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <returns>
    /// LayoutRoot；模板尚未展开时为 null。
    /// </returns>
    private static Grid? FindLayoutRoot(ContentDialog dialog)
        => FindNamedPart(dialog, FindDialogLayoutRoot);

    /// <summary>
    /// 查找对话框卡片 BackgroundElement。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <returns>
    /// BackgroundElement；模板尚未展开时为 null。
    /// </returns>
    private static Border? FindBackgroundElement(ContentDialog dialog)
        => FindNamedPart(dialog, root => FindNamedBorder(root, "BackgroundElement"));

    /// <summary>
    /// 在当前对话框模板中查找部件。
    /// </summary>
    /// <typeparam name="TPart">
    /// 部件类型。
    /// </typeparam>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="finder">
    /// 在指定根上查找部件。
    /// </param>
    /// <returns>
    /// 找到的部件；没有则为 null。
    /// </returns>
    /// <remarks>
    /// 先查对话框自身，再查打开的弹出层。WinUI 弹出层可视父链不一定包含 ContentDialog。
    /// </remarks>
    private static TPart? FindNamedPart<TPart>(ContentDialog dialog, Func<DependencyObject, TPart?> finder)
        where TPart : class
    {
        var found = AcceptDialogPart(finder(dialog), dialog);
        if (found is not null)
            return found;
        if (dialog.XamlRoot is null)
            return null;

        try
        {
            foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(dialog.XamlRoot))
            {
                if (popup.Child is null)
                    continue;

                found = AcceptDialogPart(finder(popup.Child), dialog);
                if (found is not null)
                    return found;
            }
        }
        catch (Exception)
        {
            return null;
        }

        return null;
    }

    /// <summary>
    /// 确认部件属于当前对话框。
    /// </summary>
    /// <typeparam name="TPart">
    /// 部件类型。
    /// </typeparam>
    /// <param name="part">
    /// 候选部件。
    /// </param>
    /// <param name="dialog">
    /// 当前对话框。
    /// </param>
    /// <returns>
    /// 属于当前对话框时返回该部件，否则为 null。
    /// </returns>
    private static TPart? AcceptDialogPart<TPart>(TPart? part, ContentDialog dialog)
        where TPart : class
    {
        if (part is not DependencyObject node)
            return null;
        return IsPartOfDialog(node, dialog) ? part : null;
    }

    /// <summary>
    /// 判断节点是否属于当前对话框。
    /// </summary>
    /// <param name="node">
    /// 候选部件。
    /// </param>
    /// <param name="dialog">
    /// 当前对话框。
    /// </param>
    /// <returns>
    /// 祖先链上能走到该对话框，或弹出层未挂到任何 ContentDialog 时为 true。
    /// </returns>
    /// <remarks>
    /// WinUI 弹出层部件的可视父链不一定包含 ContentDialog。同一时刻只允许一个对话框。
    /// </remarks>
    private static bool IsPartOfDialog(DependencyObject node, ContentDialog dialog)
    {
        DependencyObject? current = node;
        while (current is not null)
        {
            if (ReferenceEquals(current, dialog))
                return true;
            if (current is ContentDialog other && !ReferenceEquals(other, dialog))
                return false;
            current = VisualTreeHelper.GetParent(current);
        }

        return true;
    }

    /// <summary>
    /// 查找承载 BackgroundElement 的对话框 LayoutRoot。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <returns>
    /// 对话框 LayoutRoot；没有则为 null。
    /// </returns>
    /// <remarks>
    /// 其他控件模板也有名为 LayoutRoot 的网格，必须同时包含 BackgroundElement 才是对话框窗体。
    /// </remarks>
    private static Grid? FindDialogLayoutRoot(DependencyObject root)
        => TaktVisualTree.Find<Grid>(
            root,
            current => current is Grid grid
                && string.Equals(grid.Name, "LayoutRoot", StringComparison.Ordinal)
                && FindNamedBorder(grid, "BackgroundElement") is not null
                ? grid
                : null);

    /// <summary>
    /// 按名称查找边框。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="name">
    /// 边框名称。
    /// </param>
    /// <returns>
    /// 找到的边框；没有则为 null。
    /// </returns>
    private static Border? FindNamedBorder(DependencyObject root, string name)
        => TaktVisualTree.Find<Border>(
            root,
            current => current is Border border && string.Equals(border.Name, name, StringComparison.Ordinal)
                ? border
                : null);

    /// <summary>
    /// 按名称查找滚动视图。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="name">
    /// 滚动视图名称。
    /// </param>
    /// <returns>
    /// 找到的滚动视图；没有则为 null。
    /// </returns>
    private static ScrollViewer? FindNamedScrollViewer(DependencyObject root, string name)
        => TaktVisualTree.Find<ScrollViewer>(
            root,
            current => current is ScrollViewer viewer && string.Equals(viewer.Name, name, StringComparison.Ordinal)
                ? viewer
                : null);

    /// <summary>
    /// 按名称查找内容控件。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <param name="name">
    /// 内容控件名称。
    /// </param>
    /// <returns>
    /// 找到的内容控件；没有则为 null。
    /// </returns>
    private static ContentControl? FindNamedContentControl(DependencyObject root, string name)
        => TaktVisualTree.Find<ContentControl>(
            root,
            current => current is ContentControl control && string.Equals(control.Name, name, StringComparison.Ordinal)
                ? control
                : null);
}
