// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacSnapshot.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：当前用户的 RBAC 授权快照。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Rbac;

/// <summary>
/// 当前用户的 RBAC 授权快照。
/// </summary>
public sealed class TaktRbacSnapshot
{
    /// <summary>
    /// 当前用户。
    /// </summary>
    public TaktRbacUser User { get; set; } = new();

    /// <summary>
    /// 当前用户已启用的角色。
    /// </summary>
    public List<TaktRbacRole> Roles { get; set; } = [];

    /// <summary>
    /// 当前角色用户的授权。
    /// </summary>
    public List<TaktRbacGrant> Grants { get; set; } = [];

    /// <summary>
    /// 权限目录。
    /// </summary>
    public List<TaktRbacPermission> Permissions { get; set; } = [];
}
