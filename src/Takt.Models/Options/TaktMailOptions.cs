// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktMailOptions.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialTxtMail.xml 邮件端点模型（Upload / Ecn）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Models.Options;

/// <summary>
/// 邮件配置集合。
/// </summary>
public sealed class TaktMailOptions
{
    /// <summary>
    /// 配置节名称。
    /// </summary>
    /// <remarks>
    /// 取值：Mail。
    /// </remarks>
    public const string SectionName = "Mail";

    /// <summary>
    /// 每个文件上传成功后的完成通知。
    /// </summary>
    /// <remarks>
    /// 对应 SerialTxtMail.xml /Root/Upload。
    /// </remarks>
    public TaktSmtpEndpoint Completion { get; set; } = new();

    /// <summary>
    /// ec.accdb 新增设变时的通知。
    /// </summary>
    /// <remarks>
    /// 对应 SerialTxtMail.xml /Root/Ecn。
    /// </remarks>
    public TaktSmtpEndpoint EcnNew { get; set; } = new();
}

/// <summary>
/// 一个 SMTP 发信端点。对应 Upload / Ecn。
/// </summary>
public sealed class TaktSmtpEndpoint
{
    /// <summary>
    /// SMTP 主机。对应 Smtp/@Server。
    /// </summary>
    public string Host { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 端口。对应 Smtp/@Port。
    /// </summary>
    /// <remarks>
    /// 默认 587。
    /// </remarks>
    public int Port { get; set; } = 587;

    /// <summary>
    /// SMTP 加密方式。对应 Smtp/@Encryption。
    /// </summary>
    /// <remarks>
    /// None / Auto / StartTls / SslOnConnect。默认 StartTls。
    /// </remarks>
    public string Security { get; set; } = "StartTls";

    /// <summary>
    /// 连接超时秒数。对应 Smtp/@TimeoutSeconds。
    /// </summary>
    /// <remarks>
    /// 默认 30。
    /// </remarks>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// 发件人地址。对应 Sender/@Address。
    /// </summary>
    public string FromAddress { get; set; } = string.Empty;

    /// <summary>
    /// 发件人显示名。对应 Sender/@Name。
    /// </summary>
    public string FromName { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 认证用户。对应 Sender/@UserName；空则用 FromAddress。
    /// </summary>
    public string UserName { get; set; } = string.Empty;

    /// <summary>
    /// SMTP 认证密码（已解密明文）。
    /// </summary>
    /// <remarks>
    /// 来自 Sender/@PasswordEncrypted 的 Windows DPAPI（CurrentUser）解密结果。
    /// </remarks>
    public string Password { get; set; } = string.Empty;

    /// <summary>
    /// 密码加载结论。
    /// </summary>
    /// <remarks>
    /// Ok / MissingCipher / InvalidCipher / DecryptFailed / EmptyPlain。
    /// </remarks>
    public string PasswordLoadStatus { get; set; } = string.Empty;

    /// <summary>
    /// PasswordEncrypted 密文长度。0 表示未配置。
    /// </summary>
    public int PasswordCipherLength { get; set; } = 0;

    /// <summary>
    /// 收件人列表。对应 Recipients/To/Add。上传报告只用 To。
    /// </summary>
    public List<TaktMailAddress> ToRecipients { get; set; } = [];

    /// <summary>
    /// 抄送列表。对应 Recipients/Cc/Add。设变通知可用。
    /// </summary>
    public List<TaktMailAddress> CcRecipients { get; set; } = [];

    /// <summary>
    /// 日志用：To 地址逗号拼接。
    /// </summary>
    public string ToAddress
        => string.Join(",", ToRecipients.Select(x => x.Address).Where(x => !string.IsNullOrWhiteSpace(x)));

    /// <summary>
    /// 正文称呼：To 的 Name（空则用 Address），多个用顿号连接。
    /// </summary>
    /// <returns>
    /// 称呼文本。
    /// </returns>
    public string FormatToGreeting()
    {
        var greeting = string.Join(
            "、",
            ToRecipients
                .Where(x => !string.IsNullOrWhiteSpace(x.Address))
                .Select(x => string.IsNullOrWhiteSpace(x.Name) ? x.Address.Trim() : x.Name.Trim()));
        return TaktStringHelper.IsNullOrWhiteSpace(greeting) ? "收件人" : greeting;
    }

    /// <summary>
    /// 配置主题模板。完成报告主题仍由程序按文件生成。
    /// </summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>
    /// 是否具备发信所需最小配置。
    /// </summary>
    public bool IsConfigured
        => !TaktStringHelper.IsNullOrWhiteSpace(Host)
           && !TaktStringHelper.IsNullOrWhiteSpace(FromAddress)
           && ToRecipients.Any(x => !string.IsNullOrWhiteSpace(x.Address));
}

/// <summary>
/// 邮件地址项。对应 Recipients/*/Add。
/// </summary>
public sealed class TaktMailAddress
{
    /// <summary>
    /// 邮件地址。
    /// </summary>
    public string Address { get; set; } = string.Empty;

    /// <summary>
    /// 显示名。
    /// </summary>
    public string Name { get; set; } = string.Empty;
}
