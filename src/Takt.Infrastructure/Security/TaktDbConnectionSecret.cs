// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktDbConnectionSecret.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：把连接串中的 Password DPAPI 密文解密为明文。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text.RegularExpressions;
using Takt.Models.Options;
using Takt.Models.Helpers;

namespace Takt.Infrastructure.Security;

/// <summary>
/// 数据库连接串密码解密。
/// </summary>
/// <remarks>
/// 配置中的 Password / Pwd 与邮件、FTP 的 PasswordEncrypted 相同，均为 Windows DPAPI（CurrentUser）Base64 密文。
/// 空密码不解密。解密失败时抛出异常，不把密文当作明文使用。
/// </remarks>
public static class TaktDbConnectionSecret
{
    /// <summary>
    /// 解密连接串中的数据库密码。
    /// </summary>
    /// <param name="connectionString">
    /// 配置中的连接串，Password 为 DPAPI 密文。
    /// </param>
    /// <returns>
    /// Password 已替换为明文的连接串。
    /// </returns>
    /// <exception cref="InvalidOperationException">
    /// Password 非空但当前 Windows 用户无法按 DPAPI 解密。
    /// </exception>
    public static string UnprotectPassword(string connectionString)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);

        var parsed = TaktConnectionSettings.FromConnectionString(connectionString);
        if (TaktStringHelper.IsNullOrEmpty(parsed.Password))
            return connectionString;

        var result = TaktDpapi.UnprotectDetailed(parsed.Password);
        if (!result.Success)
        {
            throw new InvalidOperationException(
                "数据库连接串 Password 必须是 Windows DPAPI（CurrentUser）Base64 密文，当前用户解密失败：" + result.Status + "。");
        }

        return ReplacePassword(connectionString, result.PlainText);
    }

    /// <summary>
    /// 判断异常是否为当前 Windows 用户解不开连接串密码。
    /// </summary>
    /// <param name="exception">
    /// 解密抛出的异常。
    /// </param>
    /// <returns>
    /// 当前用户 DPAPI 解密失败时为 true。
    /// </returns>
    public static bool IsCurrentUserDecryptFailure(Exception? exception)
        => exception is InvalidOperationException
           && exception.Message.Contains("DecryptFailed", StringComparison.Ordinal);

    /// <summary>
    /// 用当前 Windows 用户重新加密连接串密码。
    /// </summary>
    /// <param name="connectionString">
    /// 仍含旧密文的连接串。
    /// </param>
    /// <param name="plainPassword">
    /// 数据库明文密码。
    /// </param>
    /// <returns>
    /// Password 已替换为当前用户 DPAPI 密文的连接串。
    /// </returns>
    public static string ProtectPassword(string connectionString, string plainPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionString);
        if (TaktStringHelper.IsNullOrEmpty(plainPassword))
            throw new InvalidOperationException("ui.text.databasepasswordempty.required");

        var cipher = TaktDpapi.Protect(plainPassword);
        if (TaktStringHelper.IsNullOrEmpty(cipher))
            throw new InvalidOperationException("ui.text.databasepasswordempty.required");
        return ReplacePassword(connectionString, cipher);
    }

    /// <summary>
    /// 把连接串中的 Password / Pwd 取值替换为指定文本。
    /// </summary>
    /// <param name="connectionString">
    /// 原始连接串。
    /// </param>
    /// <param name="plainPassword">
    /// 解密后的明文密码。
    /// </param>
    /// <returns>
    /// 替换后的连接串。
    /// </returns>
    private static string ReplacePassword(string connectionString, string plainPassword)
    {
        return TaktRegexHelper.Replace(
            connectionString,
            @"(?i)((?:^|;)\s*(?:Password|Pwd)\s*=\s*)([^;]*)",
            match => match.Groups[1].Value + plainPassword);
    }
}
