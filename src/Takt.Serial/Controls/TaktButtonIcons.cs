// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktButtonIcons.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按按钮文案给对话框与纯文字按钮补图标。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 按钮图标：同一动作固定同一图标，不同动作互不重复。
/// </summary>
/// <remarks>
/// 对话框主按钮、次按钮、关闭按钮在显示前套用固定样式，模板就绪后补图标。
/// 文案匹配简体原文或其当前语言译文。
/// 全部(行数)、当前(行数) 按前缀识别。
/// 新增和编辑窗体：取消在左，保存或主按钮在右。
/// 弹出窗体中的关闭、保存、取消等命令按钮宽度随文案，MinHeight=36，不拉满。
/// </remarks>
internal static class TaktButtonIcons
{
    /// <summary>
    /// 弹出窗命令按钮最小高度。
    /// </summary>
    /// <remarks>
    /// 与页面工具栏按钮 MinHeight=36 一致。
    /// </remarks>
    private const double DialogActionButtonMinHeight = 36;

    /// <summary>
    /// 已挂钩的对话框。
    /// </summary>
    private static readonly DependencyProperty AttachedProperty =
        DependencyProperty.RegisterAttached(
            "Attached",
            typeof(bool),
            typeof(TaktButtonIcons),
            new PropertyMetadata(false));

    /// <summary>
    /// 所有弹出窗主按钮的统一样式键。
    /// </summary>
    /// <remarks>
    /// 删除、新增、编辑、导入、导出等弹出窗的主按钮同一颜色，动作由按钮文字和图标区分。
    /// </remarks>
    private const string DialogPrimaryStyleKey = "ConfirmButtonStyle";

    /// <summary>
    /// 所有弹出窗次按钮的统一样式键。
    /// </summary>
    /// <remarks>
    /// 次按钮使用中性灰色，不与主按钮抢色。
    /// </remarks>
    private const string DialogSecondaryStyleKey = "InfoButtonStyle";

    /// <summary>
    /// 所有弹出窗关闭、取消按钮的统一样式键。
    /// </summary>
    private const string DialogCloseStyleKey = "CloseButtonStyle";

    /// <summary>
    /// 是否已挂钩布局刷新，避免重复订阅。
    /// </summary>
    private static readonly DependencyProperty LayoutHookedProperty =
        DependencyProperty.RegisterAttached(
            "LayoutHooked",
            typeof(bool),
            typeof(TaktButtonIcons),
            new PropertyMetadata(false));

    /// <summary>
    /// 正在装饰对话框，避免布局回调重入。
    /// </summary>
    private static readonly DependencyProperty DecoratingProperty =
        DependencyProperty.RegisterAttached(
            "Decorating",
            typeof(bool),
            typeof(TaktButtonIcons),
            new PropertyMetadata(false));

    /// <summary>
    /// 动作原文与图标对照。
    /// </summary>
    /// <remarks>
    /// 关闭与取消用 Cancel。导入、确认导入、导入数据库用 E8B5，导出用 EDE1。
    /// 下载、模板下载、预览下载、下载排除清单用 E896。上传用 E898。连接与测试用 E968。压缩用 E7B8。
    /// 浏览用 E8DA，预览与读取并预览用 E890，重置用 E777，查询用 E721，刷新与刷新主数据用 E72C。
    /// 文档、查看文档、服务条款用 F000。
    /// 全部用 F2C7，当前用 F2C8。
    /// 扫描入库用 EE6F，扫描出库用 ED14，序号处理用 EBDE。
    /// 选用用 SelectAll，确认与确定用 Accept。
    /// 分配角色用 AddFriend，分配用户用 People，分配权限用 Manage。角色菜单用 Bullets。
    /// 首页用 Previous，末页用 Next，跳转用 Go。
    /// 移入用向右箭头，移出用向左箭头。
    /// 开始处理用 E9F3。
    /// </remarks>
    private static readonly (string Text, Symbol Symbol)[] Map =
    [
        ("取消", Symbol.Cancel),
        ("关闭", Symbol.Cancel),
        ("保存", Symbol.Save),
        ("确认", Symbol.Accept),
        ("确定", Symbol.Accept),
        ("删除", Symbol.Delete),
        ("新增", Symbol.Add),
        ("编辑", Symbol.Edit),
        ("执行", Symbol.Play),
        ("确认同步", Symbol.Sync),
        ("同步", Symbol.Sync),
        ("同步到设变数据库", Symbol.Sync),
       ("登录", Symbol.Permissions),
        ("许可状态", Symbol.ProtectedDocument),
        ("选择头像", Symbol.Pictures),
        ("清除头像", Symbol.Clear),
        ("切换", Symbol.Switch),
        ("定时", Symbol.Clock),
        ("停止", Symbol.Stop),
        ("首页", Symbol.Previous),
        ("上一页", Symbol.Back),
        ("下一页", Symbol.Forward),
        ("末页", Symbol.Next),
        ("跳转", Symbol.Go),
        ("选用", Symbol.SelectAll),
        ("分配角色", Symbol.AddFriend),
        ("分配用户", Symbol.People),
        ("分配权限", Symbol.Manage),
        ("明细", Symbol.View),
        ("角色菜单", Symbol.Bullets)
    ];

