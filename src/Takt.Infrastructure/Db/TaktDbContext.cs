// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Db
// 文件名称：TaktDbContext.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL SqlSugar 连接管理与 CodeFirst。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Serilog;
using SqlSugar;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Security;

using Takt.Models.Repositories;

using Takt.Models.Options;
namespace Takt.Infrastructure.Db;

/// <summary>
/// MSSQL 上下文。
/// </summary>
/// <remarks>
/// CodeFirst 只建 Takt_Wpf_SerialTxt、Takt_Wpf_SerialTxt_OperLog、Takt_Wpf_SerialTxt_FileLog、Takt_Wpf_SerialTxt_Menu、Takt_Wpf_SerialTxt_User、Takt_Wpf_SerialTxt_Role、Takt_Wpf_SerialTxt_UserRole、Takt_Wpf_SerialTxt_RoleMenu、Takt_Wpf_SerialTxt_Language、Takt_Wpf_SerialTxt_Translation。
/// DTASSET_SCANNER_ALL、DTASSET_SCANNER_UP、DTASSET_INVMB 只读写，禁止 InitTables。
/// </remarks>
public sealed class TaktDbContext : ITaktDbContext, IDisposable
{
    /// <summary>
    /// CodeFirst 允许建表的实体。
    /// </summary>
    /// <remarks>
    /// 由 Auth 目录自动扫描得到。
    /// </remarks>
    private static readonly Type[] CodeFirstEntityTypes = TaktAuthEntities.Types;

    private readonly TaktDbOptions _dbOptions;
    private readonly object _clientGate = new();
    private SqlSugarScope? _client;

    /// <summary>
    /// 延迟创建的 SqlSugar 客户端。
    /// </summary>
    private SqlSugarScope _db
    {
        get
        {
            if (_client is not null)
                return _client;
            lock (_clientGate)
            {
                if (_client is null)
                {
                    if (TaktStringHelper.IsNullOrWhiteSpace(_dbOptions.ConnectionString))
                        throw new InvalidOperationException("数据库连接字符串不能为空。");
                    _client = TaktSqlSugarFactory.Create(_dbOptions.ConnectionString, _dbOptions.DbType);
                }

                return _client;
            }
        }
    }

    /// <summary>
    /// 已完成表结构补齐的连接串。
    /// </summary>
    private static readonly HashSet<string> ReadySchemas = new(StringComparer.Ordinal);

    /// <summary>
    /// 表结构补齐缓存锁。
    /// </summary>
    private static readonly object SchemaGate = new();

    /// <summary>
    /// 当前连接串。
    /// </summary>
    public string ConnectionString => _dbOptions.ConnectionString;

    /// <summary>
    /// SqlSugar 客户端。
    /// </summary>
    public ISqlSugarClient Client => _db;

    /// <summary>
    /// 测试连接。
    /// </summary>
    /// <returns>
    /// 连接可用时为 true。
    /// </returns>
    public bool TestConnection()
    {
        return _db.Ado.Connection.State == System.Data.ConnectionState.Open
               || TryOpenQuiet();
    }

