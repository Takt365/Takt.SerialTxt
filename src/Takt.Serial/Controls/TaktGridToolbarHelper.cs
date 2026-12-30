// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktGridToolbarHelper.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：表格工具栏：高级查询与列显隐设置。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.System;

using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models;
using Takt.Serial.Localization;
using Takt.Serial.Services;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格工具栏通用行为：按列高级查询，以及列显隐。
/// </summary>
public static class TaktGridToolbarHelper
{
    private static readonly ConditionalWeakTable<DataGrid, GridQueryState> States = new();

    /// <summary>
    /// 高级查询命令按钮最小高度。
    /// </summary>
    private const double AdvancedQueryCommandMinHeight = 36;

    /// <summary>
    /// 高级查询输入框与下拉按钮的最小宽度。
    /// </summary>
    /// <remarks>
    /// 列宽取本列条件实际宽度的最大值，不小于该值。
    /// </remarks>
    private const double AdvancedQueryColumnWidth = 280;

    /// <summary>
    /// 高级查询列间距。
    /// </summary>
    private const double AdvancedQueryColumnSpacing = 16;

    /// <summary>
    /// 高级查询条件区右侧留给滚动条的宽度。
    /// </summary>
    /// <remarks>
    /// WinUI 滚动条浮在内容上方，留出这段宽度后不遮挡输入框。
    /// </remarks>
    private const double AdvancedQueryScrollGutter = 20;

    /// <summary>
    /// 对话框左右内边距与边框合计。
    /// </summary>
    private const double AdvancedQueryDialogChrome = 50;

    /// <summary>
    /// 对话框与窗口左右边缘保留的合计宽度。
    /// </summary>
    private const double AdvancedQueryWindowMargin = 96;

    /// <summary>
    /// 条件区最小可见高度。
    /// </summary>
    private const double AdvancedQueryMinListHeight = 240;

    /// <summary>
    /// 对话框标题、底栏与上下内边距合计高度。
    /// </summary>
    /// <remarks>
    /// 条件区高度扣除这段后，对话框整体不超出窗口。
    /// </remarks>
    private const double AdvancedQueryReservedHeight = 240;

    /// <summary>
    /// 判定日期时间字段时抽样的行数。
    /// </summary>
    private const int AdvancedQueryTimeSampleSize = 50;

    /// <summary>
    /// 期间条件开始与结束的分隔符。
    /// </summary>
    private const char RangeSeparator = '|';

    /// <summary>
    /// 日期时间文本格式。
    /// </summary>
    private static readonly string[] DateTimeFormats =
    [
        "yyyy-MM-dd HH:mm:ss.fff",
        "yyyy-MM-dd HH:mm:ss",
        "yyyy-MM-dd HH:mm",
        "yyyy/MM/dd HH:mm:ss",
        "yyyy/MM/dd HH:mm",
        "yyyyMMddHHmmss",
        "yyyy-MM-ddTHH:mm:ss"
    ];

    /// <summary>
    /// 日期文本格式。
    /// </summary>
    private static readonly string[] DateFormats = ["yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd"];

    /// <summary>
    /// 时间文本格式。
    /// </summary>
    private static readonly string[] TimeFormats = ["HH:mm:ss", "HH:mm"];

    /// <summary>
    /// 高级查询每行条件数。
    /// </summary>
    /// <remarks>
    /// 四个应用统一为一行两列。
    /// </remarks>
    private const int AdvancedQueryColumns = 2;

