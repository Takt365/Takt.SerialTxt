// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtTranslation.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译信息表 Takt_Wpf_SerialTxt_Translation。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 翻译信息表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_Translation。
/// 同一 LanguageCode + TransKey 唯一。
/// Module 空值写入时使用 Frontend。
/// IsDeleted：0=未删除，1=已删除。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_Translation", "翻译信息表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_Translation_Key", nameof(LanguageCode), OrderByType.Asc, nameof(TransKey), OrderByType.Asc, true)]
public class TaktSerialTxtTranslation : TaktAuditEntityBase
{
    /// <summary>
    /// 主键 Id。
    /// </summary>
    [SugarColumn(ColumnName = "Id", ColumnDescription = "主键 Id", ColumnDataType = "bigint", IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; } = 0;

    /// <summary>
    /// 语言代码。
    /// </summary>
    [SugarColumn(ColumnName = "LanguageCode", ColumnDescription = "语言代码", Length = 20, ColumnDataType = "varchar", IsNullable = false)]
    public string LanguageCode { get; set; } = string.Empty;

    /// <summary>
    /// 翻译键。
    /// </summary>
    [SugarColumn(ColumnName = "TransKey", ColumnDescription = "翻译键", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TransKey { get; set; } = string.Empty;

    /// <summary>
    /// 翻译值。
    /// </summary>
    [SugarColumn(ColumnName = "TransValue", ColumnDescription = "翻译值", Length = 2000, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TransValue { get; set; } = string.Empty;

    /// <summary>
    /// 模块。
    /// </summary>
    /// <remarks>
    /// 空值写入时使用 Frontend。
    /// </remarks>
    [SugarColumn(ColumnName = "Module", ColumnDescription = "模块", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string Module { get; set; } = "Frontend";

    /// <summary>
    /// 说明。
    /// </summary>
    [SugarColumn(ColumnName = "Description", ColumnDescription = "说明", Length = 500, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? Description { get; set; }

    /// <summary>
    /// 排序号。
    /// </summary>
    [SugarColumn(ColumnName = "SortOrder", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

}

