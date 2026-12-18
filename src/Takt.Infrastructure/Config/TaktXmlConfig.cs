// ========================================
// 项目名称：节拍·Takt.MesAccdb
// 命名空间：Takt.Infrastructure.Config
// 文件名称：TaktXmlConfig.cs
// 创建时间：2026-12-15
// 创建人：Takt365(Cursor AI)
// 功能描述：从程序目录读取 SerialTxtFtpSetting（FTP）、SerialTxtMail（邮件）与 SerialTxtTask（定时）XML。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Xml;
using Serilog;
using Takt.Infrastructure.Security;
using Takt.Models.Options;

namespace Takt.Infrastructure.Config;

/// <summary>
/// 从程序目录读取独立 XML。每次调用都重新加载，改文件后不必重启。
/// </summary>
/// <remarks>
/// <c>SerialTxtFtpSetting.xml</c>：/Root/Ftp（Server / Credentials / Paths / Retry）。<br/>
/// <c>SerialTxtMail.xml</c>：共用 /Root/Smtp；上传完成 /Root/Upload；设变提醒 /Root/ecn。<br/>
/// <c>SerialTxtTask.xml</c>：/Root/Task（Mode / Date / Time / WeekDays / MonthDay）。
/// </remarks>
public static class TaktXmlConfig
{
    /// <summary>FTP 配置文件名。</summary>
    public const string FtpSettingFileName = "SerialTxtFtpSetting.xml";

    /// <summary>邮件配置文件名（上传完成 + 设变提醒）。</summary>
    public const string MailFileName = "SerialTxtMail.xml";

    /// <summary>定时任务配置文件名。</summary>
    public const string TaskFileName = "SerialTxtTask.xml";

    /// <summary>下载/备份目录记忆文件名。</summary>
    public const string DirsFileName = "SerialTxtDirs.xml";

    /// <summary>SerialTxtFtpSetting.xml 的程序目录绝对路径。</summary>
    public static string FtpSettingPath
        => Path.Combine(AppContext.BaseDirectory, FtpSettingFileName);

    /// <summary>SerialTxtMail.xml 的程序目录绝对路径。</summary>
    public static string MailPath
        => Path.Combine(AppContext.BaseDirectory, MailFileName);

    /// <summary>SerialTxtTask.xml 的程序目录绝对路径。</summary>
    public static string TaskPath
        => Path.Combine(AppContext.BaseDirectory, TaskFileName);

    /// <summary>SerialTxtDirs.xml 的程序目录绝对路径。</summary>
    public static string DirsPath
        => Path.Combine(AppContext.BaseDirectory, DirsFileName);

    /// <summary>
    /// 读取 FTP 配置（SerialTxtFtpSetting.xml /Root/Ftp）。文件不存在时抛出。
    /// </summary>
    public static TaktFtpOptions LoadFtp()
    {
        var path = FtpSettingPath;
        if (!File.Exists(path))
            throw new FileNotFoundException(
                "未找到 FTP 配置文件。请把 SerialTxtFtpSetting.xml 放到程序目录。",
                path);

        const string server = "/Root/Ftp/Server";
        const string credentials = "/Root/Ftp/Credentials";
        const string paths = "/Root/Ftp/Paths";
        const string retry = "/Root/Ftp/Retry";

        var portText = Read(path, server, "Port");
        var port = 21;
        if (!string.IsNullOrWhiteSpace(portText) && int.TryParse(portText.Trim(), out var parsedPort) && parsedPort is > 0 and <= 65535)
            port = parsedPort;

        var timeoutText = Read(path, server, "TimeoutSeconds");
        var timeout = 60;
        if (!string.IsNullOrWhiteSpace(timeoutText) && int.TryParse(timeoutText.Trim(), out var parsedTimeout) && parsedTimeout > 0)
            timeout = parsedTimeout;

        var maxAttemptsText = Read(path, retry, "MaxAttempts");
        var maxAttempts = 3;
        if (!string.IsNullOrWhiteSpace(maxAttemptsText) && int.TryParse(maxAttemptsText.Trim(), out var parsedAttempts) && parsedAttempts > 0)
            maxAttempts = parsedAttempts;

        var retryDelayText = Read(path, retry, "RetryDelaySeconds");
        var retryDelay = 5;
        if (!string.IsNullOrWhiteSpace(retryDelayText) && int.TryParse(retryDelayText.Trim(), out var parsedDelay) && parsedDelay >= 0)
            retryDelay = parsedDelay;

        var createRemote = Read(path, paths, "CreateRemoteDir");
        var createRemoteDir = createRemote.Equals("true", StringComparison.OrdinalIgnoreCase)
            || createRemote.Equals("1", StringComparison.OrdinalIgnoreCase);

        return new TaktFtpOptions
        {
            Host = Read(path, server, "Host"),
            Port = port,
            Encryption = FirstNonEmpty(Read(path, server, "Encryption"), "Explicit"),
            DataConnection = FirstNonEmpty(Read(path, server, "DataConnection"), "Passive"),
            TimeoutSeconds = timeout,
            Encoding = FirstNonEmpty(Read(path, server, "Encoding"), "utf-8"),
            User = Read(path, credentials, "UserName"),
            Password = TaktDpapi.Unprotect(Read(path, credentials, "PasswordEncrypted")),
            RemoteDir = FirstNonEmpty(Read(path, paths, "RemoteRoot"), "/DTA_SerialData"),
            CreateRemoteDir = createRemoteDir,
            FilePattern = FirstNonEmpty(Read(path, paths, "FilePattern"), "sndta.txt"),
            MaxAttempts = maxAttempts,
            RetryDelaySeconds = retryDelay
        };
    }

