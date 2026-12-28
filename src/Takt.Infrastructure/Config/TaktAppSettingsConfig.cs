// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktAppSettingsConfig.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：读写程序目录 appsettings.json 的 Database 节与 Serial 目录节点。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Serilog;
using SqlSugar;
using Takt.Models.Helpers;
using Takt.Models.Options;
using Takt.Models.Security;

namespace Takt.Infrastructure.Config;

/// <summary>
/// 读写程序目录 appsettings.json 的 Database 节与 Serial 目录节点。
/// </summary>
/// <remarks>
/// 数据库只改 Database:DbType、Database:InitDb、Database:SeedData。
/// 目录只改 Serial:DownloadDirectory、Serial:BackupDirectory。
/// DbType 取值：SqlServer、MySql、PostgreSQL、Oracle、Dm。
/// InitDb 与 SeedData 为 true 或 false。
/// </remarks>
public static class TaktAppSettingsConfig
{
    /// <summary>
    /// 配置文件名。
    /// </summary>
    public const string FileName = "appsettings.json";

    /// <summary>
    /// appsettings.json 的程序目录绝对路径。
    /// </summary>
    public static string FilePath
        => Path.Combine(AppContext.BaseDirectory, FileName);

    /// <summary>
    /// 读取 Database 节的数据库类型、初始化数据库与种子数据开关。
    /// </summary>
    /// <returns>
    /// 当前配置值。
    /// </returns>
    public static (string DbType, bool InitDb, bool SeedData) LoadDatabase()
    {
        var root = ReadRoot();
        var database = root["Database"] as JObject ?? new JObject();
        var dbType = NormalizeDbType(ReadText(database, "DbType"));
        var initDb = ReadBool(database, "InitDb", false);
        var seedData = ReadBool(database, "SeedData", true);
        return (dbType, initDb, seedData);
    }

    /// <summary>
    /// 读取当前数据库类型对应的连接串，Password 仍为密文。
    /// </summary>
    /// <returns>
    /// ConnectionStrings 中的当前连接串。
    /// </returns>
    public static string LoadConfiguredConnectionString()
    {
        var settings = LoadDatabase();
        var root = ReadRoot();
        var text = root["ConnectionStrings"]?[settings.DbType]?.ToString();
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            throw new InvalidOperationException("缺少连接串配置 ConnectionStrings:" + settings.DbType + "。");
        return text.Trim();
    }

    /// <summary>
    /// 把数据库类型、初始化数据库与种子数据写回 Database 节。
    /// </summary>
    /// <param name="dbType">
    /// SqlServer、MySql、PostgreSQL、Oracle 或 Dm。
    /// </param>
    /// <param name="initDb">
    /// 是否初始化数据库。
    /// </param>
    /// <param name="seedData">
    /// 是否写入种子数据。
    /// </param>
    public static void SaveDatabase(string dbType, bool initDb, bool seedData)
    {
        var normalized = NormalizeDbType(dbType);
        var path = FilePath;
        var root = ReadRoot();
        var database = root["Database"] as JObject;
        if (database is null)
        {
            database = new JObject();
            root["Database"] = database;
        }

        database["DbType"] = normalized;
        database["InitDb"] = initDb;
        database["SeedData"] = seedData;
        WriteRoot(root);
        Log.Information(
            "数据库配置已保存 File={File} DbType={DbType} InitDb={InitDb} SeedData={SeedData}",
            path,
            normalized,
            initDb,
            seedData);
    }

    /// <summary>
    /// 读取 Serial 节的下载目录与备份目录。
    /// </summary>
    /// <param name="downloadDirectory">
    /// 下载目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    /// <returns>
    /// 两个目录都非空时为 true。
    /// </returns>
    public static bool TryLoadDirectories(out string downloadDirectory, out string backupDirectory)
    {
        downloadDirectory = string.Empty;
        backupDirectory = string.Empty;
        if (!File.Exists(FilePath))
            return false;

        try
        {
            var root = ReadRoot();
            var serial = root["Serial"] as JObject ?? new JObject();
            downloadDirectory = (ReadText(serial, "DownloadDirectory") ?? string.Empty).Trim();
            backupDirectory = (ReadText(serial, "BackupDirectory") ?? string.Empty).Trim();
            return !TaktStringHelper.IsNullOrWhiteSpace(downloadDirectory)
                && !TaktStringHelper.IsNullOrWhiteSpace(backupDirectory);
        }
        catch (Exception ex)
        {
            Log.Warning(ex, "读取目录配置失败 File={File}", FilePath);
            downloadDirectory = string.Empty;
            backupDirectory = string.Empty;
            return false;
        }
    }

