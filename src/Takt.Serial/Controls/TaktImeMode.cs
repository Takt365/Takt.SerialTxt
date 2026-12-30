// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktImeMode.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：输入框 ImeMode，只接受半角英文。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Runtime.InteropServices;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using WinRT.Interop;
using Takt.Serial.Services;
using Takt.Models.Helpers;

namespace Takt.Serial.Controls;

/// <summary>
/// 输入框半角英文输入。
/// </summary>
/// <remarks>
/// WinUI 没有 WinForms ImeMode。聚焦时关闭输入法并切到半角字母数字。
/// 新输入只保留半角英文、数字和半角符号。框内已有的非半角文本在未改动时保留。
/// </remarks>
public static class TaktImeMode
{
    /// <summary>
    /// 是否对输入框启用半角英文。
    /// </summary>
    public static readonly DependencyProperty HalfWidthEnglishProperty =
        DependencyProperty.RegisterAttached(
            "HalfWidthEnglish",
            typeof(bool),
            typeof(TaktImeMode),
            new PropertyMetadata(false, OnHalfWidthEnglishChanged));

    /// <summary>
    /// 已挂接半角英文处理的输入框。
    /// </summary>
    private static readonly DependencyProperty AttachedProperty =
        DependencyProperty.RegisterAttached(
            "Attached",
            typeof(bool),
            typeof(TaktImeMode),
            new PropertyMetadata(false));

    /// <summary>
    /// 输入框上一次接受的文本。
    /// </summary>
    private static readonly DependencyProperty AcceptedTextProperty =
        DependencyProperty.RegisterAttached(
            "AcceptedText",
            typeof(string),
            typeof(TaktImeMode),
            new PropertyMetadata(string.Empty));

    /// <summary>
    /// 正在回写过滤后的文本。
    /// </summary>
    private static readonly DependencyProperty NormalizingProperty =
        DependencyProperty.RegisterAttached(
            "Normalizing",
            typeof(bool),
            typeof(TaktImeMode),
            new PropertyMetadata(false));

    /// <summary>
    /// 已挂接扫描的窗口。
    /// </summary>
    private static readonly HashSet<Window> Windows = [];

    /// <summary>
    /// IME Native 转换。
    /// </summary>
    /// <remarks>
    /// 取值 IME_CMODE_NATIVE = 0x0001。
    /// </remarks>
    private const int ImeCmodeNative = 0x0001;

    /// <summary>
    /// IME 全角转换。
    /// </summary>
    /// <remarks>
    /// 取值 IME_CMODE_FULLSHAPE = 0x0008。
    /// </remarks>
    private const int ImeCmodeFullShape = 0x0008;

    /// <summary>
    /// 读取是否启用半角英文。
    /// </summary>
    /// <param name="element">
    /// 输入框。
    /// </param>
    /// <returns>
    /// true=启用。
    /// </returns>
    public static bool GetHalfWidthEnglish(DependencyObject element)
        => (bool)element.GetValue(HalfWidthEnglishProperty);

    /// <summary>
    /// 设置是否启用半角英文。
    /// </summary>
    /// <param name="element">
    /// 输入框。
    /// </param>
    /// <param name="value">
    /// true=启用。
    /// </param>
    public static void SetHalfWidthEnglish(DependencyObject element, bool value)
        => element.SetValue(HalfWidthEnglishProperty, value);

    /// <summary>
    /// 窗口注册后扫描其中的输入框。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    public static void Attach(Window window)
    {
        ArgumentNullException.ThrowIfNull(window);
        if (!Windows.Add(window))
            return;

        window.Activated += OnWindowActivated;
        window.Closed += OnWindowClosed;
        if (TryGetContent(window) is FrameworkElement root)
        {
            root.Loaded += OnRootLoaded;
            root.GettingFocus += OnRootGettingFocus;
        }

        ScanWindow(window);
    }

    /// <summary>
    /// 窗口激活时扫描输入框。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 激活参数。
    /// </param>
    private static void OnWindowActivated(object sender, WindowActivatedEventArgs args)
    {
        if (sender is Window window)
            ScanWindow(window);
    }

    /// <summary>
    /// 窗口关闭后停止扫描。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private static void OnWindowClosed(object sender, WindowEventArgs args)
    {
        if (sender is not Window window)
            return;

        var root = TryGetContent(window) as FrameworkElement;
        Windows.Remove(window);
        window.Activated -= OnWindowActivated;
        window.Closed -= OnWindowClosed;
        if (root is not null)
        {
            root.Loaded -= OnRootLoaded;
            root.GettingFocus -= OnRootGettingFocus;
        }
    }

