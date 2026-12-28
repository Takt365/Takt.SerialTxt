// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktConfigGuard.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：配置注入防护：键值校验与安全 XML 加载。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Xml;
using Newtonsoft.Json.Linq;
using Takt.Models.Helpers;

namespace Takt.Models.Security;

/// <summary>
/// 配置注入防护。
/// </summary>
/// <remarks>
/// 拒绝配置键值中的空字节、换行、环境变量展开和命令替换。
/// 读取 XML 时禁止 DTD 与外部实体。
/// </remarks>
public static class TaktConfigGuard
{
    /// <summary>
    /// 校验一组配置键值。
    /// </summary>
    /// <param name="pairs">
    /// 配置键值。
    /// </param>
    public static void EnsureSafePairs(IEnumerable<KeyValuePair<string, string?>> pairs)
    {
        if (!TaktSecurityRuntime.Current.ConfigInjectionProtection)
            return;

        ArgumentNullException.ThrowIfNull(pairs);
        foreach (var pair in pairs)
        {
            EnsureSafeKey(pair.Key);
            if (pair.Value is null)
                continue;
            EnsureSafeValue(pair.Key, pair.Value);
        }
    }

    /// <summary>
    /// 校验 JSON 配置文本。
    /// </summary>
    /// <param name="json">
    /// JSON 文本。
    /// </param>
    public static void EnsureSafeJson(string? json)
    {
        if (!TaktSecurityRuntime.Current.ConfigInjectionProtection)
            return;

        var text = json ?? string.Empty;
        if (text.Contains('\0'))
            throw new InvalidOperationException("配置文件包含非法字符。");
        EnsureSafeToken(JToken.Parse(text), string.Empty);
    }

    /// <summary>
    /// 校验 JSON 节点。
    /// </summary>
    /// <param name="token">
    /// JSON 节点。
    /// </param>
    public static void EnsureSafeToken(JToken token)
        => EnsureSafeToken(token, string.Empty);

    /// <summary>
    /// 按安全设置加载 XML。
    /// </summary>
    /// <param name="path">
    /// XML 文件路径。
    /// </param>
    /// <returns>
    /// 已加载的文档。
    /// </returns>
    /// <remarks>
    /// 启用配置注入防护时禁止 DTD 和外部实体。
    /// </remarks>
    public static XmlDocument LoadXml(string path)
    {
        var fullPath = TaktPathGuard.RequireLocalPath(path);
        var doc = new XmlDocument { XmlResolver = null };
        if (!TaktSecurityRuntime.Current.ConfigInjectionProtection)
        {
            doc.Load(fullPath);
            return doc;
        }

        var settings = new XmlReaderSettings
        {
            DtdProcessing = DtdProcessing.Prohibit,
            XmlResolver = null,
            IgnoreComments = false
        };
        using var reader = XmlReader.Create(fullPath, settings);
        doc.Load(reader);
        return doc;
    }

    /// <summary>
    /// 校验配置键。
    /// </summary>
    /// <param name="key">
    /// 配置键。
    /// </param>
    private static void EnsureSafeKey(string? key)
    {
        var value = key ?? string.Empty;
        if (value.Length == 0)
            throw new InvalidOperationException("配置键不能为空。");
        if (HasDangerousMarkup(value))
            throw new InvalidOperationException("配置键包含不允许的片段：" + value);
    }

    /// <summary>
    /// 校验配置值。
    /// </summary>
    /// <param name="key">
    /// 配置键。
    /// </param>
    /// <param name="value">
    /// 配置值。
    /// </param>
    private static void EnsureSafeValue(string key, string value)
    {
        if (HasDangerousMarkup(value))
            throw new InvalidOperationException("配置值包含不允许的片段：" + key);

        if (IsDirectoryKey(key) && !TaktStringHelper.IsNullOrWhiteSpace(value))
        {
            TaktPathGuard.RequireLocalPath(value);
            TaktCommandGuard.EnsureSafeText(value, key);
        }

        if (IsFileNameKey(key) && !TaktStringHelper.IsNullOrWhiteSpace(value))
        {
            TaktPathGuard.RequireFileName(value);
            TaktCommandGuard.EnsureSafeText(value, key);
        }
    }

    /// <summary>
    /// 递归校验 JSON 节点。
    /// </summary>
    /// <param name="token">
    /// JSON 节点。
    /// </param>
    /// <param name="path">
    /// 当前路径。
    /// </param>
    private static void EnsureSafeToken(JToken token, string path)
    {
        switch (token)
        {
            case JObject obj:
                foreach (var property in obj.Properties())
                {
                    EnsureSafeKey(property.Name);
                    var childPath = path.Length == 0 ? property.Name : path + ":" + property.Name;
                    EnsureSafeToken(property.Value, childPath);
                }

                break;
            case JArray array:
                for (var i = 0; i < array.Count; i++)
                    EnsureSafeToken(array[i], path + ":" + i);
                break;
            case JValue { Type: JTokenType.String } value:
                EnsureSafeValue(path, value.ToString());
                break;
        }
    }

    /// <summary>
    /// 判断是否为目录配置键。
    /// </summary>
    /// <param name="key">
    /// 配置键。
    /// </param>
    /// <returns>
    /// 目录键时为 true。
    /// </returns>
    private static bool IsDirectoryKey(string key)
        => key.EndsWith("Directory", StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 判断是否为文件名配置键。
    /// </summary>
    /// <param name="key">
    /// 配置键。
    /// </param>
    /// <returns>
    /// 文件名键时为 true。
    /// </returns>
    private static bool IsFileNameKey(string key)
    {
        if (key.EndsWith("FileName", StringComparison.OrdinalIgnoreCase))
            return true;
        var parts = key.Split(':');
        return parts.Length >= 2
            && string.Equals(parts[^2], "Files", StringComparison.OrdinalIgnoreCase)
            && int.TryParse(parts[^1], out _);
    }

    /// <summary>
    /// 判断文本是否含配置注入片段。
    /// </summary>
    /// <param name="text">
    /// 原始文本。
    /// </param>
    /// <returns>
    /// 含危险片段时为 true。
    /// </returns>
    private static bool HasDangerousMarkup(string text)
    {
        if (text.Contains('\0') || text.Contains('\r') || text.Contains('\n'))
            return true;
        if (text.Contains("${", StringComparison.Ordinal) || text.Contains("$(", StringComparison.Ordinal))
            return true;
        return text.Contains("<!DOCTYPE", StringComparison.OrdinalIgnoreCase)
            || text.Contains("<!ENTITY", StringComparison.OrdinalIgnoreCase);
    }
}
