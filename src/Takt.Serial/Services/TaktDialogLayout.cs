// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktDialogLayout.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：统一弹窗的分类标题与正文、明细、注意事项分层排版。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models.Helpers;
using Takt.Models.Security;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 弹窗分层排版：分类标题、正文、明细卡片与红色注意事项。
/// </summary>
/// <remarks>
/// 标题只表示类别或动作，例如提示、注意、警告、新增、编辑、删除。
/// 正文保持默认前景色与 14 号字；明细放在卡片内按「名称 / 值」两列对齐；注意事项与错误明细用红色显示；操作说明类提醒用蓝色显示。
/// </remarks>
internal static class TaktDialogLayout
{
    /// <summary>
    /// 提示类标题键。
    /// </summary>
    public const string InfoTitle = "ui.text.dialoginfo.title";

    /// <summary>
    /// 注意类标题键。
    /// </summary>
    public const string NoticeTitle = "ui.text.dialognotice.title";

    /// <summary>
    /// 警告类标题键。
    /// </summary>
    public const string WarningTitle = "ui.text.dialogwarning.title";

    /// <summary>
    /// 正文字号。
    /// </summary>
    private const double BodyFontSize = 14;

    /// <summary>
    /// 正文行高。
    /// </summary>
    private const double BodyLineHeight = 24;

    /// <summary>
    /// 明细名称的最大长度，超过则整行显示。
    /// </summary>
    private const int MaxLabelLength = 32;

    /// <summary>
    /// 逐行排版的最大行数，超出部分合并为一段。
    /// </summary>
    private const int MaxDetailLines = 200;

    /// <summary>
    /// 归入「注意」的校验、前置条件与业务限制键。
    /// </summary>
    /// <remarks>
    /// 涵盖导入文件格式、输入规则、记录重复或不存在、内置数据保护。
    /// </remarks>
    private static readonly HashSet<string> NoticeKeys = new(StringComparer.Ordinal)
    {
        "ui.text.id.label",
        "ui.text.n0.message",
        "ui.text.sourcelogpathcontainsillegalcharacters.message",
        "ui.text.admincannotbedeleted.message",
        "ui.text.admincannotbedisabled.message",
        "ui.text.adminmustmaintainthesuperuserrole.message",
        "ui.text.builtinculturescannotbedeleted.message",
        "ui.text.builtinrolescannotbeadded.message",
        "ui.text.builtinrolescannotbedeleted.message",
        "ui.text.thecurrentlyloggedinusercannotbedeleted.message",
        "ui.text.thesuperuserrolecannotbedeactivated.message",
        "ui.text.keepatleastoneenabledculture.message",
        "ui.text.selectatleastonerole.message",
        "ui.text.maintainculturesfirst.status",
        "ui.text.excel.message",
        "ui.text.xlsx.message",
        "ui.text.importfiledoesnothaveenoughrowsorcolumns.message",
        "ui.text.importtableheader.message",
        "ui.text.insufficientnumberofrowsandcolumns.fragment",
        "ui.text.thenumberofimportedheadercolumnsisinsufficient.message",
        "ui.text.onlyorcanbeentered.message",
        "ui.text.theimportfiledoesnotexist.message",
        "ui.text.avatarfiledoesnotexist.message",
        "ui.text.avataronlysupportssvggifpngandjpg.message",
        "ui.text.thecharactercodelengthcannotexceed.message",
        "ui.text.thepermissioncodemustbealllowercaseandha.message",
        "ui.text.thestarttimecannotbelaterthantheendtime.message",
        "ui.text.theusertypemustbesuperuserguestuserorenduser.message",
        "ui.text.translationkeymustbelowercaseenglishwith.message",
        "ui.text.permissionalreadyexists.message",
        "ui.text.rolealreadyexists.message",
        "ui.text.translationkeyalreadyexists.message",
        "ui.text.useralreadyexists.message",
        "ui.text.culturedoesnotexist.message",
        "ui.text.culturedoesnotexist2.message",
        "ui.text.culturenotavailable.message",
        "ui.text.permissiondoesnotexist.message",
        "ui.text.recorddoesnotexist.message",
        "ui.text.rolepermsdonotexist.message",
        "ui.text.roledoesnotexist.message",
        "ui.text.rolehasbeendeactivated.message",
        "ui.text.systemmenudoesnotexist.message",
        "ui.text.thecharacterdoesntexist.message",
        "ui.text.translationdoesnotexist.message",
        "ui.text.translationdoesnotexist2.message",
        "ui.text.userdeactivated.message",
        "ui.text.userdoesnotexist.message",
        "ui.text.userdoesnotexist2.message",
        "ui.text.userroledoesnotexist.message"
    };

