// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Controls
// 文件名称：TaktOperationCell.xaml.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：通用操作列单元格。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Constants;
using Takt.Wpf.Localization;

namespace Takt.Wpf.Controls;

/// <summary>
/// 通用操作列单元格。按钮只显示图标，提示文本为编辑、删除、选用、明细。
/// </summary>
/// <remarks>
/// 操作按钮使用 Takt.Fluent Icon Plain。
/// 编辑 Success，删除 Danger，分配 Feature，明细 Detail，角色菜单 Promo。
/// 按钮 24px，图标 16px。
/// 分配角色用添加成员，分配用户用人员，分配权限用管理，选用用全选，角色菜单用清单。
/// 单元格从所属通用表格读取显示哪些按钮。表格复用行时重新套用图标。
/// </remarks>
public sealed partial class TaktOperationCell : UserControl
{
    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktOperationCell()
    {
        InitializeComponent();
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        DataContextChanged += OnDataContextChanged;
    }

    /// <summary>
    /// 载入后按所属表格显示操作按钮。
    /// </summary>
    /// <param name="sender">
    /// 单元格。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        TaktLocalizer.Changed -= OnLanguageChanged;
        TaktLocalizer.Changed += OnLanguageChanged;
        ApplyChrome();
    }

    /// <summary>
    /// 卸载时取消语言切换订阅。
    /// </summary>
    /// <param name="sender">
    /// 单元格。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnUnloaded(object sender, RoutedEventArgs e)
        => TaktLocalizer.Changed -= OnLanguageChanged;

    /// <summary>
    /// 行数据复用后重新套用按钮。
    /// </summary>
    /// <param name="sender">
    /// 单元格。
    /// </param>
    /// <param name="args">
    /// 数据上下文变更。
    /// </param>
    private void OnDataContextChanged(FrameworkElement sender, DataContextChangedEventArgs args)
        => ApplyChrome();

    /// <summary>
    /// 语言切换后重新套用提示和图标。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnLanguageChanged(object? sender, EventArgs e)
        => ApplyChrome();

    /// <summary>
    /// 按所属表格重新套用按钮状态。
    /// </summary>
    /// <remarks>
    /// 选择行数变化后由表格调用，多选时禁用编辑，删除保持可点。
    /// </remarks>
    public void RefreshChrome()
        => ApplyChrome();

    /// <summary>
    /// 按所属表格刷新按钮可见性、提示和图标。
    /// </summary>
    private void ApplyChrome()
    {
        var table = FindOwnerTable();
        btnEdit.Visibility = table?.ShowEdit == true ? Visibility.Visible : Visibility.Collapsed;
        btnDelete.Visibility = table?.ShowDelete == true ? Visibility.Visible : Visibility.Collapsed;
        var allowSingleRow = table is null || table.SelectedCount <= 1;
        btnEdit.IsEnabled = allowSingleRow;
        btnDelete.IsEnabled = true;
        btnPick.Visibility = table?.ShowPick == true ? Visibility.Visible : Visibility.Collapsed;
        btnView.Visibility = table?.ShowView == true ? Visibility.Visible : Visibility.Collapsed;
        var pickTooltip = TaktStringHelper.IsNullOrWhiteSpace(table?.PickTooltip) ? "ui.text.select.hint" : table.PickTooltip;
        ToolTipService.SetToolTip(btnPick, TaktLocalizer.T(pickTooltip));
        icoPick.Glyph = ResolvePickGlyph(pickTooltip);
        var viewTooltip = TaktStringHelper.IsNullOrWhiteSpace(table?.ViewTooltip) ? "ui.text.details.hint" : table.ViewTooltip;
        ToolTipService.SetToolTip(btnView, TaktLocalizer.T(viewTooltip));
        icoView.Glyph = IsAction(viewTooltip, "ui.text.rolepermissions.title", "ui.text.rolepermissions.hint") ? "\uE8FD" : "\uE890";
        ApplyViewButtonStyle(viewTooltip);
    }

    /// <summary>
    /// 按分配动作选择字形。
    /// </summary>
    /// <param name="pickTooltip">
    /// 选用或分配提示原文、翻译键或当前语言译文。
    /// </param>
    /// <returns>
    /// Segoe Fluent 字形。
    /// </returns>
    /// <remarks>
    /// 分配角色 E8FA 添加成员。分配用户 E716 人员。分配权限 E912 管理。其余选用 E8B3 全选。
    /// </remarks>
    private static string ResolvePickGlyph(string pickTooltip)
    {
        if (IsAction(pickTooltip, "ui.text.assignroles.message", "ui.text.assignroles.hint"))
            return "\uE8FA";
        if (IsAction(pickTooltip, "ui.text.assignusers.message", "ui.text.assignusers.hint"))
            return "\uE716";
        if (IsAction(pickTooltip, "ui.text.assignpermissions.message", "ui.text.assignpermissions.hint"))
            return "\uE912";
        return "\uE8B3";
    }

    /// <summary>
    /// 判断提示是否对应指定动作。
    /// </summary>
    /// <param name="text">
    /// 提示原文、翻译键或译文。
    /// </param>
    /// <param name="zh">
    /// 简体原文。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 对应同一动作时为 true。
    /// </returns>
    private static bool IsAction(string text, string zh, string key)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return false;
        if (string.Equals(text, zh, StringComparison.Ordinal) || string.Equals(text, key, StringComparison.OrdinalIgnoreCase))
            return true;
        return string.Equals(TaktLocalizer.T(zh), text, StringComparison.Ordinal)
            || string.Equals(TaktLocalizer.T(key), text, StringComparison.Ordinal);
    }

    /// <summary>
    /// 按提示文本切换明细按钮样式。
    /// </summary>
    /// <param name="viewTooltip">
    /// 明细按钮提示文本。角色菜单使用 Promo，其余使用 Detail。
    /// </param>
    /// <remarks>
    /// 明细 TaktGridViewButtonStyle（DefaultIconPlainDetailSmall），授权 DefaultIconPlainPromoSmall。
    /// </remarks>
    private void ApplyViewButtonStyle(string viewTooltip)
    {
        var key = IsAction(viewTooltip, "ui.text.rolepermissions.title", "ui.text.rolepermissions.hint")
            ? "TaktGridAuthorizeButtonStyle"
            : "TaktGridViewButtonStyle";
        if (Application.Current?.Resources.TryGetValue(key, out var styleObj) == true && styleObj is Style style)
            btnView.Style = style;
    }

    /// <summary>
    /// 编辑当前行。
    /// </summary>
    /// <param name="sender">
    /// 编辑按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnEditClick(object sender, RoutedEventArgs e)
        => FindOwnerTable()?.RaiseOperationEdit(this);

    /// <summary>
    /// 删除当前行。
    /// </summary>
    /// <param name="sender">
    /// 删除按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnDeleteClick(object sender, RoutedEventArgs e)
        => FindOwnerTable()?.RaiseOperationDelete(this);

    /// <summary>
    /// 选用当前行。
    /// </summary>
    /// <param name="sender">
    /// 选用按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnPickClick(object sender, RoutedEventArgs e)
        => FindOwnerTable()?.RaiseOperationPick(this);

    /// <summary>
    /// 查看当前行明细。
    /// </summary>
    /// <param name="sender">
    /// 明细按钮。
    /// </param>
    /// <param name="e">
    /// 路由事件。
    /// </param>
    private void OnViewClick(object sender, RoutedEventArgs e)
        => FindOwnerTable()?.RaiseOperationView(this);

    /// <summary>
    /// 查找所属通用表格。
    /// </summary>
    /// <returns>
    /// 通用表格；找不到则为 null。
    /// </returns>
    private ITaktOperationHost? FindOwnerTable()
    {
        DependencyObject? current = this;
        while (current is not null)
        {
            if (current is ITaktOperationHost table)
                return table;
            current = VisualTreeHelper.GetParent(current);
        }

        return null;
    }
}
