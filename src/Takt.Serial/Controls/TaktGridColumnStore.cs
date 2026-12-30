// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktGridColumnStore.cs
// 创建时间：2026-12-29
// 创建人：Takt365(Cursor AI)
// 功能描述：表格内容列默认显隐与用户选择持久化。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media;
using Serilog;
using System.Xml;
using Takt.Models.Common;
using Takt.Models.Helpers;
using Takt.Models.Security;
using Takt.Serial.Localization;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格内容列显隐。
/// </summary>
/// <remarks>
/// 默认显示前 5 个内容字段，并按当前视口铺满列宽。
/// 行号列、选择列、展开列、操作列始终显示，不计入 5 个字段。
/// 主键列默认隐藏，避免与行号混淆；删除后主键不连续也容易误解。
/// 其余字段和主键由用户在列显隐中选择。
/// 用户选择写入 LocalApplicationData\Takt\{AppFolder}\TaktGridColumns.xml。
/// 未保存过的表格保持默认 5 列，主键保持隐藏。
/// </remarks>
internal static class TaktGridColumnStore
{
    /// <summary>
    /// 默认显示的内容字段数。
    /// </summary>
    public const int DefaultVisibleCount = 5;

    /// <summary>
    /// 持久化文件名。
    /// </summary>
    public const string FileName = "TaktGridColumns.xml";

    /// <summary>
    /// 列键附加属性。
    /// </summary>
    /// <remarks>
    /// 首次套用时写入绑定路径或表头原文，之后语言切换不改键。
    /// </remarks>
    private static readonly DependencyProperty ColumnKeyProperty =
        DependencyProperty.RegisterAttached(
            "ColumnKey",
            typeof(string),
            typeof(TaktGridColumnStore),
            new PropertyMetadata(null));

    private static readonly object Gate = new();
    private static Dictionary<string, Dictionary<string, bool>>? _cache;

