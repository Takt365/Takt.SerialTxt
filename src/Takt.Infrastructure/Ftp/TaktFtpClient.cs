// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Ftp
// 文件名称：TaktFtpClient.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：按 SerialTxtFtpSetting 配置列出、下载、删除远端文件。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Text;
using System.Text.RegularExpressions;
using FluentFTP;
using FluentFTP.Exceptions;
using Serilog;
using Takt.Models.Options;

using Takt.Models.Ports;
using Takt.Models.Helpers;
using Takt.Models.Common;

namespace Takt.Infrastructure.Ftp;

/// <summary>
/// 列出并下载远程目录中的文件。数据连接、编码、重试取自配置。
/// </summary>
public sealed class TaktFtpClient : ITaktFtpClient
{
    /// <summary>
    /// 测试 FTP：连接、进入 RemoteRoot、按 FilePattern 列目录，不下载。
    /// </summary>
    public string TestConnection(TaktFtpOptions options)
    {
        Validate(options);
        return WithRetry(options, () =>
        {
            var rel = NormalizeDir(options.RemoteDir);
            using var client = Create(options);
            client.Connect();
            SetDirectory(client, rel, options.CreateRemoteDir);
            var names = client.GetListing()
                .Where(x => x.Type == FtpObjectType.File)
                .Select(x => NormalizeName(x.Name))
                .Where(x => x.Length > 0 && MatchesPattern(x, options.FilePattern))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            client.Disconnect();
            var msg = TaktUiRuntime.Fill(
                "ui.text.ftpconnectionsuccessfuloptionshostoptione5750a.success",
                ("options.Host", options.Host),
                ("options.Port", options.Port.ToString()),
                ("rel", rel),
                ("options.User", options.User),
                ("options.FilePattern", options.FilePattern),
                ("names.Length", names.Length.ToString()));
            Log.Information("{Message} 清单=[{List}]", msg, string.Join(", ", names));
            return msg;
        });
    }

    /// <summary>
    /// 列出远端目录中匹配 FilePattern 的文件名。
    /// </summary>
    public IReadOnlyList<string> ListFiles(TaktFtpOptions options)
    {
        Validate(options);
        return WithRetry(options, () =>
        {
            var rel = NormalizeDir(options.RemoteDir);
            using var client = Create(options);
            client.Connect();
            SetDirectory(client, rel, options.CreateRemoteDir);
            var names = client.GetListing()
                .Where(x => x.Type == FtpObjectType.File)
                .Select(x => NormalizeName(x.Name))
                .Where(x => x.Length > 0 && MatchesPattern(x, options.FilePattern))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToArray();
            Log.Information(
                "FTP 列目录成功 Host={Host} Dir={Dir} 文件数={Count} 清单=[{List}]",
                options.Host,
                rel,
                names.Length,
                string.Join(", ", names));
            return names;
        });
    }

    /// <summary>
    /// 下载远端文件到本地路径。
    /// </summary>
    public void Download(TaktFtpOptions options, string remoteFileName, string localPath)
    {
        Validate(options);
        WithRetry(options, () =>
        {
            var rel = NormalizeDir(options.RemoteDir);
            var remote = NormalizeName(remoteFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(localPath)!);
            if (File.Exists(localPath))
                File.Delete(localPath);
            using var client = Create(options);
            client.Connect();
            SetDirectory(client, rel, options.CreateRemoteDir);
            var status = client.DownloadFile(localPath, remote, FtpLocalExists.Overwrite, FtpVerify.None);
            if (status == FtpStatus.Failed || !File.Exists(localPath))
                throw new InvalidOperationException(TaktUiRuntime.Fill(
                    "ui.text.ftpdownloadfailedremote.error",
                    ("remote", remote)));
            Log.Information(
                "FTP 下载完成 远程={Remote} 本地={Local} 字节={Bytes}",
                remote,
                localPath,
                new FileInfo(localPath).Length);
            return true;
        });
    }

    /// <summary>
    /// 上传本地文件到远端目录，远程名取本地文件名。远程已存在则先删除再上传，强制覆盖。
    /// </summary>
    /// <returns>
    /// 远程原先已存在并已删除后覆盖上传则为 true；否则 false。
    /// </returns>
    public bool Upload(TaktFtpOptions options, string localPath)
    {
        Validate(options);
        return WithRetry(options, () =>
        {
            var rel = NormalizeDir(options.RemoteDir);
            var remote = NormalizeName(Path.GetFileName(localPath));
            if (!File.Exists(localPath))
                throw new FileNotFoundException("本地上传文件不存在。", localPath);

            using var client = Create(options);
            client.Connect();
            SetDirectory(client, rel, options.CreateRemoteDir);

            var existed = client.FileExists(remote);
            if (existed)
            {
                client.DeleteFile(remote);
                Log.Information("FTP 远程已存在，已删除后强制覆盖 Remote={Remote}", remote);
            }

            var status = client.UploadFile(
                localPath,
                remote,
                FtpRemoteExists.Overwrite,
                createRemoteDir: false,
                FtpVerify.None);
            if (status is FtpStatus.Failed or FtpStatus.Skipped)
                throw new InvalidOperationException(TaktUiRuntime.Fill(
                    "ui.text.ftpuploadfailedremotestatusstatus.error",
                    ("remote", remote),
                    ("status", status.ToString())));

            Log.Information(
                "FTP 上传完成 远程={Remote} 本地={Local} 字节={Bytes} 强制覆盖={Overwrote}",
                remote,
                localPath,
                new FileInfo(localPath).Length,
                existed);
            return existed;
        });
    }

