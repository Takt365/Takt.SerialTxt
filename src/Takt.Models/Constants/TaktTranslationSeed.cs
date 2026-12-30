// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktTranslationSeed.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：SerialTxt 翻译表初始化种子。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Entities;
using Takt.Models.Entities.Auth;

namespace Takt.Models.Constants;

/// <summary>
/// SerialTxt 翻译种子目录。
/// </summary>
/// <remarks>
/// 语言名、用户、角色、权限、字典、实体表字段与界面文案均写入 en-US / ja-JP / zh-CN / zh-HK。
/// TransKey 全部为英文，至少三段且全小写：ui.text.{名称}.{后缀}、entity.*、dict.*、culture.name.*。
/// </remarks>
public static class TaktTranslationSeed
{
    /// <summary>
    /// 已生成的翻译种子。
    /// </summary>
    private static IReadOnlyList<TaktSerialTxtTranslation>? _rows;

    /// <summary>
    /// 翻译种子生成锁。
    /// </summary>
    private static readonly object RowsGate = new();

    /// <summary>
    /// 语言与翻译键到译文。
    /// </summary>
    private static Dictionary<string, string>? _textMap;

    /// <summary>
    /// 任一语言译文到翻译键。
    /// </summary>
    private static Dictionary<string, string>? _valueToKey;

    /// <summary>
    /// 全部翻译键。
    /// </summary>
    private static HashSet<string>? _keys;

    /// <summary>
    /// 生成默认翻译种子。
    /// </summary>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    /// <remarks>
    /// 进程内只生成一次，避免启动和种子反复重建四语目录。
    /// </remarks>
    public static IReadOnlyList<TaktSerialTxtTranslation> Rows()
    {
        var cached = _rows;
        if (cached is not null)
            return cached;

        lock (RowsGate)
        {
            if (_rows is not null)
                return _rows;

        var rows = new List<TaktSerialTxtTranslation>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var sort = 1;
        foreach (var item in TaktEntityCatalog.Rows(sort))
        {
            if (!seen.Add(item.CultureCode + "\n" + item.TransKey))
                continue;
            item.SortOrder = sort++;
            rows.Add(item);
        }

        foreach (var item in TaktUiCatalog.Rows(sort))
        {
            if (!seen.Add(item.CultureCode + "\n" + item.TransKey))
                continue;
            item.SortOrder = sort++;
            rows.Add(item);
        }

            _rows = rows;
            return _rows;
        }
    }

    /// <summary>
    /// 判断翻译键是否在种子中。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 种子含该键时为 true。
    /// </returns>
    public static bool ContainsKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key))
            return false;
        EnsureLookup();
        return _keys!.Contains(key);
    }

    /// <summary>
    /// 按语言和翻译键取种子译文。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 指定语言的种子译文；该语言没有而英文有时退回英文，全部没有则返回键本身。
    /// </returns>
    /// <remarks>
    /// 先取传入语言。缺译文时回落 en-US。
    /// </remarks>
    public static string Text(string cultureCode, string key)
    {
        EnsureLookup();
        if (!string.IsNullOrWhiteSpace(cultureCode)
            && _textMap!.TryGetValue(cultureCode + "\n" + key, out var value)
            && !string.IsNullOrWhiteSpace(value))
            return value;
        if (!string.Equals(cultureCode, "en-US", StringComparison.OrdinalIgnoreCase)
            && _textMap!.TryGetValue("en-US\n" + key, out var english)
            && !string.IsNullOrWhiteSpace(english))
            return english;
        return key;
    }

    /// <summary>
    /// 把翻译键或种子译文解析为翻译键。
    /// </summary>
    /// <param name="text">
    /// 翻译键或任一语言译文。
    /// </param>
    /// <returns>
    /// 翻译键；无法解析时返回原文。
    /// </returns>
    /// <remarks>
    /// 语言切换时界面可能仍显示上一语言译文，按种子译文反查键后再取当前语言。
    /// </remarks>
    public static string ResolveKey(string? text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return text ?? string.Empty;
        EnsureLookup();
        if (_keys!.Contains(text))
            return text;
        return _valueToKey!.TryGetValue(text, out var key) ? key : text;
    }

    /// <summary>
    /// 装入键与译文反查表。
    /// </summary>
    private static void EnsureLookup()
    {
        if (_textMap is not null && _valueToKey is not null && _keys is not null)
            return;

        var textMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var valueToKey = new Dictionary<string, string>(StringComparer.Ordinal);
        var keys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in Rows())
        {
            if (string.IsNullOrWhiteSpace(row.TransKey) || string.IsNullOrWhiteSpace(row.TransValue))
                continue;
            keys.Add(row.TransKey);
            textMap[row.CultureCode + "\n" + row.TransKey] = row.TransValue;
            valueToKey.TryAdd(row.TransValue, row.TransKey);
        }

        _textMap = textMap;
        _valueToKey = valueToKey;
        _keys = keys;
    }

    /// <summary>
    /// 构造一条翻译种子。
    /// </summary>
    /// <param name="cultureCode">
    /// 语言代码。
    /// </param>
    /// <param name="transKey">
    /// 翻译键。
    /// </param>
    /// <param name="transValue">
    /// 翻译值。
    /// </param>
    /// <param name="module">
    /// 模块。
    /// </param>
    /// <param name="description">
    /// 说明。
    /// </param>
    /// <param name="sortOrder">
    /// 排序号。
    /// </param>
    /// <returns>
    /// 翻译实体行。
    /// </returns>
    private static TaktSerialTxtTranslation Row(
        string cultureCode,
        string transKey,
        string transValue,
        string module,
        string description,
        int sortOrder) =>
        new()
        {
            CultureCode = cultureCode,
            TransKey = transKey,
            TransValue = transValue,
            Module = module,
            Description = description,
            SortOrder = sortOrder
        };
}
