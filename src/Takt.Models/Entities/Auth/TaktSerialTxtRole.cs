// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtRole.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：系统角色表 Takt_Wpf_SerialTxt_Role。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 系统角色表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_Role。
/// RoleCode 唯一。
/// 种子角色：super=超级用户，enduser=终端用户，guest=来宾用户。
/// IsBuiltin / IsEnabled：1=是，0=否。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_Role", "系统角色表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_Role_Code", nameof(RoleCode), OrderByType.Asc, true)]
public class TaktSerialTxtRole : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 角色编码。
    /// </summary>
    /// <remarks>
    /// 种子值：super、enduser、guest。
    /// </remarks>
    [SugarColumn(ColumnName = "RoleCode", ColumnDescription = "角色编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    [SugarColumn(ColumnName = "RoleName", ColumnDescription = "角色名称", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    [SugarColumn(ColumnName = "IsBuiltin", ColumnDescription = "是否内置", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    [SugarColumn(ColumnName = "IsEnabled", ColumnDescription = "是否启用", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 排序号。
    /// </summary>
    [SugarColumn(ColumnName = "SortOrder", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

}

