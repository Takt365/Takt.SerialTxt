// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Rbac
// 文件名称：TaktRbacUser.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 当前用户数据结构。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Rbac;

/// <summary>
/// RBAC 用户。
/// </summary>
/// <remarks>
/// 由基础设施从用户表读取，供鉴权服务使用。
/// </remarks>
public sealed class TaktRbacUser
{
    /// <summary>
    /// 应用用户名。
    /// </summary>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; }
}
