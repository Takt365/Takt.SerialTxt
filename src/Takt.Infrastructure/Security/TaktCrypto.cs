// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Security
// 文件名称：TaktCrypto.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：用 BouncyCastle.Cryptography 处理 SMTP 以外的加减密与安全随机数。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Text;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using Serilog;

namespace Takt.Infrastructure.Security;

/// <summary>
/// BouncyCastle 加解密。
/// </summary>
/// <remarks>
/// SMTP / FTP 的 PasswordEncrypted 不走本类，必须由 TaktDpapi 按 Windows DPAPI 解密。
/// 本类密文格式：BC1: + Base64(12 字节 nonce + 密文与 16 字节 tag)。
/// 密钥文件：LocalApplicationData\Takt\SerialTxt\TaktCrypto.key，32 字节。
/// </remarks>
public static class TaktCrypto
{
    /// <summary>
    /// 新密文前缀。
    /// </summary>
    /// <remarks>
    /// 取值：BC1:。
    /// </remarks>
    private const string Prefix = "BC1:";

    /// <summary>
    /// AES-256 密钥字节数。
    /// </summary>
    /// <remarks>
    /// 取值：32。
    /// </remarks>
    private const int KeySize = 32;

    /// <summary>
    /// AES-GCM nonce 字节数。
    /// </summary>
    /// <remarks>
    /// 取值：12。
    /// </remarks>
    private const int NonceSize = 12;

    /// <summary>
    /// AES-GCM 认证标签位数。
    /// </summary>
    /// <remarks>
    /// 取值：128。
    /// </remarks>
    private const int TagBits = 128;

    private static readonly object KeyGate = new();
    private static readonly SecureRandom Random = new();
    private static byte[]? _key;

    /// <summary>
    /// 解密 BC1 密文。空或失败返回空串。
    /// </summary>
    /// <param name="cipherText">
    /// 密文原文。
    /// </param>
    /// <returns>
    /// 明文；失败时为空串。
    /// </returns>
    public static string Unprotect(string? cipherText)
        => UnprotectDetailed(cipherText).PlainText;