    /// <summary>
    /// 读取定时任务。文件不存在，或 Mode / Date / Time 为空时，视为尚未保存。
    /// </summary>
    public static bool TryLoadTask(out TaktTaskOptions task)
    {
        task = new TaktTaskOptions();
        var path = TaskPath;
        if (!File.Exists(path))
            return false;

        var modeText = Read(path, "/Root/Task", "Mode");
        var dateText = Read(path, "/Root/Task", "Date");
        var timeText = Read(path, "/Root/Task", "Time");
        if (string.IsNullOrWhiteSpace(modeText) || string.IsNullOrWhiteSpace(dateText) || string.IsNullOrWhiteSpace(timeText))
            return false;
        if (!DateTime.TryParse(dateText, out var date))
            return false;
        if (!TimeSpan.TryParse(timeText, out var time))
            return false;

        task.Mode = modeText.Trim();
        task.Date = date.Date;
        task.Time = new TimeSpan(time.Hours, time.Minutes, time.Seconds);
        task.WeekDays = Read(path, "/Root/Task", "WeekDays");
        var monthDayText = Read(path, "/Root/Task", "MonthDay");
        if (int.TryParse(monthDayText, out var monthDay))
            task.MonthDay = monthDay;
        else
            task.MonthDay = date.Day;

        return task.IsKnownMode;
    }

    /// <summary>
    /// 读取上次选择的数据根目录及下载/备份目录。文件不存在或字段空时返回 false。
    /// </summary>
    public static bool TryLoadDirs(out string rootDirectory, out string downloadDirectory, out string backupDirectory)
    {
        rootDirectory = string.Empty;
        downloadDirectory = string.Empty;
        backupDirectory = string.Empty;
        var path = DirsPath;
        if (!File.Exists(path))
            return false;

        rootDirectory = (Read(path, "/Root/Dirs", "Root") ?? string.Empty).Trim();
        downloadDirectory = (Read(path, "/Root/Dirs", "Download") ?? string.Empty).Trim();
        backupDirectory = (Read(path, "/Root/Dirs", "Backup") ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(downloadDirectory) || string.IsNullOrWhiteSpace(backupDirectory))
            return false;

        if (string.IsNullOrWhiteSpace(rootDirectory))
        {
            var downloadParent = Path.GetDirectoryName(Path.GetFullPath(downloadDirectory));
            var backupParent = Path.GetDirectoryName(Path.GetFullPath(backupDirectory));
            if (!string.IsNullOrWhiteSpace(downloadParent)
                && string.Equals(downloadParent, backupParent, StringComparison.OrdinalIgnoreCase))
                rootDirectory = downloadParent;
        }

        return !string.IsNullOrWhiteSpace(rootDirectory);
    }

