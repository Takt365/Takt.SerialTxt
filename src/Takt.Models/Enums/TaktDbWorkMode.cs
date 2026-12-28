// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktDbWorkMode.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：数据库工作模式（是否 InitDb）展示用枚举。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// 数据库工作模式（由 <c>Database:InitDb</c> 推导，仅供提示文案）。
/// </summary>
public enum TaktDbWorkMode
{
    /// <summary>
    /// 初始化数据库。
    /// </summary>
    Init = 0,

    /// <summary>
    /// 不初始化。
    /// </summary>
    NoInit = 1
}