    /// <summary>
    /// 打开高级查询对话框，并按列条件过滤当前表格全量行。
    /// </summary>
    /// <param name="sender">
    /// 高级查询按钮。
    /// </param>
    /// <param name="grid">
    /// 目标表格；空则从可视树查找。
    /// </param>
    /// <returns>
    /// 对话框关闭后完成的任务。
    /// </returns>
    /// <remarks>
    /// 重置在左，查询在右。关闭由 ContentDialog 标题栏统一放到右上角。
    /// 查询按钮 QueryButtonStyle 与放大镜图标，重置按钮 InfoButtonStyle 与重置图标。
    /// 查询和重置放在对话框内容底栏，避免 ContentDialog 命令列在第二次打开时重叠。
    /// 在 TaktQueryDicts 登记字典的列按字典值或显示名称精确匹配：是否、成功失败用单选，其余字典用下拉按钮。
    /// 日期时间列按期间查询：日期列用开始、结束日期，没有空值的日期列默认当前月；只有时分的列用开始、结束时间。
    /// 用户、角色等数据表字段不用选择器，与其余文本列一样按包含关系模糊查询。
    /// 其余列用输入框，条件转半角并自动转换大小写后保存，匹配时忽略大小写。
    /// 一行两列，列宽取条件实际宽度，对话框随内容变宽，超出窗口时两列平分可用宽度。
    /// 条件区右侧留出滚动条宽度，滚动条不压住输入框。
    /// </remarks>
    public static async Task ShowAdvancedQueryAsync(object sender, DataGrid? grid = null)
    {
        if (sender is not FrameworkElement button)
            return;

        grid ??= FindOwnerGrid(button);
        if (grid is null || grid.XamlRoot is null)
            return;
        if (grid.Tag is not ITaktPagedObjectSource source)
            return;

        var state = States.GetValue(grid, static _ => new GridQueryState());
        EnsureBaseline(state, source);

        var fields = CollectQueryFields(grid);
        if (fields.Count == 0)
            return;

        IReadOnlyList<object> rowsForKinds = state.Baseline ?? source.GetItems();
        state.TimeFields.Clear();
        foreach (var field in fields)
        {
            if (TryResolveTimeField(rowsForKinds, field.Path, out var timeField))
                state.TimeFields[field.Path] = timeField;
        }

        var rootSize = grid.XamlRoot.Size;
        const int columns = AdvancedQueryColumns;
        var maxDialogWidth = Math.Max(AdvancedQueryColumnWidth, rootSize.Width - AdvancedQueryWindowMargin);
        var panel = new Grid
        {
            ColumnSpacing = AdvancedQueryColumnSpacing,
            RowSpacing = 12,
            Padding = new Thickness(0, 0, AdvancedQueryScrollGutter, 0)
        };
        for (var column = 0; column < columns; column++)
            panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var rows = (fields.Count + columns - 1) / columns;
        for (var row = 0; row < rows; row++)
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var editors = new List<AdvancedQueryEditor>(fields.Count);
        for (var index = 0; index < fields.Count; index++)
        {
            var field = fields[index];
            state.Filters.TryGetValue(field.Path, out var previous);
            AdvancedQueryEditor editor;
            if (state.TimeFields.TryGetValue(field.Path, out var timeField))
                editor = CreateRangeEditor(field.Path, timeField, previous);
            else if (TaktQueryDicts.TryGet(field.Path, out var dict) && dict is not null)
                editor = dict.IsRadio
                    ? CreateRadioEditor(field.Path, field.Header, dict, previous)
                    : CreateDictEditor(field.Path, field.Header, dict, previous);
            else
                editor = CreateTextEditor(field.Path, field.Header, previous);
            var cell = new StackPanel { Spacing = 4 };
            cell.Children.Add(new TextBlock { Text = Takt.Serial.Localization.TaktLocalizer.T(field.Header) });
            cell.Children.Add(editor.Element);
            Grid.SetRow(cell, index / columns);
            Grid.SetColumn(cell, index % columns);
            panel.Children.Add(cell);
            editors.Add(editor);
        }

        panel.Loaded += (_, _) => FitAdvancedQueryColumns(panel, maxDialogWidth - AdvancedQueryDialogChrome);

        var confirmed = false;
        var resetButton = CreateAdvancedQueryCommandButton(
            "btnAdvancedQueryReset",
            "InfoButtonStyle",
            "\uE777",
            TaktLocalizer.Key("ui.text.reset.label", "ui.text.reset.label"),
            TaktLocalizer.Key("ui.text.reset.hint", "ui.text.reset.label"));
        var queryButton = CreateAdvancedQueryCommandButton(
            "btnAdvancedQuerySubmit",
            "QueryButtonStyle",
            "\uE721",
            TaktLocalizer.Key("ui.text.query2.label", "ui.text.query2.label"),
            TaktLocalizer.Key("ui.text.query2.hint", "ui.text.query2.label"));
        resetButton.HorizontalAlignment = HorizontalAlignment.Left;
        queryButton.HorizontalAlignment = HorizontalAlignment.Right;

        var footer = new Grid { Margin = new Thickness(0, 24, 0, 0) };
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        Grid.SetColumn(queryButton, 1);
        footer.Children.Add(resetButton);
        footer.Children.Add(queryButton);

        var body = new Grid();
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var scroller = new ScrollViewer
        {
            Content = panel,
            MaxHeight = Math.Max(
                AdvancedQueryMinListHeight,
                Math.Min(rootSize.Height * 0.6, rootSize.Height - AdvancedQueryWindowMargin - AdvancedQueryReservedHeight)),
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto
        };
        Grid.SetRow(footer, 1);
        body.Children.Add(scroller);
        body.Children.Add(footer);

        var dialog = new ContentDialog
        {
            Content = body,
            XamlRoot = grid.XamlRoot
        };
        dialog.Resources["ContentDialogMaxWidth"] = maxDialogWidth;
        dialog.Resources["ContentDialogMaxHeight"] = Math.Max(
            AdvancedQueryMinListHeight + AdvancedQueryReservedHeight,
            rootSize.Height - AdvancedQueryWindowMargin);
        dialog.Title = CreateAdvancedQueryTitle();
        TaktThemeHelper.ApplyToContentDialog(dialog);
        resetButton.Click += (_, _) => ResetAdvancedQuery(editors, state, source);
        queryButton.Click += (_, _) =>
        {
            confirmed = true;
            dialog.Hide();
        };
        dialog.KeyDown += (_, args) =>
        {
            if (args.Key != VirtualKey.Enter)
                return;

            confirmed = true;
            dialog.Hide();
            args.Handled = true;
        };
        await TaktContentDialogHelper.ShowAsync(dialog);
        if (!confirmed)
            return;

        var overlay = TaktWaitOverlay.FindOwner(grid);
        overlay?.Show(Takt.Serial.Localization.TaktLocalizer.T("ui.text.querying.status"));
        if (overlay is not null)
            await TaktWaitOverlay.WaitForFrameAsync();

        state.Filters.Clear();
        foreach (var editor in editors)
        {
            var value = editor.Read();
            if (value.Length > 0)
                state.Filters[editor.Path] = value;
        }

        ApplyAdvancedFilter(source, state);
        if (overlay is not null)
            await overlay.HideAsync();
    }

    /// <summary>
    /// 打开列显隐设置飞出层。
    /// </summary>
    /// <param name="sender">
    /// 列显隐按钮。
    /// </param>
    /// <param name="grid">
    /// 目标表格；空则从可视树查找。
    /// </param>
    public static void ShowColumnVisibility(object sender, DataGrid? grid = null)
    {
        if (sender is not FrameworkElement button)
            return;

        grid ??= FindOwnerGrid(button);
        if (grid is null)
            return;

        var panel = new StackPanel { Spacing = 4, MinWidth = 180 };
        var transposed = grid.Columns.Any(IsTransposeColumn);
        foreach (var column in grid.Columns)
        {
            if (TaktGridColumnStore.IsLockedColumn(column))
                continue;
            if (transposed && !IsTransposeColumn(column))
                continue;

            var header = column.Header?.ToString();
            if (TaktStringHelper.IsNullOrWhiteSpace(header))
                header = "ui.text.column.label";

            var box = new CheckBox
            {
                Content = header,
                IsChecked = column.Visibility == Visibility.Visible,
                MinHeight = 32
            };
            box.Checked += (_, _) => SetColumnVisible(grid, column, true);
            box.Unchecked += (_, _) => SetColumnVisible(grid, column, false);
            panel.Children.Add(box);
        }

        var flyout = new Flyout
        {
            Content = new ScrollViewer
            {
                Content = panel,
                MaxHeight = 360,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto
            }
        };
        flyout.ShowAt(button);
    }