    /// <summary>
    /// 解密并区分：密文缺失、格式无效、解密失败、明文为空、成功。
    /// </summary>
    /// <param name="cipherText">
    /// 密文原文。
    /// </param>
    /// <returns>
    /// 解密结果。日志只使用 Status / CipherLength / PlainLength。
    /// </returns>
    public static TaktCryptoUnprotectResult UnprotectDetailed(string? cipherText)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(cipherText))
        {
            Log.Error("BouncyCastle 解密：密文为空");
            return TaktCryptoUnprotectResult.Missing();
        }

        var text = cipherText.Trim();
        if (text.StartsWith(Prefix, StringComparison.Ordinal))
            return UnprotectBc(text);

        Log.Error("BouncyCastle 解密：密文不是 BC1 格式 密文长度={Len}", text.Length);
        return TaktCryptoUnprotectResult.InvalidCipher(text.Length);
    }

    /// <summary>
    /// 用 BouncyCastle AES-GCM 加密为 BC1: Base64 密文。
    /// </summary>
    /// <param name="plainText">
    /// 明文。
    /// </param>
    /// <returns>
    /// 密文；空明文返回空串。
    /// </returns>
    public static string Protect(string? plainText)
    {
        if (TaktStringHelper.IsNullOrEmpty(plainText))
            return string.Empty;

        var nonce = new byte[NonceSize];
        Random.NextBytes(nonce);
        var input = Encoding.UTF8.GetBytes(plainText);
        var cipher = new GcmBlockCipher(new AesEngine());
        cipher.Init(true, new AeadParameters(new KeyParameter(LoadKey()), TagBits, nonce));
        var output = new byte[cipher.GetOutputSize(input.Length)];
        var len = cipher.ProcessBytes(input, 0, input.Length, output, 0);
        len += cipher.DoFinal(output, len);
        var packed = new byte[NonceSize + len];
        Buffer.BlockCopy(nonce, 0, packed, 0, NonceSize);
        Buffer.BlockCopy(output, 0, packed, NonceSize, len);
        return Prefix + Convert.ToBase64String(packed);
    }

    /// <summary>
    /// 填充加密安全随机字节。
    /// </summary>
    /// <param name="buffer">
    /// 目标缓冲区。
    /// </param>
    public static void NextBytes(byte[] buffer)
    {
        ArgumentNullException.ThrowIfNull(buffer);
        Random.NextBytes(buffer);
    }

    /// <summary>
    /// 解密 BC1 密文。
    /// </summary>
    /// <param name="text">
    /// 带 BC1: 前缀的密文。
    /// </param>
    /// <returns>
    /// 解密结果。
    /// </returns>
    private static TaktCryptoUnprotectResult UnprotectBc(string text)
    {
        byte[] packed;
        try
        {
            packed = Convert.FromBase64String(text[Prefix.Length..]);
        }
        catch (FormatException ex)
        {
            Log.Error(ex, "BouncyCastle 解密：BC1 密文不是合法 Base64 密文长度={Len}", text.Length);
            return TaktCryptoUnprotectResult.InvalidCipher(text.Length);
        }

        if (packed.Length <= NonceSize)
        {
            Log.Error("BouncyCastle 解密：BC1 密文长度不足 密文长度={Len}", text.Length);
            return TaktCryptoUnprotectResult.InvalidCipher(text.Length);
        }

        try
        {
            var nonce = packed[..NonceSize];
            var body = packed[NonceSize..];
            var cipher = new GcmBlockCipher(new AesEngine());
            cipher.Init(false, new AeadParameters(new KeyParameter(LoadKey()), TagBits, nonce));
            var output = new byte[cipher.GetOutputSize(body.Length)];
            var len = cipher.ProcessBytes(body, 0, body.Length, output, 0);
            len += cipher.DoFinal(output, len);
            var value = Encoding.UTF8.GetString(output, 0, len);
            if (value.Length == 0)
            {
                Log.Error("BouncyCastle 解密成功但明文为空 密文长度={Len}", text.Length);
                return TaktCryptoUnprotectResult.EmptyPlain(text.Length);
            }

            Log.Information("BouncyCastle 解密成功 密文长度={CipherLen} 明文长度={PlainLen}", text.Length, value.Length);
            return TaktCryptoUnprotectResult.Ok(value, text.Length);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "BouncyCastle 解密失败 密文长度={Len}", text.Length);
            return TaktCryptoUnprotectResult.DecryptFailed(text.Length);
        }
    }

    /// <summary>
    /// 读取或生成本机 AES-256 密钥。
    /// </summary>
    /// <returns>
    /// 32 字节密钥。
    /// </returns>
    private static byte[] LoadKey()
    {
        lock (KeyGate)
        {
            if (_key is not null)
                return _key;

            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Takt",
                "SerialTxt");
            Directory.CreateDirectory(dir);
            var path = Path.Combine(dir, "TaktCrypto.key");
            if (File.Exists(path))
            {
                var existing = File.ReadAllBytes(path);
                if (existing.Length == KeySize)
                {
                    _key = existing;
                    return _key;
                }
            }

            var created = new byte[KeySize];
            Random.NextBytes(created);
            File.WriteAllBytes(path, created);
            _key = created;
            return _key;
        }
    }
}

/// <summary>
/// BouncyCastle 解密结果。日志只使用 Status / CipherLength / PlainLength。
/// </summary>
public sealed class TaktCryptoUnprotectResult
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
    public string PlainText { get; init; } = string.Empty;

    /// <summary>
    /// 密文长度。
    /// </summary>
    public int CipherLength { get; init; } = 0;

    /// <summary>
    /// 明文长度。
    /// </summary>
    public int PlainLength => PlainText.Length;

    /// <summary>
    /// 是否解密成功。
    /// </summary>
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
    /// 成功结果。
    /// </returns>
    public static TaktCryptoUnprotectResult Ok(string plain, int cipherLength)
        => new() { Status = "Ok", PlainText = plain, CipherLength = cipherLength };

    /// <summary>
    /// 密文缺失。
    /// </summary>
    /// <returns>
    /// 缺失结果。
    /// </returns>
    public static TaktCryptoUnprotectResult Missing()
        => new() { Status = "MissingCipher" };

    /// <summary>
    /// 密文格式无效。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// 无效结果。
    /// </returns>
    public static TaktCryptoUnprotectResult InvalidCipher(int cipherLength)
        => new() { Status = "InvalidCipher", CipherLength = cipherLength };

    /// <summary>
    /// 解密失败。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// 失败结果。
    /// </returns>
    public static TaktCryptoUnprotectResult DecryptFailed(int cipherLength)
        => new() { Status = "DecryptFailed", CipherLength = cipherLength };

    /// <summary>
    /// 明文为空。
    /// </summary>
    /// <param name="cipherLength">
    /// 密文长度。
    /// </param>
    /// <returns>
    /// 空明文结果。
    /// </returns>
    public static TaktCryptoUnprotectResult EmptyPlain(int cipherLength)
        => new() { Status = "EmptyPlain", CipherLength = cipherLength };
}