    /// <summary>
    /// 穿梭框移入、移出的字形。
    /// </summary>
    /// <remarks>
    /// E76C 为向右箭头，对应移入。
    /// E76B 为向左箭头，对应移出。
    /// E8B5 为导入，EDE1 为导出，E898 为上传，E896 为下载，E968 为连接与测试，E7B8 为压缩。
    /// E8DA 为浏览，E890 为预览，E777 为重置，E721 为查询，E72C 为刷新，F000 为文档。
    /// F2C7 为全部，F2C8 为当前。
    /// EE6F 为扫描入库，ED14 为扫描出库，EBDE 为序号处理。
    /// E9F3 为开始处理。
    /// </remarks>
    private static readonly (string Text, string Glyph)[] GlyphMap =
    [
        ("移入", "\uE76C"),
        ("移出", "\uE76B"),
        ("开始处理", "\uE9F3"),
        ("导入", "\uE8B5"),
        ("确认导入", "\uE8B5"),
        ("导入数据库", "\uE8B5"),
        ("导出", "\uEDE1"),
        ("全部", "\uF2C7"),
        ("当前", "\uF2C8"),
        ("扫描入库", "\uEE6F"),
        ("入库扫描", "\uEE6F"),
        ("扫描出库", "\uED14"),
        ("出库扫描", "\uED14"),
        ("序号处理", "\uEBDE"),
        ("上传", "\uE898"),
        ("下载", "\uE896"),
        ("模板下载", "\uE896"),
        ("预览下载", "\uE896"),
        ("排除清单", "\uE896"),
        ("下载排除清单", "\uE896"),
        ("浏览", "\uE8DA"),
        ("预览", "\uE890"),
        ("读取并预览", "\uE890"),
        ("重置", "\uE777"),
        ("查询", "\uE721"),
        ("刷新", "\uE72C"),
        ("刷新主数据", "\uE72C"),
        ("文档", "\uF000"),
        ("文件", "\uF000"),
        ("查看文档", "\uF000"),
        ("服务条款", "\uF000"),
        ("连接", "\uE968"),
        ("测试", "\uE968"),
        ("压缩", "\uE7B8")
    ];

    /// <summary>
    /// 显示前套用命令按钮样式，并挂钩后续补图标。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 主按钮、次按钮、关闭按钮样式在 ShowAsync 之前写入，避免首帧落到 WinUI 默认强调色。
    /// </remarks>
    public static void Attach(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        ApplyDialogCommandStyles(dialog);
        if (dialog.GetValue(AttachedProperty) is true)
            return;

        dialog.SetValue(AttachedProperty, true);
        dialog.Loaded += OnDialogLoaded;
        dialog.Opened += OnDialogOpened;
        HookLayout(dialog);
    }

    /// <summary>
    /// 显示前套用样式，并在模板就绪后补图标、对齐按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 在 ShowAsync 前调用。模板尚未生成时，Loaded 与 Opened 会再装饰一次。
    /// </remarks>
    public static void PrepareForShow(ContentDialog dialog)
    {
        ArgumentNullException.ThrowIfNull(dialog);
        Attach(dialog);
        ApplyDialogCommandStyles(dialog);
        dialog.ApplyTemplate();
        Decorate(dialog);
    }

