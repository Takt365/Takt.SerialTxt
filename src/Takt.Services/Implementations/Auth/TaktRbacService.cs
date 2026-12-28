// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktRbacService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用 RBAC 鉴权服务。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Constants;
using Takt.Models.Enums;
using Takt.Models.Ports;
using Takt.Models.Rbac;
using Takt.Models.Security;
using Takt.Services.Interfaces.Auth;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 通用 RBAC 鉴权服务。
/// </summary>
/// <remarks>
/// 匹配顺序：拒绝优先，再允许；支持 *、前缀、精确。
/// 帮助菜单始终允许。每个按钮按自身权限编码鉴权。
/// </remarks>
public sealed class TaktRbacService : ITaktRbacService
{
    private readonly ITaktRbacStore _store;
    private readonly ITaktCurrentUser _currentUser;

    /// <summary>
    /// 构造 RBAC 鉴权服务。
    /// </summary>
    /// <param name="store">
    /// RBAC 数据存储。
    /// </param>
    /// <param name="currentUser">
    /// 当前用户上下文。
    /// </param>
    public TaktRbacService(ITaktRbacStore store, ITaktCurrentUser currentUser)
    {
        _store = store ?? throw new ArgumentNullException(nameof(store));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _currentUser.AvatarChanged += OnAvatarChanged;
    }

    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    public string CurrentUser => _currentUser.UserName;

    /// <summary>
    /// 当前用户第一个角色编码。
    /// </summary>
    /// <remarks>
    /// 来自角色用户表。未加载或未分配时为空。
    /// </remarks>
    public string CurrentRoleCode => _currentUser.RoleCode;

    /// <summary>
    /// 当前用户的角色与权限清单。
    /// </summary>
    /// <returns>
    /// 已加载的授权快照。
    /// </returns>
    public TaktRbacSnapshot CurrentSnapshot => _currentUser.Snapshot;

    /// <summary>
    /// 当前用户头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。值为仓库相对路径。
    /// </remarks>
    public string CurrentAvatar => _currentUser.Avatar;

    /// <summary>
    /// 当前头像变更。
    /// </summary>
    public event EventHandler? CurrentAvatarChanged;

    /// <summary>
    /// 校验登录用户并加载其角色菜单。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public void Load(string userName)
    {
        var name = (userName ?? string.Empty).Trim();
        if (name.Length == 0)
            throw new InvalidOperationException("ui.text.usernamecannotbeempty.required");

        _store.Prepare(name);
        var snapshot = _store.ReadSnapshot(name);
        snapshot.User.UserCode = name;
        _currentUser.SignIn(snapshot);
    }

    /// <summary>
    /// 校验登录用户并开始分步加载授权。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <remarks>
    /// 用户不存在或已停用时抛出异常。成功后暂存用户，角色与权限由后续步骤加载。
    /// </remarks>
    public void LoadUser(string userName)
    {
        var name = (userName ?? string.Empty).Trim();
        if (name.Length == 0)
            throw new InvalidOperationException("ui.text.usernamecannotbeempty.required");

        _store.Prepare(name);
        var snapshot = _store.ReadUser(name);
        snapshot.User.UserCode = name;
        _currentUser.SignIn(snapshot);
    }

    /// <summary>
    /// 加载当前登录用户的角色。
    /// </summary>
    /// <remarks>
    /// 须先调用 LoadUser。
    /// </remarks>
    public void LoadRoles()
    {
        var snapshot = _currentUser.Snapshot;
        var name = snapshot.User.UserCode;
        snapshot.Roles = _store.ReadRoles(name);
        _currentUser.SignIn(snapshot);
    }

    /// <summary>
    /// 加载当前登录用户的权限。
    /// </summary>
    /// <remarks>
    /// 须先调用 LoadRoles。
    /// </remarks>
    public void LoadPermissions()
    {
        var snapshot = _currentUser.Snapshot;
        var permissions = _store.ReadPermissions(snapshot.Roles.Select(role => role.RoleCode).ToList());
        snapshot.Grants = permissions.Grants;
        snapshot.Permissions = permissions.Permissions;
        _currentUser.SignIn(snapshot);
    }

    /// <summary>
    /// 重新加载当前用户的角色菜单。
    /// </summary>
    public void Reload()
    {
        var name = _currentUser.UserName;
        if (name.Length == 0)
            return;
        Load(name);
    }

    /// <summary>
    /// 是否具备权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。帮助菜单始终允许。
    /// </returns>
    public bool Has(string permCode)
        => Decide(permCode).Kind == TaktRbacDecisionKind.Allow;

    /// <summary>
    /// 当前用户是否拥有指定角色。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// 拥有时为 true。
    /// </returns>
    public bool HasRole(string roleCode)
    {
        if (!_currentUser.IsAuthenticated || TaktStringHelper.IsNullOrWhiteSpace(roleCode))
            return false;
        return _currentUser.Snapshot.Roles.Any(x => string.Equals(x.RoleCode, roleCode, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// 无权限时返回 false 与说明。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <param name="message">
    /// 拒绝说明；允许时为空。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。
    /// </returns>
    public bool TryDemand(string permCode, out string message)
    {
        var decision = Decide(permCode);
        message = decision.Message;
        return decision.Kind == TaktRbacDecisionKind.Allow;
    }

    /// <summary>
    /// 给出鉴权结论。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 鉴权结果。
    /// </returns>
    public TaktRbacDecision Decide(string permCode)
    {
        var allowed = IsGranted(permCode);
        return new TaktRbacDecision
        {
            PermCode = permCode ?? string.Empty,
            Kind = allowed ? TaktRbacDecisionKind.Allow : TaktRbacDecisionKind.Deny,
            Message = allowed ? string.Empty : "ui.text.thecurrentuserdoesnothavepermission.message" + permCode,
        };
    }

    /// <summary>
    /// 按当前授权快照判断权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 允许时为 true。
    /// </returns>
    private bool IsGranted(string permCode)
    {
        if (string.Equals(permCode, TaktPermCodes.MenuHelp, StringComparison.OrdinalIgnoreCase))
            return true;
        if (!_currentUser.IsAuthenticated)
            return false;

        var grants = _currentUser.Snapshot.Grants;
        var direct = MatchGrants(grants, permCode);
        if (direct is not null)
            return direct.Value;

        return false;
    }

    /// <summary>
    /// 在授权中匹配权限编码。
    /// </summary>
    /// <param name="grants">
    /// 当前授权。
    /// </param>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 拒绝为 false，允许为 true，未命中为 null。
    /// </returns>
    private static bool? MatchGrants(IReadOnlyList<TaktRbacGrant> grants, string permCode)
    {
        foreach (var row in grants)
        {
            if (row.IsGranted == 0 && TaktPermMatcher.Matches(row.PermCode, permCode))
                return false;
        }

        foreach (var row in grants)
        {
            if (row.IsGranted != 0 && TaktPermMatcher.Matches(row.PermCode, permCode))
                return true;
        }

        return null;
    }

    /// <summary>
    /// 转发头像变更。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private void OnAvatarChanged(object? sender, EventArgs e)
        => CurrentAvatarChanged?.Invoke(this, e);
}
