// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktSelectColumn.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用表格最前列的行选择框。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using CommunityToolkit.WinUI.UI.Controls.Primitives;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;
using Microsoft.UI.Xaml.Media;
using Takt.Models.Security;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格最前列选择框。
/// </summary>
/// <remarks>
/// 列头 CheckBox 为三态：未选、部分选中、全选。
/// 单元格 CheckBox 只显示该行是否选中，点击由表格组件处理。
/// CommunityToolkit DataGridColumnHeader 的 Content 不接受 UIElement，列头选择框通过 ContentTemplate 生成。
/// </remarks>
public sealed class TaktSelectColumn : DataGridTemplateColumn
{
    /// <summary>
    /// 单元格选择框模板。
    /// </summary>
    /// <remarks>
    /// CheckBox 居中，IsTabStop=false。
    /// </remarks>
    private const string CellTemplateXaml =
        """
        <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <CheckBox x:Name="TaktSelectCheckBox"
                    HorizontalAlignment="Center"
                    VerticalAlignment="Center"
                    Width="20"
                    Height="20"
                    MinWidth="20"
                    MinHeight="20"
                    Padding="0"
                    IsTabStop="False" />
        </DataTemplate>
        """;

    /// <summary>
    /// 列头选择框模板。
    /// </summary>
    /// <remarks>
    /// DataGridColumnHeader.Content 不能放 CheckBox，必须用 ContentTemplate。
    /// 列头模板必须绑定 ContentTemplate，选择框才会显示。
    /// </remarks>
    private const string HeaderTemplateXaml =
        """
        <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <CheckBox x:Name="TaktSelectHeaderCheckBox"
                    IsThreeState="True"
                    HorizontalAlignment="Center"
                    VerticalAlignment="Center"
                    Width="20"
                    Height="20"
                    MinWidth="20"
                    MinHeight="20"
                    Padding="0"
                    IsTabStop="False" />
        </DataTemplate>
        """;

    /// <summary>
    /// 列头 ContentTemplate。
    /// </summary>
    private readonly DataTemplate _headerTemplate;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktSelectColumn()
    {
        Header = string.Empty;
        CanUserSort = false;
        CanUserResize = false;
        CanUserReorder = false;
        Width = new DataGridLength(48);
        MinWidth = 48;
        CellTemplate = (DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(CellTemplateXaml));
        _headerTemplate = (DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(HeaderTemplateXaml));
        ApplyLeadingStyles();
    }

    /// <summary>
    /// 列头全选框。
    /// </summary>
    /// <remarks>
    /// 列头生成前为 null。IsThreeState=true。未选为 false，部分选中为 null，全选为 true。
    /// </remarks>
    public CheckBox? HeaderCheckBox { get; private set; }

    /// <summary>
    /// 把列头选择框模板套到已生成的列头上。
    /// </summary>
    /// <param name="header">
    /// 选择列列头。
    /// </param>
    /// <returns>
    /// 已找到列头选择框时为 true。
    /// </returns>
    public bool AttachHeader(DataGridColumnHeader header)
    {
        header.ContentTemplate = _headerTemplate;
        header.ApplyTemplate();
        var box = FindHeaderCheckBox(header);
        if (box is null)
            return false;

        HeaderCheckBox = box;
        box.IsThreeState = true;
        if (box.IsChecked is null)
            box.IsChecked = false;
        ToolTipService.SetToolTip(box, "ui.text.selectallinvertselection.message");
        ToolTipService.SetToolTip(header, "ui.text.selectallinvertselection.message");
        return true;
    }

    /// <summary>
    /// 重新套用选择列单元格和列头样式。
    /// </summary>
    /// <remarks>
    /// 列头样式使用 TaktDataGridLeadingHeaderStyle，模板绑定 ContentTemplate。
    /// </remarks>
    public void EnsureStyles()
        => ApplyLeadingStyles();

    /// <summary>
    /// 在列头可视树中查找选择框。
    /// </summary>
    /// <param name="root">
    /// 起始节点。
    /// </param>
    /// <returns>
    /// 列头选择框。
    /// </returns>
    private static CheckBox? FindHeaderCheckBox(DependencyObject root)
    {
        var named = TaktVisualTree.Find<CheckBox>(
            root,
            node => node is CheckBox box && box.Name == "TaktSelectHeaderCheckBox" ? box : null);
        return named ?? (root as CheckBox);
    }

    /// <summary>
    /// 套用选择列单元格和列头样式。
    /// </summary>
    private void ApplyLeadingStyles()
    {
        if (Application.Current?.Resources.TryGetValue("TaktDataGridLeadingCellStyle", out var cellStyle) == true
            && cellStyle is Style cell)
            CellStyle = cell;

        if (Application.Current?.Resources.TryGetValue("TaktDataGridLeadingHeaderStyle", out var headerStyle) == true
            && headerStyle is Style header)
            HeaderStyle = header;
    }
}
