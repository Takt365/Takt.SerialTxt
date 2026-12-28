// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktInitDbResult.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：InitDb 执行结果（含有数据时跳过）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// <c>InitDb</c> 执行结果。
/// </summary>
public enum TaktInitDbResult
{
    /// <summary>
    /// 未是否启用（调用方传入 enabled=false）。
    /// </summary>
    SkippedDisabled = 0,

    /// <summary>
    /// 业务表已有数据，跳过 CodeFirst。
    /// </summary>
    SkippedHasData = 1,

    /// <summary>
    /// 已执行建库 / 建表。
    /// </summary>
    Executed = 2
}
