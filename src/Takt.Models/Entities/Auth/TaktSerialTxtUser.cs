// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtUser.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：系统用户表 Takt_Wpf_SerialTxt_User。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;
using Takt.Models.Constants;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 系统用户表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_User。
/// UserCode 唯一，nvarchar(20)，非空。
/// UserName nvarchar(100)，非空。
/// NickName nvarchar(40)，非空。
/// Email nvarchar(200)，非空。
/// UserType nvarchar(20)，非空。字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。
/// 种子用户：admin、100313、100315、guest。
/// 角色编码保存在角色用户表。
/// PasswordHash 为占位字段，当前登录不校验密码。
/// Avatar 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
/// IsBuiltin / IsEnabled：1=是，0=否。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_User", "系统用户表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_User_Name", nameof(UserCode), OrderByType.Asc, true)]
public class TaktSerialTxtUser : TaktAuditEntityBase
{
    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// nvarchar(20)，非空。
    /// </remarks>
    [SugarColumn(ColumnName = "UserCode", ColumnDescription = "用户编码", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    /// <remarks>
    /// nvarchar(100)，非空。
    /// </remarks>
    [SugarColumn(ColumnName = "UserName", ColumnDescription = "用户名称", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    /// <remarks>
    /// nvarchar(40)，非空。
    /// </remarks>
    [SugarColumn(ColumnName = "NickName", ColumnDescription = "昵称", Length = 40, ColumnDataType = "nvarchar", IsNullable = false)]
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 用于接收通知，例如扫描错误时的解锁密码。
    /// nvarchar(200)，非空。
    /// </remarks>
    [SugarColumn(ColumnName = "Email", ColumnDescription = "邮件地址", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// nvarchar(20)，非空。
    /// </remarks>
    [SugarColumn(ColumnName = "UserType", ColumnDescription = "用户类型", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为超级用户、来宾用户或终端用户。
    /// </remarks>
    [SugarColumn(IsIgnore = true)]
    public string UserTypeName => TaktUserRoles.DisplayName(UserType);

    /// <summary>
    /// 密码哈希。
    /// </summary>
    /// <remarks>
    /// 占位字段，当前登录不使用，不校验。
    /// </remarks>
    [SugarColumn(ColumnName = "PasswordHash", ColumnDescription = "密码哈希", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    [SugarColumn(ColumnName = "Avatar", ColumnDescription = "头像", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Avatar { get; set; } = string.Empty;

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

