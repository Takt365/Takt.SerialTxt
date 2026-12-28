// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Controls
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

namespace Takt.Wpf.Controls;

/// <summary>
/// 通用操作列。单元格使用 <see cref="TaktOperationCell"/>。
/// </summary>
/// <remarks>
/// Header 固定为操作。CanUserSort=false。CanUserReorder=false。CanUserResize=true。
/// 按钮 24px，间距 4px。单元格左右各留 8px，列宽按按钮数完整容纳，避免首尾按钮被裁切。
/// 单元格和列头使用 TaktDataGridOperationCellStyle、TaktDataGridOperationHeaderStyle。
/// </remarks>
public sealed class TaktOperationColumn : DataGridTemplateColumn
{
    /// <summary>
    /// 操作按钮边长。
    /// </summary>
    /// <remarks>
    /// 与 TaktGrid*ButtonStyle 的 Width/Height=24 一致。
    /// </remarks>
    private const int ButtonSize = 24;

    /// <summary>
    /// 相邻操作按钮间距。
    /// </summary>
    /// <remarks>
    /// 与 TaktOperationCell 中 StackPanel.Spacing=4 一致。
    /// </remarks>
    private const int ButtonSpacing = 4;

    /// <summary>
    /// 操作列单元格左右内边距。
    /// </summary>
    /// <remarks>
    /// 与 TaktDataGridOperationCellStyle 的 Padding=8,0 一致。
    /// </remarks>
    private const int CellPadding = 8;

    /// <summary>
    /// 右侧网格线宽度。
    /// </summary>
    /// <remarks>
    /// DataGridCell 模板右边框 Width=1。
    /// </remarks>
    private const int GridLineWidth = 1;

    /// <summary>
    /// 操作列最小宽度。
    /// </summary>
    /// <remarks>
    /// 单按钮时仍保留 48，避免列头“操作”过窄。
    /// </remarks>
    private const int MinColumnWidth = 48;

    /// <summary>
    /// 操作列单元格模板。
    /// </summary>
    private const string CellTemplateXaml =
        """
        <DataTemplate xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
                      xmlns:controls="using:Takt.Wpf.Controls">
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
    /// 按显示按钮数量调整列宽。
    /// </summary>
    /// <param name="buttonCount">
    /// 可见按钮数。
    /// </param>
    /// <remarks>
    /// 列宽 = 左右内边距 + 按钮宽度合计 + 间距合计 + 右侧网格线。单按钮时不低于 48。
    /// </remarks>
    public void ApplyWidth(int buttonCount)
    {
        var count = buttonCount < 1 ? 1 : buttonCount;
        var width = CellPadding * 2
            + count * ButtonSize
            + (count - 1) * ButtonSpacing
            + GridLineWidth;
        if (width < MinColumnWidth)
            width = MinColumnWidth;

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
