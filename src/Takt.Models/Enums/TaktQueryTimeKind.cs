// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktQueryTimeKind.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：高级查询期间字段类别：日期、时间。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 高级查询期间字段类别。
/// </summary>
/// <remarks>
/// Date 用开始、结束日期选择；Time 用开始、结束时间选择。
/// </remarks>
public enum TaktQueryTimeKind
{
    /// <summary>
    /// 日期，含日期时间，按年月日区间比较。
    /// </summary>
    Date = 0,

    /// <summary>
    /// 时间，只有时分，按时分区间比较。
    /// </summary>
    Time = 1
}
