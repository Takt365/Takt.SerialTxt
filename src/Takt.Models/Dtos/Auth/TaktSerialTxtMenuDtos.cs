// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Dtos.Auth
// 文件名称：TaktSerialTxtMenuDtos.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：菜单信息 Dto / QueryDto / CreateDto / UpdateDto / ImportDto / ExportDto。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Models.Dtos.Auth;

/// <summary>
/// 菜单信息。
/// </summary>
/// <remarks>
/// 对应实体 TaktSerialTxtMenu，表 Takt_Wpf_SerialTxt_Menu。
/// MenuType 字典编码：dir=目录，menu=菜单，btn=按钮。Permission 为权限编码。
/// IsEnabled：1=是否启用，0=停用。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
public sealed class TaktSerialTxtMenuDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 大写字母、数字与下划线。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    public string MenuName { get; set; } = string.Empty;

    /// <summary>
    /// 多语言键。
    /// </summary>
    /// <remarks>
    /// 对应菜单种子 I18nKey。界面按此键从翻译表取当前语言名称。
    /// </remarks>
    public string? I18nKey { get; set; }

    /// <summary>
    /// 菜单名称原文。
    /// </summary>
    /// <remarks>
    /// 不落库。表格显示库中 MenuName 原文，不随界面语言改写。
    /// </remarks>
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 菜单类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为目录、菜单或按钮。
    /// </remarks>
    public string MenuTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 目录与菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1；子菜单与按钮指向所属父菜单 Id。
    /// </remarks>
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 图标。
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// 菜单层级。
    /// </summary>
    /// <remarks>
    /// 顶级菜单为 1，由父菜单推算。
    /// </remarks>
    public int MenuLevel { get; set; } = 1;

    /// <summary>
    /// 菜单路径。
    /// </summary>
    /// <remarks>
    /// 由父菜单编码与本菜单编码拼接。
    /// </remarks>
    public string? MenuPath { get; set; }

    /// <summary>
    /// 是否叶子。
    /// </summary>
    /// <remarks>
    /// 1=叶子，0=非叶子。按钮为叶子。
    /// </remarks>
    public int IsLeaf { get; set; } = 0;

    /// <summary>
    /// 路由路径。
    /// </summary>
    public string? RoutePath { get; set; }

    /// <summary>
    /// 是否可见。
    /// </summary>
    /// <remarks>
    /// 1=可见，0=隐藏。
    /// </remarks>
    public int IsVisible { get; set; } = 1;

    /// <summary>
    /// 是否内置。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    public int IsBuiltin { get; set; } = 1;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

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
/// 菜单信息查询。
/// </summary>
/// <remarks>
/// 普通查询只使用 Keyword。
/// 高级查询使用除主键外的实体字段。空值表示该字段不过滤。
/// 日期条件使用 Start、End 后缀表示期间。
/// </remarks>
public sealed class TaktSerialTxtMenuQueryDto : TaktPagedQuery
{
    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 大写字母、数字与下划线。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    public string MenuName { get; set; } = string.Empty;


    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 菜单类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为目录、菜单或按钮。
    /// </remarks>
    public string MenuTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 目录与菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 空值不过滤。顶级菜单统一为 1。
    /// </remarks>
    public long? ParentId { get; set; }

    /// <summary>
    /// 排序号。
    /// </summary>
    public int? SortOrder { get; set; }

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
/// 菜单信息新增。
/// </summary>
/// <remarks>
/// 不包含主键。
/// </remarks>
public class TaktSerialTxtMenuCreateDto
{
    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 大写字母、数字与下划线。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    public string MenuName { get; set; } = string.Empty;


    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 目录与菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;
    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1；子菜单与按钮指向所属父菜单 Id。
    /// </remarks>
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 多语言键。
    /// </summary>
    /// <remarks>
    /// 传入 null 时保留原值。
    /// </remarks>
    public string? I18nKey { get; set; }

    /// <summary>
    /// 图标。
    /// </summary>
    /// <remarks>
    /// 传入 null 时保留原值。
    /// </remarks>
    public string? Icon { get; set; }

    /// <summary>
    /// 路由路径。
    /// </summary>
    /// <remarks>
    /// 传入 null 时保留原值。
    /// </remarks>
    public string? RoutePath { get; set; }

    /// <summary>
    /// 是否可见。
    /// </summary>
    /// <remarks>
    /// 1=可见，0=隐藏。传入 null 时保留原值。
    /// </remarks>
    public int? IsVisible { get; set; }

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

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
/// 菜单信息更新。
/// </summary>
/// <remarks>
/// 继承新增字段，并按 Id 更新。
/// </remarks>
public sealed class TaktSerialTxtMenuUpdateDto : TaktSerialTxtMenuCreateDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;
}

/// <summary>
/// 菜单信息导入。
/// </summary>
/// <remarks>
/// 导入字段与新增字段一致，不包含主键。
/// </remarks>
public sealed class TaktSerialTxtMenuImportDto
{
    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 大写字母、数字与下划线。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    public string MenuName { get; set; } = string.Empty;


    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 目录与菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;
    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1；子菜单与按钮指向所属父菜单 Id。
    /// </remarks>
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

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
/// 菜单信息导出。
/// </summary>
/// <remarks>
/// 导出列表字段。
/// </remarks>
public sealed class TaktSerialTxtMenuExportDto
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    public long Id { get; set; } = 0;

    /// <summary>
    /// 菜单编码。
    /// </summary>
    /// <remarks>
    /// 大写字母、数字与下划线。
    /// </remarks>
    public string MenuCode { get; set; } = string.Empty;

    /// <summary>
    /// 菜单名称。
    /// </summary>
    public string MenuName { get; set; } = string.Empty;


    /// <summary>
    /// 菜单类型。
    /// </summary>
    /// <remarks>
    /// 字典编码：dir=目录，menu=菜单，btn=按钮。界面显示字典名称。
    /// </remarks>
    public string MenuType { get; set; } = string.Empty;

    /// <summary>
    /// 菜单类型字典名称。
    /// </summary>
    /// <remarks>
    /// 不落库。取值为目录、菜单或按钮。
    /// </remarks>
    public string MenuTypeName { get; set; } = string.Empty;

    /// <summary>
    /// 权限编码。
    /// </summary>
    /// <remarks>
    /// 目录与菜单为 domain:biz:list，按钮为 domain:biz:action。全部小写，最少三段。
    /// </remarks>
    public string Permission { get; set; } = string.Empty;

    /// <summary>
    /// 父菜单 Id。
    /// </summary>
    /// <remarks>
    /// 顶级菜单统一为 1；子菜单与按钮指向所属父菜单 Id。
    /// </remarks>
    public long ParentId { get; set; } = 1;

    /// <summary>
    /// 排序号。
    /// </summary>
    public int SortOrder { get; set; } = 0;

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