    /// <summary>
    /// 给按钮补图标和文字。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <remarks>
    /// 仅处理 Content 为字符串的按钮。已有图标的按钮保持原样。
    /// </remarks>
    public static void Apply(Button button)
        => Apply(button, null);

    /// <summary>
    /// 给按钮补图标和文字。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <param name="fallbackText">
    /// Content 尚未写入时使用的按钮文案。
    /// </param>
    /// <remarks>
    /// 已有图标的按钮保持原样。
    /// </remarks>
    public static void Apply(Button button, string? fallbackText)
    {
        ArgumentNullException.ThrowIfNull(button);
        if (button.Content is StackPanel)
            return;

        var text = button.Content as string;
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            text = fallbackText;
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return;

        if (TryResolveGlyph(text, out var glyph))
        {
            button.Content = CreateLabeled(glyph, text.Trim());
            return;
        }

        if (!TryResolve(text, out var symbol))
            return;

        button.Content = CreateLabeled(symbol, text.Trim());
    }

    /// <summary>
    /// 对话框进入可视树后立刻装饰按钮。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="args">
    /// 加载参数。
    /// </param>
    private static void OnDialogLoaded(object sender, RoutedEventArgs args)
    {
        if (sender is ContentDialog dialog)
            Decorate(dialog);
    }

    /// <summary>
    /// 对话框打开后装饰按钮。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="args">
    /// 打开参数。
    /// </param>
    private static void OnDialogOpened(ContentDialog sender, ContentDialogOpenedEventArgs args)
    {
        Decorate(sender);
        sender.DispatcherQueue?.TryEnqueue(DispatcherQueuePriority.Low, () => Decorate(sender));
        HookLayout(sender);
    }

    /// <summary>
    /// 挂钩布局刷新，避免重复订阅。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    private static void HookLayout(ContentDialog dialog)
    {
        if (dialog.GetValue(LayoutHookedProperty) is true)
            return;

        dialog.SetValue(LayoutHookedProperty, true);
        dialog.SizeChanged += OnDialogSizeChanged;
        dialog.LayoutUpdated += OnDialogLayoutUpdated;
        dialog.Closed += OnDialogClosed;
    }

    /// <summary>
    /// 布局完成后再次套用关闭按钮样式和图标。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="e">
    /// 布局参数。
    /// </param>
    /// <remarks>
    /// WinUI 会在 Opened 之后把 DefaultButton 改回主题强调色。每次布局后重新套用 CloseButtonStyle，并在文案被还原时补回关闭图标。
    /// </remarks>
    private static void OnDialogLayoutUpdated(object? sender, object e)
    {
        if (sender is not ContentDialog dialog)
            return;
        if (dialog.GetValue(DecoratingProperty) is true)
            return;

        Decorate(dialog);
    }

    /// <summary>
    /// 对话框尺寸变化后重新对齐命令按钮。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="e">
    /// 尺寸变化。
    /// </param>
    private static void OnDialogSizeChanged(object sender, SizeChangedEventArgs e)
    {
        if (sender is not ContentDialog dialog)
            return;

        PlaceCancelFirst(dialog);
        FitDialogButtons(dialog);
    }

    /// <summary>
    /// 对话框关闭后取消尺寸挂钩。
    /// </summary>
    /// <param name="sender">
    /// 对话框。
    /// </param>
    /// <param name="args">
    /// 关闭参数。
    /// </param>
    private static void OnDialogClosed(ContentDialog sender, ContentDialogClosedEventArgs args)
    {
        sender.Loaded -= OnDialogLoaded;
        sender.Opened -= OnDialogOpened;
        sender.SizeChanged -= OnDialogSizeChanged;
        sender.LayoutUpdated -= OnDialogLayoutUpdated;
        sender.Closed -= OnDialogClosed;
        sender.SetValue(LayoutHookedProperty, false);
        sender.SetValue(AttachedProperty, false);
    }