    /// <summary>
    /// 配置文件绝对路径。
    /// </summary>
    public static string ConfigPath
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Takt",
            TaktAvatar.AppFolder,
            FileName);

    /// <summary>
    /// 按持久化或默认 5 列套用内容列显隐。
    /// </summary>
    /// <param name="grid">
    /// 目标表格。
    /// </param>
    /// <remarks>
    /// 转置或翻译语言列期间不改写原内容列。
    /// 锁定列始终可见。
    /// </remarks>
    public static void Apply(DataGrid? grid)
    {
        if (grid is null)
            return;
        if (grid.Columns.Any(IsProtectedLayoutColumn))
            return;

        foreach (var column in grid.Columns)
        {
            if (IsLockedColumn(column))
                column.Visibility = Visibility.Visible;
        }

        var content = ReadContentColumns(grid);
        if (content.Count == 0)
            return;

        var storeKey = BuildStoreKey(grid, content);
        var saved = TryRead(storeKey);
        if (saved is null)
        {
            ApplyDefault(content);
            return;
        }

        var visibleCount = 0;
        foreach (var column in content)
        {
            var key = ReadColumnKey(column);
            var visible = saved.TryGetValue(key, out var flag) && flag;
            column.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            if (visible)
                visibleCount++;
        }

        if (visibleCount == 0)
            ApplyDefault(content);
    }

    /// <summary>
    /// 保存当前表格的内容列显隐。
    /// </summary>
    /// <param name="grid">
    /// 目标表格。
    /// </param>
    public static void Save(DataGrid? grid)
    {
        if (grid is null)
            return;
        if (grid.Columns.Any(IsProtectedLayoutColumn))
            return;

        var content = ReadContentColumns(grid);
        if (content.Count == 0)
            return;

        var storeKey = BuildStoreKey(grid, content);
        var columns = new Dictionary<string, bool>(StringComparer.Ordinal);
        foreach (var column in content)
            columns[ReadColumnKey(column)] = column.Visibility == Visibility.Visible;

        lock (Gate)
        {
            EnsureLoaded();
            _cache![storeKey] = columns;
            WriteCache();
        }
    }

    /// <summary>
    /// 判断列是否固定显示。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 选择列、行号列、展开列、操作列或转置列为 true。
    /// </returns>
    public static bool IsLockedColumn(DataGridColumn column)
    {
        if (column is TaktSelectColumn or TaktRowNumberColumn or TaktOperationColumn)
            return true;
        if (IsProtectedLayoutColumn(column))
            return true;
        if (column is DataGridTemplateColumn
            && !column.CanUserReorder
            && TaktStringHelper.IsNullOrWhiteSpace(column.Header?.ToString()))
            return true;
        return false;
    }

    /// <summary>
    /// 判断列是否为可显隐的内容列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 内容列为 true。
    /// </returns>
    public static bool IsContentColumn(DataGridColumn column)
        => !IsLockedColumn(column);

    /// <summary>
    /// 列显隐变更后按视口重配列宽。
    /// </summary>
    /// <param name="grid">
    /// 目标表格。
    /// </param>
    public static void RefreshHostLayout(DataGrid grid)
    {
        DependencyObject? current = grid;
        var visited = new HashSet<DependencyObject>();
        while (current is not null && visited.Add(current))
        {
            if (current is TaktDataTable table)
            {
                table.RefreshAfterColumnVisibility();
                return;
            }

            if (current is TaktTreeTable tree)
            {
                tree.RefreshAfterColumnVisibility();
                return;
            }

            current = VisualTreeHelper.GetParent(current);
        }
    }

    /// <summary>
    /// 判断列是否为主键列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 绑定路径为 Id 或 Guid，或表头为主键键时为 true。
    /// </returns>
    /// <remarks>
    /// 主键默认不显示。用户可通过列显隐打开。
    /// ParentId 等外键不是本表主键。
    /// </remarks>
    public static bool IsPrimaryKeyColumn(DataGridColumn column)
    {
        var key = ReadColumnKey(column);
        if (string.Equals(key, "Id", StringComparison.OrdinalIgnoreCase)
            || string.Equals(key, "Guid", StringComparison.OrdinalIgnoreCase))
            return true;
        if (key.StartsWith("ui.text.primarykeyid.", StringComparison.Ordinal)
            || key.StartsWith("ui.text.primarykeyguid.", StringComparison.Ordinal))
            return true;

        var header = TaktUiLocalizer.ReadHeaderKey(column);
        if (header.StartsWith("ui.text.primarykeyid.", StringComparison.Ordinal)
            || header.StartsWith("ui.text.primarykeyguid.", StringComparison.Ordinal))
            return true;
        return string.Equals(header, "Id", StringComparison.OrdinalIgnoreCase)
            || string.Equals(header, "Guid", StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 默认显示前 5 个非主键内容字段。
    /// </summary>
    /// <param name="content">
    /// 按显示顺序排列的内容列。
    /// </param>
    /// <remarks>
    /// 主键列默认隐藏，不计入 5 个字段。
    /// </remarks>
    private static void ApplyDefault(IReadOnlyList<DataGridColumn> content)
    {
        var shown = 0;
        foreach (var column in content)
        {
            if (IsPrimaryKeyColumn(column))
            {
                column.Visibility = Visibility.Collapsed;
                continue;
            }

            column.Visibility = shown < DefaultVisibleCount ? Visibility.Visible : Visibility.Collapsed;
            if (shown < DefaultVisibleCount)
                shown++;
        }
    }

    /// <summary>
    /// 读取内容列，按显示顺序排列。
    /// </summary>
    /// <param name="grid">
    /// 表格。
    /// </param>
    /// <returns>
    /// 内容列。
    /// </returns>
    private static List<DataGridColumn> ReadContentColumns(DataGrid grid)
        => grid.Columns
            .Where(IsContentColumn)
            .OrderBy(column => column.DisplayIndex)
            .ToList();

    /// <summary>
    /// 生成表格持久化键。
    /// </summary>
    /// <param name="grid">
    /// 表格。
    /// </param>
    /// <param name="content">
    /// 内容列。
    /// </param>
    /// <returns>
    /// 页面、页签与列键组成的键。
    /// </returns>
    private static string BuildStoreKey(DataGrid grid, IReadOnlyList<DataGridColumn> content)
    {
        var page = "Table";
        var tab = string.Empty;
        DependencyObject? current = grid;
        var visited = new HashSet<DependencyObject>();
        while (current is not null && visited.Add(current))
        {
            if (current is TaktSelectorTab selector && !TaktStringHelper.IsNullOrWhiteSpace(selector.Name))
                tab = selector.Name;

            if (current is UserControl control)
            {
                var ns = control.GetType().Namespace ?? string.Empty;
                if (ns.EndsWith(".Views", StringComparison.Ordinal))
                    page = control.GetType().Name;
            }

            current = VisualTreeHelper.GetParent(current);
        }

        var signature = string.Join(",", content.Select(ReadColumnKey));
        return page + "|" + tab + "|" + signature;
    }

    /// <summary>
    /// 读取列持久化键。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 绑定路径或表头原文。
    /// </returns>
    private static string ReadColumnKey(DataGridColumn column)
    {
        if (column.GetValue(ColumnKeyProperty) is string stamped && stamped.Length > 0)
            return stamped;

        var key = string.Empty;
        if (column is DataGridBoundColumn bound && bound.Binding is Binding binding)
            key = binding.Path?.Path ?? string.Empty;
        if (key.Length == 0)
            key = TaktUiLocalizer.ReadHeaderKey(column);
        if (key.Length == 0)
            key = "column-" + column.DisplayIndex;

        column.SetValue(ColumnKeyProperty, key);
        return key;
    }

    /// <summary>
    /// 读取已保存的列显隐。
    /// </summary>
    /// <param name="storeKey">
    /// 表格键。
    /// </param>
    /// <returns>
    /// 列键到可见性；没有记录时为 null。
    /// </returns>
    private static Dictionary<string, bool>? TryRead(string storeKey)
    {
        lock (Gate)
        {
            EnsureLoaded();
            return _cache!.TryGetValue(storeKey, out var columns) ? columns : null;
        }
    }

    /// <summary>
    /// 首次读取持久化文件。
    /// </summary>
    private static void EnsureLoaded()
    {
        if (_cache is not null)
            return;

        _cache = new Dictionary<string, Dictionary<string, bool>>(StringComparer.Ordinal);
        var path = ConfigPath;
        if (!File.Exists(path))
            return;

        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var tables = doc.SelectNodes("/Root/Table");
            if (tables is null)
                return;

            foreach (XmlNode table in tables)
            {
                var storeKey = table.Attributes?["Key"]?.Value?.Trim() ?? string.Empty;
                if (storeKey.Length == 0)
                    continue;

                var columns = new Dictionary<string, bool>(StringComparer.Ordinal);
                foreach (XmlNode column in table.ChildNodes)
                {
                    if (!string.Equals(column.Name, "Column", StringComparison.Ordinal))
                        continue;
                    var columnKey = column.Attributes?["Key"]?.Value?.Trim() ?? string.Empty;
                    if (columnKey.Length == 0)
                        continue;
                    var flag = column.Attributes?["Visible"]?.Value?.Trim();
                    columns[columnKey] = string.Equals(flag, "1", StringComparison.Ordinal)
                        || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase);
                }

                _cache[storeKey] = columns;
            }
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "读取表格列显隐失败 Path={Path}", path);
        }
    }

    /// <summary>
    /// 把内存中的列显隐写回文件。
    /// </summary>
    private static void WriteCache()
    {
        var path = ConfigPath;
        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!TaktStringHelper.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            var root = doc.CreateElement("Root");
            doc.AppendChild(root);
            foreach (var tablePair in _cache!.OrderBy(pair => pair.Key, StringComparer.Ordinal))
            {
                var table = doc.CreateElement("Table");
                table.SetAttribute("Key", tablePair.Key);
                foreach (var columnPair in tablePair.Value.OrderBy(pair => pair.Key, StringComparer.Ordinal))
                {
                    var column = doc.CreateElement("Column");
                    column.SetAttribute("Key", columnPair.Key);
                    column.SetAttribute("Visible", columnPair.Value ? "1" : "0");
                    table.AppendChild(column);
                }

                root.AppendChild(table);
            }

            doc.Save(path);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "保存表格列显隐失败 Path={Path}", path);
        }
    }

    /// <summary>
    /// 判断列是否为转置或翻译语言列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 转置列或翻译语言列为 true。
    /// </returns>
    /// <remarks>
    /// 这类列由页面布局生成，不走默认 5 列和持久化。
    /// </remarks>
    private static bool IsProtectedLayoutColumn(DataGridColumn column)
        => IsTransposeColumn(column)
            || (column.Tag is string tag && tag.StartsWith("lang:", StringComparison.Ordinal));

    /// <summary>
    /// 判断列是否为转置生成列。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 转置列为 true。
    /// </returns>
    private static bool IsTransposeColumn(DataGridColumn column)
        => column.Tag is string tag && tag.StartsWith("transpose:", StringComparison.Ordinal);
}
