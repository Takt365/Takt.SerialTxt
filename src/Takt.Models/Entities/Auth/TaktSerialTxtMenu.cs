// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtMenu.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：系统菜单表 Takt_Wpf_SerialTxt_Menu。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Models.Constants;
using Takt.Models.Entities;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 系统菜单表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_Menu。
/// MenuType 字典编码：dir=目录，menu=菜单，btn=按钮。
/// Permission 为权限编码，鉴权按该字段匹配。
/// 按钮行由所属菜单派生，ParentId 指向父菜单 Id。
/// IsEnabled：1=启用，0=停用。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_Menu", "系统菜单表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_Menu_Code", nameof(MenuCode), OrderByType.Asc, true)]
public class TaktSerialTxtMenu : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 唯一。目录、菜单、按钮共用本字段。
    /// </remarks>
    [SugarColumn(ColumnName = "MenuCode", ColumnDescription = "菜单编码", Length = 80, ColumnDataType = "varchar", IsNullable = false)]
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    [SugarColumn(ColumnName = "MenuName", ColumnDescription = "菜单名称", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MenuName { get; set; } = string.Empty;

    /// <summary>
    /// 多语言键。
    /// </summary>
    [SugarColumn(ColumnName = "I18nKey", ColumnDescription = "多语言键", Length = 120, ColumnDataType = "varchar", IsNullable = true)]
    public string? I18nKey { get; set; }

    /// <summary>
    /// 图标。
    /// </summary>
    [SugarColumn(ColumnName = "Icon", ColumnDescription = "图标", Length = 40, ColumnDataType = "varchar", IsNullable = true)]
    public string? Icon { get; set; }

    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1。子菜单与按钮指向所属父菜单 Id。
    /// </remarks>
    [SugarColumn(ColumnName = "ParentId", ColumnDescription = "父菜单 Id", ColumnDataType = "bigint", IsNullable = false, DefaultValue = "1")]
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 菜单层级。
    /// </summary>
    /// <remarks>
    /// 顶级菜单为 1。
    /// </remarks>
    [SugarColumn(ColumnName = "MenuLevel", ColumnDescription = "菜单层级", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int MenuLevel { get; set; } = 1;

    /// <summary>
    /// 菜单路径。
    /// </summary>
    [SugarColumn(ColumnName = "MenuPath", ColumnDescription = "菜单路径", Length = 200, ColumnDataType = "varchar", IsNullable = true)]
    public string? MenuPath { get; set; }

    /// <summary>
    /// 是否叶子。
    /// </summary>
    /// <remarks>
    /// 1=叶子，0=非叶子。按钮为叶子。
    /// </remarks>
    [SugarColumn(ColumnName = "IsLeaf", ColumnDescription = "是否叶子", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsLeaf { get; set; } = 0;

    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    [SugarColumn(ColumnName = "MenuType", ColumnDescription = "菜单类型", Length = 20, ColumnDataType = "varchar", IsNullable = false)]
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 菜单类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为目录、菜单或按钮。
    /// </remarks>
    [SugarColumn(IsIgnore = true)]
    public string MenuTypeName => TaktMenuTypes.DisplayName(MenuType);

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    [SugarColumn(ColumnName = "Permission", ColumnDescription = "权限编码", Length = 80, ColumnDataType = "varchar", IsNullable = false)]
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 路由路径。
    /// </summary>
    [SugarColumn(ColumnName = "RoutePath", ColumnDescription = "路由路径", Length = 80, ColumnDataType = "varchar", IsNullable = true)]
    public string? RoutePath { get; set; }

    /// <summary>
    /// 是否可见。
    /// </summary>
    /// <remarks>
    /// 1=可见，0=隐藏。
    /// </remarks>
    [SugarColumn(ColumnName = "IsVisible", ColumnDescription = "是否可见", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsVisible { get; set; } = 1;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    [SugarColumn(ColumnName = "IsBuiltin", ColumnDescription = "是否内置", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 排序号。
    /// </summary>
    [SugarColumn(ColumnName = "SortOrder", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=启用，0=停用。
    /// </remarks>
    [SugarColumn(ColumnName = "IsEnabled", ColumnDescription = "是否启用", ColumnDataType = "int", IsNullable = false, DefaultValue = "1")]
    public int IsEnabled { get; set; } = 1;
}