    /// <summary>
    /// 补图标，并按需要把取消放在左侧、保存放在右侧。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    private static void Decorate(ContentDialog dialog)
    {
        if (dialog.GetValue(DecoratingProperty) is true)
            return;

        dialog.SetValue(DecoratingProperty, true);
        try
        {
            ApplyDialogCommandStyles(dialog);
            ApplyNamed(dialog, "PrimaryButton", dialog.PrimaryButtonText);
            ApplyNamed(dialog, "SecondaryButton", dialog.SecondaryButtonText);
            ApplyNamed(dialog, "CloseButton", dialog.CloseButtonText);
            if (dialog.Content is DependencyObject content)
                WalkButtons(content);
            PlaceCancelFirst(dialog);
            FitDialogButtons(dialog);
        }
        finally
        {
            dialog.SetValue(DecoratingProperty, false);
        }
    }

    /// <summary>
    /// 判断弹出窗是否同时有主按钮与关闭、取消按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <returns>
    /// 主按钮与关闭按钮都显示时为 true。
    /// </returns>
    private static bool HasPrimaryAndClose(ContentDialog dialog)
        => IsVisibleCommand(FindDialogButton(dialog, "PrimaryButton"))
            && IsVisibleCommand(FindDialogButton(dialog, "CloseButton"));

    /// <summary>
    /// 所有弹出窗统一：取消在左，确认在右，次按钮居中。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// ContentDialog 默认主按钮在左、取消在右，这里对调。删除、新增、编辑、导入同一顺序。
    /// 没有关闭按钮的弹出窗保持主按钮在左、次按钮在右。按钮宽度随文案，不拉满列宽。
    /// </remarks>
    private static void PlaceCancelFirst(ContentDialog dialog)
    {
        if (!HasPrimaryAndClose(dialog))
            return;

        var primary = FindDialogButton(dialog, "PrimaryButton")!;
        var close = FindDialogButton(dialog, "CloseButton")!;
        Grid.SetColumn(close, 0);
        Grid.SetColumnSpan(close, 1);
        Grid.SetColumn(primary, 4);
        Grid.SetColumnSpan(primary, 1);
        close.HorizontalAlignment = HorizontalAlignment.Left;
        primary.HorizontalAlignment = HorizontalAlignment.Right;

        var secondary = FindDialogButton(dialog, "SecondaryButton");
        if (!IsVisibleCommand(secondary))
            return;

        Grid.SetColumn(secondary!, 2);
        Grid.SetColumnSpan(secondary!, 1);
        secondary!.HorizontalAlignment = HorizontalAlignment.Center;
    }

    /// <summary>
    /// 把弹出窗里的关闭、保存、取消等命令按钮宽度收成文案所需宽度。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// MinHeight=36。宽度随图标和文案，不设固定最小宽度，同一窗内也不强制等宽。
    /// </remarks>
    private static void FitDialogButtons(ContentDialog dialog)
    {
        var buttons = CollectDialogCommandButtons(dialog);
        if (buttons.Count == 0)
            return;

        foreach (var button in buttons)
            FitLabeledButton(button);

        AlignDialogCommandButtons(dialog, buttons);
    }

    /// <summary>
    /// 带文字的按钮按图标和文案自适应宽度。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <remarks>
    /// 宽或最小宽度不超过 48 的图标按钮保持原尺寸。
    /// </remarks>
    private static void FitLabeledButton(Button button)
    {
        if (!double.IsNaN(button.Width) && button.Width <= 48)
            return;
        if (button.MinWidth > 0 && button.MinWidth <= 48)
            return;

        button.MinWidth = 0;
        button.MinHeight = Math.Max(button.MinHeight, DialogActionButtonMinHeight);
        button.ClearValue(FrameworkElement.WidthProperty);
    }

    /// <summary>
    /// 收集对话框主按钮、次按钮、关闭按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <returns>
    /// 当前可见的命令按钮。
    /// </returns>
    private static List<Button> CollectDialogCommandButtons(ContentDialog dialog)
    {
        var buttons = new List<Button>();
        AddDialogCommandButton(buttons, FindDialogButton(dialog, "PrimaryButton"));
        AddDialogCommandButton(buttons, FindDialogButton(dialog, "SecondaryButton"));
        AddDialogCommandButton(buttons, FindDialogButton(dialog, "CloseButton"));
        return buttons;
    }

