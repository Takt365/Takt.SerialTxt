// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Interfaces.Auth
// 文件名称：ITaktRbacService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用 RBAC 鉴权服务契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Rbac;

namespace Takt.Services.Interfaces.Auth;

/// <summary>
/// 通用 RBAC 鉴权服务。
/// </summary>
/// <remarks>
/// 鉴权判断集中在本服务。数据与当前用户上下文由基础设施提供。
/// </remarks>
public interface ITaktRbacService
{
    /// <summary>
    /// 当前应用用户名。
    /// </summary>
    string CurrentUser { get; }

    /// <summary>
    /// 当前用户第一个角色编码。
    /// </summary>
    /// <remarks>
    /// 来自角色用户表。未加载或未分配时为空。
    /// </remarks>
    string CurrentRoleCode { get; }

    /// <summary>
    /// 当前用户头像路径。
    /// </summary>
    /// <remarks>
    /// 空字符串表示默认图标。值为仓库相对路径。
    /// </remarks>
    string CurrentAvatar { get; }

    /// <summary>
    /// 当前头像变更。
    /// </summary>
    event EventHandler? CurrentAvatarChanged;

    /// <summary>
    /// 校验登录用户并加载其角色菜单。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    void Load(string userName);

    /// <summary>
    /// 校验登录用户并开始分步加载授权。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <remarks>
    /// 用户不存在或已停用时抛出异常。
    /// </remarks>
    void LoadUser(string userName);

    /// <summary>
    /// 加载当前登录用户的角色。
    /// </summary>
    /// <remarks>
    /// 须先调用 LoadUser。
    /// </remarks>
    void LoadRoles();

    /// <summary>
    /// 加载当前登录用户的权限。
    /// </summary>
    /// <remarks>
    /// 须先调用 LoadRoles。
    /// </remarks>
    void LoadPermissions();

    /// <summary>
    /// 重新加载当前用户的角色菜单。
    /// </summary>
    void Reload();

    /// <summary>
    /// 是否具备权限。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 具备权限时为 true。帮助菜单始终允许。
    /// </returns>
    bool Has(string permCode);

    /// <summary>
    /// 当前用户是否拥有指定角色。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// 拥有时为 true。
    /// </returns>
    bool HasRole(string roleCode);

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
    bool TryDemand(string permCode, out string message);

    /// <summary>
    /// 当前用户的角色与权限清单。
    /// </summary>
    /// <returns>
    /// 已加载的角色编码与已授权权限编码。
    /// </returns>
    TaktRbacSnapshot CurrentSnapshot { get; }

    /// <summary>
    /// 给出鉴权结论。
    /// </summary>
    /// <param name="permCode">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 鉴权结果。
    /// </returns>
    TaktRbacDecision Decide(string permCode);
}