    /// <summary>
    /// 尝试打开连接并立即关闭，用于连通性探测。
    /// </summary>
    /// <returns>
    /// 是否可连通。
    /// </returns>
    private bool TryOpenQuiet()
    {
        try
        {
            _db.Ado.Open();
            return true;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "数据库连通性探测失败");
            return false;
        }
        finally
        {
            try
            {
                _db.Ado.Close();
            }
            catch (Exception ex)
            {
                Log.Debug(ex, "关闭探测连接时忽略");
            }
        }
    }

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="dbOptions">
    /// 数据库配置，含当前连接串与 Database:DbType。
    /// </param>
    public TaktDbContext(TaktDbOptions dbOptions)
    {
        _dbOptions = dbOptions ?? throw new ArgumentNullException(nameof(dbOptions));
    }

    /// <summary>
    /// InitDb 为 true 时创建数据库（若不存在），并初始化 Takt_Wpf_SerialTxt 与两张日志表。
    /// </summary>
    /// <param name="enabled">
    /// 是否执行 InitDb。
    /// </param>
    public void InitDb(bool enabled)
    {
        if (IsSchemaReady("init"))
            return;

        Log.Information("InitDb 开始 Enabled={Enabled}", enabled);
        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        if (!enabled)
        {
            Log.Information("InitDb 已关闭，跳过建库建表");
            MarkSchemaReady("init");
            return;
        }

        try
        {
            Log.Information("开始创建数据库");
            _db.DbMaintenance.CreateDatabase();
            Log.Information("创建数据库完成");
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "CreateDatabase 未完成，继续创建 Takt_Wpf_SerialTxt 与日志表");
        }

        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("log");
        MarkSchemaReady("init");
    }

    /// <summary>
    /// 补 Takt_Wpf_SerialTxt 与两张日志表。不建库，不建、不改 DTASSET_*。
    /// </summary>
    public void EnsureLogTables()
    {
        if (IsSchemaReady("log"))
            return;

        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        Log.Information("开始初始化表 Tables={Tables}", string.Join(", ", CodeFirstEntityTypes.Select(type => type.Name)));
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
        Log.Information("初始化表完成");
        EnsureCodeFirstColumnDefaults();
        EnsureCurrentMenuColumns();
        MarkSchemaReady("log");
    }

    /// <summary>
    /// 按 SeedData 开关写入缺失的角色、用户、角色用户、权限、角色菜单、语言与翻译。
    /// </summary>
    /// <param name="enabled">
    /// 是否写入种子；对应 Database:SeedData。
    /// </param>
    /// <param name="userName">
    /// 写入 CreatedBy 的用户名。
    /// </param>
    /// <remarks>
    /// 与 <see cref="InitDb"/> 平级。
    /// 先补齐应用表，enabled 为 false 时不写种子行。
    /// </remarks>
    public void Seed(bool enabled, string userName)
    {
        if (IsSchemaReady("seed"))
            return;

        Log.Information("Seed 开始 Enabled={Enabled}", enabled);
        EnsureLogTables();
        if (!enabled)
        {
            Log.Information("Seed 已关闭，跳过种子写入");
            MarkSchemaReady("seed");
            return;
        }
        TaktDbSeed.Apply(this, userName);
        MarkSchemaReady("seed");
        Log.Information("Seed 完成");
    }

    /// <summary>
    /// 校验 CodeFirst 类型都来自 Auth 目录。
    /// </summary>
    /// <param name="types">
    /// 待 InitTables 的类型。
    /// </param>
    private static void EnsureCodeFirstWhitelist(IReadOnlyList<Type> types)
    {
        foreach (var type in types)
        {
            if (!TaktAuthEntities.Types.Contains(type))
                throw new InvalidOperationException(type.Name + " 不在 Auth 目录中，禁止 InitDb / CodeFirst 建表。");
        }
    }

    /// <summary>
    /// 菜单表只保留当前 ParentId 列。
    /// </summary>
    /// <remarks>
    /// 表名：Takt_Wpf_SerialTxt_Menu。存在 ParentCode 列时删除该列。
    /// </remarks>
    private void EnsureCurrentMenuColumns()
    {
        const string table = "Takt_Wpf_SerialTxt_Menu";
        if (!_db.DbMaintenance.IsAnyTable(table, false))
            return;
        if (_db.DbMaintenance.IsAnyColumn(table, "ParentCode", false))
            _db.DbMaintenance.DropColumn(table, "ParentCode");
    }

    /// <summary>
    /// 按实体 DefaultValue 补齐 CodeFirst 表的 SQL DEFAULT 约束。
    /// </summary>
    /// <remarks>
    /// 仅处理 CodeFirst 白名单表，不改 DTASSET_*。
    /// 自增 Id 不写 DefaultValue。
    /// 列上已有 DEFAULT 时不再重复添加。
    /// </remarks>
    private void EnsureCodeFirstColumnDefaults()
    {
        foreach (var type in CodeFirstEntityTypes)
        {
            var entityInfo = _db.EntityMaintenance.GetEntityInfo(type);
            if (!_db.DbMaintenance.IsAnyTable(entityInfo.DbTableName, false))
                continue;
            _db.DbMaintenance.AddDefaultValue(entityInfo);
        }
    }

    /// <summary>
    /// 同一连接串的表结构补齐是否已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别。
    /// </param>
    /// <returns>
    /// 已完成时为 true。
    /// </returns>
    /// <remarks>
    /// 本应用类别为 log。
    /// </remarks>
    private bool IsSchemaReady(string kind)
    {
        lock (SchemaGate)
            return ReadySchemas.Contains(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 记录同一连接串的表结构补齐已完成。
    /// </summary>
    /// <param name="kind">
    /// 补齐类别。
    /// </param>
    /// <remarks>
    /// 本应用类别为 log。
    /// </remarks>
    private void MarkSchemaReady(string kind)
    {
        lock (SchemaGate)
            ReadySchemas.Add(kind + "\n" + ConnectionString);
    }

    /// <summary>
    /// 释放 SqlSugar 客户端。
    /// </summary>
    public void Dispose()
    {
        lock (_clientGate)
        {
            _client?.Dispose();
            _client = null;
        }
    }
}
