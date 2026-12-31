// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktDialogCommandBar.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：对话框内容底栏：取消在左、保存或确认在右，首帧即带图标。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Takt.Models.Helpers;
using Takt.Serial.Localization;
using Windows.System;

namespace Takt.Serial.Controls;

/// <summary>
/// 对话框内容底栏命令按钮。
/// </summary>
/// <remarks>
/// 不使用 ContentDialog 自带命令列，避免打开后再对调保存与取消、再补颜色和图标。
/// 取消在左，次按钮居中，保存或确认在右。按钮宽度随文案，MinHeight=36。
/// </remarks>
internal sealed class TaktDialogCommandBar
{
    /// <summary>
    /// 命令按钮最小高度。
    /// </summary>
    private const double CommandMinHeight = 36;

    private Action? _close;
    private Func<bool>? _canAcceptPrimary;

    /// <summary>
    /// 初始化底栏。
    /// </summary>
    /// <param name="footer">
    /// 底栏根。
    /// </param>
    /// <param name="primaryButton">
    /// 保存、确认或主按钮。
    /// </param>
    /// <param name="cancelButton">
    /// 取消按钮；没有则为 null。
    /// </param>
    /// <param name="secondaryButton">
    /// 次按钮；没有则为 null。
    /// </param>
    private TaktDialogCommandBar(
        Grid footer,
        Button primaryButton,
        Button? cancelButton,
        Button? secondaryButton)
    {
        Footer = footer;
        PrimaryButton = primaryButton;
        CancelButton = cancelButton;
        SecondaryButton = secondaryButton;
    }

    /// <summary>
    /// 底栏根。
    /// </summary>
    public Grid Footer { get; }

    /// <summary>
    /// 保存、确认或主按钮。
    /// </summary>
    public Button PrimaryButton { get; }

    /// <summary>
    /// 取消按钮。
    /// </summary>
    public Button? CancelButton { get; }

    /// <summary>
    /// 次按钮。
    /// </summary>
    public Button? SecondaryButton { get; }

    /// <summary>
    /// 用户选择结果。
    /// </summary>
    /// <remarks>
    /// 自定义按钮关闭对话框时 ShowAsync 返回 None，调用方以本结果为准。
    /// Primary=主按钮，Secondary=次按钮，None=取消或关闭。
    /// </remarks>
    public ContentDialogResult Result { get; private set; } = ContentDialogResult.None;

    /// <summary>
    /// 创建底栏。取消在左，次按钮居中，主按钮在右。
    /// </summary>
    /// <param name="primaryText">
    /// 主按钮简体原文。
    /// </param>
    /// <param name="primaryHintKey">
    /// 主按钮提示文本键或已拼好的提示。
    /// </param>
    /// <param name="cancelText">
    /// 取消按钮简体原文；空则不创建取消按钮。
    /// </param>
    /// <param name="cancelHintKey">
    /// 取消按钮提示文本键或已拼好的提示。
    /// </param>
    /// <param name="secondaryText">
    /// 次按钮简体原文；空则不创建次按钮。
    /// </param>
    /// <param name="secondaryHintKey">
    /// 次按钮提示文本键或已拼好的提示。
    /// </param>
    /// <returns>
    /// 已带图标和样式的底栏。
    /// </returns>
    public static TaktDialogCommandBar Create(
        string primaryText,
        string primaryHintKey,
        string? cancelText = "ui.text.cancel.label",
        string cancelHintKey = "ui.text.cancel.hint",
        string? secondaryText = null,
        string? secondaryHintKey = null)
    {
        var footer = new Grid { Margin = new Thickness(0, 24, 0, 0) };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        Button? cancelButton = null;
        if (!TaktStringHelper.IsNullOrWhiteSpace(cancelText))
        {
            cancelButton = CreateCommandButton(
                "btnDialogCancel",
                "CloseButtonStyle",
                cancelText!,
                cancelHintKey,
                HorizontalAlignment.Left);
            footer.Children.Add(cancelButton);
        }

        Button? secondaryButton = null;
        if (!TaktStringHelper.IsNullOrWhiteSpace(secondaryText))
        {
            secondaryButton = CreateCommandButton(
                "btnDialogSecondary",
                "InfoButtonStyle",
                secondaryText!,
                secondaryHintKey ?? string.Empty,
                cancelButton is null ? HorizontalAlignment.Right : HorizontalAlignment.Center);
            Grid.SetColumn(secondaryButton, cancelButton is null ? 2 : 1);
            footer.Children.Add(secondaryButton);
        }

        var primaryButton = CreateCommandButton(
            "btnDialogPrimary",
            "ConfirmButtonStyle",
            primaryText,
            primaryHintKey,
            cancelButton is null && secondaryButton is null
                ? HorizontalAlignment.Center
                : cancelButton is null
                    ? HorizontalAlignment.Left
                    : HorizontalAlignment.Right);
        Grid.SetColumn(primaryButton, cancelButton is null && secondaryButton is null ? 1 : cancelButton is null ? 0 : 2);
        footer.Children.Add(primaryButton);

        return new TaktDialogCommandBar(footer, primaryButton, cancelButton, secondaryButton);
    }

