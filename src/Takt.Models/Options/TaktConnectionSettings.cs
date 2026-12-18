// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktConnectionSettings.cs
// 创建时间：2026-12-14
// 创建人：Takt365(Cursor AI)
// 功能描述：MSSQL 连接参数解析/组装与脱敏摘要（连接串唯一来源仍为配置）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;

namespace Takt.Models.Options;

/// <summary>
/// MSSQL 连接参数。
/// </summary>
public sealed class TaktConnectionSettings
{
    /// <summary>
    /// 服务器（主机或主机,端口）。
    /// </summary>
    public string Server { get; set; } = ".";

    /// <summary>
    /// 数据库名。
    /// </summary>
    public string Database { get; set; } = "Sap_Data";

    /// <summary>
    /// 登录用户。
    /// </summary>
    public string UserId { get; set; } = "sa";

    /// <summary>
    /// 密码。
    /// </summary>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 是否信任服务器证书。
    /// </summary>
    public bool TrustServerCertificate { get; set; } = true;

    /// <summary>
    /// 组装连接串；校验 Server/Database/UserId 不含连接串注入字符。
    /// </summary>
    /// <returns>MSSQL 连接串。</returns>
    /// <exception cref="InvalidOperationException">必填项为空或含非法字符。</exception>
    public string BuildConnectionString()
    {
        var server = Server.Trim();
        var database = Database.Trim();
        var userId = UserId.Trim();

        if (string.IsNullOrWhiteSpace(server))
            throw new InvalidOperationException("请填写服务器。");
        if (string.IsNullOrWhiteSpace(database))
            throw new InvalidOperationException("请填写数据库。");
        if (string.IsNullOrWhiteSpace(userId))
            throw new InvalidOperationException("请填写用户。");

        EnsureSafeConnectionToken(server, "服务器");
        EnsureSafeConnectionToken(database, "数据库");
        EnsureSafeConnectionToken(userId, "用户");

        return
            $"Server={server};" +
            $"Database={database};" +
            $"User Id={userId};" +
            $"Password={Password};" +
            $"TrustServerCertificate={(TrustServerCertificate ? "true" : "false")};";
    }

    /// <summary>
    /// 拒绝分号/引号等可打断连接串键值对的字符，降低连接串注入风险。
    /// </summary>
    /// <param name="value">字段值。</param>
    /// <param name="fieldName">字段中文名。</param>
    private static void EnsureSafeConnectionToken(string value, string fieldName)
    {
        if (value.IndexOfAny([';', '\'', '"', '\0', '\r', '\n']) >= 0)
            throw new InvalidOperationException($"{fieldName}含非法字符（禁止 ; ' \" 与控制符）。");
    }

    /// <summary>
    /// 从连接串解析字段（失败则保留默认值）。
    /// </summary>
    public static TaktConnectionSettings FromConnectionString(string? connectionString)
    {
        var settings = new TaktConnectionSettings();
        if (string.IsNullOrWhiteSpace(connectionString))
            return settings;

        settings.Server = Read(connectionString, "Server", "Data Source") ?? settings.Server;
        settings.Database = Read(connectionString, "Database", "Initial Catalog") ?? settings.Database;
        settings.UserId = Read(connectionString, "User Id", "Uid", "User") ?? settings.UserId;
        settings.Password = Read(connectionString, "Password", "Pwd") ?? settings.Password;
        var trust = Read(connectionString, "TrustServerCertificate");
        if (!string.IsNullOrWhiteSpace(trust) && bool.TryParse(trust, out var trustValue))
            settings.TrustServerCertificate = trustValue;

        return settings;
    }

    /// <summary>
    /// 遮蔽密码后的连接串摘要。
    /// </summary>
    /// <returns>Server / Database / User Id / Password 已替换为 * 的连接串；组装失败时回落摘要。</returns>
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

    private static string? Read(string connectionString, params string[] keys)
    {
        foreach (var key in keys)
        {
            var match = Regex.Match(
                connectionString,
                $"(?:^|;)\\s*{Regex.Escape(key)}\\s*=\\s*([^;]*)",
                RegexOptions.IgnoreCase);
            if (match.Success)
                return match.Groups[1].Value.Trim();
        }

        return null;
    }
}
