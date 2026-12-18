using SqlSugar;

namespace Takt.Models.Entities;

/// <summary>
/// sndta.txt 处理日志。表名 Takt_SerialTxt_FileLog。
/// InitDb 开启时与 Takt_SerialTxt、Takt_SerialTxt_OperLog 一起 CodeFirst。
/// DTASSET_SCANNER_ALL、DTASSET_SCANNER_UP、DTASSET_INVMB 不参与建表。
/// </summary>
[SugarTable("Takt_SerialTxt_FileLog", "成品序号文件日志")]
public class TaktSerialFileLog
{
    [SugarColumn(ColumnName = "Id", IsPrimaryKey = true, IsIdentity = true, ColumnDataType = "bigint")]
    public long Id { get; set; }

    [SugarColumn(ColumnName = "RemoteFileName", ColumnDescription = "远程文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string RemoteFileName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "BackupFileName", ColumnDescription = "备份文件名", Length = 260, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupFileName { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "BackupPath", ColumnDescription = "备份路径", Length = 500, ColumnDataType = "nvarchar", IsNullable = false)]
    public string BackupPath { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "TargetTable", ColumnDescription = "目标表", Length = 80, ColumnDataType = "nvarchar", IsNullable = false)]
    public string TargetTable { get; set; } = string.Empty;

    [SugarColumn(ColumnName = "RowCount", ColumnDescription = "行数", ColumnDataType = "int", IsNullable = false)]
    public int RowCount { get; set; }

    [SugarColumn(ColumnName = "Inserted", ColumnDescription = "新增行数", ColumnDataType = "int", IsNullable = false)]
    public int Inserted { get; set; }

    [SugarColumn(ColumnName = "Updated", ColumnDescription = "更新行数", ColumnDataType = "int", IsNullable = false)]
    public int Updated { get; set; }

    [SugarColumn(ColumnName = "ElapsedMs", ColumnDescription = "耗时毫秒", ColumnDataType = "int", IsNullable = false)]
    public int ElapsedMs { get; set; }

    [SugarColumn(ColumnName = "OperStatus", ColumnDescription = "操作状态", ColumnDataType = "int", IsNullable = false)]
    public int OperStatus { get; set; }

    [SugarColumn(ColumnName = "Message", ColumnDescription = "处理消息", ColumnDataType = "nvarchar", Length = -1, IsNullable = false)]
    public string Message { get; set; } = string.Empty;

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
