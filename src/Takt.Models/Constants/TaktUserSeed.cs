// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktUserSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：用户表初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 用户表初始化种子。
/// </summary>
/// <remarks>
/// admin 的 UserType 为 super，并关联超级角色用户。
/// 100313、100315 的 UserType 为 enduser，并关联终端角色用户。
/// guest 的 UserType 为 guest，并关联来宾角色用户。
/// 角色编码只写入角色用户表，不写入用户表。
/// PasswordHash、Avatar 写入空字符串占位，当前登录不校验密码。
/// </remarks>
public static class TaktUserSeed
{
    /// <summary>
    /// 生成默认用户种子。
    /// </summary>
    /// <returns>
    /// 用户实体行。
    /// </returns>
    public static IReadOnlyList<TaktSerialTxtUser> Rows() =>
    [
        new()
        {
            UserCode = TaktPermCodes.UserAdmin,
            UserName = "超级用户",
            NickName = "超级管理员",
            Email = string.Empty,
            UserType = TaktUserRoles.Super,
            PasswordHash = string.Empty,
            Avatar = string.Empty,
            IsBuiltin = 1,
            IsEnabled = 1,
            SortOrder = 1
        },
        new()
        {
            UserCode = TaktPermCodes.UserEndUser100313,
            UserName = "张三",
            NickName = "小张",
            Email = string.Empty,
            UserType = TaktUserRoles.EndUser,
            PasswordHash = string.Empty,
            Avatar = string.Empty,
            IsBuiltin = 1,
            IsEnabled = 1,
            SortOrder = 2
        },
        new()
        {
            UserCode = TaktPermCodes.UserEndUser100315,
            UserName = "100315",
            NickName = "100315",
            Email = string.Empty,
            UserType = TaktUserRoles.EndUser,
            PasswordHash = string.Empty,
            Avatar = string.Empty,
            IsBuiltin = 1,
            IsEnabled = 1,
            SortOrder = 3
        },
        new()
        {
            UserCode = TaktPermCodes.UserGuest,
            UserName = TaktUserRoles.GuestName,
            NickName = TaktUserRoles.GuestName,
            Email = string.Empty,
            UserType = TaktUserRoles.Guest,
            PasswordHash = string.Empty,
            Avatar = string.Empty,
            IsBuiltin = 1,
            IsEnabled = 1,
            SortOrder = 4
        }
    ];

    /// <summary>
    /// 生成默认角色用户种子。
    /// </summary>
    /// <returns>
    /// 角色用户实体行。
    /// </returns>
    public static IReadOnlyList<TaktSerialTxtUserRole> UserRoles() =>
    [
        new() { UserCode = TaktPermCodes.UserAdmin, RoleCode = TaktUserRoles.Super },
        new() { UserCode = TaktPermCodes.UserEndUser100313, RoleCode = TaktUserRoles.EndUser },
        new() { UserCode = TaktPermCodes.UserEndUser100315, RoleCode = TaktUserRoles.EndUser },
        new() { UserCode = TaktPermCodes.UserGuest, RoleCode = TaktUserRoles.Guest }
    ];
}
