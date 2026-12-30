// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktDialogService.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：提示、确认、字段录入与穿梭框用 ContentDialog。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Serilog;
using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models;
using Takt.Models.Security;
using Takt.Serial.Controls;
using Windows.Storage.Pickers;
using WinRT.Interop;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 对话框服务：提示、确认、字段录入与穿梭框走 ContentDialog。
/// </summary>
public sealed class TaktDialogService : ITaktDialogService
{
    /// <summary>
    /// 字段下方错误提示预留高度。
    /// </summary>
    /// <remarks>
    /// 固定预留，出现错误时字段之间不跳动。
    /// </remarks>
    private const double FieldErrorHeight = 18;
    private Window? _window;
    private XamlRoot? _xamlRoot;
    private FrameworkElement? _root;
    private RoutedEventHandler? _loadedHandler;

    /// <summary>
    /// 附着窗口：写 HWND；Loaded 后写 XamlRoot。
    /// </summary>
    /// <param name="window">
    /// 活动窗口。
    /// </param>
    public void Attach(Window window)
    {
        DetachRootHandler();
        _window = window;
        _xamlRoot = null;
        TaktWindowHandleHelper.Hwnd = WindowNative.GetWindowHandle(window);
        if (window.Content is not FrameworkElement root)
            return;

        _root = root;
        if (root.XamlRoot is not null)
        {
            _xamlRoot = root.XamlRoot;
            return;
        }

        _loadedHandler = OnRootLoaded;
        root.Loaded += _loadedHandler;
    }

    /// <summary>
    /// Content Loaded：缓存 XamlRoot。
    /// </summary>
    /// <param name="sender">
    /// 根元素。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnRootLoaded(object sender, RoutedEventArgs e)
    {
        DetachRootHandler();
        if (sender is FrameworkElement fe)
            _xamlRoot = fe.XamlRoot;
        if (_window is not null)
            TaktWindowHandleHelper.Hwnd = WindowNative.GetWindowHandle(_window);
    }

    /// <summary>
    /// 解除根元素 Loaded 订阅。
    /// </summary>
    private void DetachRootHandler()
    {
        if (_root is not null && _loadedHandler is not null)
            _root.Loaded -= _loadedHandler;
        _root = null;
        _loadedHandler = null;
    }

    /// <summary>
    /// 显示成功提示。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 按 microsoft-ui-xaml ContentDialog：XamlRoot、Title、Content、CloseButtonText、ShowAsync。
    /// </remarks>
    public Task ShowInfoAsync(string title, string message)
        => ShowMessageAsync(title, message, "ui.text.tips.message");

    /// <summary>
    /// 显示错误提示。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 与成功提示使用同一 ContentDialog 风格，默认标题为错误。
    /// </remarks>
    public Task ShowErrorAsync(string title, string message)
        => ShowMessageAsync(title, message, "ui.text.error.error");

    /// <summary>
    /// 确认框。按钮顺序与颜色由 TaktButtonIcons 统一：取消在左、确认在右。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <param name="primaryButtonText">
    /// 确认按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <returns>
    /// 用户点确认则为 true。
    /// </returns>
    public async Task<bool> ConfirmAsync(
        string title,
        string message,
        string primaryButtonText = "ui.text.confirm.confirm",
        string closeButtonText = "ui.text.cancel.label")
    {
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，确认框视为取消：{Title}", title);
            return false;
        }

