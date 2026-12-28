// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacPermission.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 权限目录数据结构。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Rbac;

/// <summary>
/// RBAC 权限目录项。
/// </summary>
public sealed class TaktRbacPermission
{
    /// <summary>
    /// 权限编码。
    /// </summary>
    public string PermCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限名称。
    /// </summary>
    public string PermName { get; set; } = string.Empty;

    /// <summary>
    /// 权限类型。
    /// </summary>
    public string PermType { get; set; } = string.Empty;

    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1。
    /// </remarks>
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; }
}