    /// <summary>
    /// 保存数据根目录及下载/备份目录到 SerialTxtDirs.xml。
    /// </summary>
    public static void SaveDirs(string rootDirectory, string downloadDirectory, string backupDirectory)
    {
        var path = DirsPath;
        var doc = new XmlDocument();
        var declaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
        doc.AppendChild(declaration);
        var root = doc.CreateElement("Root");
        doc.AppendChild(root);
        var node = doc.CreateElement("Dirs");
        node.SetAttribute("Root", rootDirectory.Trim());
        node.SetAttribute("Download", downloadDirectory.Trim());
        node.SetAttribute("Backup", backupDirectory.Trim());
        root.AppendChild(node);
        doc.Save(path);
        Log.Information(
            "目录已保存 File={File} Root={Root} Download={Download} Backup={Backup}",
            path,
            rootDirectory,
            downloadDirectory,
            backupDirectory);
    }

    /// <summary>
    /// 保存定时任务到 SerialTxtTask.xml。已有内容时覆盖。
    /// </summary>
    public static void SaveTask(TaktTaskOptions task)
    {
        var path = TaskPath;
        var existed = TryLoadTask(out _);
        var doc = new XmlDocument();
        var declaration = doc.CreateXmlDeclaration("1.0", "utf-8", null);
        doc.AppendChild(declaration);
        var root = doc.CreateElement("Root");
        doc.AppendChild(root);
        var node = doc.CreateElement("Task");
        node.SetAttribute("Mode", task.Mode);
        node.SetAttribute("Date", task.Date.ToString("yyyy-MM-dd"));
        node.SetAttribute("Time", task.Time.ToString(@"hh\:mm\:ss"));
        node.SetAttribute("WeekDays", task.IsWeekly ? task.NormalizeWeekDays() : string.Empty);
        node.SetAttribute("MonthDay", task.IsMonthly ? task.MonthDay.ToString() : string.Empty);
        root.AppendChild(node);
        doc.Save(path);
        Log.Information(
            "定时任务已{Action} File={File} Mode={Mode} Date={Date} Time={Time} WeekDays={WeekDays} MonthDay={MonthDay}",
            existed ? "覆盖" : "保存",
            path,
            task.Mode,
            task.Date.ToString("yyyy-MM-dd"),
            task.Time.ToString(@"hh\:mm\:ss"),
            task.WeekDays,
            task.MonthDay);
    }

    /// <summary>
    /// 同时加载完成通知与设变新增通知。
    /// </summary>
    public static TaktMailOptions LoadMail()
    {
        return new TaktMailOptions
        {
            Completion = LoadCompletion(),
            EcnNew = LoadEcnNew()
        };
    }

    /// <summary>
    /// 读取上传完成通知（SerialTxtMail.xml /Root/Upload）。文件不存在时返回空配置。
    /// </summary>
    public static TaktSmtpEndpoint LoadCompletion()
        => LoadMailEndpoint("/Root/Upload", "完成通知邮件");

    /// <summary>
    /// 读取设变提醒（SerialTxtMail.xml /Root/ecn）。文件不存在时返回空配置。
    /// </summary>
    public static TaktSmtpEndpoint LoadEcnNew()
        => LoadMailEndpoint("/Root/ecn", "设变新增通知邮件");

