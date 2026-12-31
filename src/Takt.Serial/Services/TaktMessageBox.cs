// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktMessageBox.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：统一消息框外观：标题栏、左侧图标、右侧消息与底部按钮栏。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Enums;
using Takt.Serial.Controls;
using Takt.Serial.Localization;
using Windows.UI;

namespace Takt.Serial.Services;

/// <summary>
/// 统一消息框外观。
/// </summary>
/// <remarks>
/// 适用于提示、注意、警告、确认、导入、导出与许可说明等消息窗体；新增、编辑、分配等录入窗体不使用。
/// 自上而下为标题栏、图标与消息、灰色按钮栏。标题栏不放关闭按钮，按钮在按钮栏内靠右排列。
/// </remarks>
internal static class TaktMessageBox
{
    /// <summary>
    /// 消息框最小宽度。
    /// </summary>
    private const double MinWidth = 400;

    /// <summary>
    /// 消息框最大宽度。
    /// </summary>
    private const double MaxWidth = 600;

    /// <summary>
    /// 内容区左右内边距。
    /// </summary>
    private const double SidePadding = 24;

    /// <summary>
    /// 左侧图标边长。
    /// </summary>
    private const double IconSize = 36;

    /// <summary>
    /// 创建统一消息框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <param name="title">
    /// 标题键或已翻译的标题。
    /// </param>
    /// <param name="icon">
    /// 左侧图标类别。
    /// </param>
    /// <param name="body">
    /// 消息正文。
    /// </param>
    /// <param name="commands">
    /// 底部按钮。
    /// </param>
    /// <returns>
    /// 已绑定按钮、可直接显示的对话框。
    /// </returns>
    /// <remarks>
    /// 去掉 ContentDialog 自带的标题与内边距，整块内容由本类排版。打开后焦点落在主按钮。
    /// </remarks>
    public static ContentDialog Create(XamlRoot xamlRoot, string title, TaktDialogIcon icon, UIElement body, TaktDialogCommandBar commands)
    {
        ArgumentNullException.ThrowIfNull(xamlRoot);
        ArgumentNullException.ThrowIfNull(commands);
        var titleText = TaktLocalizer.T(title);
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            FullSizeDesired = false,
            Content = CreateFrame(titleText, icon, body, commands)
        };
        dialog.Resources["ContentDialogPadding"] = new Thickness(0);
        dialog.Resources["ContentDialogTitleMargin"] = new Thickness(0);
        dialog.Resources["ContentDialogSeparatorThickness"] = new Thickness(0);
        dialog.Resources["ContentDialogMinWidth"] = MinWidth;
        dialog.Resources["ContentDialogMaxWidth"] = MaxWidth;
        dialog.Resources["ContentDialogMinHeight"] = 0.0;
        AutomationProperties.SetName(dialog, titleText);
        TaktContentDialogChrome.Exclude(dialog);
        TaktThemeHelper.ApplyToContentDialog(dialog);
        commands.Bind(dialog);
        dialog.Opened += (_, _) => commands.PrimaryButton.Focus(FocusState.Programmatic);
        return dialog;
    }

    /// <summary>
    /// 创建只有确定按钮的统一消息框。
    /// </summary>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <param name="title">
    /// 标题键或已翻译的标题。
    /// </param>
    /// <param name="icon">
    /// 左侧图标类别。
    /// </param>
    /// <param name="body">
    /// 消息正文。
    /// </param>
    /// <returns>
    /// 可直接显示的对话框。
    /// </returns>
    public static ContentDialog CreateOk(XamlRoot xamlRoot, string title, TaktDialogIcon icon, UIElement body)
        => Create(xamlRoot, title, icon, body, CreateOkCommands());

    /// <summary>
    /// 创建只有确定按钮的按钮组。
    /// </summary>
    /// <returns>
    /// 确定按钮组。
    /// </returns>
    public static TaktDialogCommandBar CreateOkCommands()
        => TaktDialogCommandBar.Create("ui.text.ok.message", "ui.text.ok.hint", cancelText: null);

    /// <summary>
    /// 创建消息框整块内容，可放入对话框或独立窗口。
    /// </summary>
    /// <param name="title">
    /// 已翻译的标题。
    /// </param>
    /// <param name="icon">
    /// 左侧图标类别。
    /// </param>
    /// <param name="body">
    /// 消息正文。
    /// </param>
    /// <param name="commands">
    /// 底部按钮。
    /// </param>
    /// <returns>
    /// 标题栏、内容区与按钮栏组成的网格。
    /// </returns>
    public static Grid CreateFrame(string title, TaktDialogIcon icon, UIElement body, TaktDialogCommandBar commands)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(commands);
        var isDark = TaktThemeHelper.Current == ElementTheme.Dark;

        var caption = new TextBlock
        {
            Name = "tbMessageBoxTitle",
            Text = title,
            FontSize = 16,
            FontWeight = FontWeights.SemiBold,
            TextWrapping = TextWrapping.Wrap,
            Margin = new Thickness(SidePadding, 16, SidePadding, 0)
        };

        var content = new Grid
        {
            ColumnSpacing = 16,
            Padding = new Thickness(SidePadding, 20, SidePadding, 24)
        };
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        content.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        var badge = CreateIcon(icon);
        var holder = new Border
        {
            MinHeight = IconSize,
            VerticalAlignment = VerticalAlignment.Center,
            Child = body
        };
        if (body is FrameworkElement element)
            element.VerticalAlignment = VerticalAlignment.Center;
        Grid.SetColumn(holder, 1);
        content.Children.Add(badge);
        content.Children.Add(holder);

        var footer = new Border
        {
            Name = "brdMessageBoxFooter",
            Padding = new Thickness(SidePadding, 12, SidePadding, 12),
            BorderThickness = new Thickness(0, 1, 0, 0),
            Background = new SolidColorBrush(isDark ? Color.FromArgb(255, 32, 32, 32) : Color.FromArgb(255, 240, 240, 240)),
            BorderBrush = new SolidColorBrush(isDark ? Color.FromArgb(255, 63, 63, 63) : Color.FromArgb(255, 224, 224, 224)),
            Child = commands.ArrangeRight()
        };

        var frame = new Grid { Name = "grdMessageBox" };
        frame.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        frame.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        frame.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRow(content, 1);
        Grid.SetRow(footer, 2);
        frame.Children.Add(caption);
        frame.Children.Add(content);
        frame.Children.Add(footer);
        return frame;
    }

    /// <summary>
    /// 创建实心圆形图标。
    /// </summary>
    /// <param name="icon">
    /// 图标类别。
    /// </param>
    /// <returns>
    /// 彩色圆底加白色符号的图标。
    /// </returns>
    /// <remarks>
    /// 符号按 36×36 坐标绘制，不依赖字体。提示、询问为蓝色，注意为橙色，警告、失败为红色。
    /// </remarks>
    private static Viewbox CreateIcon(TaktDialogIcon icon)
    {
        var (fill, mark) = icon switch
        {
            TaktDialogIcon.Question => ("#FF1565C0", "<Path Stroke='White' StrokeThickness='3.4' StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round' Data='M13.4,13.6 C13.4,8 22.6,8 22.6,13.6 C22.6,17.2 18,17.6 18,21.4'/><Ellipse Fill='White' Width='4' Height='4' Canvas.Left='16' Canvas.Top='24.6'/>"),
            TaktDialogIcon.Notice => ("#FFE08600", CreateExclamation()),
            TaktDialogIcon.Warning => ("#FFD1242F", CreateExclamation()),
            TaktDialogIcon.Error => ("#FFD1242F", "<Path Stroke='White' StrokeThickness='3.4' StrokeStartLineCap='Round' StrokeEndLineCap='Round' Data='M12.5,12.5 L23.5,23.5 M23.5,12.5 L12.5,23.5'/>"),
            _ => ("#FF1565C0", "<Ellipse Fill='White' Width='4.2' Height='4.2' Canvas.Left='15.9' Canvas.Top='8.4'/><Rectangle Fill='White' Width='3.6' Height='12.6' RadiusX='1.8' RadiusY='1.8' Canvas.Left='16.2' Canvas.Top='15'/>")
        };
        var canvas = (UIElement)XamlReader.Load(
            "<Canvas xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' Width='36' Height='36'>"
            + $"<Ellipse Fill='{fill}' Width='36' Height='36'/>{mark}</Canvas>");
        return new Viewbox
        {
            Name = "icoMessageBox",
            Width = IconSize,
            Height = IconSize,
            VerticalAlignment = VerticalAlignment.Top,
            Child = canvas
        };
    }

    /// <summary>
    /// 取得白色感叹号的绘制标记。
    /// </summary>
    /// <returns>
    /// 感叹号的 XAML 片段。
    /// </returns>
    private static string CreateExclamation()
        => "<Rectangle Fill='White' Width='3.8' Height='13' RadiusX='1.9' RadiusY='1.9' Canvas.Left='16.1' Canvas.Top='8'/><Ellipse Fill='White' Width='4.2' Height='4.2' Canvas.Left='15.9' Canvas.Top='23.8'/>";
}