    /// <summary>
    /// 归入「注意」的带占位符模板键。
    /// </summary>
    /// <remarks>
    /// 这类异常抛出时已替换占位符，按模板固定文字匹配。
    /// </remarks>
    private static readonly string[] NoticeTemplateKeys =
    [
        "ui.text.containsillegalcharactersandcontrolchara.message",
        "ui.text.fieldcontainssqldsnippet.error",
        "ui.text.inputtoolong.invalid",
        "ui.text.inputuimarkup.invalid",
        "ui.text.inputempty.required",
        "ui.text.inputcommand.invalid",
        "ui.text.importrowcolumnsshort.invalid"
    ];

    /// <summary>
    /// 已生成的模板匹配规则，按语言缓存。
    /// </summary>
    private static (string Culture, Regex[] Rules) NoticeRules = (string.Empty, []);

    /// <summary>
    /// 按提示内容选择标题。
    /// </summary>
    /// <param name="message">
    /// 调用方传入的正文键或文本。
    /// </param>
    /// <returns>
    /// 需要用户先处理的前置条件用「注意」，其余用「提示」。
    /// </returns>
    public static string ResolveInfoTitle(string? message)
        => IsPrecondition(message) ? NoticeTitle : InfoTitle;

    /// <summary>
    /// 按错误内容选择标题。
    /// </summary>
    /// <param name="message">
    /// 调用方传入的正文键或文本。
    /// </param>
    /// <returns>
    /// 校验或前置条件不满足用「注意」，操作失败用「警告」。
    /// </returns>
    public static string ResolveErrorTitle(string? message)
        => IsPrecondition(message) ? NoticeTitle : WarningTitle;

    /// <summary>
    /// 按确认动作选择标题。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的动作键。
    /// </param>
    /// <returns>
    /// 删除、导入、同步或警告标题键。
    /// </returns>
    public static string ResolveConfirmTitle(string? subject)
    {
        var key = (subject ?? string.Empty).Trim();
        if (IsDeleteAction(key))
            return "ui.text.dialogdelete.title";
        if (key.Contains("import", StringComparison.OrdinalIgnoreCase))
            return "ui.text.dialogimport.title";
        if (key.Contains("sync", StringComparison.OrdinalIgnoreCase))
            return "ui.text.dialogsync.title";
        return WarningTitle;
    }

    /// <summary>
    /// 按分类标题选择消息框图标。
    /// </summary>
    /// <param name="category">
    /// 分类标题键。
    /// </param>
    /// <returns>
    /// 注意、警告或提示图标。
    /// </returns>
    public static TaktDialogIcon ResolveIcon(string category)
        => category switch
        {
            NoticeTitle => TaktDialogIcon.Notice,
            WarningTitle => TaktDialogIcon.Warning,
            _ => TaktDialogIcon.Info
        };

    /// <summary>
    /// 按错误内容选择消息框图标。
    /// </summary>
    /// <param name="message">
    /// 调用方传入的正文键或文本。
    /// </param>
    /// <returns>
    /// 校验或前置条件不满足用注意图标，操作失败用失败图标。
    /// </returns>
    public static TaktDialogIcon ResolveErrorIcon(string? message)
        => IsPrecondition(message) ? TaktDialogIcon.Notice : TaktDialogIcon.Error;

    /// <summary>
    /// 按确认动作选择消息框图标。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的动作键。
    /// </param>
    /// <param name="note">
    /// 注意事项键或文本，可空。
    /// </param>
    /// <returns>
    /// 删除或带注意事项的确认用警告图标，其余用询问图标。
    /// </returns>
    public static TaktDialogIcon ResolveConfirmIcon(string? subject, string? note)
        => IsDeleteAction((subject ?? string.Empty).Trim()) || !TaktStringHelper.IsNullOrWhiteSpace(note)
            ? TaktDialogIcon.Warning
            : TaktDialogIcon.Question;

