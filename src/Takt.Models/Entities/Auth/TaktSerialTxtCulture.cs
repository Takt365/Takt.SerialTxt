// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Entities.Auth
// 文件名称：TaktSerialTxtCulture.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：语言信息表 Takt_Wpf_SerialTxt_Culture。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Entities.Auth;

/// <summary>
/// 语言信息表。
/// </summary>
/// <remarks>
/// 表名：Takt_Wpf_SerialTxt_Culture。
/// CultureCode 唯一。
/// IsDefault / IsBuiltin / IsEnabled：1=是，0=否。
/// IsDeleted：0=未删除，1=已删除。
/// 种子语言按 CultureCode 字母序：en-US、ja-JP、zh-CN、zh-HK。
/// </remarks>
[SugarTable("Takt_Wpf_SerialTxt_Culture", "语言信息表")]
[SugarIndex("IX_Takt_Wpf_SerialTxt_Culture_Code", nameof(CultureCode), OrderByType.Asc, true)]
public class TaktSerialTxtCulture : TaktAuditEntityBase
{
    /// <summary>
    /// 语言代码。
    /// </summary>
    /// <remarks>
    /// 如 en-US、ja-JP、zh-CN、zh-HK。
    /// </remarks>
    [SugarColumn(ColumnName = "CultureCode", ColumnDescription = "语言代码", Length = 20, ColumnDataType = "varchar", IsNullable = false)]
    public string CultureCode { get; set; } = string.Empty;

    /// <summary>
    /// 语言名称。
    /// </summary>
    [SugarColumn(ColumnName = "CultureName", ColumnDescription = "语言名称", Length = 50, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CultureName { get; set; } = string.Empty;

    /// <summary>
    /// 本地名称。
    /// </summary>
    [SugarColumn(ColumnName = "NativeName", ColumnDescription = "本地名称", Length = 50, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? NativeName { get; set; }

    /// <summary>
    /// 语言图标。
    /// </summary>
    [SugarColumn(ColumnName = "CultureIcon", ColumnDescription = "语言图标", Length = 20, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? CultureIcon { get; set; }

    /// <summary>
    /// 日期格式。
    /// </summary>
    /// <remarks>
    /// 对应 DateTimeFormat.ShortDatePattern，如 yyyy/M/d、M/d/yyyy。
    /// </remarks>
    [SugarColumn(ColumnName = "DateFormat", ColumnDescription = "日期格式", Length = 50, ColumnDataType = "nvarchar", IsNullable = false, DefaultValue = "")]
    public string DateFormat { get; set; } = string.Empty;

    /// <summary>
    /// 货币。
    /// </summary>
    /// <remarks>
    /// ISO 4217 三字母代码，如 USD、JPY、CNY、HKD。
    /// </remarks>
    [SugarColumn(ColumnName = "CurrencyCode", ColumnDescription = "货币", Length = 10, ColumnDataType = "varchar", IsNullable = false, DefaultValue = "")]
    public string CurrencyCode { get; set; } = string.Empty;

    /// <summary>
    /// 历法。
    /// </summary>
    /// <remarks>
    /// 历法类型名，如 GregorianCalendar、JapaneseCalendar。
    /// </remarks>
    [SugarColumn(ColumnName = "Calendar", ColumnDescription = "历法", Length = 50, ColumnDataType = "nvarchar", IsNullable = false, DefaultValue = "")]
    public string Calendar { get; set; } = string.Empty;

    /// <summary>
    /// 排序号。
    /// </summary>
    [SugarColumn(ColumnName = "SortOrder", ColumnDescription = "排序号", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int SortOrder { get; set; } = 0;

    /// <summary>
    /// 是否默认。
    /// </summary>
    /// <remarks>
    /// 1=是，0=否。
    /// </remarks>
    [SugarColumn(ColumnName = "IsDefault", ColumnDescription = "是否默认", ColumnDataType = "int", IsNullable = false, DefaultValue = "0")]
    public int IsDefault { get; set; } = 0;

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

}

