// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktDpapi.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：Windows DPAPI 解密配置密文（CurrentUser）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Security.Cryptography;
using System.Text;
using Serilog;

namespace Takt.Infrastructure.Security;

/// <summary>
/// DPAPI 保护数据读写。密文为 Base64。
/// </summary>
/// <remarks>
/// 加解密范围固定为 DataProtectionScope.CurrentUser。密文编码为 Base64。
/// </remarks>
public static class TaktDpapi
{
    /// <summary>
    /// 解密 CurrentUser 范围的 Base64 密文。空或失败返回空串。
    /// </summary>
    /// <param name="cipherBase64">
    /// Base64 密文。
    /// </param>
    /// <returns>
    /// 明文；失败时为空串。
    /// </returns>
    /// <remarks>
    /// 空密文或解密失败时返回空串，不抛异常。
    /// </remarks>
    public static string Unprotect(string? cipherBase64)
        => UnprotectDetailed(cipherBase64).PlainText;

    /// <summary>
    /// 解密并区分：密文缺失、Base64 无效、DPAPI 解密失败、明文为空、成功。不返回明文到日志。
    /// </summary>
    /// <param name="cipherBase64">
    /// Base64 密文。
    /// </param>
    /// <returns>
    /// 解密结论与明文。
    /// </returns>
    /// <remarks>
    /// Status 取值：Ok、MissingCipher、InvalidCipher、DecryptFailed、EmptyPlain。日志只记录长度，不记录明文。
    /// </remarks>
    public static TaktDpapiUnprotectResult UnprotectDetailed(string? cipherBase64)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(cipherBase64))
        {
            Log.Error("DPAPI 解密：密文为空，无法得到配置密码");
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
            Log.Error(ex, "DPAPI 解密：密文不是合法 Base64 密文长度={Len}", text.Length);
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
    /// <param name="plainText">
    /// 明文。
    /// </param>
    /// <returns>
    /// Base64 密文；明文为空时返回空串。
    /// </returns>
    /// <remarks>
    /// 使用 DataProtectionScope.CurrentUser，无额外熵。
    /// </remarks>
    public static string Protect(string? plainText)
    {
        if (TaktStringHelper.IsNullOrEmpty(plainText))
            return string.Empty;

        var bytes = Encoding.UTF8.GetBytes(plainText);
        var cipher = ProtectedData.Protect(bytes, optionalEntropy: null, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(cipher);
    }
}

/// <summary>
/// DPAPI 解密结果。日志只使用 Status / CipherLength / PlainLength。
/// </summary>
/// <remarks>
/// Success 仅在 Status 为 Ok 时为 true。失败时 PlainText 为空串。
/// </remarks>
public sealed class TaktDpapiUnprotectResult
{
    /// <summary>
    /// 结论码。
    /// </summary>
    /// <remarks>
    /// Ok / MissingCipher / InvalidCipher / DecryptFailed / EmptyPlain。
    /// </remarks>
    public string Status { get; init; } = string.Empty;

    /// <summary>
    /// 明文。失败时为空。
    /// </summary>
    /// <remarks>
    /// 仅 Status 为 Ok 时有值。
    /// </remarks>
    public string PlainText { get; init; } = string.Empty;

    /// <summary>
    /// 密文长度。
    /// </summary>
    /// <remarks>
    /// 单位为字符数。密文缺失时为 0。
    /// </remarks>
    public int CipherLength { get; init; } = 0;

    /// <summary>
    /// 明文长度。
    /// </summary>
    /// <remarks>
    /// 等于 PlainText.Length。
    /// </remarks>
    public int PlainLength => PlainText.Length;

    /// <summary>
    /// 是否解密成功。
    /// </summary>
    /// <remarks>
    /// Status 等于 Ok 时为 true。
    /// </remarks>
    public bool Success => Status == "Ok";

    /// <summary>
    /// 成功结果。
    /// </summary>
    /// <param name="plain">
    /// 明文。
    /// </param>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// Status 为 Ok 的结果。
    /// </returns>
    /// <remarks>
    /// Status 写入 Ok。
    /// </remarks>
    public static TaktDpapiUnprotectResult Ok(string plain, int cipherLength)
        => new() { Status = "Ok", PlainText = plain, CipherLength = cipherLength };

    /// <summary>
    /// 密文缺失。
    /// </summary>
    /// <returns>
    /// Status 为 MissingCipher 的结果。
    /// </returns>
    /// <remarks>
    /// Status 写入 MissingCipher。
    /// </remarks>
    public static TaktDpapiUnprotectResult Missing()
        => new() { Status = "MissingCipher" };

    /// <summary>
    /// Base64 无效。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// Status 为 InvalidCipher 的结果。
    /// </returns>
    /// <remarks>
    /// Status 写入 InvalidCipher。
    /// </remarks>
    public static TaktDpapiUnprotectResult InvalidCipher(int cipherLength)
        => new() { Status = "InvalidCipher", CipherLength = cipherLength };

    /// <summary>
    /// DPAPI 解密失败。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// Status 为 DecryptFailed 的结果。
    /// </returns>
    /// <remarks>
    /// Status 写入 DecryptFailed。
    /// </remarks>
    public static TaktDpapiUnprotectResult DecryptFailed(int cipherLength)
        => new() { Status = "DecryptFailed", CipherLength = cipherLength };

    /// <summary>
    /// 解密成功但明文为空。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// Status 为 EmptyPlain 的结果。
    /// </returns>
    /// <remarks>
    /// Status 写入 EmptyPlain。
    /// </remarks>
    public static TaktDpapiUnprotectResult EmptyPlain(int cipherLength)
        => new() { Status = "EmptyPlain", CipherLength = cipherLength };
}