    /// <summary>
    /// 按表单动作选择标题。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的动作键。
    /// </param>
    /// <param name="isCreate">
    /// 是否为新增。
    /// </param>
    /// <param name="isEdit">
    /// 是否为编辑。
    /// </param>
    /// <returns>
    /// 新增、编辑、分配标题键；都不是时沿用原动作键。
    /// </returns>
    public static string ResolveFormTitle(string? subject, bool isCreate, bool isEdit)
    {
        var key = (subject ?? string.Empty).Trim();
        if (isCreate)
            return "ui.text.dialogcreate.title";
        if (isEdit)
            return "ui.text.dialogedit.title";
        if (key.StartsWith("ui.text.assign", StringComparison.Ordinal))
            return "ui.text.dialogassign.title";
        return key.Length == 0 ? "ui.text.enter.message" : key;
    }

    /// <summary>
    /// 创建提示框正文。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的主题键，仅在正文为空时使用。
    /// </param>
    /// <param name="message">
    /// 正文键或文本。
    /// </param>
    /// <param name="note">
    /// 注意事项键或文本，可空。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    public static UIElement CreateInfoBody(string? subject, string? message, string? note, XamlRoot xamlRoot)
    {
        var raw = TaktStringHelper.IsNullOrWhiteSpace(message) ? subject : message;
        var text = PrepareText(raw);
        var lines = TrySplitFileResult(text) ?? SplitLines(text);
        return CreateBody(lines, PrepareText(note), ResolveMaxHeight(xamlRoot));
    }

    /// <summary>
    /// 创建带蓝色提醒的正文，用于操作说明。
    /// </summary>
    /// <param name="message">
    /// 正文键或文本。
    /// </param>
    /// <param name="reminder">
    /// 提醒键或文本。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    public static UIElement CreateReminderBody(string? message, string? reminder, XamlRoot xamlRoot)
    {
        var root = (StackPanel)CreateBody(SplitLines(PrepareText(message)), null, ResolveMaxHeight(xamlRoot));
        var text = PrepareText(reminder);
        if (text.Length > 0)
            root.Children.Add(CreateReminder(text));
        return root;
    }

    /// <summary>
    /// 创建警告框正文：统计明细之后用红色列出错误明细。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的主题键，仅在正文为空时使用。
    /// </param>
    /// <param name="message">
    /// 正文键或文本。
    /// </param>
    /// <param name="errors">
    /// 错误明细，可空。
    /// </param>
    /// <param name="note">
    /// 注意事项键或文本，可空。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    public static UIElement CreateWarningBody(string? subject, string? message, string? errors, string? note, XamlRoot xamlRoot)
    {
        var raw = TaktStringHelper.IsNullOrWhiteSpace(message) ? subject : message;
        var errorLines = SplitLines(PrepareText(errors)).Where(x => !TaktStringHelper.IsNullOrWhiteSpace(x)).ToList();
        return CreateBody(SplitLines(PrepareText(raw)), PrepareText(note), ResolveMaxHeight(xamlRoot), errorLines);
    }

    /// <summary>
    /// 创建错误框正文：首行为失败的操作，其后为原因。
    /// </summary>
    /// <param name="subject">
    /// 失败的操作。
    /// </param>
    /// <param name="message">
    /// 失败原因。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    public static UIElement CreateErrorBody(string? subject, string? message, XamlRoot xamlRoot)
    {
        var text = PrepareText(message);
        return IsPrecondition(message)
            ? CreateBody(SplitLines(text), string.Empty, ResolveMaxHeight(xamlRoot))
            : CreateFailureBody(BuildErrorLines(PrepareText(subject), text), ResolveMaxHeight(xamlRoot));
    }

    /// <summary>
    /// 创建失败正文：首行为失败的操作，其后的原因用红色显示。
    /// </summary>
    /// <param name="lines">
    /// 已翻译的各行。
    /// </param>
    /// <param name="maxHeight">
    /// 正文与原因的最大高度。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    public static UIElement CreateFailureBody(IReadOnlyList<string> lines, double maxHeight)
    {
        var items = lines.SkipWhile(TaktStringHelper.IsNullOrWhiteSpace).ToList();
        return CreateBody(items.Take(1).ToList(), null, maxHeight, items.Skip(1).ToList());
    }