    /// <summary>
    /// 把正文与底栏合成对话框内容。
    /// </summary>
    /// <param name="body">
    /// 对话框正文。
    /// </param>
    /// <param name="bar">
    /// 命令底栏。
    /// </param>
    /// <returns>
    /// 上正文、下底栏的内容根。
    /// </returns>
    public static UIElement Wrap(UIElement body, TaktDialogCommandBar bar)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(bar);
        var root = new Grid();
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(bar.Footer, 1);
        root.Children.Add(body);
        root.Children.Add(bar.Footer);
        return root;
    }

    /// <summary>
    /// 绑定点击与回车。主按钮校验失败时保持打开。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="canAcceptPrimary">
    /// 主按钮提交前校验；返回 false 则不关闭。
    /// </param>
    public void Bind(ContentDialog dialog, Func<bool>? canAcceptPrimary = null)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        Bind(dialog, dialog.Hide, canAcceptPrimary);
    }

    /// <summary>
    /// 把点击与回车绑定到对话框或独立窗口。主按钮校验失败时保持打开。
    /// </summary>
    /// <param name="host">
    /// 接收回车键的宿主元素。
    /// </param>
    /// <param name="close">
    /// 关闭宿主的方法。
    /// </param>
    /// <param name="canAcceptPrimary">
    /// 主按钮提交前校验；返回 false 则不关闭。
    /// </param>
    public void Bind(UIElement host, Action close, Func<bool>? canAcceptPrimary = null)
    {
        ArgumentNullException.ThrowIfNull(host);
        ArgumentNullException.ThrowIfNull(close);
        _close = close;
        _canAcceptPrimary = canAcceptPrimary;
        PrimaryButton.Click += OnPrimaryClick;
        if (CancelButton is not null)
            CancelButton.Click += OnCancelClick;
        if (SecondaryButton is not null)
            SecondaryButton.Click += OnSecondaryClick;
        host.KeyDown += OnHostKeyDown;
    }

    /// <summary>
    /// 把按钮改为靠右紧排，供统一消息框使用。
    /// </summary>
    /// <returns>
    /// 取消、次按钮、主按钮依次靠右排列的按钮行。
    /// </returns>
    public StackPanel ArrangeRight()
    {
        Footer.Children.Clear();
        var row = new StackPanel
        {
            Name = "pnlMessageBoxCommands",
            Orientation = Orientation.Horizontal,
            Spacing = 12,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        foreach (var button in new[] { CancelButton, SecondaryButton, PrimaryButton })
        {
            if (button is null)
                continue;
            button.HorizontalAlignment = HorizontalAlignment.Center;
            row.Children.Add(button);
        }

        return row;
    }

    /// <summary>
    /// 点主按钮后校验并关闭。
    /// </summary>
    /// <param name="sender">
    /// 主按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnPrimaryClick(object sender, RoutedEventArgs e)
        => TryAcceptPrimary();

    /// <summary>
    /// 点取消后关闭。
    /// </summary>
    /// <param name="sender">
    /// 取消按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        Result = ContentDialogResult.None;
        _close?.Invoke();
    }

    /// <summary>
    /// 点次按钮后关闭。
    /// </summary>
    /// <param name="sender">
    /// 次按钮。
    /// </param>
    /// <param name="e">
    /// 点击参数。
    /// </param>
    private void OnSecondaryClick(object sender, RoutedEventArgs e)
    {
        Result = ContentDialogResult.Secondary;
        _close?.Invoke();
    }

    /// <summary>
    /// 回车提交主按钮。
    /// </summary>
    /// <param name="sender">
    /// 宿主元素。
    /// </param>
    /// <param name="args">
    /// 按键参数。
    /// </param>
    private void OnHostKeyDown(object sender, KeyRoutedEventArgs args)
    {
        if (args.Key != VirtualKey.Enter)
            return;

        TryAcceptPrimary();
        args.Handled = true;
    }

    /// <summary>
    /// 校验通过后关闭宿主并记为主按钮结果。
    /// </summary>
    private void TryAcceptPrimary()
    {
        if (_canAcceptPrimary is not null && !_canAcceptPrimary())
            return;

        Result = ContentDialogResult.Primary;
        _close?.Invoke();
    }

    /// <summary>
    /// 创建带图标的命令按钮。
    /// </summary>
    /// <param name="name">
    /// 控件名。
    /// </param>
    /// <param name="styleKey">
    /// 样式资源键。
    /// </param>
    /// <param name="sourceText">
    /// 简体原文或已拼好的按钮文案。
    /// </param>
    /// <param name="hintKey">
    /// 提示文本键或已拼好的提示。
    /// </param>
    /// <param name="alignment">
    /// 水平对齐。
    /// </param>
    /// <returns>
    /// 命令按钮。
    /// </returns>
    private static Button CreateCommandButton(
        string name,
        string styleKey,
        string sourceText,
        string hintKey,
        HorizontalAlignment alignment)
    {
        var text = TaktLocalizer.T(sourceText);
        var button = new Button
        {
            Name = name,
            Content = text,
            MinWidth = 0,
            MinHeight = CommandMinHeight,
            HorizontalAlignment = alignment,
            VerticalAlignment = VerticalAlignment.Center
        };
        if (Application.Current?.Resources.TryGetValue(styleKey, out var styleObj) == true
            && styleObj is Style style)
            button.Style = style;

        TaktButtonIcons.Apply(button, text);
        var hintFallback = TaktLocalizer.T(sourceText);
        ToolTipService.SetToolTip(
            button,
            TaktStringHelper.IsNullOrWhiteSpace(hintKey)
                ? hintFallback
                : TaktLocalizer.T(hintKey));
        return button;
    }
}
