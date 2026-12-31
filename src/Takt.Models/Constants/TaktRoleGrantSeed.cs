// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktRoleGrantSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：角色默认菜单授予初始化种子数据。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 角色默认菜单授予初始化种子。
/// </summary>
/// <remarks>
/// 每个目录、菜单与按钮都单独写入一条授予。
/// super 授予全部菜单编码。
/// enduser 授予身份认证目录及其全部下级、日志删除按钮以外的菜单编码。
/// guest 授予系统帮助目录及其全部下级的菜单编码。
/// </remarks>
public static class TaktRoleGrantSeed
{
    /// <summary>
    /// 超级用户默认授予。
    /// </summary>
    /// <returns>
    /// 超级用户菜单编码。
    /// </returns>
    public static IReadOnlyList<string> SuperCodes() =>
        TaktMenuSeed.Catalog
            .Select(x => x.MenuCode)
            .ToArray();

    /// <summary>
    /// 来宾用户默认授予。
    /// </summary>
    /// <returns>
    /// 来宾用户菜单编码。
    /// </returns>
    public static IReadOnlyList<string> GuestCodes() =>
        TaktMenuSeed.Catalog
            .Where(x => IsUnder(x.MenuCode, TaktPermCodes.MenuCodeHelp))
            .Select(x => x.MenuCode)
            .ToArray();

    /// <summary>
    /// 终端用户默认授予。
    /// </summary>
    /// <returns>
    /// 终端用户菜单编码。
    /// </returns>
    public static IReadOnlyList<string> EndUserCodes() =>
        TaktMenuSeed.Catalog
            .Where(x => !IsUnder(x.MenuCode, TaktPermCodes.MenuCodeIdentity) && !IsLogDelete(x.Permission))
            .Select(x => x.MenuCode)
            .ToArray();

    /// <summary>
    /// 判断菜单是否为指定顶级菜单或其下级。
    /// </summary>
    /// <param name="menuCode">
    /// 菜单编码。
    /// </param>
    /// <param name="rootCode">
    /// 顶级菜单编码。
    /// </param>
    /// <returns>
    /// 属于该顶级菜单时为 true。
    /// </returns>
    private static bool IsUnder(string menuCode, string rootCode)
    {
        var item = TaktMenuSeed.Catalog.First(x => string.Equals(x.MenuCode, menuCode, StringComparison.OrdinalIgnoreCase));
        while (item.MenuLevel > 1)
        {
            var path = item.MenuPath!;
            var parentCode = path[..path.LastIndexOf('/')];
            item = TaktMenuSeed.Catalog.First(x => string.Equals(x.MenuCode, parentCode, StringComparison.OrdinalIgnoreCase));
        }

        return string.Equals(item.MenuCode, rootCode, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// 判断是否为日志删除权限。
    /// </summary>
    /// <param name="permission">
    /// 权限编码。
    /// </param>
    /// <returns>
    /// 日志删除权限为 true。
    /// </returns>
    /// <remarks>
    /// 日志删除默认只授予 super。
    /// </remarks>
    private static bool IsLogDelete(string? permission)
        => permission is TaktPermCodes.ActionLogLoginDelete
            or TaktPermCodes.ActionLogRunDelete
            or TaktPermCodes.ActionLogOperDelete
            or TaktPermCodes.ActionLogFileDelete;
}