    /// <summary>
    /// 窗口内容载入后扫描输入框。
    /// </summary>
    /// <param name="sender">
    /// 窗口内容。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private static void OnRootLoaded(object sender, RoutedEventArgs e)
        => ScanFromRoot(sender);

    /// <summary>
    /// 输入框获得焦点时挂接半角英文，并扫描弹出层。
    /// </summary>
    /// <param name="sender">
    /// 窗口内容。
    /// </param>
    /// <param name="args">
    /// 焦点参数。
    /// </param>
    private static void OnRootGettingFocus(UIElement sender, GettingFocusEventArgs args)
    {
        if (args.NewFocusedElement is DependencyObject node)
            AttachInput(node);
        ScanFromRoot(sender);
    }

    /// <summary>
    /// 从窗口内容定位窗口并扫描。
    /// </summary>
    /// <param name="sender">
    /// 窗口内容。
    /// </param>
    private static void ScanFromRoot(object sender)
    {
        foreach (var window in Windows)
        {
            if (ReferenceEquals(TryGetContent(window), sender))
            {
                ScanWindow(window);
                return;
            }
        }
    }

    /// <summary>
    /// 样式启用半角英文时挂接输入框。
    /// </summary>
    /// <param name="d">
    /// 依赖对象。
    /// </param>
    /// <param name="e">
    /// 属性变更。
    /// </param>
    private static void OnHalfWidthEnglishChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is true)
            AttachInput(d);
    }

    /// <summary>
    /// 扫描窗口内容和已打开弹出层中的输入框。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    private static void ScanWindow(Window window)
    {
        if (!Windows.Contains(window))
            return;

        try
        {
            if (window.Content is DependencyObject content)
                Scan(content);

            if (window.Content is not FrameworkElement root || root.XamlRoot is null)
                return;

            foreach (var popup in VisualTreeHelper.GetOpenPopupsForXamlRoot(root.XamlRoot))
            {
                if (popup.Child is not null)
                    Scan(popup.Child);
            }
        }
        catch (COMException)
        {
            Windows.Remove(window);
        }
    }

    /// <summary>
    /// 读取窗口内容。窗口已关闭时返回 null。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    /// <returns>
    /// 窗口内容；已关闭时为 null。
    /// </returns>
    private static UIElement? TryGetContent(Window window)
    {
        if (!Windows.Contains(window))
            return null;

        try
        {
            return window.Content;
        }
        catch (COMException)
        {
            Windows.Remove(window);
            return null;
        }
    }

    /// <summary>
    /// 递归挂接可视树中的输入框。
    /// </summary>
    /// <param name="node">
    /// 起始节点。
    /// </param>
    private static void Scan(DependencyObject node)
    {
        TaktVisualTree.Walk(node, current =>
        {
            AttachInput(current);
            return true;
        });
    }

    /// <summary>
    /// 给 TextBox 或 PasswordBox 挂接半角英文。
    /// </summary>
    /// <param name="node">
    /// 候选节点。
    /// </param>
    private static void AttachInput(DependencyObject node)
    {
        if (node.GetValue(AttachedProperty) is true)
            return;

        if (node is TextBox box)
        {
            node.SetValue(AttachedProperty, true);
            node.SetValue(AcceptedTextProperty, box.Text ?? string.Empty);
            ApplyInputScope(box);
            box.GotFocus += OnTextBoxGotFocus;
            box.KeyUp += OnTextBoxKeyUp;
            box.BeforeTextChanging += OnBeforeTextChanging;
            box.TextChanged += OnTextChanged;
            return;
        }

        if (node is PasswordBox password)
        {
            node.SetValue(AttachedProperty, true);
            node.SetValue(AcceptedTextProperty, password.Password ?? string.Empty);
            password.GotFocus += OnPasswordGotFocus;
            password.KeyUp += OnPasswordKeyUp;
            password.PasswordChanged += OnPasswordChanged;
        }
    }

    /// <summary>
    /// 未指定输入范围时使用半角字母数字。
    /// </summary>
    /// <param name="box">
    /// 文本框。
    /// </param>
    /// <remarks>
    /// 已有 InputScope 的页码框保持原范围，仍强制半角。
    /// </remarks>
    private static void ApplyInputScope(TextBox box)
    {
        if (box.InputScope is not null && box.InputScope.Names.Count > 0)
            return;

        var scope = new InputScope();
        scope.Names.Add(new InputScopeName(InputScopeNameValue.AlphanumericHalfWidth));
        box.InputScope = scope;
    }

    /// <summary>
    /// 文本框获得焦点时切到半角英文。
    /// </summary>
    /// <param name="sender">
    /// 文本框。
    /// </param>
    /// <param name="e">
    /// 焦点参数。
    /// </param>
    private static void OnTextBoxGotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is TextBox box)
            ForceHalfWidthEnglish(box);
    }

    /// <summary>
    /// 按键后再次切到半角英文，避免 Shift 重新打开输入法。
    /// </summary>
    /// <param name="sender">
    /// 文本框。
    /// </param>
    /// <param name="e">
    /// 按键参数。
    /// </param>
    private static void OnTextBoxKeyUp(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (sender is TextBox box)
            ForceHalfWidthEnglish(box);
    }

    /// <summary>
    /// 密码框获得焦点时切到半角英文。
    /// </summary>
    /// <param name="sender">
    /// 密码框。
    /// </param>
    /// <param name="e">
    /// 焦点参数。
    /// </param>
    private static void OnPasswordGotFocus(object sender, RoutedEventArgs e)
    {
        if (sender is PasswordBox box)
            ForceHalfWidthEnglish(box);
    }

    /// <summary>
    /// 密码框按键后再次切到半角英文。
    /// </summary>
    /// <param name="sender">
    /// 密码框。
    /// </param>
    /// <param name="e">
    /// 按键参数。
    /// </param>
    private static void OnPasswordKeyUp(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
    {
        if (sender is PasswordBox box)
            ForceHalfWidthEnglish(box);
    }

    /// <summary>
    /// 文本变更前拦截非半角英文。
    /// </summary>
    /// <param name="sender">
    /// 文本框。
    /// </param>
    /// <param name="args">
    /// 变更参数。
    /// </param>
    private static void OnBeforeTextChanging(TextBox sender, TextBoxBeforeTextChangingEventArgs args)
    {
        if (sender.GetValue(NormalizingProperty) is true)
            return;

        var previous = sender.GetValue(AcceptedTextProperty) as string ?? string.Empty;
        if (sender.FocusState == FocusState.Unfocused)
        {
            sender.SetValue(AcceptedTextProperty, args.NewText ?? string.Empty);
            return;
        }

        var filtered = Constrain(previous, args.NewText ?? string.Empty);
        if (string.Equals(filtered, args.NewText, StringComparison.Ordinal))
        {
            sender.SetValue(AcceptedTextProperty, filtered);
            return;
        }

        args.Cancel = true;
        var caret = sender.SelectionStart;
        sender.SetValue(NormalizingProperty, true);
        sender.Text = filtered;
        sender.SelectionStart = Math.Min(Math.Max(caret, 0), filtered.Length);
        sender.SetValue(AcceptedTextProperty, filtered);
        sender.SetValue(NormalizingProperty, false);
    }

    /// <summary>
    /// 文本变更后同步已接受文本。
    /// </summary>
    /// <param name="sender">
    /// 文本框。
    /// </param>
    /// <param name="e">
    /// 变更参数。
    /// </param>
    private static void OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (sender is not TextBox box || box.GetValue(NormalizingProperty) is true)
            return;

        if (box.FocusState == FocusState.Unfocused)
            box.SetValue(AcceptedTextProperty, box.Text ?? string.Empty);
    }

    /// <summary>
    /// 密码变更后去掉非半角英文。
    /// </summary>
    /// <param name="sender">
    /// 密码框。
    /// </param>
    /// <param name="e">
    /// 变更参数。
    /// </param>
    private static void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (sender is not PasswordBox box || box.GetValue(NormalizingProperty) is true)
            return;

        var previous = box.GetValue(AcceptedTextProperty) as string ?? string.Empty;
        var filtered = box.FocusState == FocusState.Unfocused
            ? box.Password ?? string.Empty
            : Constrain(previous, box.Password ?? string.Empty);
        if (!string.Equals(filtered, box.Password, StringComparison.Ordinal))
        {
            box.SetValue(NormalizingProperty, true);
            box.Password = filtered;
            box.SetValue(NormalizingProperty, false);
        }

        box.SetValue(AcceptedTextProperty, filtered);
    }

    /// <summary>
    /// 把输入法切到半角英文。
    /// </summary>
    /// <param name="element">
    /// 当前输入框。
    /// </param>
    private static void ForceHalfWidthEnglish(FrameworkElement element)
    {
        var hwnd = ResolveHwnd(element);
        if (hwnd == IntPtr.Zero)
            return;

        var himc = ImmGetContext(hwnd);
        if (himc == IntPtr.Zero)
            return;

        try
        {
            ImmSetOpenStatus(himc, false);
            if (ImmGetConversionStatus(himc, out var conversion, out var sentence))
            {
                conversion &= ~(ImeCmodeNative | ImeCmodeFullShape);
                ImmSetConversionStatus(himc, conversion, sentence);
            }
        }
        finally
        {
            ImmReleaseContext(hwnd, himc);
        }
    }

    /// <summary>
    /// 取输入框所在窗口句柄。
    /// </summary>
    /// <param name="element">
    /// 输入框。
    /// </param>
    /// <returns>
    /// 窗口句柄。找不到时为 Zero。
    /// </returns>
    private static IntPtr ResolveHwnd(FrameworkElement element)
    {
        foreach (var window in Windows)
        {
            var content = TryGetContent(window) as FrameworkElement;
            if (content?.XamlRoot is not null
                && element.XamlRoot is not null
                && ReferenceEquals(content.XamlRoot, element.XamlRoot))
            {
                try
                {
                    return WindowNative.GetWindowHandle(window);
                }
                catch (COMException)
                {
                    Windows.Remove(window);
                }
            }
        }

        return TaktWindowHandleHelper.Hwnd;
    }

    /// <summary>
    /// 保留原文本中未改动的字符，新输入只接受半角英文。
    /// </summary>
    /// <param name="previous">
    /// 上一次接受的文本。
    /// </param>
    /// <param name="next">
    /// 本次文本。
    /// </param>
    /// <returns>
    /// 过滤后的文本。
    /// </returns>
    private static string Constrain(string previous, string next)
    {
        next = TaktStringHelper.ToHalfWidth(next);
        if (string.Equals(previous, next, StringComparison.Ordinal))
            return next;

        var prefix = 0;
        var prefixLimit = Math.Min(previous.Length, next.Length);
        while (prefix < prefixLimit && previous[prefix] == next[prefix])
            prefix++;

        var suffix = 0;
        while (suffix < previous.Length - prefix
            && suffix < next.Length - prefix
            && previous[previous.Length - 1 - suffix] == next[next.Length - 1 - suffix])
            suffix++;

        var insertedLength = next.Length - prefix - suffix;
        var inserted = insertedLength <= 0 ? string.Empty : next.Substring(prefix, insertedLength);
        var kept = new string(inserted.Where(IsHalfWidthEnglish).ToArray());
        return next[..prefix] + kept + next[(next.Length - suffix)..];
    }

    /// <summary>
    /// 是否为半角英文输入允许的字符。
    /// </summary>
    /// <param name="value">
    /// 字符。
    /// </param>
    /// <returns>
    /// true=半角英文、数字、半角符号或换行制表。
    /// </returns>
    /// <remarks>
    /// 允许范围：Tab、CR、LF，以及 U+0020 到 U+007E。
    /// </remarks>
    private static bool IsHalfWidthEnglish(char value)
        => value is '\t' or '\r' or '\n' || (value >= ' ' && value <= '~');

    /// <summary>
    /// 取得窗口输入法上下文。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <returns>
    /// 输入法上下文。
    /// </returns>
    [DllImport("imm32.dll")]
    private static extern IntPtr ImmGetContext(IntPtr hWnd);

    /// <summary>
    /// 释放输入法上下文。
    /// </summary>
    /// <param name="hWnd">
    /// 窗口句柄。
    /// </param>
    /// <param name="hIMC">
    /// 输入法上下文。
    /// </param>
    /// <returns>
    /// 是否释放成功。
    /// </returns>
    [DllImport("imm32.dll")]
    private static extern bool ImmReleaseContext(IntPtr hWnd, IntPtr hIMC);

    /// <summary>
    /// 打开或关闭输入法。
    /// </summary>
    /// <param name="hIMC">
    /// 输入法上下文。
    /// </param>
    /// <param name="fOpen">
    /// true=打开，false=关闭。
    /// </param>
    /// <returns>
    /// 是否设置成功。
    /// </returns>
    [DllImport("imm32.dll")]
    private static extern bool ImmSetOpenStatus(IntPtr hIMC, bool fOpen);

    /// <summary>
    /// 读取输入法转换状态。
    /// </summary>
    /// <param name="hIMC">
    /// 输入法上下文。
    /// </param>
    /// <param name="conversion">
    /// 转换模式。
    /// </param>
    /// <param name="sentence">
    /// 句子模式。
    /// </param>
    /// <returns>
    /// 是否读取成功。
    /// </returns>
    [DllImport("imm32.dll")]
    private static extern bool ImmGetConversionStatus(IntPtr hIMC, out int conversion, out int sentence);

    /// <summary>
    /// 设置输入法转换状态。
    /// </summary>
    /// <param name="hIMC">
    /// 输入法上下文。
    /// </param>
    /// <param name="conversion">
    /// 转换模式。
    /// </param>
    /// <param name="sentence">
    /// 句子模式。
    /// </param>
    /// <returns>
    /// 是否设置成功。
    /// </returns>
    [DllImport("imm32.dll")]
    private static extern bool ImmSetConversionStatus(IntPtr hIMC, int conversion, int sentence);
}