    /// <summary>
    /// 从按钮向上查找所属表格。
    /// </summary>
    /// <param name="start">
    /// 起始元素。
    /// </param>
    /// <returns>
    /// 找到的表格；找不到则为 null。
    /// </returns>
    private static DataGrid? FindOwnerGrid(DependencyObject start)
    {
        DependencyObject? current = start;
        var visited = new HashSet<DependencyObject>();
        while (current is not null && visited.Add(current))
        {
            if (current is DataGrid grid)
                return grid;
            if (current is Takt.Serial.Controls.TaktDataTable table)
                return table.Grid;
            if (current is Panel panel)
            {
                var found = FindDescendantGrid(panel);
                if (found is not null)
                    return found;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }

    /// <summary>
    /// 在面板子树中查找第一张表格。
    /// </summary>
    /// <param name="root">
    /// 根节点。
    /// </param>
    /// <returns>
    /// 找到的表格；找不到则为 null。
    /// </returns>
    private static DataGrid? FindDescendantGrid(DependencyObject root)
        => TaktVisualTree.Find<DataGrid>(root, current => current as DataGrid);

    /// <summary>
    /// 收集可查询列：跳过操作列和转置生成列。
    /// </summary>
    /// <param name="grid">
    /// 表格。
    /// </param>
    /// <returns>
    /// 列标题与绑定路径。
    /// </returns>
    private static List<(string Header, string Path)> CollectQueryFields(DataGrid grid)
    {
        var fields = new List<(string Header, string Path)>();
        foreach (var column in grid.Columns)
        {
            var header = column.Header?.ToString() ?? string.Empty;
            if (string.Equals(header, "ui.text.operation.message", StringComparison.Ordinal))
                continue;
            if (IsTransposeColumn(column))
                continue;
            if (column is not DataGridBoundColumn bound)
                continue;
            if (bound.Binding is not Binding binding)
                continue;

            fields.Add((TaktStringHelper.IsNullOrWhiteSpace(header) ? "ui.text.column.label" : header, binding.Path?.Path ?? string.Empty));
        }

        return fields;
    }

    /// <summary>
    /// 若表格数据已被查询/刷新替换，则重建高级查询基线。
    /// </summary>
    /// <param name="state">
    /// 表格查询状态。
    /// </param>
    /// <param name="source">
    /// 分页源。
    /// </param>
    private static void EnsureBaseline(GridQueryState state, ITaktPagedObjectSource source)
    {
        var current = source.GetItems();
        if (state.Baseline is null || !ReferenceEquals(state.LastResult, current) && !IsSameSequence(state.LastResult, current))
        {
            state.Baseline = [.. current];
            state.LastResult = current;
        }
    }

    /// <summary>
    /// 按已填列条件过滤基线并写回分页源。
    /// </summary>
    /// <param name="source">
    /// 分页源。
    /// </param>
    /// <param name="state">
    /// 表格查询状态。
    /// </param>
    private static void ApplyAdvancedFilter(ITaktPagedObjectSource source, GridQueryState state)
    {
        var baseline = state.Baseline ?? source.GetItems();
        IEnumerable<object> filtered = baseline;
        foreach (var pair in state.Filters)
        {
            var path = pair.Key;
            if (state.TimeFields.TryGetValue(path, out var timeField))
            {
                ParseRangeFilter(pair.Value, timeField.Kind, out var from, out var to);
                filtered = filtered.Where(item => MatchesRangeFilter(ReadRawValue(item, path), timeField.Kind, from, to));
                continue;
            }

            if (TaktQueryDicts.TryGet(path, out var dict) && dict is not null)
            {
                var accepted = ResolveDictTexts(dict, pair.Value);
                filtered = filtered.Where(item => accepted.Contains(ReadValue(item, path).Trim()));
                continue;
            }

            var keyword = TaktKeyword.Canonical(pair.Value);
            filtered = filtered.Where(item => Contains(ReadValue(item, path), keyword));
        }

        var result = filtered.ToList();
        source.SetObjects(result);
        state.LastResult = source.GetItems();
    }

    /// <summary>
    /// 设置列可见性；至少保留一列可见。
    /// </summary>
    /// <param name="grid">
    /// 表格。
    /// </param>
    /// <param name="column">
    /// 目标列。
    /// </param>
    /// <param name="visible">
    /// true=显示。
    /// </param>
    private static void SetColumnVisible(DataGrid grid, DataGridColumn column, bool visible)
    {
        if (TaktGridColumnStore.IsLockedColumn(column))
        {
            column.Visibility = Visibility.Visible;
            return;
        }

        if (!visible)
        {
            var visibleCount = grid.Columns.Count(x => TaktGridColumnStore.IsContentColumn(x) && x.Visibility == Visibility.Visible);
            if (visibleCount <= 1 && column.Visibility == Visibility.Visible)
                return;
        }

        column.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
        TaktGridColumnStore.Save(grid);
        TaktGridColumnStore.RefreshHostLayout(grid);
    }

    /// <summary>
    /// 读取行上的绑定值文本。
    /// </summary>
    /// <param name="item">
    /// 行对象。
    /// </param>
    /// <param name="path">
    /// 绑定路径；空则使用行本身。
    /// </param>
    /// <returns>
    /// 文本；空值返回空串。
    /// </returns>
    /// <remarks>
    /// 索引器属性需要参数，不能直接 GetValue。
    /// </remarks>
    private static string ReadValue(object? item, string path)
        => ReadRawValue(item, path)?.ToString() ?? string.Empty;

    /// <summary>
    /// 读取行上的绑定原值。
    /// </summary>
    /// <param name="item">
    /// 行对象。
    /// </param>
    /// <param name="path">
    /// 绑定路径；空则使用行本身。
    /// </param>
    /// <returns>
    /// 原值；取不到时为 null。
    /// </returns>
    /// <remarks>
    /// 索引器属性需要参数，不能直接 GetValue。
    /// </remarks>
    private static object? ReadRawValue(object? item, string path)
    {
        if (item is null)
            return null;
        if (TaktStringHelper.IsNullOrWhiteSpace(path))
            return item;

        object? current = item;
        foreach (var part in path.Split('.'))
        {
            if (current is null)
                return null;
            var prop = current.GetType().GetProperty(part);
            if (prop is null || prop.GetIndexParameters().Length > 0)
                return null;
            current = prop.GetValue(current);
        }

        return current;
    }

    /// <summary>
    /// 沿绑定路径取属性类型。
    /// </summary>
    /// <param name="rowType">
    /// 行类型。
    /// </param>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <returns>
    /// 属性类型，可空类型取基础类型；取不到时为 null。
    /// </returns>
    private static Type? ResolvePropertyType(Type rowType, string path)
    {
        Type? current = rowType;
        foreach (var part in path.Split('.'))
        {
            var prop = current?.GetProperty(part);
            if (prop is null || prop.GetIndexParameters().Length > 0)
                return null;
            current = prop.PropertyType;
        }

        return current is null ? null : Nullable.GetUnderlyingType(current) ?? current;
    }

    /// <summary>
    /// 判断列是否为日期时间字段，并取类别。
    /// </summary>
    /// <param name="rows">
    /// 表格全量行。
    /// </param>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <param name="field">
    /// 日期或时间类别，以及是否存在空值。
    /// </param>
    /// <returns>
    /// 是日期时间字段时为 true。
    /// </returns>
    /// <remarks>
    /// DateTime、DateTimeOffset、DateOnly 为日期；TimeOnly、TimeSpan 为时间。
    /// 字符串属性名以 Date、Time、At 结尾，且非空值全部能按日期时间格式解析时，含日期即为日期，只有时分为时间。
    /// </remarks>
    private static bool TryResolveTimeField(IReadOnlyList<object> rows, string path, out QueryTimeField field)
    {
        field = new QueryTimeField(TaktQueryTimeKind.Date, false);
        if (TaktStringHelper.IsNullOrWhiteSpace(path))
            return false;

        var sample = rows.FirstOrDefault(row => row is not null);
        if (sample is null)
            return false;

        var type = ResolvePropertyType(sample.GetType(), path);
        if (type is null)
            return false;

        TaktQueryTimeKind? typedKind = type == typeof(TimeSpan) || type == typeof(TimeOnly)
            ? TaktQueryTimeKind.Time
            : type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(DateOnly)
                ? TaktQueryTimeKind.Date
                : null;
        if (typedKind is null && (type != typeof(string) || !IsTimeFieldName(path)))
            return false;

        var hasEmpty = false;
        var hasDate = false;
        var count = 0;
        foreach (var row in rows)
        {
            var raw = ReadRawValue(row, path);
            if (raw is null || raw is string text && TaktStringHelper.IsNullOrWhiteSpace(text))
            {
                hasEmpty = true;
                continue;
            }

            if (typedKind is not null || count >= AdvancedQueryTimeSampleSize)
                continue;
            if (!TryReadStamp(raw, out var date, out _))
                return false;

            hasDate |= date.HasValue;
            count++;
        }

        if (typedKind is null && count == 0)
            return false;

        var kind = typedKind ?? (hasDate ? TaktQueryTimeKind.Date : TaktQueryTimeKind.Time);
        field = new QueryTimeField(kind, hasEmpty);
        return true;
    }

    /// <summary>
    /// 判断属性名是否表示日期时间。
    /// </summary>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <returns>
    /// 末段以 Date、Time、At 结尾时为 true。
    /// </returns>
    private static bool IsTimeFieldName(string path)
    {
        var name = path[(path.LastIndexOf('.') + 1)..];
        return name.EndsWith("Date", StringComparison.Ordinal)
            || name.EndsWith("Time", StringComparison.Ordinal)
            || name.EndsWith("At", StringComparison.Ordinal);
    }

    /// <summary>
    /// 把单元格原值拆成日期与时间。
    /// </summary>
    /// <param name="raw">
    /// 单元格原值。
    /// </param>
    /// <param name="date">
    /// 日期部分；没有时为 null。
    /// </param>
    /// <param name="time">
    /// 时间部分；没有时为 null。
    /// </param>
    /// <returns>
    /// 能识别为日期或时间时为 true。
    /// </returns>
    private static bool TryReadStamp(object? raw, out DateTime? date, out TimeSpan? time)
    {
        date = null;
        time = null;
        switch (raw)
        {
            case DateTime value:
                date = value.Date;
                time = value.TimeOfDay;
                return true;
            case DateTimeOffset value:
                date = value.Date;
                time = value.TimeOfDay;
                return true;
            case DateOnly value:
                date = value.ToDateTime(TimeOnly.MinValue);
                return true;
            case TimeOnly value:
                time = value.ToTimeSpan();
                return true;
            case TimeSpan value:
                time = value;
                return true;
            case string text:
                return TryParseStamp(text.Trim(), out date, out time);
            default:
                return false;
        }
    }

    /// <summary>
    /// 按固定格式解析日期时间文本。
    /// </summary>
    /// <param name="text">
    /// 文本。
    /// </param>
    /// <param name="date">
    /// 日期部分；没有时为 null。
    /// </param>
    /// <param name="time">
    /// 时间部分；没有时为 null。
    /// </param>
    /// <returns>
    /// 匹配任一格式时为 true。
    /// </returns>
    /// <remarks>
    /// 日期时间：yyyy-MM-dd HH:mm:ss.fff、yyyy-MM-dd HH:mm:ss、yyyy-MM-dd HH:mm、yyyy/MM/dd HH:mm:ss、yyyy/MM/dd HH:mm、yyyyMMddHHmmss、yyyy-MM-ddTHH:mm:ss。
    /// 日期：yyyy-MM-dd、yyyy/MM/dd、yyyyMMdd。时间：HH:mm:ss、HH:mm。
    /// </remarks>
    private static bool TryParseStamp(string text, out DateTime? date, out TimeSpan? time)
    {
        date = null;
        time = null;
        if (text.Length == 0)
            return false;

        if (DateTime.TryParseExact(text, DateTimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var stamp))
        {
            date = stamp.Date;
            time = stamp.TimeOfDay;
            return true;
        }

        if (DateTime.TryParseExact(text, DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var day))
        {
            date = day.Date;
            return true;
        }

        if (DateTime.TryParseExact(text, TimeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var clock))
        {
            time = clock.TimeOfDay;
            return true;
        }

        return false;
    }

    /// <summary>
    /// 把区间条件写成保存文本。
    /// </summary>
    /// <param name="from">
    /// 开始值文本；未选为空串。
    /// </param>
    /// <param name="to">
    /// 结束值文本；未选为空串。
    /// </param>
    /// <returns>
    /// 开始|结束。两端都未选时为「|」，表示不限期间，再次打开不套用当前月。
    /// </returns>
    private static string FormatRangeFilter(string from, string to)
        => from + RangeSeparator + to;

    /// <summary>
    /// 解析保存的区间条件。
    /// </summary>
    /// <param name="filter">
    /// 开始|结束 条件文本。
    /// </param>
    /// <param name="kind">
    /// 日期或时间。
    /// </param>
    /// <param name="from">
    /// 开始值刻度；未选为 null。
    /// </param>
    /// <param name="to">
    /// 结束值刻度；未选为 null。
    /// </param>
    /// <remarks>
    /// 日期按 yyyy-MM-dd 取当天零点刻度，时间按 HH:mm 取当日刻度。
    /// </remarks>
    private static void ParseRangeFilter(string? filter, TaktQueryTimeKind kind, out long? from, out long? to)
    {
        from = null;
        to = null;
        if (TaktStringHelper.IsNullOrWhiteSpace(filter))
            return;

        var parts = filter.Split(RangeSeparator);
        var isTime = kind == TaktQueryTimeKind.Time;
        var format = isTime ? "HH:mm" : "yyyy-MM-dd";
        if (DateTime.TryParseExact(parts[0], format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var start))
            from = isTime ? start.TimeOfDay.Ticks : start.Date.Ticks;
        if (parts.Length > 1
            && DateTime.TryParseExact(parts[1], format, CultureInfo.InvariantCulture, DateTimeStyles.None, out var end))
            to = isTime ? end.TimeOfDay.Ticks : end.Date.Ticks;
    }

    /// <summary>
    /// 判断单元格是否落在区间内。
    /// </summary>
    /// <param name="raw">
    /// 单元格原值。
    /// </param>
    /// <param name="kind">
    /// 日期或时间。
    /// </param>
    /// <param name="from">
    /// 开始值刻度；未选为 null。
    /// </param>
    /// <param name="to">
    /// 结束值刻度；未选为 null。
    /// </param>
    /// <returns>
    /// 落在区间内时为 true，开始与结束都包含在内。日期比较年月日，时间比较时分。
    /// </returns>
    private static bool MatchesRangeFilter(object? raw, TaktQueryTimeKind kind, long? from, long? to)
    {
        if (from is null && to is null)
            return true;
        if (!TryReadStamp(raw, out var cellDate, out var cellTime))
            return false;

        long value;
        if (kind == TaktQueryTimeKind.Time)
        {
            if (cellTime is not { } clock)
                return false;
            value = clock.Ticks - clock.Ticks % TimeSpan.TicksPerMinute;
        }
        else
        {
            if (cellDate is not { } day)
                return false;
            value = day.Ticks;
        }

        return (from is null || value >= from) && (to is null || value <= to);
    }

    /// <summary>
    /// 判断列是否为表格转置生成列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// Tag 以 transpose: 开头时为 true。
    /// </returns>
    private static bool IsTransposeColumn(DataGridColumn column)
        => column.Tag is string tag && tag.StartsWith("transpose:", StringComparison.Ordinal);

    /// <summary>
    /// 忽略大小写包含。
    /// </summary>
    /// <param name="value">
    /// 原值。
    /// </param>
    /// <param name="keyword">
    /// 关键字。
    /// </param>
    /// <returns>
    /// 包含时为 true。
    /// </returns>
    private static bool Contains(string? value, string keyword)
        => TaktKeyword.Contains(value, keyword);

    /// <summary>
    /// 判断两次快照是否为同一批行。
    /// </summary>
    /// <param name="left">
    /// 上次结果。
    /// </param>
    /// <param name="right">
    /// 当前全量行。
    /// </param>
    /// <returns>
    /// 行引用序列相同时为 true。
    /// </returns>
    private static bool IsSameSequence(IReadOnlyList<object>? left, IReadOnlyList<object> right)
    {
        if (left is null || left.Count != right.Count)
            return false;
        for (var i = 0; i < left.Count; i++)
        {
            if (!ReferenceEquals(left[i], right[i]))
                return false;
        }

        return true;
    }

    /// <summary>
    /// 高级查询标题。标题排在右上角关闭按钮下方。
    /// </summary>
    /// <returns>
    /// 标题文本。
    /// </returns>
    private static TextBlock CreateAdvancedQueryTitle()
        => new()
        {
            Text = TaktLocalizer.Key("ui.text.advancedquery.hint", "ui.text.advancedquery.hint"),
            FontSize = 20,
            FontWeight = Microsoft.UI.Text.FontWeights.SemiBold,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(0, 0, 56, 0)
        };

    /// <summary>
    /// 创建高级查询底栏命令按钮。
    /// </summary>
    /// <param name="name">
    /// 控件名。
    /// </param>
    /// <param name="styleKey">
    /// 按钮样式资源键。
    /// </param>
    /// <param name="glyph">
    /// 图标字形。
    /// </param>
    /// <param name="text">
    /// 按钮文案。
    /// </param>
    /// <param name="tip">
    /// 提示文本。
    /// </param>
    /// <returns>
    /// 带图标和提示的命令按钮。
    /// </returns>
    /// <remarks>
    /// 查询用 E721，重置用 E777。宽度随文案，MinHeight=36。
    /// </remarks>
    private static Button CreateAdvancedQueryCommandButton(
        string name,
        string styleKey,
        string glyph,
        string text,
        string tip)
    {
        var button = new Button
        {
            Name = name,
            MinWidth = 0,
            MinHeight = AdvancedQueryCommandMinHeight,
            Content = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                Children =
                {
                    new FontIcon
                    {
                        Glyph = glyph,
                        FontSize = 16,
                        VerticalAlignment = VerticalAlignment.Center
                    },
                    new TextBlock
                    {
                        Text = text,
                        VerticalAlignment = VerticalAlignment.Center
                    }
                }
            }
        };
        if (Application.Current?.Resources.TryGetValue(styleKey, out var styleObj) == true
            && styleObj is Style style)
            button.Style = style;
        ToolTipService.SetToolTip(button, tip);
        return button;
    }

    /// <summary>
    /// 清空高级查询条件，并恢复查询前的全量行。
    /// </summary>
    /// <param name="editors">
    /// 列条件编辑器。
    /// </param>
    /// <param name="state">
    /// 表格查询状态。
    /// </param>
    /// <param name="source">
    /// 分页源。
    /// </param>
    private static void ResetAdvancedQuery(
        List<AdvancedQueryEditor> editors,
        GridQueryState state,
        ITaktPagedObjectSource source)
    {
        foreach (var editor in editors)
            editor.Clear();

        state.Filters.Clear();
        if (state.Baseline is null)
            return;

        source.SetObjects(state.Baseline);
        state.LastResult = source.GetItems();
    }

    /// <summary>
    /// 生成字典字段的下拉按钮。
    /// </summary>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <param name="header">
    /// 列标题。
    /// </param>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <param name="previous">
    /// 上次选中的字典值。
    /// </param>
    /// <returns>
    /// 下拉按钮编辑器。
    /// </returns>
    /// <remarks>
    /// 首项为全部，表示该列不限；其余显示字典名称，条件保存字典值。
    /// </remarks>
    private static AdvancedQueryEditor CreateDictEditor(
        string path,
        string header,
        TaktQueryDict dict,
        string? previous)
    {
        var values = BuildDictChoiceValues(dict);
        var labels = BuildDictChoiceLabels(dict);
        var selected = ResolveDictChoiceIndex(values, previous);
        var button = new DropDownButton
        {
            Name = "btnQuery" + path,
            Content = labels[selected],
            MinWidth = AdvancedQueryColumnWidth,
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            HorizontalContentAlignment = HorizontalAlignment.Left
        };
        ToolTipService.SetToolTip(button, Takt.Serial.Localization.TaktLocalizer.SelectPlaceholder(header));
        var flyout = new MenuFlyout();
        var items = new List<RadioMenuFlyoutItem>(labels.Count);
        for (var i = 0; i < labels.Count; i++)
        {
            var index = i;
            var item = new RadioMenuFlyoutItem
            {
                Text = labels[index],
                GroupName = "btnQuery" + path,
                IsChecked = index == selected
            };
            item.Click += (_, _) =>
            {
                selected = index;
                button.Content = labels[index];
            };
            flyout.Items.Add(item);
            items.Add(item);
        }

        button.Flyout = flyout;
        return new AdvancedQueryEditor(
            path,
            button,
            () => selected > 0 ? values[selected] : string.Empty,
            () =>
            {
                selected = 0;
                button.Content = labels[0];
                for (var i = 0; i < items.Count; i++)
                    items[i].IsChecked = i == 0;
            });
    }

    /// <summary>
    /// 生成两值字典字段的单选组。
    /// </summary>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <param name="header">
    /// 列标题。
    /// </param>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <param name="previous">
    /// 上次选中的字典值。
    /// </param>
    /// <returns>
    /// 单选组编辑器。
    /// </returns>
    /// <remarks>
    /// 首项为全部，表示该列不限；其余显示字典名称，条件保存字典值。
    /// 是否类显示是、否，处理结果显示成功、失败。
    /// </remarks>
    private static AdvancedQueryEditor CreateRadioEditor(
        string path,
        string header,
        TaktQueryDict dict,
        string? previous)
    {
        var values = BuildDictChoiceValues(dict);
        var radios = new RadioButtons
        {
            Name = "rdoQuery" + path,
            MaxColumns = values.Count,
            ItemsSource = BuildDictChoiceLabels(dict),
            SelectedIndex = ResolveDictChoiceIndex(values, previous)
        };
        ToolTipService.SetToolTip(radios, Takt.Serial.Localization.TaktLocalizer.SelectPlaceholder(header));
        return new AdvancedQueryEditor(
            path,
            radios,
            () => radios.SelectedIndex > 0 ? values[radios.SelectedIndex] : string.Empty,
            () => radios.SelectedIndex = 0);
    }

    /// <summary>
    /// 生成字典选择项对应的字典值。
    /// </summary>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <returns>
    /// 首项为空串，表示全部；其余为字典值。
    /// </returns>
    private static List<string> BuildDictChoiceValues(TaktQueryDict dict)
        => [string.Empty, .. dict.Options.Select(option => option.Value)];

    /// <summary>
    /// 生成字典选择项的显示文本。
    /// </summary>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <returns>
    /// 首项为全部；其余为本地化后的字典名称。
    /// </returns>
    private static List<string> BuildDictChoiceLabels(TaktQueryDict dict)
        => [TaktLocalizer.T("ui.text.all.message"), .. dict.Options.Select(option => TaktLocalizer.T(option.Label))];

    /// <summary>
    /// 取上次条件在字典选择项中的位置。
    /// </summary>
    /// <param name="values">
    /// 字典选择项对应的字典值。
    /// </param>
    /// <param name="previous">
    /// 上次选中的字典值。
    /// </param>
    /// <returns>
    /// 找到时为对应位置；未找到时为 0，表示全部。
    /// </returns>
    private static int ResolveDictChoiceIndex(List<string> values, string? previous)
    {
        if (TaktStringHelper.IsNullOrEmpty(previous))
            return 0;

        var index = values.FindIndex(value => string.Equals(value, previous, StringComparison.OrdinalIgnoreCase));
        return Math.Max(0, index);
    }

    /// <summary>
    /// 取字典条件可匹配的单元格文本。
    /// </summary>
    /// <param name="dict">
    /// 字典。
    /// </param>
    /// <param name="value">
    /// 选中的字典值。
    /// </param>
    /// <returns>
    /// 字典值、字典名称与本地化名称，忽略大小写。
    /// </returns>
    /// <remarks>
    /// 同一字段在不同表格里可能显示字典值或字典名称，例如运输方式在出库扫描显示名称，在报表显示代码。
    /// </remarks>
    private static HashSet<string> ResolveDictTexts(TaktQueryDict dict, string value)
    {
        var texts = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { value };
        foreach (var option in dict.Options)
        {
            if (!string.Equals(option.Value, value, StringComparison.OrdinalIgnoreCase))
                continue;

            texts.Add(option.Label);
            texts.Add(TaktLocalizer.T(option.Label));
        }

        return texts;
    }

    /// <summary>
    /// 按条件实际宽度设定两列列宽。
    /// </summary>
    /// <param name="panel">
    /// 条件区网格。
    /// </param>
    /// <param name="availableWidth">
    /// 对话框内容区可用宽度。
    /// </param>
    /// <remarks>
    /// 两列取同一列宽：所有条件实际宽度的最大值。
    /// 两列合计超出可用宽度时改为平分可用宽度，输入框最小宽度取消，滚动条留白保持不变。
    /// </remarks>
    private static void FitAdvancedQueryColumns(Grid panel, double availableWidth)
    {
        var cellWidth = Math.Ceiling(panel.Children
            .OfType<FrameworkElement>()
            .Select(cell => cell.ActualWidth)
            .DefaultIfEmpty(AdvancedQueryColumnWidth)
            .Max());
        var columns = panel.ColumnDefinitions.Count;
        var needed = columns * cellWidth
            + (columns - 1) * panel.ColumnSpacing
            + panel.Padding.Left
            + panel.Padding.Right;
        var fits = needed <= availableWidth;
        foreach (var column in panel.ColumnDefinitions)
            column.Width = fits ? new GridLength(cellWidth) : new GridLength(1, GridUnitType.Star);
        if (fits)
            return;

        foreach (var cell in panel.Children.OfType<Panel>())
        {
            foreach (var editor in cell.Children.OfType<FrameworkElement>())
                editor.MinWidth = 0;
        }
    }

    /// <summary>
    /// 生成日期时间字段的期间选择器。
    /// </summary>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <param name="field">
    /// 日期或时间类别，以及是否存在空值。
    /// </param>
    /// <param name="previous">
    /// 上次条件，格式 开始|结束；null 表示首次打开。
    /// </param>
    /// <returns>
    /// 开始、结束两个选择器上下排列的编辑器。
    /// </returns>
    /// <remarks>
    /// 日期用 CalendarDatePicker，时间用 24 小时制 TimePicker，开始与结束都包含在内。
    /// 首次打开时，日期列没有空值则默认当前月第一天到最后一天；有空值的日期列与时间列默认不限。
    /// </remarks>
    private static AdvancedQueryEditor CreateRangeEditor(
        string path,
        QueryTimeField field,
        string? previous)
    {
        var panel = new StackPanel { Spacing = 8, MinWidth = AdvancedQueryColumnWidth };
        if (field.Kind == TaktQueryTimeKind.Time)
        {
            ParseRangeFilter(previous, field.Kind, out var fromTicks, out var toTicks);
            var startTime = CreateRangeTimePicker("timQuery" + path + "Start", "ui.text.starttime.placeholder", fromTicks);
            var endTime = CreateRangeTimePicker("timQuery" + path + "End", "ui.text.endtime.placeholder", toTicks);
            panel.Children.Add(startTime);
            panel.Children.Add(endTime);
            return new AdvancedQueryEditor(
                path,
                panel,
                () => FormatRangeFilter(FormatClock(startTime.SelectedTime), FormatClock(endTime.SelectedTime)),
                () =>
                {
                    startTime.SelectedTime = null;
                    endTime.SelectedTime = null;
                });
        }

        DateTime? startDay;
        DateTime? endDay;
        if (previous is null && !field.HasEmpty)
        {
            var today = DateTime.Today;
            startDay = new DateTime(today.Year, today.Month, 1);
            endDay = startDay.Value.AddMonths(1).AddDays(-1);
        }
        else
        {
            ParseRangeFilter(previous, field.Kind, out var fromTicks, out var toTicks);
            startDay = fromTicks is { } from ? new DateTime(from) : null;
            endDay = toTicks is { } to ? new DateTime(to) : null;
        }

        var startDate = CreateRangeDatePicker("dtpQuery" + path + "Start", "ui.text.startdate.placeholder", startDay);
        var endDate = CreateRangeDatePicker("dtpQuery" + path + "End", "ui.text.enddate.placeholder", endDay);
        panel.Children.Add(startDate);
        panel.Children.Add(endDate);
        return new AdvancedQueryEditor(
            path,
            panel,
            () => FormatRangeFilter(FormatDay(startDate.Date), FormatDay(endDate.Date)),
            () =>
            {
                startDate.Date = null;
                endDate.Date = null;
            });
    }

    /// <summary>
    /// 生成期间日期选择器。
    /// </summary>
    /// <param name="name">
    /// 控件名。
    /// </param>
    /// <param name="placeholder">
    /// 占位简体原文。
    /// </param>
    /// <param name="day">
    /// 初始日期；null 为未选。
    /// </param>
    /// <returns>
    /// 日期选择器。
    /// </returns>
    private static CalendarDatePicker CreateRangeDatePicker(string name, string placeholder, DateTime? day)
    {
        var picker = new CalendarDatePicker
        {
            Name = name,
            PlaceholderText = Takt.Serial.Localization.TaktLocalizer.SelectPlaceholder(placeholder),
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            Date = day is { } value ? new DateTimeOffset(value) : null,
            DateFormat = TaktCultureFormat.WinUiDateFormat
        };
        ToolTipService.SetToolTip(picker, Takt.Serial.Localization.TaktLocalizer.SelectPlaceholder(placeholder));
        return picker;
    }

    /// <summary>
    /// 生成期间时间选择器。
    /// </summary>
    /// <param name="name">
    /// 控件名。
    /// </param>
    /// <param name="header">
    /// 标题简体原文。
    /// </param>
    /// <param name="ticks">
    /// 初始时间刻度；null 为未选。
    /// </param>
    /// <returns>
    /// 24 小时制时间选择器。
    /// </returns>
    private static TimePicker CreateRangeTimePicker(string name, string header, long? ticks)
    {
        var picker = new TimePicker
        {
            Name = name,
            Header = Takt.Serial.Localization.TaktLocalizer.T(header),
            ClockIdentifier = TaktCultureFormat.IsTwelveHourClock ? "12HourClock" : "24HourClock",
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            SelectedTime = ticks is { } value ? new TimeSpan(value) : null
        };
        ToolTipService.SetToolTip(picker, Takt.Serial.Localization.TaktLocalizer.SelectPlaceholder(header));
        return picker;
    }

    /// <summary>
    /// 把选中日期写成 yyyy-MM-dd。
    /// </summary>
    /// <param name="date">
    /// 选中日期。
    /// </param>
    /// <returns>
    /// 日期文本；未选为空串。
    /// </returns>
    private static string FormatDay(DateTimeOffset? date)
        => date?.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    /// <summary>
    /// 把选中时间写成 HH:mm。
    /// </summary>
    /// <param name="time">
    /// 选中时间。
    /// </param>
    /// <returns>
    /// 时间文本；未选为空串。
    /// </returns>
    private static string FormatClock(TimeSpan? time)
        => time is { } clock
            ? new DateTime(clock.Ticks % TimeSpan.TicksPerDay).ToString("HH:mm", CultureInfo.InvariantCulture)
            : string.Empty;

    /// <summary>
    /// 生成文本字段的输入框。
    /// </summary>
    /// <param name="path">
    /// 列绑定路径。
    /// </param>
    /// <param name="header">
    /// 列标题。
    /// </param>
    /// <param name="previous">
    /// 上次输入的条件。
    /// </param>
    /// <returns>
    /// 文本输入编辑器。
    /// </returns>
    /// <remarks>
    /// 条件转半角并统一大小写后按包含匹配。
    /// </remarks>
    private static AdvancedQueryEditor CreateTextEditor(string path, string header, string? previous)
    {
        var box = new TextBox
        {
            Name = "txtQuery" + path,
            Text = previous ?? string.Empty,
            MinWidth = AdvancedQueryColumnWidth,
            MinHeight = 36,
            HorizontalAlignment = HorizontalAlignment.Stretch,
            PlaceholderText = Takt.Serial.Localization.TaktLocalizer.InputPlaceholder(header)
        };
        ToolTipService.SetToolTip(box, Takt.Serial.Localization.TaktLocalizer.InputPlaceholder(header));
        return new AdvancedQueryEditor(
            path,
            box,
            () => TaktKeyword.Canonical(box.Text),
            () => box.Text = string.Empty);
    }

    /// <summary>
    /// 高级查询单列条件编辑器。
    /// </summary>
    /// <param name="Path">
    /// 列绑定路径。
    /// </param>
    /// <param name="Element">
    /// 输入框或字典选择器。
    /// </param>
    /// <param name="Read">
    /// 读取条件值；空串表示不限。
    /// </param>
    /// <param name="Clear">
    /// 清空条件。
    /// </param>
    private sealed record AdvancedQueryEditor(
        string Path,
        FrameworkElement Element,
        Func<string> Read,
        Action Clear);

    /// <summary>
    /// 单表高级查询状态。
    /// </summary>
    private sealed class GridQueryState
    {
        /// <summary>
        /// 高级查询前的全量行。
        /// </summary>
        public List<object>? Baseline { get; set; }

        /// <summary>
        /// 最近一次写回分页源的结果。
        /// </summary>
        public IReadOnlyList<object>? LastResult { get; set; }

        /// <summary>
        /// 上次高级查询条件。
        /// </summary>
        public Dictionary<string, string> Filters { get; } = new(StringComparer.Ordinal);

        /// <summary>
        /// 日期时间字段。
        /// </summary>
        /// <remarks>
        /// 每次打开高级查询时按全量行重新判定。
        /// </remarks>
        public Dictionary<string, QueryTimeField> TimeFields { get; } = new(StringComparer.Ordinal);
    }

    /// <summary>
    /// 高级查询日期时间字段。
    /// </summary>
    /// <param name="Kind">
    /// 日期或时间。
    /// </param>
    /// <param name="HasEmpty">
    /// 是否存在空值。存在空值的列默认不限期间，避免默认条件滤掉空值行。
    /// </param>
    private sealed record QueryTimeField(TaktQueryTimeKind Kind, bool HasEmpty);
}
