// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktDialogIcon.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：统一消息框左侧图标类别。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 统一消息框左侧图标类别。
/// </summary>
/// <remarks>
/// Info=提示，Question=询问，Notice=注意，Warning=警告，Error=失败。
/// </remarks>
public enum TaktDialogIcon
{
    /// <summary>
    /// 提示：蓝色圆形信息图标。
    /// </summary>
    Info = 0,

    /// <summary>
    /// 询问：蓝色圆形问号图标。
    /// </summary>
    Question = 1,

    /// <summary>
    /// 注意：橙色圆形感叹号图标。
    /// </summary>
    Notice = 2,

    /// <summary>
    /// 警告：红色圆形感叹号图标。
    /// </summary>
    Warning = 3,

    /// <summary>
    /// 失败：红色圆形叉号图标。
    /// </summary>
    Error = 4
}
