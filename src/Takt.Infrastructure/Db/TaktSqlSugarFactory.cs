// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktSqlSugarFactory.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按配置的 SqlSugar.DbType 创建客户端。主键与列定义取自实体特性。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using SqlSugar;

using Takt.Models.Common;

namespace Takt.Infrastructure.Db;

/// <summary>
/// SqlSugar 客户端工厂。主键与列定义取自实体特性。
/// </summary>
public static class TaktSqlSugarFactory
{
    /// <summary>
    /// 按连接串与数据库类型创建 SqlSugarScope。
    /// </summary>
    /// <param name="connectionString">
    /// 数据库连接串。
    /// </param>
    /// <param name="dbType">
    /// SqlSugar 数据库类型，来自 Database:DbType。
    /// </param>
    /// <returns>
    /// SqlSugar 作用域客户端。
    /// </returns>
    /// <remarks>
    /// <see cref="InitKeyType.Attribute"/>：主键/列定义取自实体特性，配合 CodeFirst 建表。
    /// 支持 SqlServer、MySql、PostgreSQL、Oracle、Dm。默认 SqlServer。
    /// DbType 为 SqlServer 时是否启用 SqlServerCodeFirstNvarchar。
    /// DbType 为 Oracle 时是否启用 OracleCodeFirstNvarchar2 与 EnableOracleIdentity。
    /// 非 SqlServer 时按目标库映射实体 ColumnDataType。
    /// </remarks>
    public static SqlSugarScope Create(string connectionString, DbType dbType)
    {
        TaktDbSql.EnsureSupported(dbType);
        var more = new ConnMoreSettings();
        if (dbType == DbType.SqlServer)
            more.SqlServerCodeFirstNvarchar = true;
        if (dbType == DbType.Oracle)
        {
            more.OracleCodeFirstNvarchar2 = true;
            more.EnableOracleIdentity = true;
        }

        var config = new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = dbType,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute,
            MoreSettings = more,
            ConfigureExternalServices = new ConfigureExternalServices
            {
                EntityService = (_, column) => TaktDbSql.ApplyColumnType(dbType, column)
            }
        };

        return new SqlSugarScope(config);
    }
}
