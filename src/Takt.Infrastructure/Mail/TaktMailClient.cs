// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.Mail
// 文件名称：TaktMailClient.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：用 MailKit 发信。SMTP 每次从程序目录 SerialTxtMail.xml 重新读取（/Root/Upload 与 /Root/ecn）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Text;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using Serilog;
using Takt.Infrastructure.Config;
using Takt.Models.Options;
using Takt.Models.Security;

using Takt.Models.Ports;
using Takt.Models.Helpers;

namespace Takt.Infrastructure.Mail;

/// <summary>
/// 用 MailKit 发信。SMTP 每次从程序目录 SerialTxtMail.xml 重新读取（/Root/Upload 与 /Root/ecn）。
/// </summary>
public sealed class TaktMailClient : ITaktMailClient
{
    /// <summary>
    /// 上传通知邮件页脚中的发件品牌。
    /// </summary>
    /// <remarks>
    /// 固定文案：DTA IT部 - DB成品序列号。
    /// </remarks>
    private const string UploadMailBrand = "DTA IT部 - DB成品序列号";

    /// <summary>
    /// 上传通知邮件主题前缀。
    /// </summary>
    /// <remarks>
    /// 固定文案：DB序列号。上传报告主题格式为 [DB序列号-文件名] 日期 上传报告，例如 [DB序列号-sndta.txt]。
    /// </remarks>
    private const string UploadMailSubjectBrand = "DB序列号";