    /// <summary>
    /// 创建确认框正文。
    /// </summary>
    /// <param name="subject">
    /// 调用方传入的动作键。
    /// </param>
    /// <param name="message">
    /// 确认询问。
    /// </param>
    /// <param name="note">
    /// 注意事项键或文本，可空。
    /// </param>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 分层后的正文。
    /// </returns>
    /// <remarks>
    /// 删除确认只保留问句作为正文，问号之后的说明去掉；没有指定注意事项时统一提示删除后不可恢复。
    /// </remarks>
    public static UIElement CreateConfirmBody(string? subject, string? message, string? note, XamlRoot xamlRoot)
    {
        var text = PrepareText(message);
        var noteText = PrepareText(note);
        if (IsDeleteAction((subject ?? string.Empty).Trim()))
        {
            var end = text.LastIndexOfAny(['？', '?']);
            if (end >= 0)
                text = text[..(end + 1)].Replace(" ？", "？", StringComparison.Ordinal);

            if (noteText.Length == 0)
                noteText = TaktLocalizer.T("ui.text.dialogdeleteirreversible.message");
        }

        return CreateBody(SplitLines(text), noteText, ResolveMaxHeight(xamlRoot));
    }

    /// <summary>
    /// 创建已翻译文本的分层正文。
    /// </summary>
    /// <param name="lines">
    /// 已翻译的各行。首个非空行为正文，其余为明细。
    /// </param>
    /// <param name="note">
    /// 已翻译的注意事项，可空。
    /// </param>
    /// <param name="maxHeight">
    /// 正文与明细的最大高度。
    /// </param>
    /// <param name="errors">
    /// 已翻译的错误明细，以红色显示在明细下方；可空。
    /// </param>
    /// <returns>
    /// 可滚动正文与固定在下方的注意事项。
    /// </returns>
    public static UIElement CreateBody(IReadOnlyList<string> lines, string? note, double maxHeight, IReadOnlyList<string>? errors = null)
    {
        var panel = new StackPanel { Spacing = 12 };
        var index = 0;
        while (index < lines.Count && TaktStringHelper.IsNullOrWhiteSpace(lines[index]))
            index++;

        if (index < lines.Count)
        {
            panel.Children.Add(CreateText(lines[index].Trim()));
            AddDetails(panel, lines.Skip(index + 1).ToList());
        }

        if (errors is { Count: > 0 })
            AddDetails(panel, errors.ToList(), ResolveNoteBrush());

        var root = new StackPanel { Spacing = 12 };
        var scroller = new ScrollViewer
        {
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            MaxHeight = maxHeight,
            Content = panel
        };
        scroller.SizeChanged += (_, _) =>
            panel.Padding = new Thickness(0, 0, panel.ActualHeight > maxHeight ? 12 : 0, 0);
        root.Children.Add(scroller);
        if (!TaktStringHelper.IsNullOrWhiteSpace(note))
            root.Children.Add(CreateNote(note));
        return root;
    }

    /// <summary>
    /// 组合错误框的首行与原因。
    /// </summary>
    /// <param name="subject">
    /// 已翻译的失败操作。
    /// </param>
    /// <param name="message">
    /// 已翻译的失败原因。
    /// </param>
    /// <returns>
    /// 首行为失败操作、其余为原因的各行。
    /// </returns>
    public static List<string> BuildErrorLines(string subject, string message)
    {
        var lines = SplitLines(message);
        var head = subject.Trim().TrimEnd('。', '.');
        if (head.Length == 0)
            return lines;

        var first = lines.FindIndex(x => !TaktStringHelper.IsNullOrWhiteSpace(x));
        if (first >= 0 && lines[first].Trim().TrimEnd('。', '.', '！', '!') == head.TrimEnd('！', '!'))
            return lines;

        lines.Insert(0, head);
        return lines;
    }

    /// <summary>
    /// 创建红色注意事项。
    /// </summary>
    /// <param name="note">
    /// 已翻译的注意事项，多条以换行分隔。
    /// </param>
    /// <returns>
    /// 每条一行、行首为警告图标的红色文本。
    /// </returns>
    /// <remarks>
    /// 每条文案不超过 40 个字符，不加「注意：」前缀。
    /// </remarks>
    public static StackPanel CreateNote(string note)
        => CreateMarkedLines(note, "\uE7BA", ResolveNoteBrush());

