// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacDecision.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 鉴权结果。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Enums;

namespace Takt.Models.Rbac;

/// <summary>
/// RBAC 鉴权结果。
/// </summary>
public sealed class TaktRbacDecision
{
    /// <summary>
    /// 被校验的权限编码。
    /// </summary>
    public string PermCode { get; set; } = string.Empty;

    /// <summary>
    /// 鉴权结论。
    /// </summary>
    public TaktRbacDecisionKind Kind { get; set; } = TaktRbacDecisionKind.Deny;

    /// <summary>
    /// 拒绝说明。
    /// </summary>
    /// <remarks>
    /// 允许时为空字符串。
    /// </remarks>
    public string Message { get; set; } = string.Empty;
}