    /// <summary>
    /// 按新 schema 读取 Upload / ecn。
    /// </summary>
    private static TaktSmtpEndpoint LoadMailEndpoint(string rootNode, string logLabel)
    {
        var path = MailPath;
        if (!File.Exists(path))
        {
            Log.Information("{Label}跳过：未找到 {File}", logLabel, path);
            return new TaktSmtpEndpoint();
        }

        const string smtpNode = "/Root/Smtp";
        var senderNode = rootNode + "/Sender";
        var portText = Read(path, smtpNode, "Port");
        var port = 587;
        if (!string.IsNullOrWhiteSpace(portText) && int.TryParse(portText.Trim(), out var parsedPort) && parsedPort is > 0 and <= 65535)
            port = parsedPort;

        var timeoutText = Read(path, smtpNode, "TimeoutSeconds");
        var timeout = 30;
        if (!string.IsNullOrWhiteSpace(timeoutText) && int.TryParse(timeoutText.Trim(), out var parsedTimeout) && parsedTimeout > 0)
            timeout = parsedTimeout;

        var cipher = Read(path, senderNode, "PasswordEncrypted");
        var pwd = TaktDpapi.UnprotectDetailed(cipher);
        Log.Information(
            "{Label} 读取密码 File={File} Node={Node} PasswordLoad={Status} 密文长度={CipherLen} 明文长度={PlainLen}",
            logLabel,
            path,
            senderNode,
            pwd.Status,
            pwd.CipherLength,
            pwd.PlainLength);

        return new TaktSmtpEndpoint
        {
            Host = Read(path, smtpNode, "Server"),
            Port = port,
            Security = NormalizeSmtpSecurity(Read(path, smtpNode, "Encryption")),
            TimeoutSeconds = timeout,
            FromAddress = Read(path, senderNode, "Address"),
            FromName = Read(path, senderNode, "Name"),
            UserName = Read(path, senderNode, "UserName"),
            Password = pwd.PlainText,
            PasswordLoadStatus = pwd.Status,
            PasswordCipherLength = pwd.CipherLength,
            ToRecipients = ReadMailAddresses(path, rootNode + "/Recipients/To/Add"),
            CcRecipients = ReadMailAddresses(path, rootNode + "/Recipients/Cc/Add"),
            Subject = Read(path, rootNode + "/Subject", string.Empty)
        };
    }

    /// <summary>
    /// 规范化 SMTP 加密方式。缺省 StartTls。
    /// </summary>
    private static string NormalizeSmtpSecurity(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
            return "StartTls";

        var value = raw.Trim();
        if (value.Equals("None", StringComparison.OrdinalIgnoreCase))
            return "None";
        if (value.Equals("Auto", StringComparison.OrdinalIgnoreCase))
            return "Auto";
        if (value.Equals("StartTls", StringComparison.OrdinalIgnoreCase)
            || value.Equals("TLS", StringComparison.OrdinalIgnoreCase))
            return "StartTls";
        if (value.Equals("SslOnConnect", StringComparison.OrdinalIgnoreCase)
            || value.Equals("SSL", StringComparison.OrdinalIgnoreCase)
            || value.Equals("Ssl", StringComparison.OrdinalIgnoreCase))
            return "SslOnConnect";

        return value;
    }

    /// <summary>
    /// 读取 Recipients/*/Add 列表。
    /// </summary>
    private static List<TaktMailAddress> ReadMailAddresses(string path, string xpath)
    {
        var list = new List<TaktMailAddress>();
        try
        {
            var doc = new XmlDocument();
            doc.Load(path);
            var nodes = doc.SelectNodes(xpath);
            if (nodes is null)
                return list;

            foreach (XmlNode node in nodes)
            {
                var address = node.Attributes?["Address"]?.Value?.Trim() ?? string.Empty;
                if (address.Length == 0)
                    continue;
                list.Add(new TaktMailAddress
                {
                    Address = address,
                    Name = node.Attributes?["Name"]?.Value?.Trim() ?? string.Empty
                });
            }
        }
        catch (Exception ex)
        {
            Log.Error(ex, "读取邮件收件人失败 Path={Path} XPath={XPath}", path, xpath);
        }

        return list;
    }

    private static string Read(string path, string node, string attribute)
    {
        try
        {
            var doc = new XmlDocument();
            doc.Load(path);
            var xn = doc.SelectSingleNode(node);
            if (xn is null)
                return string.Empty;
            if (string.IsNullOrEmpty(attribute))
                return xn.InnerText?.Trim() ?? string.Empty;
            return xn.Attributes?[attribute]?.Value?.Trim() ?? string.Empty;
        }
        catch (Exception ex)
        {
            Log.Error(ex, "读取 XML 失败 Path={Path} Node={Node} Attr={Attr}", path, node, attribute);
            return string.Empty;
        }
    }

    private static string FirstNonEmpty(params string[] values)
    {
        foreach (var value in values)
        {
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();
        }

        return string.Empty;
    }
}
