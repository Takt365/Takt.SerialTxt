// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities
// 文件名称：TaktEntityBase.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：通用实体基类。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 通用实体基类。
/// </summary>
/// <remarks>
/// 需要初始化的实体继承本基类。不初始化的既有外部库表实体不继承本基类。
/// Id：主键，bigint，自增。
/// ExtField：扩展字段，nvarchar(max)。Remark：备注，nvarchar(500)。
/// 权限与应用表使用 <see cref="TaktAuditEntityBase"/>。
/// 审计字段顺序：CreatedBy、CreatedIpAddr、CreatedAt，UpdatedBy、UpdatedIpAddr、UpdatedAt，DeletedBy、DeletedIpAddr、DeletedAt。
/// </remarks>
public abstract class TaktEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    /// <remarks>
    /// bigint，自增主键。
    /// </remarks>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public virtual long Id { get; set; } = 0;

    /// <summary>
    /// 扩展字段。
    /// </summary>
    /// <remarks>
    /// 扩展字段（JSON 履历等；nvarchar(max)；勿用 ntext——RTRIM/LTRIM/ISJSON 不支持，定时同步脚本会失败）。
    /// 可空。
    /// </remarks>
    [SugarColumn(ColumnName = "ExtField", ColumnDescription = "扩展字段", ColumnDataType = "nvarchar(max)", Length = -1, IsNullable = true)]
    public string? ExtField { get; set; }

    /// <summary>
    /// 备注。
    /// </summary>
    /// <remarks>
    /// 备注说明。nvarchar(500)，可空。
    /// </remarks>
    [SugarColumn(ColumnName = "Remark", ColumnDescription = "备注", Length = 500, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Remark { get; set; }

    /// <summary>
    /// 写入扩展字段和备注。
    /// </summary>
    /// <remarks>
    /// 传入 null 时保留原值。传入空字符串时清空。
    /// </remarks>
    /// <param name="extField">
    /// 扩展字段。
    /// </param>
    /// <param name="remark">
    /// 备注。
    /// </param>
    public void ApplyBaseFields(string? extField, string? remark)
    {
        if (extField is not null)
            ExtField = extField;
        if (remark is not null)
            Remark = remark;
    }
}

/// <summary>
/// 带审计留痕的实体基类。
/// </summary>
/// <remarks>
/// CreatedBy、CreatedIpAddr、UpdatedBy、UpdatedIpAddr、DeletedBy、DeletedIpAddr 由仓储自动写入。
/// IsDeleted：0=未删除，1=已删除。
/// 字段顺序：CreatedBy 后接 CreatedIpAddr，UpdatedBy 后接 UpdatedIpAddr，DeletedBy 后接 DeletedIpAddr。
/// </remarks>
public abstract class TaktAuditEntityBase : TaktEntityBase
{
    /// <summary>
    /// 创建人。
    /// </summary>
    /// <remarks>
    /// 写入操作用户。nvarchar(200)，不可空。
    /// </remarks>
    [SugarColumn(ColumnName = "CreatedBy", ColumnDescription = "创建人", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// 创建 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 CreatedBy。nvarchar(200)，不可空。
    /// </remarks>
    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    /// <summary>
    /// 创建时间。
    /// </summary>
    /// <remarks>
    /// datetime，不可空。
    /// </remarks>
    [SugarColumn(ColumnName = "CreatedAt", ColumnDescription = "创建时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>
    /// 更新人。
    /// </summary>
    /// <remarks>
    /// 更新时写入操作用户。nvarchar(200)，可空。
    /// </remarks>
    [SugarColumn(ColumnName = "UpdatedBy", ColumnDescription = "更新人", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// 更新 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 UpdatedBy。nvarchar(200)，可空。
    /// </remarks>
    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    /// <summary>
    /// 更新时间。
    /// </summary>
    /// <remarks>
    /// datetime，可空。
    /// </remarks>
    [SugarColumn(ColumnName = "UpdatedAt", ColumnDescription = "更新时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// 是否删除。
    /// </summary>
    /// <remarks>
    /// 0=未删除，1=已删除。
    /// </remarks>
    [SugarColumn(ColumnName = "IsDeleted", ColumnDescription = "是否删除", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsDeleted { get; set; } = 0;

    /// <summary>
    /// 删除人。
    /// </summary>
    /// <remarks>
    /// 软删除时写入操作用户；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedBy", ColumnDescription = "删除人", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedBy { get; set; }

    /// <summary>
    /// 删除 IP 地址。
    /// </summary>
    /// <remarks>
    /// 紧跟 DeletedBy。软删除时写入操作 IP；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

    /// <summary>
    /// 删除时间。
    /// </summary>
    /// <remarks>
    /// 软删除时写入删除时刻；未删除时为空。
    /// </remarks>
    [SugarColumn(ColumnName = "DeletedAt", ColumnDescription = "删除时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? DeletedAt { get; set; }
}
