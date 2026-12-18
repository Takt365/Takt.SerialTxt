using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// 操作日志。表名 Takt_SerialTxt_OperLog。InitDb 开启时与 Takt_SerialTxt、Takt_SerialTxt_FileLog 一起 CodeFirst。
/// </summary>
[SugarTable("Takt_SerialTxt_OperLog", "操作日志")]
public class TaktOperLog
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true, ColumnDataType = "bigint")]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "OperType", ColumnDescription = "操作类型", Length = 40, ColumnDataType = "varchar", IsNullable = false)]
    public string OperType { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "OperMethod", ColumnDescription = "操作方法", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OperMethod { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "RequestParam", ColumnDescription = "请求参数", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string RequestParam { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "JsonResult", ColumnDescription = "返回结果", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string JsonResult { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "ErrorMsg", ColumnDescription = "错误消息", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string ErrorMsg { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false)]
    public int OperStatus { get; set; }

    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false)]
    public int ElapsedMs { get; set; }

    [SugarColumn(ColumnName = "MachineName", ColumnDescription = "机器名", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string MachineName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "SystemInfo", ColumnDescription = "系统", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string SystemInfo { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "OsUiLanguage", ColumnDescription = "语言", Length = 20, ColumnDataType = "nvarchar", IsNullable = false)]
    public string OsUiLanguage { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "CpuId", ColumnDescription = "CPUID", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CpuId { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "CreatedBy", ColumnDescription = "创建人", Length = 100, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedBy { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "CreatedIpAddr", ColumnDescription = "创建IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = false)]
    public string CreatedIpAddr { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "CreatedAt", ColumnDescription = "创建时间", ColumnDataType = "datetime", IsNullable = false)]
    public DateTime CreatedAt { get; set; } = DateTime.Now;

    [SugarColumn(ColumnName = "UpdatedBy", ColumnDescription = "更新人", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedBy { get; set; }

    [SugarColumn(ColumnName = "UpdatedIpAddr", ColumnDescription = "更新IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? UpdatedIpAddr { get; set; }

    [SugarColumn(ColumnName = "UpdatedAt", ColumnDescription = "更新时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? UpdatedAt { get; set; }

    /// <summary>0=未删除，1=已删除。</summary>
    [SugarColumn(ColumnName = "IsDeleted", ColumnDescription = "是否删除", ColumnDataType = "int", IsNullable = false)]
    public int IsDeleted { get; set; }

    [SugarColumn(ColumnName = "DeletedBy", ColumnDescription = "删除人", Length = 100, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedBy { get; set; }

    [SugarColumn(ColumnName = "DeletedIpAddr", ColumnDescription = "删除IP", Length = 200, ColumnDataType = "nvarchar", IsNullable = true)]
    public string? DeletedIpAddr { get; set; }

    [SugarColumn(ColumnName = "DeletedAt", ColumnDescription = "删除时间", ColumnDataType = "datetime", IsNullable = true)]
    public DateTime? DeletedAt { get; set; }
}
