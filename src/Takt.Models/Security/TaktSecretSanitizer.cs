// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Models.Security
// 文件名称：TaktSecretSanitizer.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：日志连接信息脱敏：Server/Database/User/Password 用 *。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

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
    /// <param name="text">可能含连接串的文本。</param>
    /// <returns>脱敏后的文本。</returns>
    public static string Mask(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return text ?? string.Empty;

        return ConnectionSecretRegex().Replace(text, "$1=*");
    }

    /// <summary>
    /// 匹配 Server / Data Source / Initial Catalog / Database / User Id / UserId / Uid / Password / Pwd。
    /// </summary>
    [GeneratedRegex(
        "(Server|Data\\s*Source|Initial\\s*Catalog|Database|User\\s*Id|UserId|Uid|Password|Pwd)\\s*=\\s*[^;\\s\\r\\n]*",
        RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ConnectionSecretRegex();
}
