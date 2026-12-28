// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktCurrentUser.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：保存当前登录用户的 RBAC 上下文。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Ports;
using Takt.Models.Rbac;
using Takt.Models.Security;

namespace Takt.Infrastructure.Security;

/// <summary>
/// 当前登录用户上下文。
/// </summary>
public sealed class TaktCurrentUser : ITaktCurrentUser
{
    private readonly object _gate = new();
    private TaktRbacSnapshot _snapshot = new();
    private bool _authenticated;

    /// <summary>
    /// 是否已加载当前用户。
    /// </summary>
    public bool IsAuthenticated
    {
        get
        {
            lock (_gate)
                return _authenticated;
        }
    }

    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    public string UserName
    {
        get
        {
            lock (_gate)
                return _snapshot.User.UserCode;
        }
    }

    /// <summary>
    /// 当前用户第一个角色编码。
    /// </summary>
    /// <remarks>
    /// 未加载或未分配时为空。
    /// </remarks>
    public string RoleCode
    {
        get
        {
            lock (_gate)
                return _snapshot.Roles.Count == 0 ? string.Empty : _snapshot.Roles[0].RoleCode;
        }
    }

    /// <summary>
    /// 当前用户头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。
    /// </remarks>
    public string Avatar
    {
        get
        {
            lock (_gate)
                return _snapshot.User.Avatar;
        }
    }

    /// <summary>
    /// 当前授权快照。
    /// </summary>
    public TaktRbacSnapshot Snapshot
    {
        get
        {
            lock (_gate)
                return _snapshot;
        }
    }

    /// <summary>
    /// 当前头像变更。
    /// </summary>
    public event EventHandler? AvatarChanged;

    /// <summary>
    /// 写入当前用户快照。
    /// </summary>
    /// <param name="snapshot">
    /// 授权快照。
    /// </param>
    public void SignIn(TaktRbacSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        lock (_gate)
        {
            _snapshot = snapshot;
            _authenticated = true;
        }

        TaktActor.SetAppUser(snapshot.User.UserCode);
        AvatarChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// 清除当前用户。
    /// </summary>
    public void SignOut()
    {
        lock (_gate)
        {
            _snapshot = new TaktRbacSnapshot();
            _authenticated = false;
        }

        TaktActor.SetAppUser(string.Empty);
        AvatarChanged?.Invoke(this, EventArgs.Empty);
    }
}
