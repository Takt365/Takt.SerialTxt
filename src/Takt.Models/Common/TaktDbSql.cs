// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktDbSql.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按 SqlSugar.DbType 生成标识符引用，并映射 CodeFirst 列类型。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Data;
using SqlSugar;

namespace Takt.Models.Common;

/// <summary>
/// 多数据库 SQL 辅助。
/// </summary>
/// <remarks>
/// 支持的 <see cref="SqlSugar.DbType"/>：SqlServer、MySql、PostgreSQL、Oracle、Dm。
/// PostgreSQL 标识符转小写；Oracle 与 Dm 标识符转大写。
/// </remarks>
public static class TaktDbSql
{
    /// <summary>
    /// 校验当前应用支持的数据库类型。
    /// </summary>
    /// <param name="dbType">
    /// 配置中的 SqlSugar 数据库类型。
    /// </param>
    /// <exception cref="InvalidOperationException">
    /// 类型不在 SqlServer、MySql、PostgreSQL、Oracle、Dm 之内。
    /// </exception>
    public static void EnsureSupported(SqlSugar.DbType dbType)
    {
        if (dbType is SqlSugar.DbType.SqlServer or SqlSugar.DbType.MySql or SqlSugar.DbType.PostgreSQL or SqlSugar.DbType.Oracle or SqlSugar.DbType.Dm)
            return;

        throw new InvalidOperationException(
            "Database:SqlSugar.DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 " + dbType + "。");
    }

    /// <summary>
    /// 按当前连接的数据库类型引用表名或列名。
    /// </summary>
    /// <param name="db">
    /// SqlSugar 客户端。
    /// </param>
    /// <param name="name">
    /// 实体上的表名或列名。
    /// </param>
    /// <returns>
    /// 已按方言引用的标识符。
    /// </returns>
    public static string Quote(ISqlSugarClient db, string name)
    {
        ArgumentNullException.ThrowIfNull(db);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        var normalized = Takt.Models.Security.TaktSqlGuard.RequireIdentifier(Normalize(db.CurrentConnectionConfig.DbType, name));
        return db.CurrentConnectionConfig.DbType switch
        {
            SqlSugar.DbType.SqlServer => "[" + normalized.Replace("]", "]]", StringComparison.Ordinal) + "]",
            SqlSugar.DbType.MySql => "`" + normalized.Replace("`", "``", StringComparison.Ordinal) + "`",
            _ => "\"" + normalized.Replace("\"", "\"\"", StringComparison.Ordinal) + "\""
        };
    }

    /// <summary>
    /// 把实体上的 SQL Server 列类型映射到当前数据库。
    /// </summary>
    /// <param name="dbType">
    /// 当前数据库类型。
    /// </param>
    /// <param name="column">
    /// SqlSugar 列信息。
    /// </param>
    /// <remarks>
    /// SqlServer 保持实体 ColumnDataType 不变。
    /// Length 为 -1 的 nvarchar 映射为各库大文本类型。
    /// </remarks>
    public static void ApplyColumnType(SqlSugar.DbType dbType, EntityColumnInfo column)
    {
        ArgumentNullException.ThrowIfNull(column);
        if (dbType == SqlSugar.DbType.SqlServer || TaktStringHelper.IsNullOrWhiteSpace(column.DataType))
            return;

        column.DataType = MapDataType(dbType, column.DataType, column.Length);
    }

    /// <summary>
    /// 按列名忽略大小写读取文本。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <param name="column">
    /// 列名。
    /// </param>
    /// <returns>
    /// 去空白后的文本；空值为空串。
    /// </returns>
    public static string ReadText(DataRow row, string column)
    {
        ArgumentNullException.ThrowIfNull(row);
        foreach (DataColumn item in row.Table.Columns)
        {
            if (!string.Equals(item.ColumnName, column, StringComparison.OrdinalIgnoreCase))
                continue;
            var value = row[item];
            return value == DBNull.Value ? string.Empty : Convert.ToString(value)?.Trim() ?? string.Empty;
        }

        return string.Empty;
    }

    /// <summary>
    /// 按数据库类型转换标识符大小写。
    /// </summary>
    /// <param name="dbType">
    /// 数据库类型。
    /// </param>
    /// <param name="name">
    /// 原始标识符。
    /// </param>
    /// <returns>
    /// 转换后的标识符。
    /// </returns>
    private static string Normalize(SqlSugar.DbType dbType, string name)
    {
        return dbType switch
        {
            SqlSugar.DbType.PostgreSQL => name.ToLowerInvariant(),
            SqlSugar.DbType.Oracle or SqlSugar.DbType.Dm => name.ToUpperInvariant(),
            _ => name
        };
    }

    /// <summary>
    /// 映射列类型文本。
    /// </summary>
    /// <param name="dbType">
    /// 数据库类型。
    /// </param>
    /// <param name="dataType">
    /// 实体 ColumnDataType。
    /// </param>
    /// <param name="length">
    /// 实体 Length；-1 表示大文本。
    /// </param>
    /// <returns>
    /// 目标库列类型。
    /// </returns>
    public static string MapDataType(SqlSugar.DbType dbType, string dataType, int length)
    {
        var raw = dataType.Trim();
        var key = raw.ToLowerInvariant();
        if (key == "nvarchar(max)" || (key == "nvarchar" && length < 0))
        {
            return dbType switch
            {
                SqlSugar.DbType.MySql => "longtext",
                SqlSugar.DbType.PostgreSQL => "text",
                SqlSugar.DbType.Oracle => "nclob",
                SqlSugar.DbType.Dm => "text",
                _ => raw
            };
        }

        return dbType switch
        {
            SqlSugar.DbType.MySql => key switch
            {
                "nvarchar" => "varchar",
                "nchar" => "char",
                "uniqueidentifier" => "char(36)",
                "datetime" => "datetime",
                _ => raw
            },
            SqlSugar.DbType.PostgreSQL => key switch
            {
                "nvarchar" => "varchar",
                "nchar" => "char",
                "datetime" => "timestamp",
                "uniqueidentifier" => "uuid",
                "tinyint" => "smallint",
                "decimal" => "numeric",
                "decimal(18,2)" => "numeric(18,2)",
                _ => raw
            },
            SqlSugar.DbType.Oracle => key switch
            {
                "nvarchar" => "nvarchar2",
                "nchar" => "nchar",
                "varchar" => "varchar2",
                "datetime" => "timestamp",
                "date" => "date",
                "bigint" => "number(19)",
                "int" => "number(10)",
                "tinyint" => "number(3)",
                "uniqueidentifier" => "varchar2(36)",
                "decimal" => "number",
                "decimal(18,2)" => "number(18,2)",
                _ => raw
            },
            SqlSugar.DbType.Dm => key switch
            {
                "uniqueidentifier" => "varchar(36)",
                _ => raw
            },
            _ => raw
        };
    }
}