    /// <summary>
    /// 把下载目录与备份目录写回 Serial 节。
    /// </summary>
    /// <param name="downloadDirectory">
    /// 下载目录。
    /// </param>
    /// <param name="backupDirectory">
    /// 备份目录。
    /// </param>
    public static void SaveDirectories(string downloadDirectory, string backupDirectory)
    {
        var download = downloadDirectory.Trim();
        var backup = backupDirectory.Trim();
        var root = ReadRoot();
        var serial = root["Serial"] as JObject;
        if (serial is null)
        {
            serial = new JObject();
            root["Serial"] = serial;
        }

        serial["DownloadDirectory"] = download;
        serial["BackupDirectory"] = backup;
        WriteRoot(root);
        Log.Information(
            "目录配置已保存 File={File} Download={Download} Backup={Backup}",
            FilePath,
            download,
            backup);
    }

    /// <summary>
    /// 把配置中的数据库类型规范为当前枚举名。
    /// </summary>
    /// <param name="dbType">
    /// 配置或界面上的数据库类型。
    /// </param>
    /// <returns>
    /// SqlServer、MySql、PostgreSQL、Oracle 或 Dm。
    /// </returns>
    public static string NormalizeDbType(string? dbType)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(dbType))
            return nameof(DbType.SqlServer);

        if (!Enum.TryParse<DbType>(dbType.Trim(), ignoreCase: true, out var parsed))
            throw new InvalidOperationException("Database:DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 " + dbType + "。");

        return TaktDbOptions.GetConnectionName(parsed);
    }

    /// <summary>
    /// 读取 Database 节中的文本值。
    /// </summary>
    /// <param name="database">
    /// Database 节。
    /// </param>
    /// <param name="name">
    /// 节点名。
    /// </param>
    /// <returns>
    /// 文本值；缺失时为空。
    /// </returns>
    private static string? ReadText(JObject database, string name)
    {
        var token = database[name];
        if (token is null || token.Type == JTokenType.Null)
            return null;
        return token.ToString();
    }

    /// <summary>
    /// 读取 Database 节中的是否值。
    /// </summary>
    /// <param name="database">
    /// Database 节。
    /// </param>
    /// <param name="name">
    /// 节点名。
    /// </param>
    /// <param name="fallback">
    /// 节点缺失时的默认值。
    /// </param>
    /// <returns>
    /// true 或 false。
    /// </returns>
    private static bool ReadBool(JObject database, string name, bool fallback)
    {
        var token = database[name];
        if (token is null || token.Type == JTokenType.Null)
            return fallback;
        if (token.Type == JTokenType.Boolean)
            return token.Value<bool>();
        if (bool.TryParse(token.ToString(), out var parsed))
            return parsed;
        throw new InvalidOperationException("Database:" + name + " 只支持 true 或 false，当前是 " + token + "。");
    }

    /// <summary>
    /// 读取并解析 appsettings.json。
    /// </summary>
    /// <returns>
    /// 配置根对象。
    /// </returns>
    private static JObject ReadRoot()
    {
        var path = FilePath;
        if (!File.Exists(path))
            throw new FileNotFoundException("缺少配置文件 " + FileName + "。", path);

        var json = File.ReadAllText(path);
        TaktConfigGuard.EnsureSafeJson(json);
        var root = JObject.Parse(json);
        TaktConfigGuard.EnsureSafeToken(root);
        return root;
    }

    /// <summary>
    /// 把当前数据库连接串写回 ConnectionStrings。
    /// </summary>
    /// <param name="connectionName">
    /// SqlServer、MySql、PostgreSQL、Oracle 或 Dm。
    /// </param>
    /// <param name="connectionString">
    /// Password 已换成当前 Windows 用户密文的连接串。
    /// </param>
    public static void SaveConnectionString(string connectionName, string connectionString)
    {
        var name = (connectionName ?? string.Empty).Trim();
        if (name.Length == 0)
            throw new InvalidOperationException("连接串名称不能为空。");
        if (TaktStringHelper.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("连接串不能为空。");

        var root = ReadRoot();
        var section = root["ConnectionStrings"] as JObject;
        if (section is null)
        {
            section = new JObject();
            root["ConnectionStrings"] = section;
        }

        section[name] = connectionString.Trim();
        WriteRoot(root);
        Log.Information("连接串已按当前 Windows 用户重新加密 File={File} Name={Name}", FilePath, name);
    }

    /// <summary>
    /// 把配置根对象写回 appsettings.json。
    /// </summary>
    /// <param name="root">
    /// 配置根对象。
    /// </param>
    private static void WriteRoot(JObject root)
    {
        TaktConfigGuard.EnsureSafeToken(root);
        File.WriteAllText(FilePath, root.ToString(Formatting.Indented) + Environment.NewLine);
    }
}