    /// <summary>
    /// 把可见命令按钮加入列表。
    /// </summary>
    /// <param name="buttons">
    /// 目标列表。
    /// </param>
    /// <param name="button">
    /// 候选按钮。
    /// </param>
    private static void AddDialogCommandButton(List<Button> buttons, Button? button)
    {
        if (button is null || button.Visibility != Visibility.Visible)
            return;
        if (buttons.Contains(button))
            return;
        buttons.Add(button);
    }

    /// <summary>
    /// 命令按钮保持紧凑，不拉满列宽。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="buttons">
    /// 已按文案收窄的按钮。
    /// </param>
    /// <remarks>
    /// 三个命令时次按钮居中。只有主按钮和次按钮时，主按钮在左、次按钮在右。
    /// </remarks>
    private static void AlignDialogCommandButtons(ContentDialog dialog, List<Button> buttons)
    {
        var primary = FindDialogButton(dialog, "PrimaryButton");
        var secondary = FindDialogButton(dialog, "SecondaryButton");
        var close = FindDialogButton(dialog, "CloseButton");
        var visibleCommands = 0;
        if (IsVisibleCommand(primary))
            visibleCommands++;
        if (IsVisibleCommand(secondary))
            visibleCommands++;
        if (IsVisibleCommand(close))
            visibleCommands++;

        if (visibleCommands == 1)
        {
            foreach (var button in buttons)
                button.HorizontalAlignment = HorizontalAlignment.Center;
            return;
        }

        if (HasPrimaryAndClose(dialog))
            return;

        if (IsVisibleCommand(primary))
            primary!.HorizontalAlignment = HorizontalAlignment.Left;
        if (IsVisibleCommand(secondary))
            secondary!.HorizontalAlignment = IsVisibleCommand(close)
                ? HorizontalAlignment.Center
                : HorizontalAlignment.Right;
        if (IsVisibleCommand(close))
            close!.HorizontalAlignment = HorizontalAlignment.Right;
    }

    /// <summary>
    /// 判断命令按钮当前是否显示。
    /// </summary>
    /// <param name="button">
    /// 主按钮、次按钮或关闭按钮。
    /// </param>
    /// <returns>
    /// 找到且可见时为 true。
    /// </returns>
    private static bool IsVisibleCommand(Button? button)
        => button is not null && button.Visibility == Visibility.Visible;

    /// <summary>
    /// 按模板名装饰对话框按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="name">
    /// 模板部件名。
    /// </param>
    /// <param name="fallbackText">
    /// Content 尚未写入时使用的按钮文案。
    /// </param>
    private static void ApplyNamed(ContentDialog dialog, string name, string? fallbackText)
    {
        var button = FindDialogButton(dialog, name);
        if (button is not null)
            Apply(button, fallbackText);
    }

    /// <summary>
    /// 把所有弹出窗的主按钮、次按钮、关闭按钮统一成固定样式。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <remarks>
    /// 主按钮 ConfirmButtonStyle，次按钮 InfoButtonStyle，关闭与取消 CloseButtonStyle。
    /// 调用方不再按动作单独指定颜色。WinUI 在 Opened 之后会把 DefaultButton 改回强调色，布局后重新套用。
    /// </remarks>
    private static void ApplyDialogCommandStyles(ContentDialog dialog)
    {
        if (TryFindStyle(DialogPrimaryStyleKey, out var primary))
        {
            dialog.PrimaryButtonStyle = primary;
            ApplyDialogCommandStyle(dialog, "PrimaryButton", primary);
        }

        if (TryFindStyle(DialogSecondaryStyleKey, out var secondary))
        {
            dialog.SecondaryButtonStyle = secondary;
            ApplyDialogCommandStyle(dialog, "SecondaryButton", secondary);
        }

        if (TryFindStyle(DialogCloseStyleKey, out var close))
        {
            dialog.CloseButtonStyle = close;
            ApplyDialogCommandStyle(dialog, "CloseButton", close);
        }
    }

