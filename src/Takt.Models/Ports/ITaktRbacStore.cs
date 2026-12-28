// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Ports
// 文件名称：ITaktRbacStore.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：RBAC 数据读取契约。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Rbac;

namespace Takt.Models.Ports;

/// <summary>
/// RBAC 数据存储。
/// </summary>
/// <remarks>
/// 由基础设施实现，负责准备权限数据并读取当前用户的授权快照。
/// </remarks>
public interface ITaktRbacStore
{
    /// <summary>
    /// 准备权限表与内置角色。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    void Prepare(string userName);

    /// <summary>
    /// 读取指定用户的授权快照。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 用户、角色、授权与权限目录。
    /// </returns>
    TaktRbacSnapshot ReadSnapshot(string userName);

    /// <summary>
    /// 校验并读取登录用户。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 仅包含已验证用户的快照。
    /// </returns>
    /// <remarks>
    /// 用户不存在或已停用时抛出异常。
    /// </remarks>
    TaktRbacSnapshot ReadUser(string userName);

    /// <summary>
    /// 读取指定用户已启用的角色。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 已启用角色清单。
    /// </returns>
    List<TaktRbacRole> ReadRoles(string userName);

    /// <summary>
    /// 读取指定角色的授权与权限目录。
    /// </summary>
    /// <param name="roleCodes">
    /// 已加载的角色编码。
    /// </param>
    /// <returns>
    /// 包含授权与权限目录的快照。
    /// </returns>
    TaktRbacSnapshot ReadPermissions(IReadOnlyList<string> roleCodes);
}
