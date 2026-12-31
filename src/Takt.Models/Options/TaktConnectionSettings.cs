// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktConnectionSettings.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：五库连接参数解析/组装与脱敏摘要（连接串唯一来源仍为配置）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;
using SqlSugar;

using Takt.Models.Security;
using Takt.Models.Helpers;
using Takt.Models.Common;

namespace Takt.Models.Options;

/// <summary>
/// 数据库连接参数。
/// </summary>
/// <remarks>
/// SqlServer：Server、Database、User Id、Password、TrustServerCertificate。
/// MySql：Server、Port、Database、User Id、Password、CharSet。
/// PostgreSQL：Host、Port、Database、Username、Password。
/// Oracle：Data Source、User Id、Password。
/// Dm：Server、Port、Database、User Id、Password。
/// </remarks>
public sealed class TaktConnectionSettings
{
    /// <summary>
    /// 服务器（主机或主机,端口）。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 Server；别名 Host、Data Source。
    /// </remarks>
    public string Server { get; set; } = ".";

    /// <summary>
    /// 端口。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 Port。SqlServer 可空。
    /// </remarks>
    public string Port { get; set; } = string.Empty;

    /// <summary>
    /// 数据库名。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 Database；别名 Initial Catalog。
    /// Oracle 无 Database 键时取 Data Source 中 / 后的服务名。
    /// </remarks>
    public string Database { get; set; } = "Sap_Data";

    /// <summary>
    /// 登录用户。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 User Id；别名 User ID、Uid、User、Username、User Name。
    /// </remarks>
    public string UserId { get; set; } = "sa";

    /// <summary>
    /// 密码。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 Password；别名 Pwd。
    /// 配置文件中的取值为 Windows DPAPI（CurrentUser）Base64 密文；加载后由 TaktDbConnectionSecret 解密为明文。
    /// </remarks>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 是否信任服务器证书。
    /// </summary>
    /// <remarks>
    /// 对应连接串关键字 TrustServerCertificate；别名 Trust Server Certificate。仅 SqlServer 使用。
    /// </remarks>
    public bool TrustServerCertificate { get; set; } = true;

    /// <summary>
    /// 按 SqlServer 组装连接串。
    /// </summary>
    /// <returns>
    /// SqlServer 连接串。
    /// </returns>
    public string BuildConnectionString()
    {
        return BuildConnectionString(DbType.SqlServer);
    }

