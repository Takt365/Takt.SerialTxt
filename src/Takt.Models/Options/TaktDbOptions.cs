// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktDbOptions.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：数据库类型、CodeFirst 与种子开关配置。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using SqlSugar;

namespace Takt.Models.Options;

/// <summary>
/// 数据库配置。
/// </summary>
/// <remarks>
/// 对应 appsettings.json 节点 <c>Database</c>：DbType、InitDb 与 SeedData 平级。
/// 连接串来源为 <c>ConnectionStrings</c> 下与 <c>Database:DbType</c> 同名的键。
/// 连接串 Password 为 Windows DPAPI（CurrentUser）Base64 密文，加载时解密。
/// 默认 DbType 为 SqlServer。
/// 本工具表列名固定为实体属性；设变表列名由 <c>TaktPpSap*</c> 实体特性映射。
/// </remarks>
public sealed class TaktDbOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    /// <remarks>
    /// 对应 appsettings.json 节点 Database。
    /// </remarks>
    public const string SectionName = "Database";

    /// <summary>
    /// 按数据库类型取连接串键名。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型。
    /// </param>
    /// <returns>
    /// ConnectionStrings 下的键名，与 <see cref="SqlSugar.DbType"/> 枚举名相同。
    /// </returns>
    /// <remarks>
    /// 支持 SqlServer、MySql、PostgreSQL、Oracle、Dm。
    /// </remarks>
    public static string GetConnectionName(DbType dbType)
    {
        return dbType switch
        {
            DbType.SqlServer => nameof(DbType.SqlServer),
            DbType.MySql => nameof(DbType.MySql),
            DbType.PostgreSQL => nameof(DbType.PostgreSQL),
            DbType.Oracle => nameof(DbType.Oracle),
            DbType.Dm => nameof(DbType.Dm),
            _ => throw new InvalidOperationException(
                "Database:DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 " + dbType + "。")
        };
    }

    /// <summary>
    /// 校验并返回当前数据库类型对应的连接串。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型。
    /// </param>
    /// <param name="connectionString">
    /// 配置中读到的连接串。
    /// </param>
    /// <returns>
    /// 去掉首尾空白后的连接串。
    /// </returns>
    /// <remarks>
    /// 返回值仍含配置中的 Password 密文，调用方必须再经 TaktDbConnectionSecret 解密。
    /// </remarks>
    public static string RequireConnectionString(DbType dbType, string? connectionString)
    {
        var name = GetConnectionName(dbType);
        if (TaktStringHelper.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("缺少连接串配置 ConnectionStrings:" + name + "。");
        return connectionString.Trim();
    }

    /// <summary>
    /// 当前数据库连接串。
    /// </summary>
    /// <remarks>
    /// 启动时从 ConnectionStrings 读取并解密。服务统一从这里取连接，不再由调用方逐次传入。
    /// </remarks>
    public string ConnectionString { get; set; } = string.Empty;
    /// <summary>
    /// SqlSugar 数据库类型。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Database:DbType。取值必须是 <see cref="SqlSugar.DbType"/> 枚举名。
    /// 默认 SqlServer。同时支持 MySql、PostgreSQL、Oracle、Dm。
    /// </remarks>
    public DbType DbType { get; set; } = DbType.SqlServer;

    /// <summary>
    /// 是否初始化数据库（建库/建表/补列）。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Database:InitDb。默认 true。
    /// true 时由 <c>TaktDbContext.InitDb</c> 创建 Takt_Wpf_SerialTxt、Takt_Wpf_SerialTxt_OperLog、Takt_Wpf_SerialTxt_FileLog。
    /// </remarks>
    public bool InitDb { get; set; } = true;

    /// <summary>
    /// 是否初始化种子数据。
    /// </summary>
    /// <remarks>
    /// 对应配置键：Database:SeedData。与 Database:InitDb 平级。默认 true。
    /// true=登录时按业务键写入或更新用户、权限、语言、翻译种子行；false=不写入。
    /// </remarks>
    public bool SeedData { get; set; } = true;
}
