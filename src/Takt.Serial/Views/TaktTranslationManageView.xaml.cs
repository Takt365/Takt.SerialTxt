// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Views
// 文件名称：TaktTranslationManageView.xaml.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译管理页：默认普通表，转置后按翻译键展开语言列。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using Takt.Serial.Controls;
using Takt.Serial.ViewModels;
using Takt.Serial.Converters;

namespace Takt.Serial.Views;

/// <summary>
/// 翻译管理页。
/// </summary>
/// <remarks>
/// 未转置：普通表，列是语言代码、翻译键、翻译值、模块、说明、排序号。
/// 转置后：行是翻译键，列是翻译键加上语言代码表中的每一种语言代码。
/// </remarks>
public sealed partial class TaktTranslationManageView : UserControl
{
    private const string CultureColumnTagPrefix = "lang:";
    private readonly TaktTranslationValueConverter _valueConverter = new();

    /// <summary>
    /// 绑定的 ViewModel。
    /// </summary>
    public TaktTranslationManageViewModel ViewModel { get; private set; } = null!;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktTranslationManageView()
    {
        InitializeComponent();
        Loaded += (_, _) => RebuildColumns();
        ucTranslationTable.Grid.SelectionChanged += OnGridSelectionChanged;
    }

    /// <summary>
    /// 绑定翻译管理 ViewModel。
    /// </summary>
    /// <param name="viewModel">
    /// 翻译管理 ViewModel。
    /// </param>
    public void Attach(TaktTranslationManageViewModel viewModel)
    {
        if (ViewModel is not null)
        {
            ViewModel.CulturesChanged -= OnCulturesChanged;
            ViewModel.LayoutChanged -= OnLayoutChanged;
        }

        ViewModel = viewModel;
        DataContext = viewModel;
        ucTranslationTable.TransposeCommand = viewModel.TransposeCommand;
        ViewModel.CulturesChanged += OnCulturesChanged;
        ViewModel.LayoutChanged += OnLayoutChanged;
        RebuildColumns();
    }

    /// <summary>
    /// 语言列表变化后重建列。
    /// </summary>
    /// <param name="sender">
    /// ViewModel。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnCulturesChanged(object? sender, EventArgs e)
        => RebuildColumns();

    /// <summary>
    /// 转置方向变化后重建列。
    /// </summary>
    /// <param name="sender">
    /// ViewModel。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnLayoutChanged(object? sender, EventArgs e)
        => RebuildColumns();

    /// <summary>
    /// 按当前转置方向重建内容列。
    /// </summary>
    private void RebuildColumns()
    {
        if (ViewModel is null)
            return;

        RemoveDynamicColumns();
        if (ViewModel.IsTransposed)
            BuildKeyColumns();
        else
        {
            BuildLineColumns();
            TaktGridColumnStore.Apply(ucTranslationTable.Grid);
            ucTranslationTable.RefreshAfterColumnVisibility();
        }
    }

    /// <summary>
    /// 未转置：普通表列。
    /// </summary>
    private void BuildLineColumns()
    {
        SetXamlColumnVisible("CultureCode", true);
        SetXamlColumnVisible("TransKey", true);
        SetXamlColumnVisible("TransValue", true);
        SetXamlColumnVisible("Module", true);
        SetXamlColumnVisible("Description", true);
        SetXamlColumnVisible("SortOrder", true);
    }

    /// <summary>
    /// 转置后：翻译键行，语言列标题为语言代码。
    /// </summary>
    private void BuildKeyColumns()
    {
        SetXamlColumnVisible("CultureCode", false);
        SetXamlColumnVisible("TransKey", true);
        SetXamlColumnVisible("TransValue", false);
        SetXamlColumnVisible("Module", true);
        SetXamlColumnVisible("Description", true);
        SetXamlColumnVisible("SortOrder", true);

        var transKeyColumn = FindXamlColumn("TransKey");
        var insertAt = transKeyColumn is null
            ? ucTranslationTable.Columns.Count
            : ucTranslationTable.Columns.IndexOf(transKeyColumn) + 1;

        foreach (var culture in ViewModel.Cultures)
        {
            var column = new DataGridTextColumn
            {
                Header = culture.CultureCode,
                Tag = CultureColumnTagPrefix + culture.CultureCode,
                MinWidth = 120,
                Width = new DataGridLength(1, DataGridLengthUnitType.Star),
                Binding = new Binding
                {
                    Mode = BindingMode.OneWay,
                    Converter = _valueConverter,
                    ConverterParameter = culture.CultureCode
                }
            };
            ucTranslationTable.Columns.Insert(Math.Min(insertAt, ucTranslationTable.Columns.Count), column);
            insertAt++;
        }
    }

