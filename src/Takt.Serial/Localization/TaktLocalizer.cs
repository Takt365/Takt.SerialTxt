// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Localization
// 文件名称：TaktLocalizer.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：界面按当前语言取种子文案。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Constants;
using Takt.Models.Common;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;

namespace Takt.Serial.Localization;

/// <summary>
/// 界面翻译入口。
/// </summary>
/// <remarks>
/// 登录界面与登录窗出现前的文案取自四语言资源文件。
/// TransKey 使用至少三段的全小写英文键。
/// 登录成功后全部界面按翻译键从翻译表取当前语言译文。
/// </remarks>
internal static class TaktLocalizer
{
    private static ITaktSerialTxtTranslationService? _translation;
    private static ITaktSerialTxtCultureService? _culture;
    private static Dictionary<string, string>? _valueToKey;
    private static HashSet<string>? _knownKeys;

    /// <summary>
    /// 语言切换后通知界面刷新。
    /// </summary>
    public static event EventHandler? Changed;

    /// <summary>
    /// 绑定翻译与语言服务。
    /// </summary>
    /// <param name="translation">
    /// 翻译服务。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    /// <remarks>
    /// 绑定后立即按当前语言重建界面字典，避免启动时字典仍停留在默认英文。
    /// </remarks>
    public static void Bind(ITaktSerialTxtTranslationService translation, ITaktSerialTxtCultureService culture)
    {
        _translation = translation ?? throw new ArgumentNullException(nameof(translation));
        if (_culture is not null)
            _culture.CultureChanged -= OnCultureChanged;
        _culture = culture ?? throw new ArgumentNullException(nameof(culture));
        _culture.CultureChanged += OnCultureChanged;
        TaktUiRuntime.Translate = T;
        InvalidateCache();
        TaktCultureDictionary.Apply();
    }

    /// <summary>
    /// 当前语言代码。
    /// </summary>
    /// <remarks>
    /// 未绑定语言服务时回落 en-US。手册页按此代码选择 Docs\Guides\{语言}\index.html。
    /// </remarks>
    public static string CurrentCulture
    {
        get
        {
            var code = _culture?.CurrentCulture;
            return TaktStringHelper.IsNullOrWhiteSpace(code) ? "en-US" : code;
        }
    }

    /// <summary>
    /// 丢掉译文反查缓存。
    /// </summary>
    /// <remarks>
    /// 语言字典重建或翻译保存后调用。
    /// </remarks>
    public static void InvalidateCache()
    {
        _valueToKey = null;
        _knownKeys = null;
    }

    /// <summary>
    /// 判断文本是否能对应到已知翻译键。
    /// </summary>
    /// <param name="text">
    /// 翻译键或任一语言译文。
    /// </param>
    /// <returns>
    /// 能解析为已知键时为 true。
    /// </returns>
    /// <remarks>
    /// 表格单元格只翻译能精确命中的种子文案，业务数据保持原样。
    /// </remarks>
    public static bool IsKnown(string? text)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return false;

