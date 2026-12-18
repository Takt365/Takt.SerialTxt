using SqlSugar;

namespace Takt.Infrastructure.Db;

/// <summary>
/// SqlSugar 客户端工厂。主键与列定义取自实体特性。
/// </summary>
public static class TaktSqlSugarFactory
{
    public static SqlSugarScope Create(string connectionString)
    {
        return new SqlSugarScope(new ConnectionConfig
        {
            ConnectionString = connectionString,
            DbType = DbType.SqlServer,
            IsAutoCloseConnection = true,
            InitKeyType = InitKeyType.Attribute,
            MoreSettings = new ConnMoreSettings
            {
                SqlServerCodeFirstNvarchar = true
            }
        });
    }
}
