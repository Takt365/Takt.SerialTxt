// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktFtpOptions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialTxtFtpSetting.xml FTP 配置模型。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Options;

/// <summary>
/// FTP 配置。对应 SerialTxtFtpSetting.xml /Root/Ftp。
/// </summary>
public sealed class TaktFtpOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    /// <remarks>
    /// 取值：Ftp。
    /// </remarks>
    public const string SectionName = "Ftp";

    /// <summary>
    /// 主机。对应 Server/@Host。
    /// </summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// 端口。对应 Server/@Port。
    /// </summary>
    /// <remarks>
    /// 默认 21。
    /// </remarks>
    public int Port { get; set; } = 21;

    /// <summary>
    /// None / Explicit / Implicit。对应 Server/@Encryption。
    /// </summary>
    public string Encryption { get; set; } = "Explicit";

    /// <summary>
    /// Passive / Active。对应 Server/@DataConnection。
    /// </summary>
    /// <remarks>
    /// 默认 Passive。
    /// </remarks>
    public string DataConnection { get; set; } = "Passive";

    /// <summary>
    /// 超时秒数。对应 Server/@TimeoutSeconds。
    /// </summary>
    /// <remarks>
    /// 默认 60。
    /// </remarks>
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>
    /// 字符编码名。对应 Server/@Encoding。
    /// </summary>
    /// <remarks>
    /// 默认 utf-8。
    /// </remarks>
    public string Encoding { get; set; } = "utf-8";

    /// <summary>
    /// 用户名。对应 Credentials/@UserName。
    /// </summary>
    public string User { get; set; } = string.Empty;

    /// <summary>
    /// 密码明文。
    /// </summary>
    /// <remarks>
    /// 由 PasswordEncrypted 经 Windows DPAPI（CurrentUser）解密。
    /// </remarks>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 远程根目录。对应 Paths/@RemoteRoot。
    /// </summary>
    public string RemoteDir { get; set; } = "/DTA_SerialData";

    /// <summary>
    /// 是否创建远端目录。对应 Paths/@CreateRemoteDir。
    /// </summary>
    /// <remarks>
    /// 默认 false（只校验不创建）。
    /// </remarks>
    public bool CreateRemoteDir { get; set; }

    /// <summary>
    /// 远端文件匹配。对应 Paths/@FilePattern。
    /// </summary>
    /// <remarks>
    /// 默认 sndta.txt。
    /// </remarks>
    public string FilePattern { get; set; } = "sndta.txt";

    /// <summary>
    /// 最大尝试次数。对应 Retry/@MaxAttempts。
    /// </summary>
    /// <remarks>
    /// 默认 3。
    /// </remarks>
    public int MaxAttempts { get; set; } = 3;

    /// <summary>
    /// 重试间隔秒。对应 Retry/@RetryDelaySeconds。
    /// </summary>
    /// <remarks>
    /// 默认 5。
    /// </remarks>
    public int RetryDelaySeconds { get; set; } = 5;
}
