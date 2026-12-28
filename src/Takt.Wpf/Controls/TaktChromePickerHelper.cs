// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Controls
// 文件名称：TaktChromePickerHelper.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：标题栏语言与主题图标下拉，菜单项按图标宽高显示，文字走提示。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Serilog;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Windows.UI;

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Wpf.Localization;
using Takt.Wpf.Services;

namespace Takt.Wpf.Controls;

/// <summary>
/// 语言与主题图标下拉。
/// </summary>
/// <remarks>
/// 语言项来自 ITaktSerialTxtLanguageService.GetSerialTxtLanguageListAsync，按钮与下拉只显示国旗 SVG。
/// 主题下拉只显示明亮 / 暗黑图标，名称放在提示里。
/// 明亮图标 E706，暗黑图标 E708。
/// 菜单宽高跟随图标，不使用 MenuFlyout 默认最小宽度。
/// 打开下拉时，当前语言菜单项使用青绿选中底色，当前主题菜单项使用主题按钮色，并把焦点落到该项。
/// 主题按钮图标跟随 Light/Dark 的 ButtonThemeDefaultBrush；悬停与按下改用 ButtonTextOnThemeBrush。
/// 菜单项关闭系统焦点白边，避免第一项看起来像当前项。
/// </remarks>
public static class TaktChromePickerHelper
{
    /// <summary>
    /// 明亮主题图标。
    /// </summary>
    private const string ThemeLightGlyph = "\uE706";

    /// <summary>
    /// 暗黑主题图标。
    /// </summary>
    private const string ThemeDarkGlyph = "\uE708";

    /// <summary>
    /// 同步菜单选中时抑制 Click。
    /// </summary>
    private static bool _syncing;

    /// <summary>
    /// 选中项底色。
    /// </summary>
    private static readonly SolidColorBrush SelectedBackgroundBrush = new(Color.FromArgb(255, 0, 150, 136));

    /// <summary>
    /// 选中项文字色。
    /// </summary>
    private static readonly SolidColorBrush SelectedForegroundBrush = new(Colors.White);

    /// <summary>
    /// 绑定语言按钮：点图标弹出是否启用语言信息。
    /// </summary>
    /// <param name="button">
    /// 语言图标按钮。
    /// </param>
    /// <param name="flyout">
    /// 语言下拉菜单。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    public static void AttachLanguage(Button button, MenuFlyout flyout, ITaktSerialTxtLanguageService language)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(flyout);
        ArgumentNullException.ThrowIfNull(language);