    /// <summary>
    /// 创建蓝色提醒，用于操作说明。
    /// </summary>
    /// <param name="reminder">
    /// 已翻译的提醒，多条以换行分隔。
    /// </param>
    /// <returns>
    /// 每条一行、行首为信息图标的蓝色文本。
    /// </returns>
    /// <remarks>
    /// 每条文案不超过 40 个字符，不加「提醒：」前缀。
    /// </remarks>
    public static StackPanel CreateReminder(string reminder)
        => CreateMarkedLines(reminder, "\uE946", ResolveReminderBrush());

    /// <summary>
    /// 把多条提示逐行排成图标加文本。
    /// </summary>
    /// <param name="text">
    /// 已翻译的提示，多条以换行分隔。
    /// </param>
    /// <param name="glyph">
    /// 行首图标字形。
    /// </param>
    /// <param name="brush">
    /// 图标与文本颜色。
    /// </param>
    /// <returns>
    /// 纵向排列的提示行。
    /// </returns>
    private static StackPanel CreateMarkedLines(string text, string glyph, Brush brush)
    {
        var panel = new StackPanel { Spacing = 4 };
        foreach (var line in SplitLines(text).Where(x => !TaktStringHelper.IsNullOrWhiteSpace(x)))
        {
            var row = new Grid { ColumnSpacing = 8 };
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            var block = CreateText(line.Trim());
            block.Foreground = brush;
            Grid.SetColumn(block, 1);
            row.Children.Add(new FontIcon
            {
                Glyph = glyph,
                FontSize = 14,
                Height = BodyLineHeight,
                VerticalAlignment = VerticalAlignment.Top,
                Foreground = brush
            });
            row.Children.Add(block);
            panel.Children.Add(row);
        }

        return panel;
    }

    /// <summary>
    /// 取得提醒使用的蓝色画刷。
    /// </summary>
    /// <returns>
    /// 浅色主题用深蓝，深色主题用浅蓝。
    /// </returns>
    public static Brush ResolveReminderBrush()
        => new SolidColorBrush(TaktThemeHelper.Current == ElementTheme.Dark
            ? Windows.UI.Color.FromArgb(255, 100, 181, 246)
            : Windows.UI.Color.FromArgb(255, 21, 101, 192));

    /// <summary>
    /// 取得注意事项使用的红色画刷。
    /// </summary>
    /// <returns>
    /// 浅色主题用深红，深色主题用浅红。
    /// </returns>
    public static Brush ResolveNoteBrush()
        => new SolidColorBrush(TaktThemeHelper.Current == ElementTheme.Dark
            ? Windows.UI.Color.FromArgb(255, 255, 120, 130)
            : Windows.UI.Color.FromArgb(255, 209, 36, 47));

    /// <summary>
    /// 创建明细卡片。
    /// </summary>
    /// <param name="lines">
    /// 已翻译的明细行，含冒号的行按名称与值两列对齐。
    /// </param>
    /// <param name="brush">
    /// 明细文字颜色；为空时沿用正文颜色。
    /// </param>
    /// <returns>
    /// 带边框的明细卡片。
    /// </returns>
    public static Border CreateDetailCard(IReadOnlyList<string> lines, Brush? brush = null)
    {
        var grid = new Grid { ColumnSpacing = 16, RowSpacing = 4 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

        foreach (var line in lines)
        {
            var row = grid.RowDefinitions.Count;
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            if (TrySplitNumbered(line, out var label, out var value) || TrySplitPair(line, out label, out value))
            {
                var labelBlock = CreateText(label);
                labelBlock.MaxWidth = 200;
                var valueBlock = CreateText(value);
                if (brush is null)
                {
                    labelBlock.Opacity = 0.65;
                }
                else
                {
                    labelBlock.Foreground = brush;
                    valueBlock.Foreground = brush;
                }

                Grid.SetRow(labelBlock, row);
                Grid.SetRow(valueBlock, row);
                Grid.SetColumn(valueBlock, 1);
                grid.Children.Add(labelBlock);
                grid.Children.Add(valueBlock);
                continue;
            }

            var block = CreateText(line.Trim());
            if (brush is not null)
                block.Foreground = brush;
            Grid.SetRow(block, row);
            Grid.SetColumnSpan(block, 2);
            grid.Children.Add(block);
        }

        return new Border
        {
            Padding = new Thickness(12, 8, 12, 8),
            CornerRadius = new CornerRadius(6),
            BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Windows.UI.Color.FromArgb(20, 128, 128, 128)),
            BorderBrush = new SolidColorBrush(Windows.UI.Color.FromArgb(64, 128, 128, 128)),
            Child = grid
        };
    }

