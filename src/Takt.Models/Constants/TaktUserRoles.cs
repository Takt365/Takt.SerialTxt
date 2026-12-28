// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktUserRoles.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：角色表初始化种子常量。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// 角色种子常量。
/// </summary>
/// <remarks>
/// 运行时角色以角色表为准。
/// RoleCode：super=超级用户，enduser=终端用户，guest=来宾用户。
/// 用户类型字典名称：超级用户、来宾用户、终端用户。
/// </remarks>
public static class TaktUserRoles
{
    /// <summary>
    /// 超级角色用户名。
    /// </summary>
    public const string Super = "super";

    /// <summary>
    /// 终端角色用户名。
    /// </summary>
    public const string EndUser = "enduser";

    /// <summary>
    /// 来宾角色用户名。
    /// </summary>
    public const string Guest = "guest";

    /// <summary>
    /// 超级用户显示名称。
    /// </summary>
    public const string SuperName = "超级用户";

    /// <summary>
    /// 终端用户显示名称。
    /// </summary>
    public const string EndUserName = "终端用户";

    /// <summary>
    /// 来宾用户显示名称。
    /// </summary>
    public const string GuestName = "来宾用户";

    /// <summary>
    /// 用户类型字典名称。
    /// </summary>
    /// <remarks>
    /// 顺序：超级用户、来宾用户、终端用户。
    /// </remarks>
    public static readonly string[] UserTypeNames = [SuperName, GuestName, EndUserName];

    /// <summary>
    /// 三种种子角色。
    /// </summary>
    public static readonly TaktSerialTxtRole[] All =
    [
        new() { RoleCode = Super, RoleName = SuperName, IsBuiltin = 1, IsEnabled = 1, SortOrder = 1 },
        new() { RoleCode = EndUser, RoleName = EndUserName, IsBuiltin = 1, IsEnabled = 1, SortOrder = 2 },
        new() { RoleCode = Guest, RoleName = GuestName, IsBuiltin = 1, IsEnabled = 1, SortOrder = 3 }
    ];

    /// <summary>
    /// 角色编码是否为三种种子角色之一。
    /// </summary>
    /// <param name="roleCode">
    /// 角色编码。
    /// </param>
    /// <returns>
    /// 是种子角色时为 true。
    /// </returns>
    public static bool IsKnown(string? roleCode)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(roleCode))
            return false;
        var code = roleCode.Trim();
        return string.Equals(code, Super, StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, EndUser, StringComparison.OrdinalIgnoreCase)
            || string.Equals(code, Guest, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 把用户类型编码或名称转成字典名称。
    /// </summary>
    /// <param name="userType">
    /// 用户类型编码或字典名称。
    /// </param>
    /// <returns>
    /// 超级用户、来宾用户或终端用户；无法识别时返回原值。
    /// </returns>
    /// <remarks>
    /// super=超级用户，guest=来宾用户，enduser=终端用户。
    /// </remarks>
    public static string DisplayName(string? userType)
    {
        var value = (userType ?? string.Empty).Trim();
        if (string.Equals(value, Super, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, SuperName, StringComparison.OrdinalIgnoreCase))
            return SuperName;
        if (string.Equals(value, Guest, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, GuestName, StringComparison.OrdinalIgnoreCase))
            return GuestName;
        if (string.Equals(value, EndUser, StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, EndUserName, StringComparison.OrdinalIgnoreCase))
            return EndUserName;
        return value;
    }
}
