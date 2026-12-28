// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Enums
// 文件名称：TaktRbacDecisionKind.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 鉴权结论。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Enums;

/// <summary>
/// RBAC 鉴权结论。
/// </summary>
public enum TaktRbacDecisionKind
{
    /// <summary>
    /// 拒绝。
    /// </summary>
    Deny = 0,

    /// <summary>
    /// 允许。
    /// </summary>
    Allow = 1,
}
