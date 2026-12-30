// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktLoginRememberHelper.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：登录页记住登录用户的本地持久化。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Xml;
using Serilog;
using Takt.Models.Common;
using Takt.Models;
using Takt.Models.Security;

namespace Takt.Serial.Services;

/// <summary>
/// 记住登录用户。
/// </summary>
/// <remarks>
/// 文件：LocalApplicationData\Takt\SerialTxt\TaktLoginRemember.xml。
/// Remember=true 时保存应用用户编码。取消勾选后清空用户编码。
/// </remarks>
public static class TaktLoginRememberHelper
{
    /// <summary>
    /// 持久化文件名。
    /// </summary>
    public const string FileName = "TaktLoginRemember.xml";

    /// <summary>
    /// 配置文件绝对路径。
    /// </summary>
    public static string ConfigPath
        => Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Takt",
            TaktAvatar.AppFolder,
            FileName);

    /// <summary>
    /// 读取记住状态和用户编码。
    /// </summary>
    /// <param name="remember">
    /// 是否记住登录用户。
    /// </param>
    /// <param name="userName">
    /// 已保存的应用用户编码；未记住时为空。
    /// </param>
    public static void Load(out bool remember, out string userName)
    {
        remember = false;
        userName = string.Empty;
        var path = ConfigPath;
        if (!File.Exists(path))
            return;

        try
        {
            var doc = TaktConfigGuard.LoadXml(path);
            var node = doc.SelectSingleNode("/Root/Login");
            var flag = node?.Attributes?["Remember"]?.Value?.Trim();
            remember = string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase)
                || string.Equals(flag, "1", StringComparison.Ordinal);
            if (!remember)
                return;

            userName = node?.Attributes?["UserCode"]?.Value?.Trim() ?? string.Empty;
            if (userName.Length == 0)
                remember = false;
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "读取记住登录用户失败 Path={Path}", path);
            remember = false;
            userName = string.Empty;
        }
    }

    /// <summary>
    /// 保存记住状态和用户编码。
    /// </summary>
    /// <param name="remember">
    /// 是否记住登录用户。
    /// </param>
    /// <param name="userName">
    /// 应用用户编码。未记住时忽略并写成空。
    /// </param>
    public static void Save(bool remember, string? userName)
    {
        var path = ConfigPath;
        try
        {
            var directory = Path.GetDirectoryName(path);
            if (!TaktStringHelper.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            var savedName = remember ? (userName ?? string.Empty).Trim() : string.Empty;
            if (savedName.Length == 0)
                remember = false;

            var doc = new XmlDocument();
            doc.AppendChild(doc.CreateXmlDeclaration("1.0", "utf-8", null));
            var root = doc.CreateElement("Root");
            doc.AppendChild(root);
            var node = doc.CreateElement("Login");
            node.SetAttribute("Remember", remember ? "true" : "false");
            node.SetAttribute("UserCode", savedName);
            root.AppendChild(node);
            doc.Save(path);
        }
        catch (Exception ex)
        {
            Log.Debug(ex, "保存记住登录用户失败 Path={Path}", path);
        }
    }
}
