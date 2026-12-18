// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktDpapi.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Windows DPAPI 解密配置密文（CurrentUser）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Security.Cryptography;
using System.Text;
using Serilog;

namespace Takt.Infrastructure.Security;

/// <summary>
/// DPAPI 保护数据读写。密文为 Base64。
/// </summary>
public static class TaktDpapi
{
    /// <summary>
    /// 解密 CurrentUser 范围的 Base64 密文。空或失败返回空串。
    /// </summary>
    public static string Unprotect(string? cipherBase64)
        => UnprotectDetailed(cipherBase64).PlainText;

    /// <summary>
    /// 解密并区分：密文缺失、Base64 无效、DPAPI 解密失败、明文为空、成功。不返回明文到日志。
    /// </summary>
    public static TaktDpapiUnprotectResult UnprotectDetailed(string? cipherBase64)
    {
        if (string.IsNullOrWhiteSpace(cipherBase64))
        {
            Log.Error("DPAPI 解密：PasswordEncrypted 为空，无法得到 SMTP 密码");
            return TaktDpapiUnprotectResult.Missing();
        }

        var text = cipherBase64.Trim();
        byte[] bytes;
        try
        {
            bytes = Convert.FromBase64String(text);
        }
        catch (FormatException ex)
        {
            Log.Error(ex, "DPAPI 解密：PasswordEncrypted 不是合法 Base64 密文长度={Len}", text.Length);
            return TaktDpapiUnprotectResult.InvalidCipher(text.Length);
        }

        try
        {
            var plain = ProtectedData.Unprotect(bytes, optionalEntropy: null, DataProtectionScope.CurrentUser);
            var value = Encoding.UTF8.GetString(plain);
            if (value.Length == 0)
            {
                Log.Error("DPAPI 解密成功但明文为空 密文长度={Len}", text.Length);
                return TaktDpapiUnprotectResult.EmptyPlain(text.Length);
            }

            Log.Information("DPAPI 解密成功 密文长度={CipherLen} 明文长度={PlainLen}", text.Length, value.Length);
            return TaktDpapiUnprotectResult.Ok(value, text.Length);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "DPAPI 解密失败（当前 Windows 用户解不开密文，属本地密码错误）密文长度={Len}", text.Length);
            return TaktDpapiUnprotectResult.DecryptFailed(text.Length);
        }
    }

    /// <summary>
    /// 加密为 CurrentUser 范围的 Base64 密文。
    /// </summary>
    public static string Protect(string? plainText)
    {
        if (string.IsNullOrEmpty(plainText))
            return string.Empty;

        var bytes = Encoding.UTF8.GetBytes(plainText);
        var cipher = ProtectedData.Protect(bytes, optionalEntropy: null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(cipher);
    }
}

/// <summary>
/// DPAPI 解密结果。日志只使用 Status / CipherLength / PlainLength。
/// </summary>
public sealed class TaktDpapiUnprotectResult
{
    public string Status { get; init; } = string.Empty;
    public string PlainText { get; init; } = string.Empty;
    public int CipherLength { get; init; }
    public int PlainLength => PlainText.Length;
    public bool Success => Status == "Ok";

    public static TaktDpapiUnprotectResult Ok(string plain, int cipherLength)
        => new() { Status = "Ok", PlainText = plain, CipherLength = cipherLength };

    public static TaktDpapiUnprotectResult Missing()
        => new() { Status = "MissingCipher" };

    public static TaktDpapiUnprotectResult InvalidCipher(int cipherLength)
        => new() { Status = "InvalidCipher", CipherLength = cipherLength };

    public static TaktDpapiUnprotectResult DecryptFailed(int cipherLength)
        => new() { Status = "DecryptFailed", CipherLength = cipherLength };

    public static TaktDpapiUnprotectResult EmptyPlain(int cipherLength)
        => new() { Status = "EmptyPlain", CipherLength = cipherLength };
}