    /// <summary>
    /// 去掉动态插入的语言列。
    /// </summary>
    private void RemoveDynamicColumns()
    {
        var existing = ucTranslationTable.Columns
            .Where(column => column.Tag is string tag
                && tag.StartsWith(CultureColumnTagPrefix, StringComparison.Ordinal))
            .ToList();
        foreach (var column in existing)
            ucTranslationTable.Columns.Remove(column);
    }

    /// <summary>
    /// 按绑定路径显示或隐藏 XAML 内容列。
    /// </summary>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <param name="visible">
    /// 是否显示。
    /// </param>
    private void SetXamlColumnVisible(string path, bool visible)
    {
        var column = FindXamlColumn(path);
        if (column is not null)
            column.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
    }

    /// <summary>
    /// 按绑定路径查找 XAML 内容列。
    /// </summary>
    /// <param name="path">
    /// 绑定路径。
    /// </param>
    /// <returns>
    /// 找到的列；没有则为空。
    /// </returns>
    private DataGridTextColumn? FindXamlColumn(string path)
        => ucTranslationTable.Columns
            .OfType<DataGridTextColumn>()
            .FirstOrDefault(column => column.Binding is Binding binding
                && string.Equals(binding.Path?.Path, path, StringComparison.Ordinal));

    /// <summary>
    /// 选中行时同步当前翻译键。
    /// </summary>
    /// <param name="sender">
    /// 内部表格。
    /// </param>
    /// <param name="e">
    /// 选择变更。
    /// </param>
    private void OnGridSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ViewModel is null)
            return;
        if (ucTranslationTable.Grid.SelectedItem is TaktTranslationKeyRow row)
        {
            ViewModel.SelectedRow = row;
            return;
        }

        if (ucTranslationTable.Grid.SelectedItem is TaktTranslationLineRow line)
        {
            ViewModel.SelectedRow = FindKeyRow(line.TransKey);
        }
    }

    /// <summary>
    /// 操作列编辑翻译键。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnEditClick(object sender, RoutedEventArgs e)
    {
        var row = ResolveKeyRow(sender);
        if (row is not null)
            await ViewModel.EditAsync(row);
    }

    /// <summary>
    /// 操作列删除翻译键。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private async void OnDeleteClick(object sender, RoutedEventArgs e)
    {
        if (ViewModel.SelectedCount > 1)
        {
            if (ViewModel.DeleteSelectedCommand.CanExecute(null))
                await ViewModel.DeleteSelectedCommand.ExecuteAsync(null);
            return;
        }

        var row = ResolveKeyRow(sender);
        if (row is not null)
            await ViewModel.DeleteAsync(row);
    }

    /// <summary>
    /// 从操作按钮或当前选中行解析翻译键行。
    /// </summary>
    /// <param name="sender">
    /// 操作按钮。
    /// </param>
    /// <returns>
    /// 对应的翻译键行；找不到则为空。
    /// </returns>
    private TaktTranslationKeyRow? ResolveKeyRow(object sender)
    {
        if (sender is FrameworkElement { DataContext: TaktTranslationKeyRow keyRow })
            return keyRow;
        if (sender is FrameworkElement { DataContext: TaktTranslationLineRow line })
            return FindKeyRow(line.TransKey);
        return ViewModel.SelectedRow;
    }

    /// <summary>
    /// 按翻译键查找汇总行。
    /// </summary>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 对应的翻译键行；找不到则为空。
    /// </returns>
    private TaktTranslationKeyRow? FindKeyRow(string transKey)
        => ViewModel.Rows.PageItems
            .FirstOrDefault(item => string.Equals(item.TransKey, transKey, StringComparison.OrdinalIgnoreCase))
            ?? ViewModel.Rows.AllItems.FirstOrDefault(item => string.Equals(item.TransKey, transKey, StringComparison.OrdinalIgnoreCase));
}
