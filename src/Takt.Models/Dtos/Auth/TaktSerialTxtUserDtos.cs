// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtUserDtos.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：用户信息 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 用户信息。
/// </summary>
/// <remarks>
/// 对应实体 TaktSerialTxtUser，表 Takt_Wpf_SerialTxt_User。
/// UserCode 唯一。
/// 种子用户：admin、100313、100315、guest。
/// UserType 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。
/// 角色编码仍只保存在角色用户表，本表不保存 RoleCode。
/// PasswordHash 为占位字段，当前登录不校验密码。
/// Avatar 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
/// IsBuiltin / IsEnabled：1=是，0=否。
/// IsDeleted：0=未删除，1=已删除。
/// 密码哈希不进入列表、查询、导出传输对象。
/// </remarks>
public sealed class TaktSerialTxtUserDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// </remarks>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 用于接收通知，例如扫描错误时的解锁密码。非空。
    /// </remarks>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// </remarks>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为超级用户、来宾用户或终端用户。
    /// </remarks>
    public string UserTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 CreatedBy。nvarchar(200)，不可空。
    /// </remarks>
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 UpdatedBy。nvarchar(200)，可空。
    /// </remarks>
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 DeletedBy。软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    public string? DeletedIpAddr { get; set; }

}

/// <summary>
/// 用户信息查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// 密码哈希不作为查询条件。
/// </remarks>
public sealed class TaktSerialTxtUserQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// </remarks>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// </remarks>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为超级用户、来宾用户或终端用户。
    /// </remarks>
    public string UserTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int? SortOrder { get; set; }

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int? IsBuiltin { get; set; }

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    public int? IsEnabled { get; set; }

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? CreatedAtStart { get; set; }

    /// <summary>
    /// 创建时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? CreatedAtEnd { get; set; }

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? UpdatedAtStart { get; set; }

    /// <summary>
    /// 更新时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? UpdatedAtEnd { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int? IsDeleted { get; set; }

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除时间期间开始。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制开始时间。
    /// </remarks>
    public DateTime? DeletedAtStart { get; set; }

    /// <summary>
    /// 删除时间期间结束。
    /// </summary>
    /// <remarks>
    /// 空值表示不限制结束时间。
    /// </remarks>
    public DateTime? DeletedAtEnd { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 空值表示不过滤。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 用户信息新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// 密码哈希只用于写入，不进入列表与导出。
/// </remarks>
public class TaktSerialTxtUserCreateDto
{
    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// </remarks>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 用于接收通知，例如扫描错误时的解锁密码。非空。
    /// </remarks>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// </remarks>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 密码哈希。
    /// </summary>
    /// <remarks>
    /// 占位字段，当前登录不使用，不校验。
    /// </remarks>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 用户信息更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSerialTxtUserUpdateDto : TaktSerialTxtUserCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 用户信息导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSerialTxtUserImportDto
{
    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// </remarks>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 用于接收通知，例如扫描错误时的解锁密码。非空。
    /// </remarks>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// </remarks>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 密码哈希。
    /// </summary>
    /// <remarks>
    /// 占位字段，当前登录不使用，不校验。
    /// </remarks>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}

/// <summary>
/// 用户信息导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// 密码哈希不进入导出。
/// </remarks>
public sealed class TaktSerialTxtUserExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 用户编码。
    /// </summary>
    /// <remarks>
    /// 登录使用该字段，不是 Windows 系统用户。权限按角色用户与角色菜单计算。
    /// </remarks>
    public string UserCode { get; set; } = string.Empty;

    /// <summary>
    /// 用户名称。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// 昵称。
    /// </summary>
    public string NickName { get; set; } = string.Empty;

    /// <summary>
    /// 邮件地址。
    /// </summary>
    /// <remarks>
    /// 用于接收通知，例如扫描错误时的解锁密码。非空。
    /// </remarks>
    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：super=超级用户，guest=来宾用户，enduser=终端用户。界面显示字典名称。
    /// </remarks>
    public string UserType { get; set; } = string.Empty;

    /// <summary>
    /// 用户类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为超级用户、来宾用户或终端用户。
    /// </remarks>
    public string UserTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 头像。
    /// </summary>
    /// <remarks>
    /// 保存头像相对路径。空字符串表示默认图标。支持本地 svg、gif、png、jpg。
    /// </remarks>
    public string Avatar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 是否启用。
    /// </summary>
    /// <remarks>
    /// 1=是否启用，0=停用。
    /// </remarks>
    public int IsEnabled { get; set; } = 1;

    /// <summary>
    /// 创建人。
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    public DateTime? DeletedAt { get; set; }

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。最长 500 个字符，可空。
    /// </remarks>
    public string? Remark { get; set; }
}
