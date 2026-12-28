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
/// super 授予全部顶级菜单。
/// enduser 授予除身份认证及其按钮以外的菜单编码。
/// guest 授予 DIR_SERIALTXT_HELP。
/// 授予目录或菜单时，鉴权派生其下目录、菜单与按钮的权限标识。
/// </remarks>
public static class TaktRoleGrantSeed
{
    /// <summary>
    /// 超级用户默认授予。
    /// </summary>
    public static readonly string[] Super =
    [
        TaktPermCodes.MenuCodeHome,
        "DIR_SERIALTXT_SETTINGS",
        "MENU_SERIALTXT_SCHEDULE",
        "MENU_SERIALTXT_REPORT",
        TaktPermCodes.MenuCodeIdentity,
        TaktPermCodes.MenuCodeLocale,
        "DIR_SERIALTXT_LOG",
        TaktPermCodes.MenuCodeHelp
    ];

    /// <summary>
    /// 来宾用户默认授予。
    /// </summary>
    public static readonly string[] Guest = [TaktPermCodes.MenuCodeHelp];

    /// <summary>
    /// 终端用户默认授予。
    /// </summary>
    /// <returns>
    /// 终端用户菜单编码。
    /// </returns>
    public static IReadOnlyList<string> EndUserCodes() =>
        TaktMenuSeed.Catalog
            .Where(x =>
            {
                var path = x.MenuPath ?? x.MenuCode;
                return !string.Equals(x.MenuCode, TaktPermCodes.MenuCodeIdentity, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(path, TaktPermCodes.MenuCodeIdentity, StringComparison.OrdinalIgnoreCase)
                    && !path.StartsWith(TaktPermCodes.MenuCodeIdentity + "/", StringComparison.OrdinalIgnoreCase);
            })
            .Select(x => x.MenuCode)
            .ToArray();
}
