// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacRole.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 角色数据结构。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Rbac;

/// <summary>
/// RBAC 角色。
/// </summary>
public sealed class TaktRbacRole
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
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=内置，0=自定义。
    /// </remarks>
    public int IsBuiltin { get; set; }

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; }
}
