// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktCurrentUser.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：当前登录用户上下文契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Rbac;

namespace Takt.Models.Ports;

/// <summary>
/// 当前登录用户上下文。
/// </summary>
/// <remarks>
/// 由基础设施保存登录后的 RBAC 快照，并同步审计操作人。
/// </remarks>
public interface ITaktCurrentUser
{
    /// <summary>
    /// 是否已加载当前用户。
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    string UserName { get; }

    /// <summary>
    /// 当前用户第一个角色编码。
    /// </summary>
    /// <remarks>
    /// 未加载或未分配时为空。
    /// </remarks>
    string RoleCode { get; }

    /// <summary>
    /// 当前用户头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。
    /// </remarks>
    string Avatar { get; }

    /// <summary>
    /// 当前授权快照。
    /// </summary>
    TaktRbacSnapshot Snapshot { get; }

    /// <summary>
    /// 当前头像变更。
    /// </summary>
    event EventHandler? AvatarChanged;

    /// <summary>
    /// 写入当前用户快照。
    /// </summary>
    /// <param name="snapshot">
    /// 授权快照。
    /// </param>
    void SignIn(TaktRbacSnapshot snapshot);

    /// <summary>
    /// 清除当前用户。
    /// </summary>
    void SignOut();
}
