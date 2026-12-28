// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacGrant.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 角色授权数据结构。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Rbac;

/// <summary>
/// RBAC 角色授权。
/// </summary>
/// <remarks>
/// IsGranted：1=允许，0=拒绝。拒绝优先于允许。
/// </remarks>
public sealed class TaktRbacGrant
{
    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 支持精确码、前缀 * 和单独 *。
    /// </remarks>
    public string PermCode { get; set; } = string.Empty;

    /// <summary>
    /// 是否允许。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。
    /// </remarks>
    public int IsGranted { get; set; }
}
