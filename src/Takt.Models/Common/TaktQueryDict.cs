// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktQueryDict.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：高级查询字典：字段取值、显示名称与选择方式。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Common;

/// <summary>
/// 高级查询字典。
/// </summary>
/// <remarks>
/// Options 为字典项：Value 为字典值，Label 为显示名称。
/// IsRadio：true=单选，false=下拉按钮。是否字典在新增、编辑时用开关。
/// </remarks>
public sealed class TaktQueryDict
{
    /// <summary>
    /// 创建高级查询字典。
    /// </summary>
    /// <param name="options">
    /// 字典项。
    /// </param>
    /// <param name="isRadio">
    /// true=单选，false=下拉按钮。
    /// </param>
    public TaktQueryDict(IReadOnlyList<(string Value, string Label)> options, bool isRadio)
    {
        Options = options;
        IsRadio = isRadio;
    }

    /// <summary>
    /// 字典项。
    /// </summary>
    /// <remarks>
    /// Value 为字典值，Label 为显示名称。
    /// </remarks>
    public IReadOnlyList<(string Value, string Label)> Options { get; }

    /// <summary>
    /// 是否用单选。
    /// </summary>
    /// <remarks>
    /// true=单选，false=下拉按钮。
    /// </remarks>
    public bool IsRadio { get; }
}