        var key = ResolveAny(text);
        return IsKnownKey(key);
    }

    /// <summary>
    /// 按翻译键取当前语言文案。
    /// </summary>
    /// <param name="zh">
    /// 翻译键；语言切换时也可以是上一语言译文。
    /// </param>
    /// <returns>
    /// 当前语言文案；按已选定语言直接取译文。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </returns>
    public static string T(string? zh)
    {
        if (TaktStringHelper.IsNullOrEmpty(zh))
            return zh ?? string.Empty;

        var key = ResolveAny(zh);
        if (ShouldReadPreLoginText() && TaktPreLoginText.TryGet(UiCulture(), key, out var preLogin))
            return FinishTranslation(preLogin, translate: _translation is not null);

        if (_translation is null)
            return FinishTranslation(ExpandEmbeddedKeys(zh, translate: false), translate: false);

        var translated = IsKnownKey(key)
            ? PreferResolvedText(_translation.GetText(key, SeedText(key)), key)
            : ExpandEmbeddedKeys(zh, translate: true);
        return FinishTranslation(translated, translate: true);
    }

    /// <summary>
    /// 按编码键取当前语言文案。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <param name="fallback">
    /// 缺省原文。
    /// </param>
    /// <returns>
    /// 翻译值或 fallback。
    /// </returns>
    /// <remarks>
    /// 登录前资源键取资源文件。登录成功后按翻译表取值。翻译服务尚未绑定时，其余键按当前语言种子取值，避免界面露出翻译键。
    /// </remarks>
    public static string Key(string key, string fallback)
    {
        if (ShouldReadPreLoginText() && TaktPreLoginText.TryGet(UiCulture(), key, out var preLogin))
            return FinishTranslation(preLogin, translate: _translation is not null);

        if (_translation is not null)
            return FinishTranslation(PreferResolvedText(_translation.GetText(key, fallback), key), translate: true);

        var seed = TaktTranslationSeed.Text(CurrentCulture, key);
        var text = TaktStringHelper.IsNullOrWhiteSpace(seed) || string.Equals(seed, key, StringComparison.Ordinal)
            ? fallback
            : seed;
        return FinishTranslation(text, translate: false);
    }

    /// <summary>
    /// 翻译分页等带数字的模板。
    /// </summary>
    /// <param name="template">
    /// 含占位符的简体模板。
    /// </param>
    /// <param name="name">
    /// 占位符名称，不含花括号。
    /// </param>
    /// <param name="value">
    /// 替换值。
    /// </param>
    /// <returns>
    /// 替换后的当前语言文案。
    /// </returns>
    public static string Format(string template, string name, string value)
        => T(template).Replace("{" + name + "}", value, StringComparison.Ordinal);

    /// <summary>
    /// 翻译模板并替换多个占位符。
    /// </summary>
    /// <param name="template">
    /// 翻译键或含占位符的模板。
    /// </param>
    /// <param name="values">
    /// 占位符名称与替换值。
    /// </param>
    /// <returns>
    /// 替换后的当前语言文案。
    /// </returns>
    /// <remarks>
    /// 替换值为空时按空字符串处理。替换值里若仍含翻译键，先按当前语言展开，避免界面拼出键名。
    /// </remarks>
    public static string Fill(string template, params (string Name, string? Value)[] values)
    {
        var text = T(template);
        foreach (var (name, value) in values)
        {
            var replacement = value ?? string.Empty;
            if (replacement.Contains("ui.text.", StringComparison.Ordinal))
                replacement = T(replacement);
            text = text.Replace("{" + name + "}", replacement, StringComparison.Ordinal);
        }

        return text;
    }

    /// <summary>
    /// 按当前操作拼接取消提示：放弃{Action}并关闭。
    /// </summary>
    /// <param name="action">
    /// 操作名称的翻译键或已翻译文案。
    /// </param>
    /// <returns>
    /// 当前语言的放弃并关闭提示。
    /// </returns>
    public static string DiscardAndCloseHint(string? action)
        => Fill("ui.text.discardandclose.hint", ("Action", action ?? string.Empty));

    /// <summary>
    /// 按当前操作拼接取消提示：取消{Action}并关闭。
    /// </summary>
    /// <param name="action">
    /// 操作名称的翻译键或已翻译文案。
    /// </param>
    /// <returns>
    /// 当前语言的取消并关闭提示。
    /// </returns>
    public static string CancelAndCloseHint(string? action)
        => Fill("ui.text.cancelandclose.hint", ("Action", action ?? string.Empty));

    /// <summary>
    /// 生成输入框占位：请输入 + 字段名。
    /// </summary>
    /// <param name="label">
    /// 字段名，简体原文或已显示译文。
    /// </param>
    /// <returns>
    /// 当前语言的「请输入{Name}」。
    /// </returns>
    public static string InputPlaceholder(string? label)
        => Format("ui.text.pleaseenter.placeholder", "Name", T(TrimFieldLabel(label)));

    /// <summary>
    /// 生成选择器占位：请选择 + 字段名。
    /// </summary>
    /// <param name="label">
    /// 字段名，简体原文或已显示译文。
    /// </param>
    /// <returns>
    /// 当前语言的「请选择{Name}」。
    /// </returns>
    public static string SelectPlaceholder(string? label)
        => Format("ui.text.pleaseselect.placeholder", "Name", T(TrimFieldLabel(label)));

    /// <summary>
    /// 生成只读字段提示：字段名 + 只读。
    /// </summary>
    /// <param name="label">
    /// 字段名，简体原文或已显示译文。
    /// </param>
    /// <returns>
    /// 当前语言的字段名与「只读」。
    /// </returns>
    public static string ReadOnlyHint(string? label)
        => T(TrimFieldLabel(label)) + T("ui.text.readonly.message");

    /// <summary>
    /// 拼接字段名与红色校验提示。
    /// </summary>
    /// <param name="label">
    /// 字段名，简体原文或已显示译文。
    /// </param>
    /// <param name="suffix">
    /// 校验提示原文，例如「不可空白。」「格式不正确。」。
    /// </param>
    /// <returns>
    /// 当前语言的字段校验提示。
    /// </returns>
    /// <remarks>
    /// 英文在字段名与提示之间留空格，并把提示首字母改为小写。
    /// 简体、繁体、日语按各自习惯直接拼接，不加空格。
    /// 提示译文若已带前导空格，不再重复插入。
    /// </remarks>
    public static string FieldError(string? label, string suffix)
        => JoinByCultureHabit(T(TrimFieldLabel(label)), T(suffix));

    /// <summary>
    /// 按当前语言习惯拼接两段文案。
    /// </summary>
    /// <param name="left">
    /// 前段，通常是字段名。
    /// </param>
    /// <param name="right">
    /// 后段，通常是校验提示。
    /// </param>
    /// <returns>
    /// 拼接后的当前语言文案。
    /// </returns>
    private static string JoinByCultureHabit(string left, string right)
    {
        if (TaktStringHelper.IsNullOrEmpty(left))
            return right;
        if (TaktStringHelper.IsNullOrEmpty(right))
            return left;
        if (char.IsWhiteSpace(left[^1]) || char.IsWhiteSpace(right[0]))
            return left + right;
        if (!CurrentCulture.StartsWith("en", StringComparison.OrdinalIgnoreCase))
            return left + right;

        if (char.IsUpper(right[0]))
            right = char.ToLowerInvariant(right[0]) + right[1..];
        return left + " " + right;
    }

    /// <summary>
    /// 去掉字段名两端空白与末尾冒号。
    /// </summary>
    /// <param name="label">
    /// 字段名。
    /// </param>
    /// <returns>
    /// 可放进占位模板的字段名。
    /// </returns>
    private static string TrimFieldLabel(string? label)
        => (label ?? string.Empty).Trim().TrimEnd(':', '：').Trim();
    /// <summary>
    /// 语言变更时清缓存并转发通知。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private static void OnCultureChanged(object? sender, EventArgs e)
    {
        InvalidateCache();
        try
        {
            Changed?.Invoke(sender, e);
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "语言切换后刷新界面文案失败");
        }
    }

    /// <summary>
    /// 把翻译键或任一语言译文解析为翻译键。
    /// </summary>
    /// <param name="text">
    /// 待解析文本。
    /// </param>
    /// <returns>
    /// 翻译键；无法解析时返回原文。
    /// </returns>
    private static string ResolveAny(string text)
    {
        if (ShouldReadPreLoginText())
        {
            var preLogin = TaktPreLoginText.ResolveKey(text);
            if (!TaktStringHelper.IsNullOrEmpty(preLogin))
                return preLogin!;
        }

        if (TaktTranslationSeed.ContainsKey(text))
            return text;

        EnsureCache();
        if (_valueToKey is not null && _valueToKey.TryGetValue(text, out var key))
            return key;

        return TaktTranslationSeed.ResolveKey(text);
    }

    /// <summary>
    /// 判断文本是否为已知翻译键。
    /// </summary>
    /// <param name="key">
    /// 待判断文本。
    /// </param>
    /// <returns>
    /// 种子或翻译表含该键时为 true。
    /// </returns>
    private static bool IsKnownKey(string key)
    {
        if ((ShouldReadPreLoginText() && TaktPreLoginText.ContainsKey(key)) || TaktTranslationSeed.ContainsKey(key))
            return true;
        EnsureCache();
        return _knownKeys is not null && _knownKeys.Contains(key);
    }

    /// <summary>
    /// 把文案中的翻译键展开为当前语言或英文。
    /// </summary>
    /// <param name="text">
    /// 可能含 ui.text 键的拼接文案。
    /// </param>
    /// <param name="translate">
    /// 为 true 时取当前语言译文；否则回落 en-US。
    /// </param>
    /// <returns>
    /// 展开后的文案。
    /// </returns>
    /// <remarks>
    /// 按已知键最长匹配，避免把紧随其后的用户编码、编码或数量吃进键名。
    /// 译文末尾没有空白或标点、且下一段以字母或数字开头时，补一个间隔空格。
    /// </remarks>
    private static string ExpandEmbeddedKeys(string text, bool translate)
    {
        if (TaktStringHelper.IsNullOrEmpty(text) || !text.Contains("ui.text.", StringComparison.Ordinal))
            return text;

        var builder = new System.Text.StringBuilder(text.Length);
        var index = 0;
        while (index < text.Length)
        {
            var start = text.IndexOf("ui.text.", index, StringComparison.Ordinal);
            if (start < 0)
            {
                builder.Append(text, index, text.Length - index);
                break;
            }

            builder.Append(text, index, start - index);
            var key = MatchKnownEmbeddedKey(text, start);
            if (key is null)
            {
                var end = start + "ui.text.".Length;
                while (end < text.Length)
                {
                    var ch = text[end];
                    if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9') || ch == '.')
                        end++;
                    else
                        break;
                }

                builder.Append(text, start, end - start);
                index = end;
                continue;
            }

            var source = SeedText(key);
            var replacement = !translate || _translation is null
                ? source
                : PreferResolvedText(_translation.GetText(key, source), key);
            builder.Append(replacement);

            var next = start + key.Length;
            if (ShouldInsertJoinSpace(replacement, text, next))
                builder.Append(' ');
            index = next;
        }

        return builder.ToString();
    }

    /// <summary>
    /// 从指定位置匹配最长的已知翻译键。
    /// </summary>
    /// <param name="text">
    /// 拼接文案。
    /// </param>
    /// <param name="start">
    /// ui.text. 的起始下标。
    /// </param>
    /// <returns>
    /// 已知翻译键；没有命中时为 null。
    /// </returns>
    private static string? MatchKnownEmbeddedKey(string text, int start)
    {
        var end = start;
        while (end < text.Length)
        {
            var ch = text[end];
            if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9') || ch == '.')
                end++;
            else
                break;
        }

        for (var length = end - start; length > "ui.text.".Length; length--)
        {
            var candidate = text.Substring(start, length);
            if (IsKnownKey(candidate))
                return candidate;
        }

        return null;
    }

    /// <summary>
    /// 判断展开后的译文与后续拼接值之间是否需要补空格。
    /// </summary>
    /// <param name="replacement">
    /// 已展开的译文或简体原文。
    /// </param>
    /// <param name="text">
    /// 原始拼接文案。
    /// </param>
    /// <param name="next">
    /// 键结束后的下标。
    /// </param>
    /// <returns>
    /// 需要补间隔空格时为 true。
    /// </returns>
    private static bool ShouldInsertJoinSpace(string replacement, string text, int next)
    {
        if (TaktStringHelper.IsNullOrEmpty(replacement) || next >= text.Length)
            return false;
        if (char.IsWhiteSpace(replacement[^1]) || IsJoinBoundary(replacement[^1]))
            return false;
        if (char.IsWhiteSpace(text[next]) || IsJoinBoundary(text[next]))
            return false;
        return char.IsLetterOrDigit(text[next]);
    }

    /// <summary>
    /// 判断字符是否可作为拼接边界，无需再补空格。
    /// </summary>
    /// <param name="ch">
    /// 待判断字符。
    /// </param>
    /// <returns>
    /// 空白以外的标点边界时为 true。
    /// </returns>
    private static bool IsJoinBoundary(char ch)
        => ch is '：' or ':' or '，' or ',' or '。' or '.' or '？' or '?' or '！' or '!'
            or '；' or ';' or '、' or '/' or '\\' or '（' or '(' or '）' or ')' or '】' or ']'
            or '」' or '』' or '"' or '\'' or '》' or '>';

    /// <summary>
    /// 按当前语言取种子文案。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 当前语言种子。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </returns>
    private static string SeedText(string key)
        => ShouldReadPreLoginText() && TaktPreLoginText.TryGet(UiCulture(), key, out var preLogin)
            ? preLogin
            : TaktTranslationSeed.Text(CurrentCulture, key);

    /// <summary>
    /// 判断当前是否仍应读取登录前资源文件。
    /// </summary>
    /// <returns>
    /// 翻译表尚未装入时为 true。
    /// </returns>
    private static bool ShouldReadPreLoginText()
        => _translation is null || !_translation.IsDatabaseLoaded;

    /// <summary>
    /// 登录前资源与界面取文案所用的语言。
    /// </summary>
    /// <returns>
    /// 已绑定语言服务时返回当前语言，否则返回操作系统界面语言。
    /// </returns>
    private static string UiCulture()
    {
        var code = _culture?.CurrentCulture;
        return TaktStringHelper.IsNullOrWhiteSpace(code) ? TaktPreLoginText.OsCulture() : code;
    }

    /// <summary>
    /// 译文仍是翻译键时改用种子文案。
    /// </summary>
    /// <param name="translated">
    /// 翻译服务返回值。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 可显示的译文。
    /// </returns>
    private static string PreferResolvedText(string? translated, string key)
    {
        if (IsDisplayText(translated, key))
            return translated!;

        var seed = SeedText(key);
        return IsDisplayText(seed, key) ? seed : (translated ?? key);
    }

    /// <summary>
    /// 判断译文是否已经可以显示。
    /// </summary>
    /// <param name="value">
    /// 待检查文案。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <returns>
    /// 非空、不等于键名且不再含翻译键时为 true。
    /// </returns>
    private static bool IsDisplayText(string? value, string key)
        => !TaktStringHelper.IsNullOrWhiteSpace(value)
            && !string.Equals(value, key, StringComparison.Ordinal)
            && !value.Contains("ui.text.", StringComparison.Ordinal)
            && !IsForbiddenEnglishMix(value);

    /// <summary>
    /// 判断英文界面是否夹了中文或日文。
    /// </summary>
    /// <param name="value">
    /// 待检查文案。
    /// </param>
    /// <returns>
    /// 当前为 en-US 且含汉字或假名时为 true。
    /// </returns>
    /// <remarks>
    /// 默认语言是 en-US。中文、日文界面允许夹英文。
    /// </remarks>
    private static bool IsForbiddenEnglishMix(string? value)
    {
        if (!string.Equals(CurrentCulture, "en-US", StringComparison.OrdinalIgnoreCase)
            || TaktStringHelper.IsNullOrWhiteSpace(value))
            return false;

        foreach (var ch in value)
        {
            if (ch >= 0x3040 && ch <= 0x30FF || ch >= 0x4E00 && ch <= 0x9FFF)
                return true;
        }

        return false;
    }

    /// <summary>
    /// 译文里仍有翻译键时再展开一次。
    /// </summary>
    /// <param name="text">
    /// 当前译文。
    /// </param>
    /// <param name="translate">
    /// 为 true 时取当前语言译文。
    /// </param>
    /// <returns>
    /// 可显示文案。
    /// </returns>
    private static string FinishTranslation(string text, bool translate)
    {
        if (TaktStringHelper.IsNullOrEmpty(text))
            return text;
        if (text.Contains("ui.text.", StringComparison.Ordinal))
            text = ExpandEmbeddedKeys(text, translate);
        if (!IsForbiddenEnglishMix(text))
            return text;

        var key = ResolveAny(text);
        if (!IsKnownKey(key))
            return text;
        var seed = SeedText(key);
        return IsDisplayText(seed, key) ? seed : text;
    }

    /// <summary>
    /// 装入全部语言的译文反查表。
    /// </summary>
    private static void EnsureCache()
    {
        if (_translation is null || _valueToKey is not null)
            return;

        var valueToKey = new Dictionary<string, string>(StringComparer.Ordinal);
        var knownKeys = new HashSet<string>(StringComparer.Ordinal);
        foreach (var row in _translation.GetSerialTxtTranslationListAsync(new TaktSerialTxtTranslationQueryDto { PageSize = 0 }).GetAwaiter().GetResult().Items)
        {
            if (TaktStringHelper.IsNullOrWhiteSpace(row.TransKey) || TaktStringHelper.IsNullOrWhiteSpace(row.TransValue))
                continue;
            knownKeys.Add(row.TransKey);
            valueToKey.TryAdd(row.TransValue, row.TransKey);
        }

        _valueToKey = valueToKey;
        _knownKeys = knownKeys;
    }
}