        var dialog = CreateDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.confirm.confirm" : title.Trim();
        var commands = TaktDialogCommandBar.Create(
            primaryButtonText,
            ResolvePrimaryHintKey(primaryButtonText),
            closeButtonText,
            ResolveConfirmCancelHint(title));
        dialog.Content = TaktDialogCommandBar.Wrap(
            new TextBlock
            {
                Text = TaktSecretSanitizer.Mask(message),
                TextWrapping = TextWrapping.WrapWholeWords
            },
            commands);
        commands.Bind(dialog);
        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
            return commands.Result == ContentDialogResult.Primary;
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "确认对话框显示失败：{Title}", title);
            return false;
        }
    }

    /// <summary>
    /// 字段录入框。取消在左、保存或主按钮在右，按钮带图标。按钮顺序与颜色由 TaktButtonIcons 统一：取消在左、确认在右。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="fields">
    /// 字段列表。
    /// </param>
    /// <param name="primaryButtonText">
    /// 保存按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <returns>
    /// 用户点保存则返回各字段当前值；取消或无法显示则为 null。
    /// </returns>
    public async Task<IReadOnlyList<string>?> PromptFieldsAsync(
        string title,
        IReadOnlyList<TaktDialogField> fields,
        string primaryButtonText = "ui.text.save.message",
        string closeButtonText = "ui.text.cancel.label")
    {
        ArgumentNullException.ThrowIfNull(fields);
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，字段框视为取消：{Title}", title);
            return null;
        }

        var readers = new List<Func<string>>(fields.Count);
        var errors = new List<TextBlock>(fields.Count);
        var inputs = new List<Control?>(fields.Count);
        TryFindBrush("SystemFillColorCriticalBrush", out var critical);

        var body = new StackPanel { Spacing = 4 };
        for (var index = 0; index < fields.Count; index++)
        {
            var field = fields[index];
            var row = new Grid { ColumnSpacing = 12 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(120) });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var label = new TextBlock
            {
                Text = TaktLocalizer.T(field.Label),
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(0, 8, 0, 0)
            };
            if (TryFindStyle("TaktQueryLabelStyle", out var labelStyle))
                label.Style = labelStyle;
            label.VerticalAlignment = VerticalAlignment.Top;
            var error = new TextBlock
            {
                Name = "tbFieldError" + index,
                MinHeight = FieldErrorHeight,
                FontSize = 12,
                Margin = new Thickness(0, 2, 0, 0),
                TextWrapping = TextWrapping.WrapWholeWords
            };
            if (critical is not null)
                error.Foreground = critical;

            Control? input = null;
            FrameworkElement editor;
            if (field.Dict is { } flagDict && ReferenceEquals(flagDict, TaktQueryDicts.FlagDict))
            {
                var toggle = new ToggleSwitch
                {
                    Name = "tglField" + index,
                    OnContent = TaktLocalizer.T(TaktFlagDict.YesName),
                    OffContent = TaktLocalizer.T(TaktFlagDict.NoName),
                    IsOn = string.Equals((field.Value ?? string.Empty).Trim(), TaktFlagDict.Yes, StringComparison.Ordinal),
                    IsEnabled = !field.IsReadOnly,
                    HorizontalAlignment = HorizontalAlignment.Left
                };
                ToolTipService.SetToolTip(toggle, field.IsReadOnly ? TaktLocalizer.ReadOnlyHint(field.Label) : TaktLocalizer.SelectPlaceholder(field.Label));
                toggle.Toggled += (_, _) => ClearFieldError(error, null);
                editor = toggle;
                readers.Add(() => toggle.IsOn ? TaktFlagDict.Yes : TaktFlagDict.No);
            }
            else if (field.Dict is { IsRadio: true } radioDict)
            {
                var radios = new RadioButtons
                {
                    Name = "rdoField" + index,
                    MaxColumns = Math.Max(1, radioDict.Options.Count),
                    IsEnabled = !field.IsReadOnly
                };
                foreach (var option in radioDict.Options)
                    radios.Items.Add(TaktLocalizer.T(option.Label));
                radios.SelectedIndex = ResolveDictIndex(radioDict, field.Value);
                ToolTipService.SetToolTip(radios, field.IsReadOnly ? TaktLocalizer.ReadOnlyHint(field.Label) : TaktLocalizer.SelectPlaceholder(field.Label));
                radios.SelectionChanged += (_, _) => ClearFieldError(error, null);
                editor = radios;
                readers.Add(() => radios.SelectedIndex >= 0 ? radioDict.Options[radios.SelectedIndex].Value : string.Empty);
            }
            else if (field.Dict is { } dropDict)
            {
                var labels = dropDict.Options.Select(option => TaktLocalizer.T(option.Label)).ToList();
                var stored = dropDict.Options.Select(option => option.Value).ToList();
                var drop = CreateDropDownChoice(
                    "btnField" + index,
                    labels,
                    stored,
                    ResolveDictIndex(dropDict, field.Value),
                    TaktLocalizer.SelectPlaceholder(field.Label),
                    !field.IsReadOnly,
                    field.IsReadOnly ? TaktLocalizer.ReadOnlyHint(field.Label) : TaktLocalizer.SelectPlaceholder(field.Label),
                    error);
                input = drop.Button;
                editor = drop.Button;
                readers.Add(drop.Read);
            }
            else if (field.Options.Count > 0)
            {
                var stored = field.Options.ToList();
                var labels = stored.Select(TaktLocalizer.T).ToList();
                var selected = stored.IndexOf(field.Value);
                var drop = CreateDropDownChoice(
                    "btnField" + index,
                    labels,
                    stored,
                    selected,
                    TaktLocalizer.SelectPlaceholder(field.Label),
                    !field.IsReadOnly,
                    field.IsReadOnly ? TaktLocalizer.ReadOnlyHint(field.Label) : TaktLocalizer.SelectPlaceholder(field.Label),
                    error);
                input = drop.Button;
                editor = drop.Button;
                readers.Add(drop.Read);
            }
            else if (field.IsAvatar)
            {
                editor = CreateAvatarEditor(field, readers);
            }
            else
            {
                var box = new TextBox
                {
                    Name = "txtField" + index,
                    Text = field.Value,
                    IsReadOnly = field.IsReadOnly,
                    IsEnabled = !field.IsReadOnly,
                    PlaceholderText = field.IsReadOnly ? string.Empty : TaktLocalizer.InputPlaceholder(field.Label),
                    MinHeight = 36
                };
                ToolTipService.SetToolTip(box, field.IsReadOnly ? TaktLocalizer.ReadOnlyHint(field.Label) : TaktLocalizer.InputPlaceholder(field.Label));
                box.TextChanged += (_, _) => ClearFieldError(error, box);
                input = box;
                editor = box;
                readers.Add(() => (box.Text ?? string.Empty).Trim());
            }

            var cell = new StackPanel();
            cell.Children.Add(editor);
            cell.Children.Add(error);
            Grid.SetColumn(cell, 1);
            row.Children.Add(label);
            row.Children.Add(cell);
            body.Children.Add(row);
            errors.Add(error);
            inputs.Add(input);
        }
        var dialog = CreateDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.enter.message" : title.Trim();
        var commands = TaktDialogCommandBar.Create(
            primaryButtonText,
            ResolvePrimaryHintKey(primaryButtonText),
            closeButtonText,
            ResolveFormCancelHint(title));
        dialog.Content = TaktDialogCommandBar.Wrap(body, commands);
        commands.Bind(dialog, () =>
        {
            var valid = true;
            for (var i = 0; i < fields.Count; i++)
            {
                var message = ValidateField(fields[i], readers[i]());
                if (message.Length == 0)
                {
                    ClearFieldError(errors[i], inputs[i]);
                    continue;
                }

                ShowFieldError(errors[i], inputs[i], message, critical);
                valid = false;
            }

            return valid;
        });

        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
            if (commands.Result != ContentDialogResult.Primary)
                return null;
            return readers.Select(x => x()).ToList();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "字段对话框显示失败：{Title}", title);
            return null;
        }
    }

    /// <summary>
    /// 校验单个录入字段。
    /// </summary>
    /// <param name="field">
    /// 字段定义。
    /// </param>
    /// <param name="entered">
    /// 当前录入值。
    /// </param>
    /// <returns>
    /// 错误提示；通过时为空串。
    /// </returns>
    /// <remarks>
    /// 依次检查必填、格式正则、头像格式与头像文件。
    /// </remarks>
    private static string ValidateField(TaktDialogField field, string entered)
    {
        if (field.IsRequired && TaktStringHelper.IsNullOrWhiteSpace(entered))
            return TaktLocalizer.FieldError(field.Label, "ui.text.cannotbeblank.required");

        var pattern = ResolveFieldPattern(field);
        if (!TaktStringHelper.IsNullOrEmpty(pattern)
            && !TaktStringHelper.IsNullOrEmpty(entered)
            && !TaktRegexHelper.IsMatch(entered, pattern))
            return TaktLocalizer.FieldError(field.Label, "ui.text.format.invalid");

        if (!field.IsAvatar || entered.Length == 0)
            return string.Empty;
        if (!TaktAvatar.IsSupported(entered))
            return TaktLocalizer.T("ui.text.avataronlysupportssvggifpngandjpg.message");
        if (TaktAvatar.Resolve(entered) is null)
            return TaktLocalizer.T("ui.text.avatarfiledoesnotexist.message");

        return string.Empty;
    }

    /// <summary>
    /// 在字段下方显示错误，并把输入框边框改为红色。
    /// </summary>
    /// <param name="error">
    /// 字段下方的错误提示。
    /// </param>
    /// <param name="input">
    /// 输入框或下拉按钮；开关、单选与头像为 null。
    /// </param>
    /// <param name="message">
    /// 错误提示。
    /// </param>
    /// <param name="critical">
    /// 错误色画刷。
    /// </param>
    private static void ShowFieldError(TextBlock error, Control? input, string message, Brush? critical)
    {
        error.Text = message;
        if (input is null || critical is null)
            return;

        input.BorderBrush = critical;
        input.BorderThickness = new Thickness(1);
    }

    /// <summary>
    /// 清除字段错误并恢复输入框边框。
    /// </summary>
    /// <param name="error">
    /// 字段下方的错误提示。
    /// </param>
    /// <param name="input">
    /// 输入框或下拉按钮；开关、单选与头像为 null。
    /// </param>
    private static void ClearFieldError(TextBlock error, Control? input)
    {
        error.Text = string.Empty;
        if (input is null)
            return;

        input.ClearValue(Control.BorderBrushProperty);
        input.ClearValue(Control.BorderThicknessProperty);
    }

    /// <summary>
    /// 取字典值在字典项中的序号。
    /// </summary>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <param name="value">
    /// 字典值。
    /// </param>
    /// <returns>
    /// 序号；找不到为 -1，不预选。
    /// </returns>
    private static int ResolveDictIndex(TaktQueryDict dict, string? value)
    {
        var key = (value ?? string.Empty).Trim();
        for (var i = 0; i < dict.Options.Count; i++)
        {
            if (string.Equals(dict.Options[i].Value, key, StringComparison.OrdinalIgnoreCase))
                return i;
        }

        return -1;
    }

    /// <summary>
    /// 下拉按钮选择结果。
    /// </summary>
    private sealed class DropDownChoice
    {
        /// <summary>
        /// 构造下拉按钮选择结果。
        /// </summary>
        /// <param name="button">
        /// 下拉按钮。
        /// </param>
        /// <param name="read">
        /// 读取当前选中的保存值。
        /// </param>
        public DropDownChoice(DropDownButton button, Func<string> read)
        {
            Button = button;
            Read = read;
        }

        /// <summary>
        /// 下拉按钮。
        /// </summary>
        public DropDownButton Button { get; }

        /// <summary>
        /// 读取当前选中的保存值。
        /// </summary>
        public Func<string> Read { get; }
    }

    /// <summary>
    /// 生成下拉按钮，选中后显示该项并返回保存值。
    /// </summary>
    /// <param name="name">
    /// 控件名。
    /// </param>
    /// <param name="labels">
    /// 显示文本。
    /// </param>
    /// <param name="stored">
    /// 与显示文本对应的保存值。
    /// </param>
    /// <param name="selectedIndex">
    /// 当前选中序号；未选中为 -1。
    /// </param>
    /// <param name="placeholder">
    /// 未选中时的占位文本。
    /// </param>
    /// <param name="isEnabled">
    /// 是否可改。
    /// </param>
    /// <param name="tooltip">
    /// 提示文本源文。
    /// </param>
    /// <param name="error">
    /// 字段下方错误提示。
    /// </param>
    /// <returns>
    /// 下拉按钮与读取器。
    /// </returns>
    /// <remarks>
    /// 菜单项用单选菜单项，同一组只保留一项。
    /// </remarks>
    private static DropDownChoice CreateDropDownChoice(
        string name,
        IReadOnlyList<string> labels,
        IReadOnlyList<string> stored,
        int selectedIndex,
        string placeholder,
        bool isEnabled,
        string tooltip,
        TextBlock error)
    {
        var chosen = selectedIndex >= 0 && selectedIndex < labels.Count ? selectedIndex : -1;
        var button = new DropDownButton
        {
            Name = name,
            Content = chosen >= 0 ? labels[chosen] : placeholder,
            IsEnabled = isEnabled,
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left
        };
        ToolTipService.SetToolTip(button, tooltip);
        var flyout = new MenuFlyout();
        for (var i = 0; i < labels.Count; i++)
        {
            var index = i;
            var item = new RadioMenuFlyoutItem
            {
                Text = labels[index],
                GroupName = name,
                IsChecked = index == chosen
            };
            item.Click += (_, _) =>
            {
                chosen = index;
                button.Content = labels[index];
                ClearFieldError(error, button);
            };
            flyout.Items.Add(item);
        }

        button.Flyout = flyout;
        return new DropDownChoice(button, () => chosen >= 0 ? stored[chosen] : string.Empty);
    }

    /// <summary>
    /// 头像录入：默认图标、预览、选择本地图片、清除。
    /// </summary>
    /// <param name="field">
    /// 头像字段。
    /// </param>
    /// <param name="readers">
    /// 字段读取器。
    /// </param>
    /// <returns>
    /// 头像编辑区。
    /// </returns>
    /// <remarks>
    /// 空值显示默认人物图标。选择文件支持 svg、gif、png、jpg、jpeg。
    /// </remarks>
    private FrameworkElement CreateAvatarEditor(TaktDialogField field, List<Func<string>> readers)
    {
        var preview = new TaktAvatarView
        {
            Width = 48,
            Height = 48,
            Avatar = field.Value,
            VerticalAlignment = VerticalAlignment.Center
        };
        var box = new TextBox
        {
            Text = field.Value,
            IsReadOnly = true,
            MinHeight = 36,
            PlaceholderText = TaktLocalizer.T("ui.text.defaulticon.message"),
            VerticalAlignment = VerticalAlignment.Center
        };
        ToolTipService.SetToolTip(box, TaktLocalizer.T("ui.text.avataronlysupportssvggifpngandjpg.message"));
        var browse = new Button
        {
            Name = "btnChooseAvatar",
            Content = TaktLocalizer.T("ui.text.chooseavatar.message"),
            MinHeight = 36,
            MinWidth = 0
        };
        ToolTipService.SetToolTip(browse, TaktLocalizer.T("ui.text.chooseavatar.message"));
        var clear = new Button
        {
            Name = "btnClearAvatar",
            Content = TaktLocalizer.T("ui.text.clearavatar.message"),
            MinHeight = 36,
            MinWidth = 0
        };
        ToolTipService.SetToolTip(clear, TaktLocalizer.T("ui.text.clearavatar.message"));

        void SetAvatar(string path)
        {
            box.Text = path;
            preview.Avatar = path;
        }

        browse.Click += async (_, _) =>
        {
            try
            {
                var picker = new FileOpenPicker
                {
                    SuggestedStartLocation = PickerLocationId.PicturesLibrary,
                    ViewMode = PickerViewMode.Thumbnail
                };
                picker.FileTypeFilter.Add(".svg");
                picker.FileTypeFilter.Add(".gif");
                picker.FileTypeFilter.Add(".png");
                picker.FileTypeFilter.Add(".jpg");
                picker.FileTypeFilter.Add(".jpeg");
                InitializeWithWindow.Initialize(picker, TaktWindowHandleHelper.Hwnd);
                var file = await picker.PickSingleFileAsync();
                if (file is null || TaktStringHelper.IsNullOrWhiteSpace(file.Path))
                    return;
                if (!TaktAvatar.IsSupported(file.Path))
                    return;
                SetAvatar(file.Path);
            }
            catch (Exception ex)
            {
                Log.Warning(ex, "选择头像失败");
            }
        };
        clear.Click += (_, _) => SetAvatar(string.Empty);

        var editor = new Grid { ColumnSpacing = 8, RowSpacing = 8 };
        editor.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        editor.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        editor.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        editor.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        Grid.SetRowSpan(preview, 2);
        editor.Children.Add(preview);
        Grid.SetColumn(box, 1);
        editor.Children.Add(box);
        var actions = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8
        };
        actions.Children.Add(browse);
        actions.Children.Add(clear);
        Grid.SetRow(actions, 1);
        Grid.SetColumn(actions, 1);
        editor.Children.Add(actions);
        readers.Add(() => (box.Text ?? string.Empty).Trim());
        return editor;
    }

    /// <summary>
    /// 穿梭框。左侧未选中，右侧已选中。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="subject">
    /// 当前对象说明。
    /// </param>
    /// <param name="items">
    /// 全部可选项目。
    /// </param>
    /// <param name="selectedKeys">
    /// 初始已选中编码。
    /// </param>
    /// <param name="requireSelection">
    /// true=保存前至少选择一项。
    /// </param>
    /// <param name="primaryButtonText">
    /// 保存按钮文案。
    /// </param>
    /// <param name="closeButtonText">
    /// 取消按钮文案。
    /// </param>
    /// <param name="requireSelectionMessage">
    /// 未选中任何项时的提示键。
    /// </param>
    /// <returns>
    /// 用户点保存则返回已选中编码；取消或无法显示则为 null。
    /// </returns>
    public async Task<IReadOnlyList<string>?> PromptTransferAsync(
        string title,
        string subject,
        IReadOnlyList<TaktTransferItem> items,
        IReadOnlyList<string> selectedKeys,
        bool requireSelection = false,
        string primaryButtonText = "ui.text.save.message",
        string closeButtonText = "ui.text.cancel.label",
        string requireSelectionMessage = "ui.text.selectatleastonerole.message")
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(selectedKeys);
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，穿梭框视为取消：{Title}", title);
            return null;
        }

        var selected = selectedKeys
            .Select(x => (x ?? string.Empty).Trim())
            .Where(x => x.Length > 0)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var leftAll = new List<TaktTransferItem>();
        var rightAll = new List<TaktTransferItem>();
        foreach (var item in items)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(item.Key))
                continue;
            if (selected.Contains(item.Key.Trim()))
                rightAll.Add(item);
            else
                leftAll.Add(item);
        }

        var left = CreateTransferPane("ui.text.unselected.message", leftAll);
        var right = CreateTransferPane("ui.text.selected.message", rightAll);
        RefreshTransferPane(left);
        RefreshTransferPane(right);

        var moveOut = CreateTransferMoveButton("\uE76B", "ui.text.remove.message");
        var moveIn = CreateTransferMoveButton("\uE76C", "ui.text.add.message");

        var error = new TextBlock
        {
            Visibility = Visibility.Collapsed,
            TextWrapping = TextWrapping.WrapWholeWords
        };
        if (TryFindBrush("SystemFillColorCriticalBrush", out var critical))
            error.Foreground = critical;

        moveIn.Click += (_, _) =>
        {
            MoveTransferItems(left, right);
            error.Visibility = Visibility.Collapsed;
        };
        moveOut.Click += (_, _) =>
        {
            MoveTransferItems(right, left);
            error.Visibility = Visibility.Collapsed;
        };
        left.List.DoubleTapped += (_, e) =>
        {
            CheckTransferItemFromSource(e.OriginalSource);
            MoveTransferItems(left, right);
            error.Visibility = Visibility.Collapsed;
        };
        right.List.DoubleTapped += (_, e) =>
        {
            CheckTransferItemFromSource(e.OriginalSource);
            MoveTransferItems(right, left);
            error.Visibility = Visibility.Collapsed;
        };

        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            Spacing = 8,
            VerticalAlignment = VerticalAlignment.Center,
            Padding = new Thickness(8, 0, 8, 0)
        };
        buttons.Children.Add(moveOut);
        buttons.Children.Add(moveIn);

        var grid = new Grid { ColumnSpacing = 12 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(left.Root, 0);
        Grid.SetColumn(buttons, 1);
        Grid.SetColumn(right.Root, 2);
        grid.Children.Add(left.Root);
        grid.Children.Add(buttons);
        grid.Children.Add(right.Root);

        var body = new StackPanel { Spacing = 12 };
        if (!TaktStringHelper.IsNullOrWhiteSpace(subject))
        {
            body.Children.Add(new TextBlock
            {
                Text = TaktLocalizer.T(subject.Trim()),
                TextWrapping = TextWrapping.WrapWholeWords
            });
        }

        body.Children.Add(grid);
        body.Children.Add(error);

        var dialog = CreateTransferDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.enter.message" : title.Trim();
        var commands = TaktDialogCommandBar.Create(
            primaryButtonText,
            ResolvePrimaryHintKey(primaryButtonText),
            closeButtonText,
            ResolveFormCancelHint(title));
        dialog.Content = TaktDialogCommandBar.Wrap(body, commands);
        commands.Bind(dialog, () =>
        {
            if (!requireSelection || rightAll.Count > 0)
                return true;
            error.Text = TaktLocalizer.T(requireSelectionMessage);
            error.Visibility = Visibility.Visible;
            return false;
        });

        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
            if (commands.Result != ContentDialogResult.Primary)
                return null;
            return rightAll.Select(x => x.Key.Trim()).ToList();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "穿梭框显示失败：{Title}", title);
            return null;
        }
    }

    /// <summary>
    /// 导入框。次按钮下载模板，主按钮上传，关闭按钮取消。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 说明文字。
    /// </param>
    /// <returns>
    /// 模板下载、上传或取消。
    /// </returns>
    public async Task<TaktImportDialogChoice> ShowImportAsync(string title, string message)
    {
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，导入框视为取消：{Title}", title);
            return TaktImportDialogChoice.Cancel;
        }

        var dialog = CreateDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.import.label" : title.Trim();
        var commands = TaktDialogCommandBar.Create(
            "ui.text.upload.message",
            "ui.text.upload.hint",
            "ui.text.cancel.label",
            TaktLocalizer.DiscardAndCloseHint("ui.text.import.label"),
            "ui.text.templatedownload.label",
            "ui.text.templatedownload.hint");
        dialog.Content = TaktDialogCommandBar.Wrap(
            new TextBlock
            {
                Text = TaktSecretSanitizer.Mask(message),
                TextWrapping = TextWrapping.WrapWholeWords
            },
            commands);
        commands.Bind(dialog);
        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
            return commands.Result switch
            {
                ContentDialogResult.Primary => TaktImportDialogChoice.Upload,
                ContentDialogResult.Secondary => TaktImportDialogChoice.DownloadTemplate,
                _ => TaktImportDialogChoice.Cancel
            };
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "导入对话框显示失败：{Title}", title);
            return TaktImportDialogChoice.Cancel;
        }
    }

    /// <summary>
    /// 导出框。主按钮全部(行数)，次按钮当前(行数)，右上角关闭视为取消。颜色由 TaktButtonIcons 统一。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 说明文字。
    /// </param>
    /// <param name="allCount">
    /// 全部记录行数。
    /// </param>
    /// <param name="currentCount">
    /// 当前页行数。
    /// </param>
    /// <returns>
    /// 全部、当前或取消。
    /// </returns>
    public async Task<TaktExportDialogChoice> ShowExportAsync(string title, string message, int allCount, int currentCount)
    {
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，导出框视为取消：{Title}", title);
            return TaktExportDialogChoice.Cancel;
        }

        var dialog = CreateDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.export.label" : title.Trim();
        var commands = TaktDialogCommandBar.Create(
            "ui.text.all2.message" + allCount + ")",
            "ui.text.all.hint",
            cancelText: null,
            secondaryText: "ui.text.current.message" + currentCount + ")",
            secondaryHintKey: "ui.text.current.hint");
        dialog.Content = TaktDialogCommandBar.Wrap(
            new TextBlock
            {
                Text = TaktSecretSanitizer.Mask(message),
                TextWrapping = TextWrapping.WrapWholeWords
            },
            commands);
        commands.Bind(dialog);
        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
            return commands.Result switch
            {
                ContentDialogResult.Primary => TaktExportDialogChoice.All,
                ContentDialogResult.Secondary => TaktExportDialogChoice.Current,
                _ => TaktExportDialogChoice.Cancel
            };
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "导出对话框显示失败：{Title}", title);
            return TaktExportDialogChoice.Cancel;
        }
    }

    /// <summary>
    /// 显示统一消息提示框。
    /// </summary>
    /// <param name="title">
    /// 标题。
    /// </param>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <param name="fallbackTitle">
    /// 标题为空时使用的默认标题。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 按 microsoft-ui-xaml ContentDialog：设置 XamlRoot、Title、Content、CloseButtonText 后调用 ShowAsync。
    /// CloseButtonText 为关闭。关闭按钮使用 CloseButtonStyle。正文可滚动、可选中。
    /// </remarks>
    private async Task ShowMessageAsync(string title, string message, string fallbackTitle)
    {
        var xamlRoot = ResolveXamlRoot();
        if (xamlRoot is null)
        {
            Log.Warning("TaktDialogService 未附着 XamlRoot，消息框未显示：{Title}", title);
            return;
        }

        var dialog = CreateDialog(xamlRoot);
        dialog.Title = TaktStringHelper.IsNullOrWhiteSpace(title) ? fallbackTitle : title.Trim();
        dialog.Content = CreateMessageBody(TaktSecretSanitizer.Mask(message), xamlRoot);
        dialog.CloseButtonText = "ui.text.close.message";
        dialog.CloseButtonStyle = RequireStyle("CloseButtonStyle");
        dialog.DefaultButton = ContentDialogButton.Close;
        try
        {
            LocalizeDialog(dialog);
            await TaktContentDialogHelper.ShowAsync(dialog);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "消息对话框显示失败：{Title}", title);
        }
    }

    /// <summary>
    /// 创建 ContentDialog。
    /// </summary>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 对话框。
    /// </returns>
    /// <remarks>
    /// 宽度按窗口计算，约 520–640。XamlRoot 必须在显示前设置。
    /// </remarks>
    private static ContentDialog CreateDialog(XamlRoot xamlRoot)
    {
        var rootW = xamlRoot.Size.Width;
        var maxW = rootW > 0 ? Math.Clamp(rootW * 0.72, 520, 640) : 640;
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            FullSizeDesired = false
        };
        dialog.Resources["ContentDialogMinWidth"] = 520.0;
        dialog.Resources["ContentDialogMaxWidth"] = maxW;
        TaktThemeHelper.ApplyToContentDialog(dialog);
        return dialog;
    }

    /// <summary>
    /// 消息框正文：可滚动可选中文本。
    /// </summary>
    /// <param name="message">
    /// 正文。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 可滚动正文。
    /// </returns>
    /// <remarks>
    /// 高度按窗口高度限制在 180 到 360。
    /// </remarks>
    private static UIElement CreateMessageBody(string message, XamlRoot xamlRoot)
    {
        var rootH = xamlRoot.Size.Height;
        var maxBodyHeight = rootH > 0
            ? Math.Clamp(rootH * 0.4, 180, 360)
            : 280;

        return new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            MaxHeight = maxBodyHeight,
            Content = new TextBlock
            {
                Text = TaktLocalizer.T(message),
                TextWrapping = TextWrapping.WrapWholeWords,
                IsTextSelectionEnabled = true,
                FontSize = 14,
                LineHeight = 24
            }
        };
    }

    /// <summary>
    /// 创建穿梭框用 ContentDialog。
    /// </summary>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 对话框。
    /// </returns>
    /// <remarks>
    /// 宽度按窗口计算，约 720–860，便于并排放未选中与已选中。
    /// </remarks>
    private static ContentDialog CreateTransferDialog(XamlRoot xamlRoot)
    {
        var rootW = xamlRoot.Size.Width;
        var maxW = rootW > 0 ? Math.Clamp(rootW * 0.86, 720, 860) : 860;
        var dialog = new ContentDialog
        {
            XamlRoot = xamlRoot,
            FullSizeDesired = false
        };
        dialog.Resources["ContentDialogMinWidth"] = 720.0;
        dialog.Resources["ContentDialogMaxWidth"] = maxW;
        TaktThemeHelper.ApplyToContentDialog(dialog);
        return dialog;
    }

    /// <summary>
    /// 解析当前窗口 XamlRoot。
    /// </summary>
    /// <returns>
    /// 已附着的 XamlRoot；未附着则为 null。
    /// </returns>
    private XamlRoot? ResolveXamlRoot()
    {
        if (_window?.Content is FrameworkElement fe && fe.XamlRoot is not null)
        {
            _xamlRoot = fe.XamlRoot;
            return _xamlRoot;
        }

        return _xamlRoot;
    }

    /// <summary>
    /// 读取必需样式。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <returns>
    /// 找到的样式。
    /// </returns>
    private static Style RequireStyle(string key)
    {
        if (TryFindStyle(key, out var style))
            return style;
        throw new InvalidOperationException("ui.text.buttonstylenotfound.message" + key + "`。");
    }

    /// <summary>
    /// 查找应用资源中的样式。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <param name="style">
    /// 找到的样式。
    /// </param>
    /// <returns>
    /// 找到则为 true。
    /// </returns>
    private static bool TryFindStyle(string key, out Style style)
    {
        style = null!;
        var resources = Application.Current?.Resources;
        if (resources is null)
            return false;
        if (resources.TryGetValue(key, out var direct) && direct is Style found)
        {
            style = found;
            return true;
        }

        foreach (var dict in resources.MergedDictionaries)
        {
            if (dict.TryGetValue(key, out var nested) && nested is Style nestedStyle)
            {
                style = nestedStyle;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 查找应用资源中的画刷。
    /// </summary>
    /// <param name="key">
    /// 资源键。
    /// </param>
    /// <param name="brush">
    /// 找到的画刷。
    /// </param>
    /// <returns>
    /// 找到则为 true。
    /// </returns>
    private static bool TryFindBrush(string key, out Brush brush)
    {
        brush = null!;
        var resources = Application.Current?.Resources;
        if (resources is null)
            return false;
        if (resources.TryGetValue(key, out var direct) && direct is Brush found)
        {
            brush = found;
            return true;
        }

        foreach (var dict in resources.MergedDictionaries)
        {
            if (dict.TryGetValue(key, out var nested) && nested is Brush nestedBrush)
            {
                brush = nestedBrush;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 构造穿梭框一侧。
    /// </summary>
    /// <param name="title">
    /// 未选中或已选中。
    /// </param>
    /// <param name="all">
    /// 该侧全部项目。
    /// </param>
    /// <returns>
    /// 该侧控件。
    /// </returns>
    /// <remarks>
    /// 面板含全选框、标题、已选/总数、搜索框和带复选框的列表。
    /// </remarks>
    private static TransferPane CreateTransferPane(string title, List<TaktTransferItem> all)
    {
        var selectAll = new CheckBox
        {
            MinWidth = 0,
            Padding = new Thickness(0),
            Margin = new Thickness(0),
            VerticalAlignment = VerticalAlignment.Center,
            IsThreeState = true
        };
        var header = new TextBlock
        {
            Text = TaktLocalizer.T(title),
            FontWeight = FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(8, 0, 8, 0)
        };
        var count = new TextBlock
        {
            VerticalAlignment = VerticalAlignment.Center,
            HorizontalAlignment = HorizontalAlignment.Right
        };
        if (TryFindBrush("TextFillColorSecondaryBrush", out var secondary))
            count.Foreground = secondary;

        var headerGrid = new Grid();
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        headerGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        Grid.SetColumn(header, 1);
        Grid.SetColumn(count, 2);
        headerGrid.Children.Add(selectAll);
        headerGrid.Children.Add(header);
        headerGrid.Children.Add(count);

        var filter = new TextBox
        {
            PlaceholderText = TaktLocalizer.T("ui.text.filter.message"),
            MinHeight = 32,
            Padding = new Thickness(32, 0, 8, 0)
        };
        var searchIcon = new FontIcon
        {
            Glyph = "\uE721",
            FontSize = 12,
            Margin = new Thickness(10, 0, 0, 0),
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            IsHitTestVisible = false
        };
        if (TryFindBrush("TextFillColorSecondaryBrush", out var iconBrush))
            searchIcon.Foreground = iconBrush;
        var filterHost = new Grid();
        filterHost.Children.Add(filter);
        filterHost.Children.Add(searchIcon);

        var view = new ObservableCollection<TaktTransferItem>();
        var list = new ListView
        {
            ItemsSource = view,
            ItemTemplate = CreateTransferItemTemplate(),
            SelectionMode = ListViewSelectionMode.None,
            IsItemClickEnabled = true,
            MinHeight = 260,
            MaxHeight = 320,
            BorderThickness = new Thickness(0),
            Padding = new Thickness(4)
        };
        ApplyTransferListStyle(list);

        var empty = new TextBlock
        {
            Text = TaktLocalizer.T("ui.text.nodata.empty"),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            Visibility = Visibility.Collapsed
        };
        if (TryFindBrush("TextFillColorSecondaryBrush", out var emptyBrush))
            empty.Foreground = emptyBrush;

        var listHost = new Grid();
        listHost.Children.Add(list);
        listHost.Children.Add(empty);

        var pane = new TransferPane(title, all, view, header, filter, list, selectAll, count, empty);
        filter.TextChanged += (_, _) => RefreshTransferPane(pane);
        selectAll.Checked += (_, _) => SetTransferSelectAll(pane, true);
        selectAll.Unchecked += (_, _) => SetTransferSelectAll(pane, false);
        list.ItemClick += (_, e) => ToggleTransferItem(e.ClickedItem);
        WatchTransferItems(pane);

        var headerBar = new Border
        {
            Padding = new Thickness(12, 8, 12, 8),
            BorderThickness = new Thickness(0, 0, 0, 1),
            Child = headerGrid
        };
        var filterBar = new Border
        {
            Padding = new Thickness(8),
            Child = filterHost
        };
        if (TryFindBrush("DividerStrokeColorDefaultBrush", out var divider))
            headerBar.BorderBrush = divider;

        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        Grid.SetRow(headerBar, 0);
        Grid.SetRow(filterBar, 1);
        Grid.SetRow(listHost, 2);
        body.Children.Add(headerBar);
        body.Children.Add(filterBar);
        body.Children.Add(listHost);

        var root = new Border
        {
            BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(6),
            Padding = new Thickness(0),
            Child = body
        };
        if (TryFindBrush("DividerStrokeColorDefaultBrush", out var stroke))
            root.BorderBrush = stroke;
        if (TryFindBrush("CardBackgroundFillColorDefaultBrush", out var background))
            root.Background = background;
        pane.Root = root;
        return pane;
    }

    /// <summary>
    /// 生成带复选框的穿梭列表项模板。
    /// </summary>
    /// <returns>
    /// 每行前面带复选框的模板。
    /// </returns>
    /// <remarks>
    /// 复选框只负责显示勾选，点击整行切换 IsChecked。
    /// </remarks>
    private static DataTemplate CreateTransferItemTemplate()
    {
        const string xaml =
            "<DataTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'>" +
            "<Grid ColumnSpacing='8'>" +
            "<Grid.ColumnDefinitions>" +
            "<ColumnDefinition Width='Auto'/>" +
            "<ColumnDefinition Width='*'/>" +
            "</Grid.ColumnDefinitions>" +
            "<CheckBox IsChecked='{Binding IsChecked, Mode=OneWay}' MinWidth='0' Padding='0' VerticalAlignment='Center' IsHitTestVisible='False'/>" +
            "<TextBlock Grid.Column='1' Text='{Binding Text}' VerticalAlignment='Center'/>" +
            "</Grid>" +
            "</DataTemplate>";
        return (DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(xaml));
    }

    /// <summary>
    /// 让穿梭列表行与参考面板一致。
    /// </summary>
    /// <param name="list">
    /// 未选中或已选中列表。
    /// </param>
    /// <remarks>
    /// 复选框行无表格下边框，行高保持紧凑。
    /// </remarks>
    private static void ApplyTransferListStyle(ListView list)
    {
        var style = new Style(typeof(ListViewItem));
        style.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(8, 4, 8, 4)));
        style.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty, HorizontalAlignment.Stretch));
        style.Setters.Add(new Setter(Control.MinHeightProperty, 32.0));
        if (TryFindBrush("CardBackgroundFillColorDefaultBrush", out var background))
            style.Setters.Add(new Setter(Control.BackgroundProperty, background));
        list.ItemContainerStyle = style;
        if (TryFindBrush("CardBackgroundFillColorDefaultBrush", out var listBackground))
            list.Background = listBackground;
    }

    /// <summary>
    /// 生成穿梭框中间的图标按钮。
    /// </summary>
    /// <param name="glyph">
    /// 向左或向右箭头。
    /// </param>
    /// <param name="tip">
    /// 移出或移入。
    /// </param>
    /// <returns>
    /// 图标按钮。
    /// </returns>
    /// <remarks>
    /// E76B 对应移出，E76C 对应移入。提示文案走当前语言。
    /// </remarks>
    private static Button CreateTransferMoveButton(string glyph, string tip)
    {
        var button = new Button
        {
            Width = 32,
            Height = 32,
            MinWidth = 32,
            MinHeight = 32,
            Padding = new Thickness(0),
            Content = new FontIcon
            {
                Glyph = glyph,
                FontSize = 12
            }
        };
        ToolTipService.SetToolTip(button, TaktLocalizer.T(tip));
        if (TryFindStyle("PrimaryButtonStyle", out var primaryStyle))
            button.Style = primaryStyle;
        return button;
    }

    /// <summary>
    /// 按筛选刷新一侧可见项目。
    /// </summary>
    /// <param name="pane">
    /// 未选中或已选中一侧。
    /// </param>
    private static void RefreshTransferPane(TransferPane pane)
    {
        var raw = pane.Filter.Text ?? string.Empty;
        var keyword = TaktKeyword.Canonical(raw);
        if (!string.Equals(raw, keyword, StringComparison.Ordinal))
        {
            pane.Filter.Text = keyword;
            return;
        }

        pane.View.Clear();
        foreach (var item in pane.All.OrderBy(x => x.Text, StringComparer.CurrentCultureIgnoreCase))
        {
            if (keyword.Length > 0
                && !TaktKeyword.Contains(item.Text, keyword)
                && !TaktKeyword.Contains(item.Key, keyword))
                continue;
            pane.View.Add(item);
        }

        pane.Header.Text = TaktLocalizer.T(pane.Title);
        pane.Empty.Text = TaktLocalizer.T("ui.text.nodata.empty");
        WatchTransferItems(pane);
        UpdateTransferSelectionState(pane);
    }

    /// <summary>
    /// 监视该侧各项勾选变化。
    /// </summary>
    /// <param name="pane">
    /// 未选中或已选中一侧。
    /// </param>
    private static void WatchTransferItems(TransferPane pane)
    {
        foreach (var item in pane.All)
        {
            item.PropertyChanged -= pane.OnItemPropertyChanged;
            item.PropertyChanged += pane.OnItemPropertyChanged;
        }
    }

    /// <summary>
    /// 点击行时切换该项勾选。
    /// </summary>
    /// <param name="clicked">
    /// 当前点击项。
    /// </param>
    private static void ToggleTransferItem(object? clicked)
    {
        if (clicked is TaktTransferItem item)
            item.IsChecked = !item.IsChecked;
    }

    /// <summary>
    /// 从双击源找到穿梭项并勾选。
    /// </summary>
    /// <param name="source">
    /// 双击原始元素。
    /// </param>
    private static void CheckTransferItemFromSource(object? source)
    {
        var current = source as DependencyObject;
        while (current is not null)
        {
            if (current is FrameworkElement element && element.DataContext is TaktTransferItem item)
            {
                item.IsChecked = true;
                return;
            }

            current = VisualTreeHelper.GetParent(current);
        }
    }

    /// <summary>
    /// 按全选框勾选或清空当前可见项。
    /// </summary>
    /// <param name="pane">
    /// 未选中或已选中一侧。
    /// </param>
    /// <param name="selected">
    /// true 全选可见项，false 清空。
    /// </param>
    private static void SetTransferSelectAll(TransferPane pane, bool selected)
    {
        if (pane.Syncing)
            return;

        pane.Syncing = true;
        try
        {
            foreach (var item in pane.View)
                item.IsChecked = selected;
        }
        finally
        {
            pane.Syncing = false;
        }

        UpdateTransferSelectionState(pane);
    }

    /// <summary>
    /// 刷新已选计数、全选状态和空数据提示。
    /// </summary>
    /// <param name="pane">
    /// 未选中或已选中一侧。
    /// </param>
    /// <remarks>
    /// 计数格式为 已选数/该侧总数，例如 0/7。
    /// </remarks>
    private static void UpdateTransferSelectionState(TransferPane pane)
    {
        var selected = pane.All.Count(x => x.IsChecked);
        var visibleChecked = pane.View.Count(x => x.IsChecked);
        var visible = pane.View.Count;
        pane.Count.Text = selected + "/" + pane.All.Count;
        pane.Empty.Visibility = visible == 0 ? Visibility.Visible : Visibility.Collapsed;

        pane.Syncing = true;
        try
        {
            if (visible == 0 || visibleChecked == 0)
                pane.SelectAll.IsChecked = false;
            else if (visibleChecked == visible)
                pane.SelectAll.IsChecked = true;
            else
                pane.SelectAll.IsChecked = null;
        }
        finally
        {
            pane.Syncing = false;
        }
    }

    /// <summary>
    /// 把源侧当前选中项移到目标侧。
    /// </summary>
    /// <param name="source">
    /// 源侧。
    /// </param>
    /// <param name="target">
    /// 目标侧。
    /// </param>
    private static void MoveTransferItems(TransferPane source, TransferPane target)
    {
        var moving = source.All.Where(x => x.IsChecked).ToList();
        if (moving.Count == 0)
            return;

        foreach (var item in moving)
        {
            item.IsChecked = false;
            source.All.Remove(item);
            if (target.All.All(x => !string.Equals(x.Key, item.Key, StringComparison.OrdinalIgnoreCase)))
                target.All.Add(item);
        }

        RefreshTransferPane(source);
        RefreshTransferPane(target);
    }

    /// <summary>
    /// 穿梭框一侧。
    /// </summary>
    private sealed class TransferPane
    {
        /// <summary>
        /// 构造一侧。
        /// </summary>
        /// <param name="title">
        /// 未选中或已选中。
        /// </param>
        /// <param name="all">
        /// 该侧全部项目。
        /// </param>
        /// <param name="view">
        /// 当前可见项目。
        /// </param>
        /// <param name="header">
        /// 标题。
        /// </param>
        /// <param name="filter">
        /// 筛选框。
        /// </param>
        /// <param name="list">
        /// 列表。
        /// </param>
        /// <param name="selectAll">
        /// 全选框。
        /// </param>
        /// <param name="count">
        /// 已选/总数。
        /// </param>
        /// <param name="empty">
        /// 无数据提示。
        /// </param>
        public TransferPane(
            string title,
            List<TaktTransferItem> all,
            ObservableCollection<TaktTransferItem> view,
            TextBlock header,
            TextBox filter,
            ListView list,
            CheckBox selectAll,
            TextBlock count,
            TextBlock empty)
        {
            Title = title;
            All = all;
            View = view;
            Header = header;
            Filter = filter;
            List = list;
            SelectAll = selectAll;
            Count = count;
            Empty = empty;
            Root = new Border();
            OnItemPropertyChanged = (_, e) =>
            {
                if (Syncing)
                    return;
                if (!string.Equals(e.PropertyName, nameof(TaktTransferItem.IsChecked), StringComparison.Ordinal))
                    return;
                UpdateTransferSelectionState(this);
            };
        }

        /// <summary>
        /// 未选中或已选中。
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// 该侧全部项目。
        /// </summary>
        public List<TaktTransferItem> All { get; }

        /// <summary>
        /// 当前可见项目。
        /// </summary>
        public ObservableCollection<TaktTransferItem> View { get; }

        /// <summary>
        /// 标题。
        /// </summary>
        public TextBlock Header { get; }

        /// <summary>
        /// 筛选框。
        /// </summary>
        public TextBox Filter { get; }

        /// <summary>
        /// 列表。
        /// </summary>
        public ListView List { get; }

        /// <summary>
        /// 全选框。
        /// </summary>
        public CheckBox SelectAll { get; }

        /// <summary>
        /// 已选/总数。
        /// </summary>
        public TextBlock Count { get; }

        /// <summary>
        /// 无数据提示。
        /// </summary>
        public TextBlock Empty { get; }

        /// <summary>
        /// 同步全选框时为 true，避免勾选事件回写。
        /// </summary>
        public bool Syncing { get; set; }

        /// <summary>
        /// 该侧根控件，含圆角边框面板。
        /// </summary>
        public FrameworkElement Root { get; set; }

        /// <summary>
        /// 单项勾选变化时刷新计数。
        /// </summary>
        public PropertyChangedEventHandler OnItemPropertyChanged { get; }
    }

    /// <summary>
    /// 按当前语言刷新对话框标题、按钮与正文。
    /// </summary>
    /// <param name="dialog">
    /// 待显示对话框。
    /// </param>
    private static void LocalizeDialog(ContentDialog dialog)
    {
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.PrimaryButtonText))
            dialog.PrimaryButtonText = TaktLocalizer.T(dialog.PrimaryButtonText);
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.SecondaryButtonText))
            dialog.SecondaryButtonText = TaktLocalizer.T(dialog.SecondaryButtonText);
        if (!TaktStringHelper.IsNullOrWhiteSpace(dialog.CloseButtonText))
            dialog.CloseButtonText = TaktLocalizer.T(dialog.CloseButtonText);
        if (dialog.Title is string title)
            dialog.Title = TaktLocalizer.T(title);
        else if (dialog.Title is DependencyObject titleNode)
            TaktUiLocalizer.Apply(titleNode);
        if (dialog.Content is string body)
            dialog.Content = TaktLocalizer.T(body);
        else if (dialog.Content is DependencyObject content)
            TaktUiLocalizer.Apply(content);
    }

    /// <summary>
    /// 取得字段录入框关联的格式正则。
    /// </summary>
    /// <param name="field">
    /// 录入字段。
    /// </param>
    /// <returns>
    /// 正则表达式；没有关联时为空。
    /// </returns>
    private static string ResolveFieldPattern(TaktDialogField field)
    {
        if (!TaktStringHelper.IsNullOrEmpty(field.Pattern))
            return field.Pattern;
        return field.Label switch
        {
            "ui.text.usercode.label" => TaktRegexHelper.UserNamePattern,
            "ui.text.username.label" => TaktRegexHelper.DisplayNamePattern,
            "ui.text.nickname.label" => TaktRegexHelper.NickNamePattern,
            "ui.text.email.label" => TaktRegexHelper.EmailPattern,
            "ui.text.menucode.label" => TaktRegexHelper.MenuCodePattern,
            "ui.text.parentid.label" => @"^[1-9][0-9]*$",
            "ui.text.permissioncode.label" or "ui.text.permissionencoding.label" => TaktRegexHelper.PermCodePattern,
            "ui.text.permissionname.message" or "ui.text.menuname.label" => TaktRegexHelper.MenuNamePattern,
            "ui.text.rolecode.label" => TaktRegexHelper.RoleCodePattern,
            "ui.text.charactername.label" => TaktRegexHelper.RoleNamePattern,
            "ui.text.culturecode.label" => TaktRegexHelper.CultureCodePattern,
            "ui.text.culturename.label" => TaktRegexHelper.CultureNamePattern,
            "ui.text.translationkey.label" => TaktRegexHelper.TransKeyPattern,
            _ => string.Empty
        };
    }

    /// <summary>
    /// 按对话框标题拼接放弃并关闭提示。
    /// </summary>
    /// <param name="title">
    /// 对话框标题键或文案。
    /// </param>
    /// <returns>
    /// 已翻译的取消提示。
    /// </returns>
    /// <remarks>
    /// 新增类标题用「放弃新增并关闭」，编辑类标题用「放弃更改并关闭」，其余用「放弃{标题}并关闭」。
    /// </remarks>
    private static string ResolveFormCancelHint(string? title)
    {
        var key = TaktStringHelper.IsNullOrWhiteSpace(title) ? string.Empty : title.Trim();
        var text = TaktLocalizer.T(key);
        if (IsCreateDialog(key, text))
            return TaktLocalizer.DiscardAndCloseHint("ui.text.create.fragment");
        if (IsEditDialog(key, text))
            return TaktLocalizer.DiscardAndCloseHint("ui.text.changes.fragment");
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return TaktLocalizer.T("ui.text.cancel.hint");
        return TaktLocalizer.DiscardAndCloseHint(key);
    }

    /// <summary>
    /// 按确认框标题拼接取消并关闭提示。
    /// </summary>
    /// <param name="title">
    /// 确认框标题键或文案。
    /// </param>
    /// <returns>
    /// 已翻译的取消提示。
    /// </returns>
    private static string ResolveConfirmCancelHint(string? title)
    {
        var key = TaktStringHelper.IsNullOrWhiteSpace(title) ? "ui.text.confirm.confirm" : title.Trim();
        return TaktLocalizer.CancelAndCloseHint(key);
    }

    /// <summary>
    /// 判断字段框是否为新增。
    /// </summary>
    /// <param name="key">
    /// 标题键。
    /// </param>
    /// <param name="text">
    /// 当前语言标题。
    /// </param>
    /// <returns>
    /// 新增对话框时为 true。
    /// </returns>
    private static bool IsCreateDialog(string key, string text)
        => key.Contains("addnew", StringComparison.OrdinalIgnoreCase)
            || key.Contains("addrole", StringComparison.OrdinalIgnoreCase)
            || key.Contains("newculture", StringComparison.OrdinalIgnoreCase)
            || key.Contains("newtranslation", StringComparison.OrdinalIgnoreCase)
            || key.Contains("newscript", StringComparison.OrdinalIgnoreCase)
            || key.Contains("newmaterial", StringComparison.OrdinalIgnoreCase)
            || key.Contains(".new", StringComparison.OrdinalIgnoreCase)
            || text.Contains("新增", StringComparison.Ordinal)
            || text.Contains("新建", StringComparison.Ordinal);

    /// <summary>
    /// 判断字段框是否为编辑。
    /// </summary>
    /// <param name="key">
    /// 标题键。
    /// </param>
    /// <param name="text">
    /// 当前语言标题。
    /// </param>
    /// <returns>
    /// 编辑对话框时为 true。
    /// </returns>
    private static bool IsEditDialog(string key, string text)
        => key.Contains("edit", StringComparison.OrdinalIgnoreCase)
            || text.Contains("编辑", StringComparison.Ordinal)
            || text.Contains("編輯", StringComparison.Ordinal);

    /// <summary>
    /// 按主按钮文案选择提示文本键。
    /// </summary>
    /// <param name="primaryButtonText">
    /// 主按钮简体原文。
    /// </param>
    /// <returns>
    /// 对应 hint 键。
    /// </returns>
    private static string ResolvePrimaryHintKey(string primaryButtonText)
    {
        var text = (primaryButtonText ?? string.Empty).Trim();
        if (text.StartsWith("ui.text.confirm.confirm", StringComparison.Ordinal) || text.StartsWith("ui.text.ok2.message", StringComparison.Ordinal))
            return "ui.text.confirm.hint";
        if (text.StartsWith("ui.text.save.message", StringComparison.Ordinal))
            return "ui.text.save.hint";
        return "ui.text.save.hint";
    }

}
