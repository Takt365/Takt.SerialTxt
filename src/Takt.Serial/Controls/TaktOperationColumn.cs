// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：TaktOperationColumn.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：通用操作列。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Markup;
using Takt.Models.Security;

namespace Takt.Serial.Controls;

/// <summary>
/// 通用操作列。单元格使用 <see cref="TaktOperationCell"/>。
/// </summary>
/// <remarks>
/// Header 固定为操作。CanUserSort=false。CanUserReorder=false。CanUserResize=true。
/// 列宽固定为按钮数 × 40：1 按钮 40，2 按钮 80，3 按钮 120。单元格和列头使用 TaktDataGridOperationCellStyle、TaktDataGridOperationHeaderStyle。
/// </remarks>
public sealed class TaktOperationColumn : DataGridTemplateColumn
{
    /// <summary>
    /// 操作列每按钮占用的固定宽度。
    /// </summary>
    /// <remarks>
    /// 1 个按钮固定 40，2 个按钮固定 80，3 个按钮固定 120，依此类推每按钮 40。
    /// 操作列不随视口伸缩，宽度只由可见按钮数决定。
    /// </remarks>
    private const int ButtonStep = 40;

    /// <summary>
    /// 操作列单元格模板。
    /// </summary>
    private const string CellTemplateXaml =
        """
        <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:controls="using:Takt.Serial.Controls">
          <controls:TaktOperationCell />
        </DataTemplate>
        """;

    /// <summary>
    /// 构造函数。
    /// </summary>
    public TaktOperationColumn()
    {
        Header = "ui.text.operation.message";
        CanUserSort = false;
        CanUserReorder = false;
        CanUserResize = true;
        CellTemplate = (Microsoft.UI.Xaml.DataTemplate)XamlReader.Load(TaktXamlGuard.RequireTrustedMarkup(CellTemplateXaml));
        ApplyActionStyles();
        ApplyWidth(1);
    }

    /// <summary>
    /// 按显示按钮数量固定列宽。
    /// </summary>
    /// <param name="buttonCount">
    /// 可见按钮数。
    /// </param>
    /// <remarks>
    /// 列宽 = 按钮数 × 40。1 按钮 40，2 按钮 80，3 按钮 120。固定像素宽，不参与自动列宽伸缩。
    /// </remarks>
    public void ApplyWidth(int buttonCount)
    {
        var count = buttonCount < 1 ? 1 : buttonCount;
        var width = count * ButtonStep;

        Width = new DataGridLength(width);
        MinWidth = width;
    }

    /// <summary>
    /// 套用操作列单元格和列头样式。
    /// </summary>
    /// <remarks>
    /// 文本列默认左右 12px 内边距会裁切操作按钮。操作列改为居中，左右各 8px。
    /// </remarks>
    private void ApplyActionStyles()
    {
        if (Application.Current?.Resources.TryGetValue("TaktDataGridOperationCellStyle", out var cellStyle) == true
            && cellStyle is Style cell)
            CellStyle = cell;

        if (Application.Current?.Resources.TryGetValue("TaktDataGridOperationHeaderStyle", out var headerStyle) == true
            && headerStyle is Style header)
            HeaderStyle = header;
    }
}