    /// <summary>
    /// 按数据库类型组装连接串；校验关键字段不含连接串注入字符。
    /// </summary>
    /// <param name="dbType">
    /// SqlSugar 数据库类型。
    /// </param>
    /// <returns>
    /// 对应数据库的连接串。
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// 必填项为空或含非法字符。
    /// </exception>
    public string BuildConnectionString(DbType dbType)
    {
        var server = Server.Trim();
        var database = Database.Trim();
        var userId = UserId.Trim();
        var port = Port.Trim();

        if (TaktStringHelper.IsNullOrWhiteSpace(server))
            throw new InvalidOperationException("ui.text.pleasefillintheserver.required");
        if (TaktStringHelper.IsNullOrWhiteSpace(database))
            throw new InvalidOperationException("ui.text.pleasefillinthedatabase.required");
        if (TaktStringHelper.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("ui.text.pleasefillintheuser.required");

        EnsureSafeConnectionToken(server, "服务器");
        EnsureSafeConnectionToken(database, "数据库");
        EnsureSafeConnectionToken(userId, "用户");
        if (!TaktStringHelper.IsNullOrWhiteSpace(port))
            EnsureSafeConnectionToken(port, "端口");

        return dbType switch
        {
            DbType.SqlServer =>
                $"Server={server};" +
                $"Database={database};" +
                $"User Id={userId};" +
                $"Password={Password};" +
                $"TrustServerCertificate={(TrustServerCertificate ? "true" : "false")};",
            DbType.MySql =>
                $"Server={server};" +
                $"Port={(TaktStringHelper.IsNullOrWhiteSpace(port) ? "3306" : port)};" +
                $"Database={database};" +
                $"User Id={userId};" +
                $"Password={Password};" +
                "CharSet=utf8mb4;",
            DbType.PostgreSQL =>
                $"Host={server};" +
                $"Port={(TaktStringHelper.IsNullOrWhiteSpace(port) ? "5432" : port)};" +
                $"Database={database};" +
                $"Username={userId};" +
                $"Password={Password};",
            DbType.Oracle =>
                $"Data Source={BuildOracleDataSource(server, port, database)};" +
                $"User Id={userId};" +
                $"Password={Password};",
            DbType.Dm =>
                $"Server={server};" +
                $"Port={(TaktStringHelper.IsNullOrWhiteSpace(port) ? "5236" : port)};" +
                $"Database={database};" +
                $"User Id={userId};" +
                $"Password={Password};",
            _ => throw new InvalidOperationException(
                "Database:DbType 只支持 SqlServer、MySql、PostgreSQL、Oracle、Dm，当前是 " + dbType + "。")
        };
    }

    /// <summary>
    /// 拒绝分号/引号等可打断连接串键值对的字符，降低连接串注入风险。
    /// </summary>
    /// <param name="value">
    /// 字段值。
    /// </param>
    /// <param name="fieldName">
    /// 字段中文名。
    /// </param>
    private static void EnsureSafeConnectionToken(string value, string fieldName)
    {
        if (value.IndexOfAny([';', '\'', '"', '\0', '\r', '\n']) >= 0)
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.containsillegalcharactersandcontrolchara.message",
                ("fieldName", fieldName)));
    }

    /// <summary>
    /// 从连接串解析字段（失败则保留默认值）。
    /// </summary>
    /// <param name="connectionString">
    /// 配置中的连接串。
    /// </param>
    /// <returns>
    /// 解析后的连接参数。
    /// </returns>
    public static TaktConnectionSettings FromConnectionString(string? connectionString)
    {
        var settings = new TaktConnectionSettings();
        if (TaktStringHelper.IsNullOrWhiteSpace(connectionString))
            return settings;

        var server = Read(connectionString, "Server", "Host");
        var database = Read(connectionString, "Database", "Initial Catalog");
        var dataSource = Read(connectionString, "Data Source");
        if (server is not null)
            settings.Server = server;
        settings.Port = Read(connectionString, "Port") ?? settings.Port;
        if (database is not null)
            settings.Database = database;
        settings.UserId = Read(connectionString, "User Id", "User ID", "Uid", "User", "Username", "User Name") ?? settings.UserId;
        settings.Password = Read(connectionString, "Password", "Pwd") ?? settings.Password;
        var trust = Read(connectionString, "TrustServerCertificate", "Trust Server Certificate");
        if (!TaktStringHelper.IsNullOrWhiteSpace(trust) && bool.TryParse(trust, out var trustValue))
            settings.TrustServerCertificate = trustValue;

        if (!TaktStringHelper.IsNullOrWhiteSpace(dataSource))
            ApplyDataSource(settings, dataSource, server is null, database is null);

        return settings;
    }

    /// <summary>
    /// 遮蔽密码后的连接串摘要。
    /// </summary>
    /// <returns>
    /// Server / Database / User Id / Password 已替换为 * 的连接串；组装失败时回落摘要。
    /// </returns>
    public string MaskedConnectionString()
    {
        try
        {
            return Takt.Models.Security.TaktSecretSanitizer.Mask(BuildConnectionString());
        }
        catch (Exception)
        {
            return "*/*/*";
        }
    }

    /// <summary>
    /// 组装 Oracle Data Source。
    /// </summary>
    /// <param name="server">
    /// 主机。
    /// </param>
    /// <param name="port">
    /// 端口。
    /// </param>
    /// <param name="database">
    /// 服务名。
    /// </param>
    /// <returns>
    /// host:port/service。
    /// </returns>
    private static string BuildOracleDataSource(string server, string port, string database)
    {
        if (server.Contains('/', StringComparison.Ordinal) || server.Contains(':', StringComparison.Ordinal))
            return server;
        var oraclePort = TaktStringHelper.IsNullOrWhiteSpace(port) ? "1521" : port;
        return server + ":" + oraclePort + "/" + database;
    }

    /// <summary>
    /// 把 Data Source 拆到 Server、Port、Database。
    /// </summary>
    /// <param name="settings">
    /// 连接参数。
    /// </param>
    /// <param name="dataSource">
    /// Data Source 原文。
    /// </param>
    /// <param name="fillServer">
    /// 连接串没有 Server/Host 时写入 Server。
    /// </param>
    /// <param name="fillDatabase">
    /// 连接串没有 Database 时写入服务名。
    /// </param>
    private static void ApplyDataSource(
        TaktConnectionSettings settings,
        string dataSource,
        bool fillServer,
        bool fillDatabase)
    {
        var value = dataSource.Trim();
        if (value.Length == 0)
            return;

        var slash = value.IndexOf('/');
        var hostPort = slash >= 0 ? value[..slash] : value;
        if (fillDatabase && slash >= 0 && slash < value.Length - 1)
            settings.Database = value[(slash + 1)..].Trim();

        if (!fillServer)
            return;

        var colon = hostPort.LastIndexOf(':');
        if (colon > 0 && colon < hostPort.Length - 1 && hostPort[(colon + 1)..].All(char.IsDigit))
        {
            settings.Server = hostPort[..colon].Trim();
            if (TaktStringHelper.IsNullOrWhiteSpace(settings.Port))
                settings.Port = hostPort[(colon + 1)..].Trim();
            return;
        }

        settings.Server = hostPort.Trim();
    }

    /// <summary>
    /// 按关键字读取连接串取值。
    /// </summary>
    /// <param name="connectionString">
    /// 连接串。
    /// </param>
    /// <param name="keys">
    /// 规范关键字及其别名，按优先顺序。
    /// </param>
    /// <returns>
    /// 命中的取值；未命中为 null。
    /// </returns>
    private static string? Read(string connectionString, params string[] keys)
    {
        foreach (var key in keys)
        {
            var value = TaktRegexHelper.ReadPair(connectionString, key, RegexOptions.IgnoreCase);
            if (value is not null)
                return value.Trim();
        }

        return null;
    }
}
