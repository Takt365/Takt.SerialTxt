// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Wpf.Localization
// 文件名称：TaktPreLoginText.cs
// 创建时间：2026-12-28
// 创建人：Takt365(Cursor AI)
// 功能描述：登录界面与登录窗出现前窗体的四语言资源读取。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Resources;
using Takt.Models.Helpers;

namespace Takt.Wpf.Localization;

/// <summary>
/// 登录前界面资源文案。
/// </summary>
/// <remarks>
/// 资源文件：Resources\TaktPreLogin.zh-CN.resx、zh-HK、en-US、ja-JP。
/// 这些键不写入翻译表。缺译文时回落 zh-CN。
/// </remarks>
internal static class TaktPreLoginText
{
    /// <summary>
    /// 嵌入资源管理器。
    /// </summary>
    private static readonly ResourceManager Manager = new(
        "Takt.Wpf.Resources.TaktPreLogin",
        typeof(TaktPreLoginText).Assembly);

    /// <summary>
    /// 键与反查表装入锁。
    /// </summary>
    private static readonly object Gate = new();

    /// <summary>
    /// 资源文件中的翻译键。
    /// </summary>
    private static HashSet<string>? _keys;

    /// <summary>
    /// 四语言译文到翻译键的反查表。
    /// </summary>
    private static Dictionary<string, string>? _valueToKey;

    /// <summary>
    /// 资源文件中的全部翻译键。
    /// </summary>
    public static IReadOnlyCollection<string> Keys
    {
        get
        {
            EnsureLookup();
            return _keys!;
        }
    }

    /// <summary>
    /// 判断文本是否为登录前资源键。
    /// </summary>
    /// <param name="key">
    /// 待判断文本。
    /// </param>
    /// <returns>
    /// 资源文件含该键时为 true。
    /// </returns>
    public static bool ContainsKey(string? key)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(key))
            return false;

        EnsureLookup();
        return _keys!.Contains(key);
    }

    /// <summary>
    /// 按语言读取登录前资源译文。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <param name="text">
    /// 读到的译文。
    /// </param>
    /// <returns>
    /// 资源文件含该键且有译文时为 true。
    /// </returns>
    public static bool TryGet(string? languageCode, string? key, out string text)
    {
        text = string.Empty;
        if (!ContainsKey(key))
            return false;

        var language = NormalizeLanguage(languageCode);
        var value = Read(language, key!);
        if (TaktStringHelper.IsNullOrWhiteSpace(value) && !string.Equals(language, "zh-CN", StringComparison.OrdinalIgnoreCase))
            value = Read("zh-CN", key!);
        if (TaktStringHelper.IsNullOrWhiteSpace(value))
            return false;

        text = value;
        return true;
    }

    /// <summary>
    /// 按语言读取登录前资源译文。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 译文；没有时返回翻译键。
    /// </returns>
    public static string Text(string? languageCode, string key)
        => TryGet(languageCode, key, out var text) ? text : key;

    /// <summary>
    /// 把翻译键或资源译文解析为翻译键。
    /// </summary>
    /// <param name="text">
    /// 翻译键或任一语言译文。
    /// </param>
    /// <returns>
    /// 翻译键；无法解析时返回 null。
    /// </returns>
    public static string? ResolveKey(string? text)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(text))
            return null;
        if (ContainsKey(text))
            return text;

        EnsureLookup();
        return _valueToKey!.TryGetValue(text, out var key) ? key : null;
    }

    /// <summary>
    /// 把操作系统界面语言映射为资源语言代码。
    /// </summary>
    /// <returns>
    /// en-US、ja-JP、zh-CN 或 zh-HK。
    /// </returns>
    /// <remarks>
    /// 操作系统语言取 CultureInfo.InstalledUICulture。
    /// zh-CN / zh-Hans 对应 zh-CN；zh-HK / zh-TW / zh-MO / zh-Hant 对应 zh-HK；ja 对应 ja-JP；en 对应 en-US。
    /// </remarks>
    public static string OsLanguage()
    {
        var name = CultureInfo.InstalledUICulture.Name.Replace('_', '-');
        if (name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Hant", StringComparison.OrdinalIgnoreCase))
            return "zh-HK";
        if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";
        if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            return "ja-JP";
        if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return "en-US";
        return "zh-CN";
    }

    /// <summary>
    /// 装入资源键与译文反查表。
    /// </summary>
    private static void EnsureLookup()
    {
        if (_keys is not null && _valueToKey is not null)
            return;

        lock (Gate)
        {
            if (_keys is not null && _valueToKey is not null)
                return;

            var keys = new HashSet<string>(StringComparer.Ordinal);
            var valueToKey = new Dictionary<string, string>(StringComparer.Ordinal);
            var set = Manager.GetResourceSet(CultureInfo.GetCultureInfo("zh-CN"), createIfNotExists: true, tryParents: true);
            if (set is not null)
            {
                foreach (System.Collections.DictionaryEntry entry in set)
                {
                    if (entry.Key is not string key || TaktStringHelper.IsNullOrWhiteSpace(key))
                        continue;

                    keys.Add(key);
                    foreach (var language in new[] { "zh-CN", "zh-HK", "en-US", "ja-JP" })
                    {
                        var value = Read(language, key);
                        if (TaktStringHelper.IsNullOrWhiteSpace(value) || valueToKey.ContainsKey(value))
                            continue;
                        valueToKey[value] = key;
                    }
                }
            }

            _keys = keys;
            _valueToKey = valueToKey;
        }
    }

    /// <summary>
    /// 按指定语言读取一条资源。
    /// </summary>
    /// <param name="languageCode">
    /// 语言代码。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 译文；没有时返回 null。
    /// </returns>
    private static string? Read(string languageCode, string key)
    {
        try
        {
            return Manager.GetString(key, CultureInfo.GetCultureInfo(languageCode));
        }
        catch (MissingManifestResourceException)
        {
            return null;
        }
        catch (CultureNotFoundException)
        {
            return null;
        }
    }

    /// <summary>
    /// 把语言代码规范为四语言之一。
    /// </summary>
    /// <param name="languageCode">
    /// 当前语言代码。
    /// </param>
    /// <returns>
    /// en-US、ja-JP、zh-CN 或 zh-HK。
    /// </returns>
    private static string NormalizeLanguage(string? languageCode)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(languageCode))
            return OsLanguage();

        var name = languageCode.Replace('_', '-');
        if (name.StartsWith("zh-HK", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-TW", StringComparison.OrdinalIgnoreCase)
            || name.StartsWith("zh-MO", StringComparison.OrdinalIgnoreCase)
            || name.Contains("Hant", StringComparison.OrdinalIgnoreCase))
            return "zh-HK";
        if (name.StartsWith("zh", StringComparison.OrdinalIgnoreCase))
            return "zh-CN";
        if (name.StartsWith("ja", StringComparison.OrdinalIgnoreCase))
            return "ja-JP";
        if (name.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return "en-US";
        return OsLanguage();
    }
}
