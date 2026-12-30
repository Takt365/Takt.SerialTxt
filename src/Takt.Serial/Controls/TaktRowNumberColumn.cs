// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktRowNumberColumn.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用表格行号列。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using Takt.Models.Security;

namespace Takt.Serial.Controls;

/// <summary>
/// 表格行号列。
/// </summary>
/// <remarks>
/// Header 固定为行号。行号按当前页计算，从 1 起，并加上前面各页条数。
/// </remarks>
public sealed class TaktRowNumberColumn : DataGridTemplateColumn
{
    /// <summary>
    /// 行号单元格模板。
    /// </summary>
    /// <remarks>
    /// TextBlock 名为 TaktRowNumberText，居中显示。
    /// </remarks>
    private const string CellTemplateXaml =
        """
        <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml">
          <TextBlock x:Name="TaktRowNumberText"
                     HorizontalAlignment="Center"
                     VerticalAlignment="Center"
                     TextAlignment="Center" />
        </DataTemplate>
        """;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktRowNumberColumn()
    {
        Header = "ui.text.linenumber.message";
        CanUserSort = false;
        CanUserResize = false;
        CanUserReorder = false;
        Width = new DataGridLength(64);
        MinWidth = 64;
        CellTemplate = (DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(CellTemplateXaml));
        ApplyLeadingStyles();
    }

    /// <summary>
    /// 重新套用行号列单元格和列头样式。
    /// </summary>
    /// <remarks>
    /// 列头样式使用 TaktDataGridLeadingHeaderStyle，完整显示行号。
    /// </remarks>
    public void EnsureStyles()
        => ApplyLeadingStyles();

    /// <summary>
    /// 套用行号列单元格和列头样式。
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
