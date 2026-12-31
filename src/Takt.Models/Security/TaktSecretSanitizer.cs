// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktSecretSanitizer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：日志脱敏：连接串与界面中的服务器、数据库、用户、密码用 *，机器名与用户名部分脱敏。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text.RegularExpressions;

namespace Takt.Models.Security;

/// <summary>
/// 敏感信息脱敏（连接串与界面文案中的服务器、数据库、用户、密码，日志中的机器名与用户名）。
/// </summary>
public static partial class TaktSecretSanitizer
{
    /// <summary>
    /// 部分脱敏时隐藏尾部字符的百分比。
    /// </summary>
    /// <remarks>
    /// 取值：30。
    /// </remarks>
    private const int HiddenPercent = 30;

    /// <summary>
    /// 脱敏一条待写出的日志：连接信息与密码完全脱敏，机器名与用户名部分脱敏。
    /// </summary>
    /// <param name="text">
    /// 格式化后的日志文本。
    /// </param>
    /// <returns>
    /// 脱敏后的日志文本。
    /// </returns>
    /// <remarks>
    /// 只用于日志输出。IpAddr 等 IP 地址保持原样。
    /// </remarks>
    public static string MaskLog(string? text)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text ?? string.Empty;

        var masked = ConnectionSecretRegex().Replace(text, "$1=*");
        masked = ConnectionUserNameRegex().Replace(masked, "$1$2=*");
        masked = ConnectionLabelRegex().Replace(masked, "$1*");
        masked = ConnectingTargetRegex().Replace(masked, "$1* / *");
        masked = JsonSecretRegex().Replace(masked, "$1\"*\"");
        masked = BearerRegex().Replace(masked, "$1*");
        masked = IdentityPairRegex().Replace(masked, match => match.Groups[1].Value + MaskIdentity(match.Groups[2].Value));
        masked = IdentityLabelRegex().Replace(masked, match => match.Groups[1].Value + MaskIdentity(match.Groups[2].Value));
        masked = UserProfileRegex().Replace(masked, match => match.Groups[1].Value + MaskIdentity(match.Groups[2].Value));
        masked = JsonIdentityRegex().Replace(masked, match => match.Groups[1].Value + "\"" + MaskIdentity(match.Groups[2].Value) + "\"");
        masked = JsonIdentityArrayRegex().Replace(
            masked,
            match => match.Groups[1].Value + "[" + JsonStringRegex().Replace(match.Groups[2].Value, item => "\"" + MaskIdentity(item.Groups[1].Value) + "\"") + "]");
        return TaktLogGuard.SanitizeFormatted(masked);
    }

    /// <summary>
    /// 部分脱敏机器名或用户名，保留前段，尾部用 * 替换。
    /// </summary>
    /// <param name="value">
    /// 机器名或用户名。
    /// </param>
    /// <returns>
    /// 部分脱敏后的文本。
    /// </returns>
    /// <remarks>
    /// 隐藏尾部约 30% 的字符，至少 1 个，每个隐藏字符对应一个 *，例如 EDP01 为 EDP**，Davis.Cheng 为 Davis.Ch***。
    /// 域、斜杠与冒号分隔的各段分别脱敏。邮箱只脱敏 @ 之前的部分。
    /// </remarks>
    public static string MaskIdentity(string? value)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value) || value == "-")
            return value ?? string.Empty;

        return IdentitySegmentRegex().Replace(value, match => MaskSegment(match.Value));
    }

    /// <summary>
    /// 部分脱敏单段机器名或用户名。
    /// </summary>
    /// <param name="segment">
    /// 不含分隔符的单段文本。
    /// </param>
    /// <returns>
    /// 部分脱敏后的单段文本。
    /// </returns>
    private static string MaskSegment(string segment)
    {
        var at = segment.IndexOf('@');
        var name = at > 0 ? segment[..at] : segment;
        var suffix = at > 0 ? segment[at..] : string.Empty;
        var hidden = Math.Max(1, (name.Length * HiddenPercent + 50) / 100);
        return name[..^hidden] + new string('*', hidden) + suffix;
    }

    /// <summary>
    /// 匹配机器名或用户名中由反斜杠、斜杠、冒号分隔的单段。
    /// </summary>
    /// <returns>
    /// 单段匹配正则。
    /// </returns>
    [GeneratedRegex(@"[^\\/:]+", RegexOptions.CultureInvariant)]
    private static partial Regex IdentitySegmentRegex();

    /// <summary>
    /// 匹配日志中 Machine=、User=、UserName= 形式的键值。
    /// </summary>
    /// <returns>
    /// 键值匹配正则。
    /// </returns>
    [GeneratedRegex(
        @"(?<![A-Za-z0-9_])((?:Machine|MachineName|HostName|ComputerName|User|UserName|UserCode|LoginUser|SystemUserName|UserDisplayName)=)([^\s;,|""]+)",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex IdentityPairRegex();

    /// <summary>
    /// 匹配日志中紧跟标签的用户名。
    /// </summary>
    /// <returns>
    /// 标签匹配正则。
    /// </returns>
    /// <remarks>
    /// 标签对应翻译键 ui.text.userverifiedsigninuser.message 的四种语言文案，以及登录、邮件日志中的固定标签。
    /// </remarks>
    [GeneratedRegex(@"((?:登录用户|登入用戶|ログインユーザー|Sign inUser|用户不存在：|用户已停用：) ?|(?<= )用户(?=[A-Za-z0-9_*]))([^\s;,|""]+)", RegexOptions.CultureInvariant)]
    private static partial Regex IdentityLabelRegex();

    /// <summary>
    /// 匹配路径中 Users 目录下的用户目录名。
    /// </summary>
    /// <returns>
    /// 用户目录匹配正则。
    /// </returns>
    [GeneratedRegex(@"([A-Za-z]:\\{1,2}Users\\{1,2})(?!(?:Public|Default|All Users)(?:\\|$))([^\\/""\r\n]+)(?=\\)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex UserProfileRegex();

    /// <summary>
    /// 匹配 JSON 中的机器名与用户名字段。
    /// </summary>
    /// <returns>
    /// JSON 字段匹配正则。
    /// </returns>
    [GeneratedRegex(
        @"(""(?:machine|machineName|hostName|computerName|user|userName|userCode|loginUser|systemUserName|userDisplayName|createdBy|updatedBy|deletedBy)""\s*:\s*)""((?:\\.|[^""\\])*)""",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex JsonIdentityRegex();

    /// <summary>
    /// 匹配 JSON 中的用户名数组字段。
    /// </summary>
    /// <returns>
    /// JSON 数组匹配正则。
    /// </returns>
    [GeneratedRegex(
        @"(""(?:userNames|userCodes|users)""\s*:\s*)\[((?:""(?:\\.|[^""\\])*""|[\s,])*)\]",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex JsonIdentityArrayRegex();

    /// <summary>
    /// 匹配 JSON 字符串。
    /// </summary>
    /// <returns>
    /// JSON 字符串匹配正则。
    /// </returns>
    [GeneratedRegex(@"""((?:\\.|[^""\\])*)""", RegexOptions.CultureInvariant)]
    private static partial Regex JsonStringRegex();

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
        masked = UserNameRegex().Replace(masked, "$1=*");
        masked = ConnectionLabelRegex().Replace(masked, "$1*");
        masked = ConnectingTargetRegex().Replace(masked, "$1* / *");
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
    /// 匹配 Server / Host / Data Source / Initial Catalog / Database / User Id / UserId / Uid / Password / Pwd。
    /// </summary>
    [GeneratedRegex(
        "(Server|Host|Data\\s*Source|Initial\\s*Catalog|Database|User\\s*Id|UserId|Uid|Password|Pwd)\\s*=\\s*[^;\\s\\r\\n]*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionSecretRegex();

    /// <summary>
    /// 匹配界面文案中的服务器名与数据库名。
    /// </summary>
    /// <returns>
    /// 服务器与数据库标签匹配正则。
    /// </returns>
    /// <remarks>
    /// 覆盖服务器、伺服器、サーバー、Server、数据库、資料庫、データベース、Database 后的取值。
    /// </remarks>
    [GeneratedRegex(
        @"(?<![A-Za-z0-9_])((?:服务器|伺服器|サーバー|Server|数据库|資料庫|データベース|Database)\s*[:：]\s*)[^\s\r\n]+",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionLabelRegex();

    /// <summary>
    /// 匹配测试连接状态中的服务器与数据库。
    /// </summary>
    /// <returns>
    /// 连接状态目标匹配正则。
    /// </returns>
    /// <remarks>
    /// 对应 ui.text.connectingserverdatabase.status 的四种语言，格式为前缀、服务器、斜杠、数据库。
    /// </remarks>
    [GeneratedRegex(
        @"((?:正在连接|正在連線|Connecting|接続中)\s*[:：]\s*)[^\s/]+\s*/\s*[^\s\r\n]+",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectingTargetRegex();

    /// <summary>
    /// 匹配 Username / User Name。
    /// </summary>
    /// <returns>
    /// 用户名键值匹配正则。
    /// </returns>
    [GeneratedRegex("(User\\s*Name)\\s*=\\s*[^;\\s\\r\\n]*", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex UserNameRegex();

    /// <summary>
    /// 匹配连接串中以分号相邻的 Username / User Name。
    /// </summary>
    /// <returns>
    /// 连接串用户名匹配正则。
    /// </returns>
    [GeneratedRegex(
        @"(User\s*Name)\s*=\s*[^;\s\r\n]*(?=;)|(?<=;\s*)(User\s*Name)\s*=\s*[^;\s\r\n]*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionUserNameRegex();
}
