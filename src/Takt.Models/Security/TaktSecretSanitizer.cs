// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktSecretSanitizer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：日志连接信息脱敏：Server/Database/User/Password 用 *。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text.RegularExpressions;

namespace Takt.Models.Security;

/// <summary>
/// 敏感信息脱敏（连接串 Server / Database / User Id / Password）。
/// </summary>
public static partial class TaktSecretSanitizer
{
    /// <summary>
    /// 将文本中的连接敏感取值替换为 *；空输入原样返回。
    /// </summary>
    /// <param name="text">
    /// 可能含连接串的文本。
    /// </param>
    /// <returns>
    /// 脱敏后的文本。
    /// </returns>
    public static string Mask(string? text)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;

        var masked = ConnectionSecretRegex().Replace(text, "$1=*");
        masked = JsonSecretRegex().Replace(masked, "$1\"*\"");
        masked = BearerRegex().Replace(masked, "$1*");
        return TaktLogGuard.SanitizeFormatted(masked);
    }

    /// <summary>
    /// 匹配 JSON 中的密码、令牌和密钥。
    /// </summary>
    [GeneratedRegex(
        "(\"(?:password|pwd|passwd|secret|token|accessToken|refreshToken|unlockPassword|passwordHash|apiKey)\"\\s*:\\s*)\"(?:\\\\.|[^\"\\\\])*\"",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex JsonSecretRegex();

    /// <summary>
    /// 匹配 Bearer 令牌。
    /// </summary>
    [GeneratedRegex("(Bearer\\s+)[A-Za-z0-9\\-._~+/]+=*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex BearerRegex();

    /// <summary>
    /// 匹配 Server / Host / Data Source / Initial Catalog / Database / User Id / UserId / Uid / Username / User Name / Password / Pwd。
    /// </summary>
    [GeneratedRegex(
        "(Server|Host|Data\\s*Source|Initial\\s*Catalog|Database|User\\s*Id|UserId|Uid|Username|User\\s*Name|Password|Pwd)\\s*=\\s*[^;\\s\\r\\n]*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionSecretRegex();
}