    /// <summary>
    /// 把文本拆成行。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 各行文本。
    /// </returns>
    /// <remarks>
    /// 译文中以字面量 \\r\\n 书写的换行同样拆开。
    /// </remarks>
    public static List<string> SplitLines(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return [];
        return text
            .Replace("\\r\\n", "\n", StringComparison.Ordinal)
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .Split('\n')
            .ToList();
    }

    /// <summary>
    /// 翻译并逐行脱敏，保留换行与缩进。
    /// </summary>
    /// <param name="text">
    /// 翻译键或文本。
    /// </param>
    /// <returns>
    /// 可显示的多行文本。
    /// </returns>
    /// <remarks>
    /// 整段脱敏会把换行压成空格，所以逐行处理。
    /// </remarks>
    private static string PrepareText(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return string.Empty;
        var lines = SplitLines(TaktLocalizer.T(text)).Select(x => TaktSecretSanitizer.Mask(x));
        return string.Join("\n", lines).TrimEnd();
    }

    /// <summary>
    /// 把导出、下载成功的单行结果拆成正文与明细。
    /// </summary>
    /// <param name="text">
    /// 已翻译并脱敏的文本。
    /// </param>
    /// <returns>
    /// 拆分后的各行；不是文件结果时为 null。
    /// </returns>
    private static List<string>? TrySplitFileResult(string text)
    {
        if (text.Contains('\n'))
            return null;

        foreach (var key in new[] { "ui.text.exportsuccessful.success", "ui.text.templatedownloadsuccessful.success", "ui.text.downloadsuccessful.success" })
        {
            var head = TaktLocalizer.T(key).Trim();
            if (head == key || !text.StartsWith(head, StringComparison.Ordinal))
                continue;

            var rest = text[head.Length..].Trim();
            var lines = new List<string> { head.TrimEnd(':', '：').Trim() };
            var countLabel = TaktLocalizer.T("ui.text.dialogrowcount.label") + "：";
            var pathLabel = TaktLocalizer.T("ui.text.dialogfilepath.label") + "：";

            var arrow = rest.IndexOf('→');
            var space = rest.IndexOf(' ');
            if (arrow > 0)
            {
                lines.Add(countLabel + rest[..arrow].Trim());
                rest = rest[(arrow + 1)..].Trim();
            }
            else if (space > 0 && rest[..space].All(char.IsDigit))
            {
                lines.Add(countLabel + rest[..space]);
                rest = rest[(space + 1)..].Trim();
            }

            if (rest.Length > 0)
                lines.Add(pathLabel + rest);
            return lines;
        }

        return null;
    }

    /// <summary>
    /// 把明细行按段加入正文面板。
    /// </summary>
    /// <param name="panel">
    /// 正文面板。
    /// </param>
    /// <param name="lines">
    /// 正文之后的各行。
    /// </param>
    /// <param name="brush">
    /// 明细文字颜色；为空时沿用正文颜色。
    /// </param>
    /// <remarks>
    /// 空行分段。段首行不缩进且其后为缩进行时，段首行作为段标题。
    /// </remarks>
    private static void AddDetails(StackPanel panel, List<string> lines, Brush? brush = null)
    {
        var overflow = lines.Count > MaxDetailLines ? lines.Skip(MaxDetailLines).ToList() : [];
        var group = new List<string>();
        foreach (var line in lines.Take(MaxDetailLines))
        {
            if (!TaktStringHelper.IsNullOrWhiteSpace(line))
            {
                group.Add(line);
                continue;
            }

            AddGroup(panel, group, brush);
            group = [];
        }

        AddGroup(panel, group, brush);
        if (overflow.Count > 0)
            panel.Children.Add(CreateDetailCard([string.Join(Environment.NewLine, overflow)], brush));
    }