    /// <summary>
    /// 每个文件上传成功后的完成报告。未配置时不发送。失败不抛出。
    /// </summary>
    /// <param name="remoteOverwritten">
    /// 远程已存在同名文件，已先删除再上传。
    /// </param>
    public string SendCompletion(
        string fileName,
        int rowCount,
        int inserted,
        int updated,
        TimeSpan elapsed,
        bool ftpUploaded = true,
        bool remoteOverwritten = false)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("完成通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var sentAt = DateTime.Now;
        var elapsedText = FormatElapsed(elapsed);
        var countText = rowCount.ToString("N0", CultureInfo.InvariantCulture);
        var syncLine = ftpUploaded
            ? "已同步至数据库。并上传完成。\r\n"
            : "已同步至数据库。\r\n";
        var overwriteLine = ftpUploaded && remoteOverwritten
            ? "FTP 说明：远程已存在同名文件，已先删除再上传（强制覆盖）。\r\n"
            : string.Empty;
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "以下数据表\r\n"
            + fileName + "（共 " + countText + " 条记录）的上传已完成。\r\n"
            + "新增 ：" + inserted.ToString(CultureInfo.InvariantCulture) + "笔\r\n"
            + "更新：" + updated.ToString(CultureInfo.InvariantCulture) + "笔\r\n"
            + syncLine
            + overwriteLine
            + "本次耗时：" + elapsedText + "。\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = FormatUploadReportSubject(fileName, sentAt);
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "处理完成通知");
    }

    /// <summary>
    /// FTP 连接失败：报错退出。Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendFtpConnectFailed(string detail, TimeSpan elapsed)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("FTP 连接失败通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var sentAt = DateTime.Now;
        var elapsedText = FormatElapsed(elapsed);
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "FTP 连接失败，本次任务已退出，未进行下载上传。\r\n"
            + "本次耗时：" + elapsedText + "。\r\n"
            + "\r\n"
            + "错误详情：\r\n"
            + (TaktStringHelper.IsNullOrWhiteSpace(detail) ? "（无）" : detail)
            + "\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " FTP 连接失败,"
            + elapsedText;
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "FTP 连接失败通知");
    }

    /// <summary>
    /// 备份压缩成功。定时/手工共用 Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendCompressSuccess(string triggerLabel, string backupDir, IReadOnlyList<string> zipFiles, TimeSpan elapsed)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("压缩成功通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var sentAt = DateTime.Now;
        var elapsedText = FormatElapsed(elapsed);
        var trigger = TaktStringHelper.IsNullOrWhiteSpace(triggerLabel) ? "压缩" : triggerLabel.Trim();
        var zipText = zipFiles is { Count: > 0 }
            ? string.Join("、", zipFiles)
            : "（无新生成 zip，该范围无待处理散文件）";
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "备份压缩已完成（" + trigger + "）。\r\n"
            + "备份目录：" + (TaktStringHelper.IsNullOrWhiteSpace(backupDir) ? "（未指定）" : backupDir) + "\r\n"
            + "生成文件：" + zipText + "\r\n"
            + "本次耗时：" + elapsedText + "。\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " 备份压缩成功（"
            + trigger
            + "）,"
            + elapsedText;
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "压缩成功通知");
    }

    /// <summary>
    /// 备份压缩失败。定时/手工共用 Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendCompressFailure(string triggerLabel, string backupDir, string detail, TimeSpan elapsed)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("压缩失败通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var sentAt = DateTime.Now;
        var elapsedText = FormatElapsed(elapsed);
        var trigger = TaktStringHelper.IsNullOrWhiteSpace(triggerLabel) ? "压缩" : triggerLabel.Trim();
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "备份压缩失败（" + trigger + "）。\r\n"
            + "备份目录：" + (TaktStringHelper.IsNullOrWhiteSpace(backupDir) ? "（未指定）" : backupDir) + "\r\n"
            + "本次耗时：" + elapsedText + "。\r\n"
            + "\r\n"
            + "错误详情：\r\n"
            + (TaktStringHelper.IsNullOrWhiteSpace(detail) ? "（无）" : detail)
            + "\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " 备份压缩失败（"
            + trigger
            + "）,"
            + elapsedText;
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "压缩失败通知");
    }

    /// <summary>
    /// 单文件下载/上传/备份过程出错。Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendProcessError(string fileName, string detail, TimeSpan elapsed)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("处理失败通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var reportName = ReportName(fileName);
        var sentAt = DateTime.Now;
        var elapsedText = FormatElapsed(elapsed);
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "文件处理失败：\r\n"
            + fileName + "（" + reportName + "）\r\n"
            + "本次耗时：" + elapsedText + "。\r\n"
            + "\r\n"
            + "错误详情：\r\n"
            + (TaktStringHelper.IsNullOrWhiteSpace(detail) ? "（无）" : detail)
            + "\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " "
            + reportName
            + "处理失败,"
            + elapsedText;
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "处理失败通知");
    }

    /// <summary>
    /// 远程目录为空：无任务可处理。定时/手工共用 Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendEmptyDirectory(int ftpElapsedMs, string ftpHost, string remoteDir)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("目录为空通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var sentAt = DateTime.Now;
        var host = (ftpHost ?? string.Empty).Trim();
        var dir = (remoteDir ?? string.Empty).Trim().Trim('/');
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "本次连接FTP（" + host + "）耗时：" + ftpElapsedMs.ToString(CultureInfo.InvariantCulture) + " 毫秒。\r\n"
            + "FTP服务器中" + dir + "为空，没有文件需要处理。\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " 目录为空通知";
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "目录为空通知");
    }

    /// <summary>
    /// 远程目录非空但缺少期望文件：该文件本次不处理。定时/手工共用 Upload 收件人。未配置时不发送。失败不抛出。
    /// </summary>
    public string SendMissingFile(string fileName, string remoteInventory)
    {
        var endpoint = TaktXmlConfig.LoadCompletion();
        if (!endpoint.IsConfigured)
        {
            Log.Information("缺文件通知邮件跳过：SerialTxtMail.xml 的 /Root/Upload 未配置完整");
            return string.Empty;
        }

        var reportName = ReportName(fileName);
        var sentAt = DateTime.Now;
        var body = endpoint.FormatToGreeting() + "\r\n" + "您好\r\n"
            + "\r\n"
            + "远程服务器目录中不存在该文件：\r\n"
            + fileName + "（" + reportName + "）\r\n"
            + "本次不处理。\r\n"
            + "\r\n"
            + "当前远程清单：\r\n"
            + (TaktStringHelper.IsNullOrWhiteSpace(remoteInventory) ? "（空）" : remoteInventory)
            + "\r\n"
            + "\r\n"
            + Footer(sentAt);

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        message.Subject = "[" + UploadMailBrand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " "
            + reportName
            + "文件不存在通知";
        message.Body = CreateTextBody(body, Encoding.UTF8);
        return Send(endpoint, message, "文件不存在通知");
    }

    /// <summary>
    /// 上传类通知邮件页脚。
    /// </summary>
    /// <param name="sentAt">
    /// 发送时间。
    /// </param>
    /// <returns>
    /// 联系方式、自动发送说明与版权行。
    /// </returns>
    /// <remarks>
    /// 自动发送与勿回复只写一处：此邮件由系统自动发送，请勿直接回复。
    /// </remarks>
    private static string Footer(DateTime sentAt)
        => "如有疑问，请联系。\r\n"
            + "邮件地址：" + UploadMailBrand + " [ itsup@teac.com.cn ]\r\n"
            + "内线：696\r\n"
            + "\r\n"
            + "此邮件由系统自动发送，请勿直接回复。\r\n"
            + "Copyright (c) " + sentAt.Year.ToString(CultureInfo.InvariantCulture) + " Takt\r\n"
            + TaktDateHelper.FormatDateTime(sentAt, CultureInfo.InvariantCulture) + "\r\n";

    private static string FormatElapsed(TimeSpan elapsed)
    {
        if (elapsed < TimeSpan.Zero)
            elapsed = TimeSpan.Zero;
        return ((int)elapsed.TotalHours).ToString(CultureInfo.InvariantCulture)
            + "小时"
            + elapsed.Minutes.ToString(CultureInfo.InvariantCulture)
            + "分"
            + elapsed.Seconds.ToString(CultureInfo.InvariantCulture)
            + "秒";
    }

    /// <summary>
    /// 生成上传报告主题。
    /// </summary>
    /// <param name="fileName">
    /// 具体文件名，例如 sndta.txt。
    /// </param>
    /// <param name="sentAt">
    /// 发送时间。
    /// </param>
    /// <returns>
    /// 形如 [DB序列号-sndta.txt] yyyy-MM-dd 上传报告 的主题。
    /// </returns>
    /// <remarks>
    /// 文件名保留扩展名；sndta.txt 对应主题中的 sndta.txt。
    /// </remarks>
    private static string FormatUploadReportSubject(string fileName, DateTime sentAt)
    {
        var fileKey = Path.GetFileName(fileName ?? string.Empty);
        var brand = TaktStringHelper.IsNullOrWhiteSpace(fileKey)
            ? UploadMailSubjectBrand
            : UploadMailSubjectBrand + "-" + fileKey;
        return "[" + brand + "] "
            + TaktDateHelper.FormatDate(sentAt, CultureInfo.InvariantCulture)
            + " 上传报告";
    }

    private static string ReportName(string fileName)
    {
        var name = Path.GetFileName(fileName);
        if (name.Equals("sndta.txt", StringComparison.OrdinalIgnoreCase))
            return "成品序号";
        if (name.Equals("order.accdb", StringComparison.OrdinalIgnoreCase))
            return "工单";
        if (name.Equals("serial.accdb", StringComparison.OrdinalIgnoreCase))
            return "工单序列号";
        if (name.Equals("st.accdb", StringComparison.OrdinalIgnoreCase))
            return "标准工时";
        if (name.Equals("item.accdb", StringComparison.OrdinalIgnoreCase))
            return "工厂物料";
        if (name.Equals("model.accdb", StringComparison.OrdinalIgnoreCase))
            return "机种仕向";
        if (name.Equals("ec.accdb", StringComparison.OrdinalIgnoreCase))
            return "主设变";
        if (name.Equals("ec_sub.accdb", StringComparison.OrdinalIgnoreCase))
            return "次设变";
        return Path.GetFileNameWithoutExtension(name);
    }

    /// <summary>
    /// 设变新增通知。
    /// </summary>
    /// <param name="subjectCodes">
    /// 到当前行止已读到的设变号，分号分隔。
    /// </param>
    /// <returns>
    /// 成功返回空串；失败返回原因。
    /// </returns>
    /// <remarks>
    /// 正文写入设变号。自动发送与勿回复只写一处。
    /// </remarks>
    public string SendNewEcn(string subjectCodes)
    {
        var endpoint = TaktXmlConfig.LoadEcnNew();
        if (!endpoint.IsConfigured)
        {
            Log.Information("设变新增通知邮件跳过：SerialTxtMail.xml 的 /Root/ecn 未配置完整");
            return "设变新增通知邮件未发送：未配置 SMTP。";
        }

        var codes = TaktStringHelper.IsNullOrWhiteSpace(subjectCodes) ? "（无）" : subjectCodes.Trim().TrimEnd(';');
        var sentAt = DateTime.Now;
        var body = endpoint.FormatToGreeting() + "\r\n"
            + "\r\n"
            + "此设变技术部门未处理。\r\n"
            + "设变号：" + codes + "\r\n"
            + "请贵部门担当者及时处理为盼。\r\n"
            + "\r\n"
            + "よろしくお願いいたします。\r\n"
            + "\r\n"
            + "「设变数据库系统\r\n"
            + TaktDateHelper.FormatDateTime(sentAt, CultureInfo.InvariantCulture)
            + "」\r\n"
            + "此邮件由系统自动发送，请勿直接回复。\r\n";

        var message = new MimeMessage();
        message.From.Add(CreateMailbox(endpoint.FromAddress, endpoint.FromName));
        foreach (var to in endpoint.ToRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.To.Add(CreateMailbox(to.Address, to.Name));
        foreach (var cc in endpoint.CcRecipients.Where(x => !string.IsNullOrWhiteSpace(x.Address)))
            message.Cc.Add(CreateMailbox(cc.Address, cc.Name));
        message.Subject = "[设变数据库系统] "
            + TaktDateHelper.FormatDate(DateTime.Now, CultureInfo.InvariantCulture)
            + " 您有新的设变请及时处理";
        message.Body = CreateTextBody(body, Encoding.UTF8);
        message.XPriority = XMessagePriority.Low;
        return Send(endpoint, message, "设变新增通知");
    }

    private static string Send(TaktSmtpEndpoint endpoint, MimeMessage message, string kind)
    {
        var host = (endpoint.Host ?? string.Empty).Trim();
        var user = TaktStringHelper.IsNullOrWhiteSpace(endpoint.UserName)
            ? (endpoint.FromAddress ?? string.Empty).Trim()
            : endpoint.UserName.Trim();
        var password = endpoint.Password ?? string.Empty;
        var security = ParseSecurity(endpoint.Security, endpoint.Port);
        var pwdStatus = TaktStringHelper.IsNullOrWhiteSpace(endpoint.PasswordLoadStatus)
            ? (password.Length > 0 ? "Ok" : "Unknown")
            : endpoint.PasswordLoadStatus;

        Log.Information(
            "邮件发送诊断: 类型={Kind} SMTP={Smtp}:{Port} Security={Security} From={From} 用户{User} PasswordLoad={PwdStatus} 密文长度={CipherLen} 明文长度={PwdLen} 收件人={To} 主题={Subject}",
            kind,
            host,
            endpoint.Port,
            security,
            endpoint.FromAddress,
            user,
            pwdStatus,
            endpoint.PasswordCipherLength,
            password.Length,
            endpoint.ToAddress,
            message.Subject);

        if (TaktStringHelper.IsNullOrWhiteSpace(host))
            return Fail(kind, "配置错误：SMTP Server 未配置。");
        if (TaktStringHelper.IsNullOrWhiteSpace(user))
            return Fail(kind, "配置错误：SMTP 用户未配置。");

        if (pwdStatus is "MissingCipher" or "InvalidCipher" or "DecryptFailed" or "EmptyPlain"
            || password.Length == 0)
        {
            var reason = pwdStatus switch
            {
                "MissingCipher" => "本地密码错误：SerialTxtMail.xml 未配置 PasswordEncrypted。",
                "InvalidCipher" => "本地密码错误：PasswordEncrypted 不是合法 DPAPI Base64。",
                "DecryptFailed" => "本地密码错误：DPAPI 解密失败。当前 Windows 用户解不开该密文，请用运行本程序的同一用户执行 pwd\\protect-pwd.bat 重写。",
                "EmptyPlain" => "本地密码错误：DPAPI 解密成功但明文为空。",
                _ => "本地密码错误：解密后密码为空。"
            };
            Log.Error("邮件发送诊断: 结论={Reason} PasswordLoad={PwdStatus} 明文长度={PwdLen}", reason, pwdStatus, password.Length);
            return Fail(kind, reason);
        }

        Log.Information(
            "邮件发送诊断: 本地密码已就绪 PasswordLoad=Ok 明文长度={PwdLen}。接下来连接 SMTP 并做认证。",
            password.Length);

        using var client = new SmtpClient();
        var stage = "Connect";
        try
        {
            client.Timeout = Math.Max(1, endpoint.TimeoutSeconds) * 1000;
            client.CheckCertificateRevocation = false;

            // MailKit：465 用 SslOnConnect；587 用 StartTls。先 Connect，再改 AuthenticationMechanisms。
            client.Connect(host, endpoint.Port, security);
            Log.Information(
                "邮件发送诊断: Connect 成功 IsSecure={Secure} IsAuthenticated={Authed} Capabilities={Caps}",
                client.IsSecure,
                client.IsAuthenticated,
                client.Capabilities);

            client.AuthenticationMechanisms.Remove("XOAUTH2");
            client.AuthenticationMechanisms.Remove("NTLM");
            client.AuthenticationMechanisms.Remove("GSSAPI");
            Log.Information(
                "邮件发送诊断: 认证机制=[{Mech}]",
                string.Join(", ", client.AuthenticationMechanisms));

            stage = "Authenticate";
            if (!client.IsAuthenticated)
                client.Authenticate(user, password);
            Log.Information("邮件发送诊断: Authenticate 成功 用户{User}", user);

            stage = "Send";
            client.Send(message);
            Log.Information("邮件发送: 类型={Kind} 结果=成功 收件人={To}", kind, endpoint.ToAddress);
            return string.Empty;
        }
        catch (AuthenticationException ex)
        {
            var smtp = FindSmtpCommand(ex);
            var code = smtp?.StatusCode.ToString() ?? "无";
            var smtpText = smtp?.Message ?? ex.Message;
            var reason =
                "认证密码错误：本地密码已解密成功（明文长度="
                + password.Length
                + "），但 SMTP 服务器拒绝认证。"
                + " 阶段=" + stage
                + " 用户" + user
                + " SMTP=" + host + ":" + endpoint.Port
                + " Security=" + security
                + " 状态码=" + code
                + " 服务器返回=" + smtpText
                + "。结论：不是 DPAPI/本地解密失败，是服务器认为账号或密码不正确。";
            Log.Error(
                ex,
                "邮件发送诊断: 结论=认证密码错误 PasswordLoad={PwdStatus} 明文长度={PwdLen} 用户{User} SMTP={Smtp}:{Port} Security={Security} StatusCode={Code} 服务器返回={SmtpMsg}",
                pwdStatus,
                password.Length,
                user,
                host,
                endpoint.Port,
                security,
                code,
                smtpText);
            return Fail(kind, TaktSecretSanitizer.Mask(reason));
        }
        catch (Exception ex)
        {
            var reason =
                "连接或发送失败（不是认证阶段的密码判定）。阶段="
                + stage
                + " SMTP=" + host + ":" + endpoint.Port
                + " Security=" + security
                + " 异常=" + ex.GetType().Name
                + " 消息=" + ex.Message;
            Log.Error(
                ex,
                "邮件发送诊断: 结论=连接或发送失败 阶段={Stage} SMTP={Smtp}:{Port} Security={Security} 用户{User} PasswordLoad={PwdStatus} 明文长度={PwdLen}",
                stage,
                host,
                endpoint.Port,
                security,
                user,
                pwdStatus,
                password.Length);
            return Fail(kind, TaktSecretSanitizer.Mask(reason));
        }
        finally
        {
            if (client.IsConnected)
                client.Disconnect(true);
        }
    }

    private static string Fail(string kind, string reason)
    {
        Log.Error("邮件发送: 类型={Kind} 结果=失败 {Reason}", kind, reason);
        return kind + "邮件发送失败：" + reason;
    }

    private static SmtpCommandException? FindSmtpCommand(Exception ex)
    {
        for (var cur = ex; cur is not null; cur = cur.InnerException)
        {
            if (cur is SmtpCommandException smtp)
                return smtp;
        }

        return null;
    }

    /// <summary>
    /// 解析加密方式；Port=465 且未配时默认 SslOnConnect，Port=587 默认 StartTls。
    /// </summary>
    private static SecureSocketOptions ParseSecurity(string value, int port)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return port == 465 ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;

        if (value.Equals("None", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.None;
        if (value.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.Auto;
        if (value.Equals("StartTls", StringComparison.OrdinalIgnoreCase)
            || value.Equals("TLS", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.StartTls;
        if (value.Equals("SslOnConnect", StringComparison.OrdinalIgnoreCase)
            || value.Equals("SSL", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Ssl", StringComparison.OrdinalIgnoreCase))
            return SecureSocketOptions.SslOnConnect;

        throw new InvalidOperationException("不支持的 SMTP 加密方式：" + value);
    }

    private static MailboxAddress CreateMailbox(string address, string name)
    {
        var addr = (address ?? string.Empty).Trim();
        var display = TaktStringHelper.IsNullOrWhiteSpace(name) ? addr : name.Trim();
        return new MailboxAddress(Encoding.UTF8, display, addr);
    }

    private static MimeEntity CreateTextBody(string text, Encoding encoding)
    {
        var builder = new BodyBuilder
        {
            TextBody = text ?? string.Empty
        };
        // BodyBuilder 默认 UTF-8；encoding 参数保留与调用方一致（当前均为 UTF8）。
        _ = encoding;
        return builder.ToMessageBody();
    }
}
