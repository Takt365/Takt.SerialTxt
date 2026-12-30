// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Controls
// 文件名称：ITaktOperationHost.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：操作列宿主：平表与树表共用编辑、删除、选用、明细。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.Controls;

/// <summary>
/// 操作列所属表格。
/// </summary>
/// <remarks>
/// 平表与树表都实现该接口，操作单元格按显示标志读取按钮。
/// </remarks>
public interface ITaktOperationHost
{
    /// <summary>
    /// 是否显示编辑。
    /// </summary>
    bool ShowEdit { get; }

    /// <summary>
    /// 是否显示删除。
    /// </summary>
    bool ShowDelete { get; }

    /// <summary>
    /// 是否显示选用或分配。
    /// </summary>
    bool ShowPick { get; }

    /// <summary>
    /// 是否显示明细。
    /// </summary>
    bool ShowView { get; }

    /// <summary>
    /// 选用或分配提示原文。
    /// </summary>
    string PickTooltip { get; }

    /// <summary>
    /// 明细提示原文。
    /// </summary>
    string ViewTooltip { get; }

    /// <summary>
    /// 当前已选行数。
    /// </summary>
    /// <remarks>
    /// 编辑只在恰好 1 行时可用。删除在多选时仍可点。0 行时操作列仍可点当前行。
    /// </remarks>
    int SelectedCount { get; }

    /// <summary>
    /// 触发编辑。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    void RaiseOperationEdit(object cell);

    /// <summary>
    /// 触发删除。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    void RaiseOperationDelete(object cell);

    /// <summary>
    /// 触发选用或分配。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    void RaiseOperationPick(object cell);

    /// <summary>
    /// 触发明细。
    /// </summary>
    /// <param name="cell">
    /// 操作单元格，DataContext 为当前行。
    /// </param>
    void RaiseOperationView(object cell);
}