        ApplyChromeFlyout(flyout);
        flyout.Opening += (_, _) => RebuildLanguageFlyout(flyout, language, button);
        flyout.Opened += (_, _) =>
        {
            SyncLanguageSelection(flyout, language);
            FocusCurrentLanguage(flyout, language);
        };
        language.LanguageChanged += (_, _) =>
        {
            try
            {
                SyncLanguageButton(button, language);
                SyncLanguageSelection(flyout, language);
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "刷新语言按钮失败");
            }
        };
        TaktLocalizer.Changed += (_, _) =>
        {
            try
            {
                SyncLanguageTooltip(button, language);
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "刷新语言提示失败");
            }
        };
        SyncLanguageButton(button, language);
    }

    /// <summary>
    /// 绑定主题按钮：点图标弹出明亮 / 暗黑。
    /// </summary>
    /// <param name="button">
    /// 主题图标按钮。
    /// </param>
    /// <param name="icon">
    /// 当前主题图标。
    /// </param>
    /// <param name="flyout">
    /// 主题下拉菜单。
    /// </param>
    /// <param name="lightItem">
    /// 明亮菜单项。
    /// </param>
    /// <param name="darkItem">
    /// 暗黑菜单项。
    /// </param>
    /// <param name="reapplyWindow">
    /// 登录窗需再次套用主题时传入；主窗体传 null。
    /// </param>
    public static void AttachTheme(
        Button button,
        FontIcon icon,
        MenuFlyout flyout,
        MenuFlyoutItem lightItem,
        MenuFlyoutItem darkItem,
        Window? reapplyWindow)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(icon);
        ArgumentNullException.ThrowIfNull(flyout);
        ArgumentNullException.ThrowIfNull(lightItem);
        ArgumentNullException.ThrowIfNull(darkItem);

        ApplyChromeFlyout(flyout);
        PrepareMenuItem(lightItem);
        PrepareMenuItem(darkItem);
        lightItem.Text = string.Empty;
        darkItem.Text = string.Empty;
        lightItem.Icon = new FontIcon { Glyph = ThemeLightGlyph, FontSize = 16 };
        darkItem.Icon = new FontIcon { Glyph = ThemeDarkGlyph, FontSize = 16 };
        lightItem.Click += (_, _) => ApplyThemeChoice(ElementTheme.Light, reapplyWindow, button, icon, lightItem, darkItem);
        darkItem.Click += (_, _) => ApplyThemeChoice(ElementTheme.Dark, reapplyWindow, button, icon, lightItem, darkItem);
        button.PointerEntered += (_, _) => ApplyThemeIconColor(icon, filled: true);
        button.PointerPressed += (_, _) => ApplyThemeIconColor(icon, filled: true);
        button.PointerReleased += (_, _) => ApplyThemeIconColor(icon, filled: true);
        button.PointerExited += (_, _) => ApplyThemeIconColor(icon, filled: false);
        flyout.Opening += (_, _) => SyncTheme(button, icon, lightItem, darkItem);
        flyout.Opened += (_, _) =>
        {
            SyncTheme(button, icon, lightItem, darkItem);
            FocusCurrentTheme(lightItem, darkItem);
        };
        TaktLocalizer.Changed += (_, _) =>
        {
            try
            {
                SyncTheme(button, icon, lightItem, darkItem);
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "刷新主题按钮失败");
            }
        };
        SyncTheme(button, icon, lightItem, darkItem);
    }

    /// <summary>
    /// 按当前主题刷新图标、选中样式与提示。
    /// </summary>
    /// <param name="button">
    /// 主题图标按钮。
    /// </param>
    /// <param name="icon">
    /// 当前主题图标。
    /// </param>
    /// <param name="lightItem">
    /// 明亮菜单项。
    /// </param>
    /// <param name="darkItem">
    /// 暗黑菜单项。
    /// </param>
    public static void SyncTheme(
        Button button,
        FontIcon icon,
        MenuFlyoutItem lightItem,
        MenuFlyoutItem darkItem)
    {
        ArgumentNullException.ThrowIfNull(button);
        ArgumentNullException.ThrowIfNull(icon);
        ArgumentNullException.ThrowIfNull(lightItem);
        ArgumentNullException.ThrowIfNull(darkItem);

        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        _syncing = true;
        try
        {
            icon.Glyph = dark ? ThemeDarkGlyph : ThemeLightGlyph;
            ApplyThemeIconColor(icon, filled: false);
            ApplyThemeSelected(lightItem, !dark, dark);
            ApplyThemeSelected(darkItem, dark, dark);
            ToolTipService.SetToolTip(lightItem, TaktLocalizer.T("ui.text.light.message"));
            ToolTipService.SetToolTip(darkItem, TaktLocalizer.T("ui.text.dark.message"));
            ToolTipService.SetToolTip(button, TaktLocalizer.T(dark ? "ui.text.themedark.message" : "ui.text.themebright.message"));
        }
        finally
        {
            _syncing = false;
        }
    }

    /// <summary>
    /// 重建语言下拉项并选中当前语言。
    /// </summary>
    /// <param name="flyout">
    /// 语言下拉菜单。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    /// <param name="button">
    /// 语言图标按钮。
    /// </param>
    private static void RebuildLanguageFlyout(MenuFlyout flyout, ITaktSerialTxtLanguageService language, Button button)
    {
        flyout.Items.Clear();
        foreach (var row in language.GetSerialTxtLanguageListAsync(new TaktSerialTxtLanguageQueryDto { PageSize = 0, IsEnabled = 1 }).GetAwaiter().GetResult().Items)
        {
            var code = row.LanguageCode;
            var name = TaktStringHelper.IsNullOrWhiteSpace(row.NativeName) ? row.LanguageName : row.NativeName;
            var item = new MenuFlyoutItem
            {
                Text = string.Empty,
                Tag = code,
                Icon = CreateFlagIcon(code)
            };
            PrepareMenuItem(item);
            ToolTipService.SetToolTip(item, name);
            item.Click += (_, _) =>
            {
                if (_syncing)
                    return;
                try
                {
                    language.SetCurrentLanguage(code);
                }
                catch (Exception ex)
                {
                    Log.Debug(ex, "切换语言失败 Code={Code}", code);
                }

                SyncLanguageButton(button, language);
                SyncLanguageSelection(flyout, language);
            };
            flyout.Items.Add(item);
        }

        SyncLanguageSelection(flyout, language);
        SyncLanguageButton(button, language);
    }

    /// <summary>
    /// 按当前语言刷新下拉选中样式。
    /// </summary>
    /// <param name="flyout">
    /// 语言下拉菜单。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    private static void SyncLanguageSelection(MenuFlyout flyout, ITaktSerialTxtLanguageService language)
    {
        foreach (var entry in flyout.Items)
        {
            if (entry is not MenuFlyoutItem item)
                continue;

            var code = item.Tag as string;
            var selected = string.Equals(code, language.CurrentLanguage, StringComparison.OrdinalIgnoreCase);
            ApplySelected(item, selected);
        }
    }

    /// <summary>
    /// 打开语言下拉后把焦点放到当前语言项。
    /// </summary>
    /// <param name="flyout">
    /// 语言下拉菜单。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    private static void FocusCurrentLanguage(MenuFlyout flyout, ITaktSerialTxtLanguageService language)
    {
        foreach (var entry in flyout.Items)
        {
            if (entry is not MenuFlyoutItem item)
                continue;

            var code = item.Tag as string;
            if (!string.Equals(code, language.CurrentLanguage, StringComparison.OrdinalIgnoreCase))
                continue;

            item.Focus(FocusState.Programmatic);
            return;
        }
    }

    /// <summary>
    /// 打开主题下拉后把焦点放到当前主题项。
    /// </summary>
    /// <param name="lightItem">
    /// 明亮菜单项。
    /// </param>
    /// <param name="darkItem">
    /// 暗黑菜单项。
    /// </param>
    private static void FocusCurrentTheme(MenuFlyoutItem lightItem, MenuFlyoutItem darkItem)
    {
        var current = TaktThemeHelper.Current == ElementTheme.Dark ? darkItem : lightItem;
        current.Focus(FocusState.Programmatic);
    }

    /// <summary>
    /// 套用按图标收缩的下拉外观。
    /// </summary>
    /// <param name="flyout">
    /// 语言或主题下拉。
    /// </param>
    /// <remarks>
    /// 覆盖 MenuFlyoutPresenter 默认 MinWidth=96。
    /// Placement 固定为 Bottom，语言与主题都从按钮下方弹出。
    /// </remarks>
    private static void ApplyChromeFlyout(MenuFlyout flyout)
    {
        flyout.Placement = FlyoutPlacementMode.Bottom;
        if (TryFindStyle("TaktChromeMenuFlyoutPresenterStyle", out var style))
            flyout.MenuFlyoutPresenterStyle = style;
    }

    /// <summary>
    /// 套用图标菜单项样式并关闭系统焦点白边。
    /// </summary>
    /// <param name="item">
    /// 菜单项。
    /// </param>
    /// <remarks>
    /// WinUI 打开 MenuFlyout 时默认把焦点落到第一项，白边会让未选中项看起来像当前项。
    /// 默认模板把图标限制为 16×16，这里改为按图标自身宽高排布。
    /// </remarks>
    private static void PrepareMenuItem(MenuFlyoutItem item)
    {
        item.UseSystemFocusVisuals = false;
        item.Text = string.Empty;
        item.MinWidth = 0;
        item.MinHeight = 0;
        if (TryFindStyle("TaktChromeMenuFlyoutItemStyle", out var style))
            item.Style = style;
    }

    /// <summary>
    /// 从应用资源取样式。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <param name="style">
    /// 找到的样式。
    /// </param>
    /// <returns>
    /// true=已找到。
    /// </returns>
    private static bool TryFindStyle(string key, out Style style)
    {
        style = null!;
        return Application.Current?.Resources is { } root && TryFindStyle(root, key, out style);
    }

    /// <summary>
    /// 在资源字典及其合并字典中查找样式。
    /// </summary>
    /// <param name="dictionary">
    /// 起始字典。
    /// </param>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <param name="style">
    /// 找到的样式。
    /// </param>
    /// <returns>
    /// true=已找到。
    /// </returns>
    private static bool TryFindStyle(ResourceDictionary dictionary, string key, out Style style)
    {
        if (dictionary.TryGetValue(key, out var value) && value is Style found)
        {
            style = found;
            return true;
        }

        foreach (var merged in dictionary.MergedDictionaries)
        {
            if (TryFindStyle(merged, key, out style))
                return true;
        }

        style = null!;
        return false;
    }

    /// <summary>
    /// 给菜单项套用或清除选中样式。
    /// </summary>
    /// <param name="item">
    /// 菜单项。
    /// </param>
    /// <param name="selected">
    /// true=当前项。
    /// </param>
    private static void ApplySelected(MenuFlyoutItem item, bool selected)
    {
        if (selected)
        {
            item.Background = SelectedBackgroundBrush;
            item.Foreground = SelectedForegroundBrush;
            return;
        }

        item.ClearValue(Control.BackgroundProperty);
        item.ClearValue(Control.ForegroundProperty);
    }

    /// <summary>
    /// 给主题菜单项套用或清除与主题按钮一致的选中样式。
    /// </summary>
    /// <param name="item">
    /// 主题菜单项。
    /// </param>
    /// <param name="selected">
    /// true=当前项。
    /// </param>
    /// <param name="dark">
    /// true=当前为暗黑主题。
    /// </param>
    /// <remarks>
    /// Light 选中底色 #C05621，前景 #FFFFFF。
    /// Dark 选中底色 #F0B429，前景 #1F1F1F。
    /// </remarks>
    private static void ApplyThemeSelected(MenuFlyoutItem item, bool selected, bool dark)
    {
        if (selected)
        {
            item.Background = ResolveThemeBrush("ButtonThemeDefaultBrush", dark);
            item.Foreground = ResolveThemeBrush("ButtonTextOnThemeBrush", dark);
            return;
        }

        item.ClearValue(Control.BackgroundProperty);
        item.ClearValue(Control.ForegroundProperty);
    }

    /// <summary>
    /// 按悬停态刷新主题按钮图标颜色。
    /// </summary>
    /// <param name="icon">
    /// 当前主题图标。
    /// </param>
    /// <param name="filled">
    /// true=按钮已填充，图标用填充上的前景色。
    /// </param>
    private static void ApplyThemeIconColor(FontIcon icon, bool filled)
    {
        var dark = TaktThemeHelper.Current == ElementTheme.Dark;
        icon.Foreground = ResolveThemeBrush(filled ? "ButtonTextOnThemeBrush" : "ButtonThemeDefaultBrush", dark);
    }

    /// <summary>
    /// 从 ThemeDictionaries 读取当前主题画刷。
    /// </summary>
    /// <param name="key">
    /// 画刷资源键。
    /// </param>
    /// <param name="dark">
    /// true=暗黑主题。
    /// </param>
    /// <returns>
    /// 主题画刷；找不到时回退到明亮焦橙或暗黑琥珀。
    /// </returns>
    private static Brush ResolveThemeBrush(string key, bool dark)
    {
        if (Application.Current?.Resources is { } resources
            && TryFindThemeBrush(resources, dark ? "Dark" : "Light", key, out var brush))
        {
            return brush;
        }

        if (key == "ButtonTextOnThemeBrush")
        {
            return dark
                ? new SolidColorBrush(Color.FromArgb(255, 31, 31, 31))
                : new SolidColorBrush(Colors.White);
        }

        return dark
            ? new SolidColorBrush(Color.FromArgb(255, 240, 180, 41))
            : new SolidColorBrush(Color.FromArgb(255, 192, 86, 33));
    }

    /// <summary>
    /// 在资源字典及其合并字典中查找主题画刷。
    /// </summary>
    /// <param name="dictionary">
    /// 起始资源字典。
    /// </param>
    /// <param name="themeKey">
    /// ThemeDictionaries 键，Light 或 Dark。
    /// </param>
    /// <param name="key">
    /// 画刷资源键。
    /// </param>
    /// <param name="brush">
    /// 找到的画刷。
    /// </param>
    /// <returns>
    /// true=找到画刷。
    /// </returns>
    private static bool TryFindThemeBrush(ResourceDictionary dictionary, string themeKey, string key, out Brush brush)
    {
        if (dictionary.ThemeDictionaries.TryGetValue(themeKey, out var themeObject)
            && themeObject is ResourceDictionary themeDictionary
            && themeDictionary.TryGetValue(key, out var value)
            && value is Brush found)
        {
            brush = found;
            return true;
        }

        foreach (var merged in dictionary.MergedDictionaries)
        {
            if (TryFindThemeBrush(merged, themeKey, key, out brush))
                return true;
        }

        brush = null!;
        return false;
    }

    /// <summary>
    /// 刷新语言按钮国旗与提示。
    /// </summary>
    /// <param name="button">
    /// 语言图标按钮。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    private static void SyncLanguageButton(Button button, ITaktSerialTxtLanguageService language)
    {
        button.Content = new Image
        {
            Source = CreateFlagSource(language.CurrentLanguage),
            Width = 22,
            Height = 16
        };
        SyncLanguageTooltip(button, language);
    }

    /// <summary>
    /// 创建下拉项国旗图标。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// 国旗图标。
    /// </returns>
    private static IconElement CreateFlagIcon(string languageCode)
        => new ImageIcon { Source = CreateFlagSource(languageCode) };

    /// <summary>
    /// 读取语言对应国旗。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <returns>
    /// SVG 图像源。
    /// </returns>
    /// <remarks>
    /// 文件位于运行目录 Assets/Flags/{LanguageCode}.svg。
    /// </remarks>
    private static SvgImageSource CreateFlagSource(string languageCode)
    {
        var path = Path.Combine(AppContext.BaseDirectory, "Assets", "Flags", languageCode + ".svg");
        return new SvgImageSource(new Uri(path))
        {
            RasterizePixelWidth = 22,
            RasterizePixelHeight = 16
        };
    }

    /// <summary>
    /// 按当前语言刷新按钮提示。
    /// </summary>
    /// <param name="button">
    /// 语言图标按钮。
    /// </param>
    /// <param name="language">
    /// 语言服务。
    /// </param>
    private static void SyncLanguageTooltip(Button button, ITaktSerialTxtLanguageService language)
    {
        ToolTipService.SetToolTip(button, TaktLocalizer.T("ui.text.language.label"));
    }

    /// <summary>
    /// 应用主题菜单选择并刷新按钮。
    /// </summary>
    /// <param name="theme">
    /// 目标主题。
    /// </param>
    /// <param name="reapplyWindow">
    /// 需要再次套用的窗口。
    /// </param>
    /// <param name="button">
    /// 主题图标按钮。
    /// </param>
    /// <param name="icon">
    /// 当前主题图标。
    /// </param>
    /// <param name="lightItem">
    /// 明亮菜单项。
    /// </param>
    /// <param name="darkItem">
    /// 暗黑菜单项。
    /// </param>
    private static void ApplyThemeChoice(
        ElementTheme theme,
        Window? reapplyWindow,
        Button button,
        FontIcon icon,
        MenuFlyoutItem lightItem,
        MenuFlyoutItem darkItem)
    {
        if (_syncing)
            return;

        TaktThemeHelper.SetTheme(theme);
        if (reapplyWindow is not null)
            TaktThemeHelper.Reapply(reapplyWindow);
        SyncTheme(button, icon, lightItem, darkItem);
    }
}