    /// <summary>
    /// 加入一段明细。
    /// </summary>
    /// <param name="panel">
    /// 正文面板。
    /// </param>
    /// <param name="group">
    /// 同一段内的各行。
    /// </param>
    /// <param name="brush">
    /// 明细文字颜色；为空时沿用正文颜色。
    /// </param>
    private static void AddGroup(StackPanel panel, List<string> group, Brush? brush)
    {
        if (group.Count == 0)
            return;
        if (group.Count > 1 && !char.IsWhiteSpace(group[0][0]) && char.IsWhiteSpace(group[1][0]))
        {
            var section = new StackPanel { Spacing = 4 };
            var header = CreateText(group[0].Trim());
            header.FontWeight = FontWeights.SemiBold;
            section.Children.Add(header);
            section.Children.Add(CreateDetailCard(group.Skip(1).ToList(), brush));
            panel.Children.Add(section);
            return;
        }

        panel.Children.Add(CreateDetailCard(group, brush));
    }

    /// <summary>
    /// 把「1. 内容」拆成序号与内容。
    /// </summary>
    /// <param name="line">
    /// 明细行。
    /// </param>
    /// <param name="number">
    /// 序号，含句点。
    /// </param>
    /// <param name="content">
    /// 内容。
    /// </param>
    /// <returns>
    /// 以序号开头时为 true。
    /// </returns>
    private static bool TrySplitNumbered(string line, out string number, out string content)
    {
        number = string.Empty;
        content = string.Empty;
        var text = line.Trim();
        var index = 0;
        while (index < text.Length && index < 3 && char.IsAsciiDigit(text[index]))
            index++;
        if (index == 0 || index + 1 >= text.Length || text[index] is not ('.' or '、' or '．') || text.Contains('\n'))
            return false;
        if (text[index] == '.' && !char.IsWhiteSpace(text[index + 1]))
            return false;

        number = text[..(index + 1)];
        content = text[(index + 1)..].Trim();
        return content.Length > 0;
    }

    /// <summary>
    /// 把「名称：值」拆成两段。
    /// </summary>
    /// <param name="line">
    /// 明细行。
    /// </param>
    /// <param name="label">
    /// 名称。
    /// </param>
    /// <param name="value">
    /// 值。
    /// </param>
    /// <returns>
    /// 可拆分时为 true。
    /// </returns>
    /// <remarks>
    /// 半角冒号后须跟空格，避免拆开盘符、网址和时间。
    /// </remarks>
    private static bool TrySplitPair(string line, out string label, out string value)
    {
        label = string.Empty;
        value = string.Empty;
        var text = line.Trim();
        if (text.Contains('\n'))
            return false;

        var index = text.IndexOf('：');
        var half = text.IndexOf(": ", StringComparison.Ordinal);
        if (half >= 0 && (index < 0 || half < index))
            index = half;
        if (index <= 0 || index > MaxLabelLength)
            return false;

        label = text[..index].Trim();
        value = text[(index + 1)..].Trim();
        return label.Length > 0 && value.Length > 0 && label.IndexOfAny(['\\', '/', '，', '。']) < 0;
    }

    /// <summary>
    /// 创建正文样式的文本。
    /// </summary>
    /// <param name="text">
    /// 显示文本。
    /// </param>
    /// <returns>
    /// 可选中、自动换行的文本。
    /// </returns>
    private static TextBlock CreateText(string text)
        => new()
        {
            Text = text,
            TextWrapping = TextWrapping.Wrap,
            IsTextSelectionEnabled = true,
            FontSize = BodyFontSize,
            LineHeight = BodyLineHeight
        };

    /// <summary>
    /// 判断正文是否为需要用户先处理的校验、前置条件或业务限制。
    /// </summary>
    /// <param name="message">
    /// 调用方传入的正文键或文本。
    /// </param>
    /// <returns>
    /// 属于「注意」类时为 true。
    /// </returns>
    /// <remarks>
    /// 只看首行。拼接文案中的每个翻译键都参与判断；首个键为失败类时保持「警告」。
    /// </remarks>
    private static bool IsPrecondition(string? message)
    {
        var text = SplitLines(message).FirstOrDefault(x => !TaktStringHelper.IsNullOrWhiteSpace(x))?.Trim() ?? string.Empty;
        if (text.Length == 0)
            return false;

        var keys = FindKeys(text);
        if (keys.Count > 0)
        {
            if (keys[0].EndsWith(".error", StringComparison.Ordinal) && !NoticeKeys.Contains(keys[0]))
                return false;
            return keys.Any(IsNoticeKey);
        }

        var resolved = TaktTranslationSeed.ResolveKey(text);
        if (resolved != text && IsNoticeKey(resolved))
            return true;
        return ResolveNoticeRules().Any(rule => rule.IsMatch(text));
    }