    /// <summary>
    /// 把样式套到对话框模板里的命令按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="name">
    /// 模板部件名。
    /// </param>
    /// <param name="style">
    /// 按钮样式。
    /// </param>
    private static void ApplyDialogCommandStyle(ContentDialog dialog, string name, Style style)
    {
        var button = FindDialogButton(dialog, name);
        if (button is not null)
            ApplyButtonStyle(button, style);
    }

    /// <summary>
    /// 查找应用资源中的按钮样式。
    /// </summary>
    /// <param name="key">
    /// 样式资源键。
    /// </param>
    /// <param name="style">
    /// 找到的样式。
    /// </param>
    /// <returns>
    /// 找到时为 true。
    /// </returns>
    private static bool TryFindStyle(string key, out Style style)
    {
        style = null!;
        if (Application.Current?.Resources.TryGetValue(key, out var value) != true || value is not Style found)
            return false;

        style = found;
        return true;
    }

    /// <summary>
    /// 套用按钮样式，并清除 WinUI 写上的本地强调色。
    /// </summary>
    /// <param name="button">
    /// 目标按钮。
    /// </param>
    /// <param name="style">
    /// 目标样式。
    /// </param>
    /// <remarks>
    /// DefaultButton 会把 Background、Foreground 写成强调色本地值。不清除时 CloseButtonStyle 的红色不会显示。
    /// </remarks>
    private static void ApplyButtonStyle(Button button, Style style)
    {
        if (!ReferenceEquals(button.Style, style))
            button.Style = style;

        if (button.ReadLocalValue(Control.BackgroundProperty) != DependencyProperty.UnsetValue)
            button.ClearValue(Control.BackgroundProperty);
        if (button.ReadLocalValue(Control.ForegroundProperty) != DependencyProperty.UnsetValue)
            button.ClearValue(Control.ForegroundProperty);
        if (button.ReadLocalValue(Control.BorderBrushProperty) != DependencyProperty.UnsetValue)
            button.ClearValue(Control.BorderBrushProperty);
    }

