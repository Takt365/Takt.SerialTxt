// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtRoleMenu.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：角色菜单表 Takt_Wpf_SerialTxt_RoleMenu。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Models.Entities;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 角色菜单表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_RoleMenu。
/// RoleCode 与 MenuCode 联合唯一。
/// 授权通过角色用户与角色菜单完成。菜单行内的 Permission 为鉴权编码。
/// 授予目录或菜单时，派生其下按钮权限。
/// IsGranted：1=允许，0=拒绝。拒绝优先于允许。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_RoleMenu", "角色菜单表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_RoleMenu_Role_Menu", nameof(RoleCode), OrderByType.Asc, nameof(MenuCode), OrderByType.Asc, true)]
public class TaktSerialTxtRoleMenu : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 角色编码。
    /// </summary>
    [SugarColumn(ColumnName = "RoleCode", ColumnDescription = "角色编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    /// <remarks>
    /// 由角色表填充，不落库。
    /// </remarks>
    [SugarColumn(IsIgnore = true)]
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    [SugarColumn(ColumnName = "MenuCode", ColumnDescription = "菜单编码", Length = 80, ColumnDataType = "varchar", IsNullable = false)]
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    [SugarColumn(IsIgnore = true)]
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    [SugarColumn(ColumnName = "IsGranted", ColumnDescription = "是否授予", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsGranted { get; set; } = 1;
}
