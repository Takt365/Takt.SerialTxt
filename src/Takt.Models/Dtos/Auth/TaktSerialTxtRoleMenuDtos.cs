// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtRoleMenuDtos.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：角色菜单 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 角色菜单。
/// </summary>
/// <remarks>
/// 对应实体 TaktSerialTxtRoleMenu，表 Takt_Wpf_SerialTxt_RoleMenu。
/// RoleCode 与 MenuCode 联合唯一。
/// IsGranted：1=允许，0=拒绝。拒绝优先于允许。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    /// <remarks>
    /// 由角色表填充，不落库。
    /// </remarks>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 对应菜单表 MenuCode。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    public int IsGranted { get; set; } = 1;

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
/// 角色菜单查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    /// <remarks>
    /// 由角色表填充，不落库。
    /// </remarks>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 对应菜单表 MenuCode。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    public int? IsGranted { get; set; }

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
/// 角色菜单新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktSerialTxtRoleMenuCreateDto
{
    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 对应菜单表 MenuCode。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    public int IsGranted { get; set; } = 1;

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
/// 角色菜单更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuUpdateDto : TaktSerialTxtRoleMenuCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 角色菜单导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuImportDto
{
    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 对应菜单表 MenuCode。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    public int IsGranted { get; set; } = 1;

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
/// 角色菜单导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktSerialTxtRoleMenuExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 角色编码。
    /// </summary>
    public string RoleCode { get; set; } = string.Empty;

    /// <summary>
    /// 角色名称。
    /// </summary>
    /// <remarks>
    /// 由角色表填充，不落库。
    /// </remarks>
    public string RoleName { get; set; } = string.Empty;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 对应菜单表 MenuCode。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 由菜单表填充，不落库。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 是否授予。
    /// </summary>
    /// <remarks>
    /// 1=允许，0=拒绝。拒绝优先于允许。
    /// </remarks>
    public int IsGranted { get; set; } = 1;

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