    /// <summary>
    /// 判断单个翻译键是否属于「注意」类。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 必填、无效、空状态、以「请」开头或已登记的限制键时为 true。
    /// </returns>
    private static bool IsNoticeKey(string key)
        => key.StartsWith("ui.text.please", StringComparison.Ordinal)
            || key.StartsWith("ui.text.thereareno", StringComparison.Ordinal)
            || key.EndsWith(".required", StringComparison.Ordinal)
            || key.EndsWith(".invalid", StringComparison.Ordinal)
            || key.EndsWith(".empty", StringComparison.Ordinal)
            || NoticeKeys.Contains(key);

    /// <summary>
    /// 取出文本中内嵌的全部翻译键。
    /// </summary>
    /// <param name="text">
    /// 可能拼接了翻译键与业务值的文本。
    /// </param>
    /// <returns>
    /// 按出现顺序排列的翻译键。
    /// </returns>
    private static List<string> FindKeys(string text)
    {
        const string prefix = "ui.text.";
        var keys = new List<string>();
        var start = text.IndexOf(prefix, StringComparison.Ordinal);
        while (start >= 0)
        {
            var end = start + prefix.Length;
            while (end < text.Length && (char.IsAsciiLetterOrDigit(text[end]) || text[end] == '.'))
                end++;
            var next = text.IndexOf(prefix, start + prefix.Length, StringComparison.Ordinal);
            if (next >= 0 && next < end)
                end = next;

            for (var length = end - start; length > prefix.Length; length--)
            {
                var candidate = text.Substring(start, length);
                if (!TaktTranslationSeed.ContainsKey(candidate))
                    continue;
                keys.Add(candidate);
                break;
            }

            start = next;
        }

        return keys;
    }

    /// <summary>
    /// 取得当前语言下「注意」类模板的匹配规则。
    /// </summary>
    /// <returns>
    /// 匹配规则。
    /// </returns>
    private static Regex[] ResolveNoticeRules()
    {
        var culture = TaktLocalizer.CurrentCulture ?? string.Empty;
        var cached = NoticeRules;
        if (cached.Rules.Length > 0 && cached.Culture == culture)
            return cached.Rules;

        var rules = new List<Regex>();
        foreach (var key in NoticeTemplateKeys)
        {
            foreach (var template in new[] { TaktLocalizer.T(key), TaktTranslationSeed.Text("zh-CN", key) }.Distinct())
            {
                var parts = Regex.Split(template.Trim(), @"\{[^}]+\}");
                if (template == key || parts.Length < 2 || parts.Sum(x => x.Trim().Length) < 4)
                    continue;
                rules.Add(new Regex("^" + string.Join(".*?", parts.Select(Regex.Escape)) + "$", RegexOptions.Singleline));
            }
        }

        NoticeRules = (culture, rules.ToArray());
        return NoticeRules.Rules;
    }

    /// <summary>
    /// 判断动作是否为删除。
    /// </summary>
    /// <param name="key">
    /// 动作键。
    /// </param>
    /// <returns>
    /// 删除或移除时为 true。
    /// </returns>
    private static bool IsDeleteAction(string key)
        => key.StartsWith("ui.text.delete", StringComparison.Ordinal)
            || key.StartsWith("ui.text.remove", StringComparison.Ordinal);

    /// <summary>
    /// 按窗口高度计算正文最大高度。
    /// </summary>
    /// <param name="xamlRoot">
    /// 当前窗口根。
    /// </param>
    /// <returns>
    /// 180 到 400 之间的高度。
    /// </returns>
    private static double ResolveMaxHeight(XamlRoot xamlRoot)
    {
        var rootH = xamlRoot.Size.Height;
        return rootH > 0 ? Math.Clamp(rootH * 0.45, 180, 400) : 280;
    }
}