    /// <summary>
    /// 在对话框及其弹出层中查找命令按钮。
    /// </summary>
    /// <param name="dialog">
    /// 目标对话框。
    /// </param>
    /// <param name="name">
    /// 模板部件名。
    /// </param>
    /// <returns>
    /// 找到的按钮；找不到则为 null。
    /// </returns>
    private static Button? FindDialogButton(ContentDialog dialog, string name)
    {
        var found = FindNamedButton(dialog, name);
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
                found = FindNamedButton(popup.Child, name);
                if (found is not null && IsInsideDialog(found, dialog))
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
    /// 遍历内容树，给纯文字按钮补图标，并按文案收窄宽度。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    private static void WalkButtons(DependencyObject node)
    {
        TaktVisualTree.Walk(node, current =>
        {
            if (current is Button button)
            {
                Apply(button);
                FitLabeledButton(button);
            }
            return true;
        });
    }

    /// <summary>
    /// 按名称查找按钮。
    /// </summary>
    /// <param name="node">
    /// 当前节点。
    /// </param>
    /// <param name="name">
    /// 按钮名称。
    /// </param>
    /// <returns>
    /// 找到的按钮；找不到则为 null。
    /// </returns>
    private static Button? FindNamedButton(DependencyObject node, string name)
        => TaktVisualTree.Find<Button>(
            node,
            current => current is Button button && string.Equals(button.Name, name, StringComparison.Ordinal)
                ? button
                : null);

    /// <summary>
    /// 判断节点是否属于当前对话框。
    /// </summary>
    /// <param name="node">
    /// 候选按钮。
    /// </param>
    /// <param name="dialog">
    /// 当前对话框。
    /// </param>
    /// <returns>
    /// 祖先链上能走到该对话框，或弹出层未挂到任何 ContentDialog 时为 true。
    /// </returns>
    /// <remarks>
    /// WinUI 弹出层按钮的可视父链不一定包含 ContentDialog。同一时刻只允许一个对话框，未挂到其他对话框的按钮视为当前对话框。
    /// </remarks>
    private static bool IsInsideDialog(DependencyObject node, ContentDialog dialog)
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
    /// 按文案解析图标。
    /// </summary>
    /// <param name="text">
    /// 按钮当前文案。
    /// </param>
    /// <param name="symbol">
    /// 对应图标。
    /// </param>
    /// <returns>
    /// 识别到动作时为 true。
    /// </returns>
    private static bool TryResolve(string text, out Symbol symbol)
    {
        var value = text.Trim();
        foreach (var (source, mapped) in Map)
        {
            if (Matches(value, source))
            {
                symbol = mapped;
                return true;
            }
        }

        symbol = default;
        return false;
    }

    /// <summary>
    /// 按文案解析穿梭框字形。
    /// </summary>
    /// <param name="text">
    /// 按钮当前文案。
    /// </param>
    /// <param name="glyph">
    /// 对应字形。
    /// </param>
    /// <returns>
    /// 识别到移入或移出时为 true。
    /// </returns>
    private static bool TryResolveGlyph(string text, out string glyph)
    {
        var value = text.Trim();
        foreach (var (source, mapped) in GlyphMap)
        {
            if (Matches(value, source))
            {
                glyph = mapped;
                return true;
            }
        }

        glyph = string.Empty;
        return false;
    }

    /// <summary>
    /// 判断文案是否对应该动作。
    /// </summary>
    /// <param name="text">
    /// 当前文案。
    /// </param>
    /// <param name="source">
    /// 简体原文。
    /// </param>
    /// <returns>
    /// 原文、译文或带行数前缀时为 true。
    /// </returns>
    /// <remarks>
    /// 全部(行数)、当前(行数) 同时按简体前缀与当前语言的「全部(」「当前(」前缀识别。
    /// 模板下载按钮按 ui.text.templatedownload.label 的当前语言文案识别。
    /// </remarks>
    private static bool Matches(string text, string source)
    {
        if (string.Equals(text, source, StringComparison.Ordinal))
            return true;

        var translated = TaktLocalizer.T(source);
        if (string.Equals(text, translated, StringComparison.Ordinal))
            return true;

        if (string.Equals(source, "确定", StringComparison.Ordinal)
            && string.Equals(text, TaktLocalizer.Key("ui.text.ok.message"), StringComparison.Ordinal))
            return true;

        if (string.Equals(source, "模板下载", StringComparison.Ordinal)
            && string.Equals(text, TaktLocalizer.Key("ui.text.templatedownload.label"), StringComparison.Ordinal))
            return true;

        if (source is "全部" or "当前")
        {
            return text.StartsWith(source + "(", StringComparison.Ordinal)
                || text.StartsWith(translated + "(", StringComparison.Ordinal)
                || text.StartsWith(TaktLocalizer.T(source + "("), StringComparison.Ordinal);
        }

        return false;
    }

    /// <summary>
    /// 生成图标加文字内容。
    /// </summary>
    /// <param name="symbol">
    /// 图标。
    /// </param>
    /// <param name="text">
    /// 按钮文字。
    /// </param>
    /// <returns>
    /// 横向排列的图标与文字。
    /// </returns>
    private static StackPanel CreateLabeled(Symbol symbol, string text)
        => CreateLabeled(new SymbolIcon
        {
            Symbol = symbol,
            VerticalAlignment = VerticalAlignment.Center
        }, text);

    /// <summary>
    /// 生成字形加文字内容。
    /// </summary>
    /// <param name="glyph">
    /// 字形。
    /// </param>
    /// <param name="text">
    /// 按钮文字。
    /// </param>
    /// <returns>
    /// 横向排列的图标与文字。
    /// </returns>
    private static StackPanel CreateLabeled(string glyph, string text)
        => CreateLabeled(new FontIcon
        {
            Glyph = glyph,
            FontSize = 16,
            VerticalAlignment = VerticalAlignment.Center
        }, text);

    /// <summary>
    /// 生成图标加文字内容。
    /// </summary>
    /// <param name="icon">
    /// 图标。
    /// </param>
    /// <param name="text">
    /// 按钮文字。
    /// </param>
    /// <returns>
    /// 横向排列的图标与文字。
    /// </returns>
    private static StackPanel CreateLabeled(IconElement icon, string text)
    {
        var panel = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center
        };
        panel.Children.Add(icon);
        panel.Children.Add(new TextBlock
        {
            Text = text,
            VerticalAlignment = VerticalAlignment.Center
        });
        return panel;
    }
}
