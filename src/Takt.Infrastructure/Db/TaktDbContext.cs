using Serilog;
using SqlSugar;
using Takt.Models.Entities;

namespace Takt.Infrastructure.Db;

/// <summary>
/// MSSQL 上下文。CodeFirst 只建 Takt_SerialTxt、Takt_SerialTxt_OperLog、Takt_SerialTxt_FileLog。
/// DTASSET_SCANNER_ALL、DTASSET_SCANNER_UP、DTASSET_INVMB 只读写，禁止 InitTables。
/// </summary>
public sealed class TaktDbContext : IDisposable
{
    private static readonly Type[] CodeFirstEntityTypes =
    [
        typeof(TaktSerialTxt),
        typeof(TaktOperLog),
        typeof(TaktSerialFileLog)
    ];

    private readonly SqlSugarScope _db;

    public string ConnectionString { get; }

    public ISqlSugarClient Client => _db;

    public TaktDbContext(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("数据库连接字符串不能为空。");

        ConnectionString = connectionString;
        _db = TaktSqlSugarFactory.Create(connectionString);
    }

    /// <summary>
    /// InitDb 为 true 时创建数据库（若不存在），并初始化 Takt_SerialTxt 与两张日志表。
    /// </summary>
    public void InitDb(bool enabled)
    {
        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        if (!enabled)
            return;

        try
        {
            _db.DbMaintenance.CreateDatabase();
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "CreateDatabase 未完成，继续创建 Takt_SerialTxt 与日志表");
        }

        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
    }

    /// <summary>
    /// 补 Takt_SerialTxt 与两张日志表。不建库，不建、不改 DTASSET_*。
    /// </summary>
    public void EnsureLogTables()
    {
        EnsureCodeFirstWhitelist(CodeFirstEntityTypes);
        _db.CodeFirst.SetStringDefaultLength(200).InitTables(CodeFirstEntityTypes);
    }

    private static void EnsureCodeFirstWhitelist(IReadOnlyList<Type> types)
    {
        if (types.Count != 3
            || !types.Contains(typeof(TaktSerialTxt))
            || !types.Contains(typeof(TaktOperLog))
            || !types.Contains(typeof(TaktSerialFileLog)))
        {
            throw new InvalidOperationException(
                "InitDb / CodeFirst 只允许 Takt_SerialTxt、Takt_SerialTxt_OperLog 与 Takt_SerialTxt_FileLog。");
        }
    }

    public void Dispose() => _db.Dispose();
}