    /// <summary>
    /// 删除远端文件。
    /// </summary>
    public void Delete(TaktFtpOptions options, string remoteFileName)
    {
        Validate(options);
        WithRetry(options, () =>
        {
            var rel = NormalizeDir(options.RemoteDir);
            var remote = NormalizeName(remoteFileName);
            using var client = Create(options);
            client.Connect();
            SetDirectory(client, rel, options.CreateRemoteDir);
            client.DeleteFile(remote);
            Log.Information("FTP 已删除远程文件 {Remote} Host={Host}", remote, options.Host);
            return true;
        });
    }

    private static FtpClient Create(TaktFtpOptions options)
    {
        var encryption = ParseEncryption(options.Encryption);
        var timeoutMs = Math.Max(1, options.TimeoutSeconds) * 1000;
        var config = new FtpConfig
        {
            EncryptionMode = encryption,
            DataConnectionType = ParseDataConnection(options.DataConnection),
            ValidateAnyCertificate = encryption != FtpEncryptionMode.None,
            ConnectTimeout = timeoutMs,
            ReadTimeout = timeoutMs,
            DataConnectionConnectTimeout = timeoutMs
        };
        var client = new FtpClient(options.Host.Trim(), options.User, options.Password, options.Port, config);
        client.Encoding = ResolveEncoding(options.Encoding);
        return client;
    }

    private static void SetDirectory(FtpClient client, string rel, bool createRemoteDir)
    {
        if (TrySetWorkingDirectory(client, rel))
            return;

        if (!createRemoteDir)
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.ftpremotedirectorydoesnotexistorisunavailablerel.message",
                ("rel", rel)));

        client.CreateDirectory(rel, force: true);
        if (!TrySetWorkingDirectory(client, rel))
            throw new InvalidOperationException(TaktUiRuntime.Fill(
                "ui.text.ftpremotedirectorystillunavailableaftercd23fa2.message",
                ("rel", rel)));
    }

    private static bool TrySetWorkingDirectory(FtpClient client, string rel)
    {
        try
        {
            client.SetWorkingDirectory(rel);
            return true;
        }
        catch (FtpCommandException)
        {
        }

        try
        {
            client.SetWorkingDirectory("/" + rel);
            return true;
        }
        catch (FtpCommandException)
        {
            return false;
        }
    }

    private static T WithRetry<T>(TaktFtpOptions options, Func<T> action)
    {
        var attempts = Math.Max(1, options.MaxAttempts);
        var delayMs = Math.Max(0, options.RetryDelaySeconds) * 1000;
        Exception? last = null;
        for (var i = 1; i <= attempts; i++)
        {
            try
            {
                return action();
            }
            catch (Exception ex)
            {
                last = ex;
                Log.Warning(ex, "FTP 操作失败 第 {Attempt}/{Max} 次", i, attempts);
                if (i < attempts && delayMs > 0)
                    Thread.Sleep(delayMs);
            }
        }

        throw new InvalidOperationException(
            "FTP 操作失败：" + (last?.Message ?? "未知错误"),
            last);
    }

    private static void Validate(TaktFtpOptions options)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(options.Host))
            throw new InvalidOperationException("FTP 主机不能为空。");
        if (TaktStringHelper.IsNullOrWhiteSpace(options.RemoteDir))
            throw new InvalidOperationException("FTP 远程目录不能为空。");
        if (options.Port is < 1 or > 65535)
            throw new InvalidOperationException("FTP 端口无效。");
    }

    private static string NormalizeDir(string path)
    {
        var s = path.Replace('\\', '/').Trim().Trim('/');
        while (s.Contains("//", StringComparison.Ordinal))
            s = s.Replace("//", "/", StringComparison.Ordinal);
        return s;
    }

    private static string NormalizeName(string name)
    {
        var s = name.Trim().Replace('\\', '/');
        var slash = s.LastIndexOf('/');
        return slash >= 0 ? s[(slash + 1)..].Trim() : s;
    }

    private static bool MatchesPattern(string name, string pattern)
    {
        return TaktRegexHelper.MatchesWildcard(name, pattern, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
    }

    private static FtpEncryptionMode ParseEncryption(string? raw)
    {
        return (raw ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "explicit" or "tls" or "ftps" => FtpEncryptionMode.Explicit,
            "implicit" => FtpEncryptionMode.Implicit,
            _ => FtpEncryptionMode.None
        };
    }

    private static FtpDataConnectionType ParseDataConnection(string? raw)
    {
        return (raw ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "active" or "port" => FtpDataConnectionType.PORT,
            "pasv" or "epsv" => FtpDataConnectionType.PASV,
            _ => FtpDataConnectionType.AutoPassive
        };
    }

    private static Encoding ResolveEncoding(string? raw)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(raw) || raw.Equals("utf-8", StringComparison.OrdinalIgnoreCase) || raw.Equals("utf8", StringComparison.OrdinalIgnoreCase))
            return Encoding.UTF8;
        try
        {
            return Encoding.GetEncoding(raw.Trim());
        }
        catch
        {
            return Encoding.UTF8;
        }
    }
}
