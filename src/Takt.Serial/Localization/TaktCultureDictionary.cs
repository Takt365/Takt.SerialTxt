// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Localization
// 文件名称：TaktCultureDictionary.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：按当前语言替换界面字典，并刷新 DynamicResource 绑定。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using System.Reflection;
using CommunityToolkit.WinUI.UI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;

using Takt.Models.Constants;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Serial.Composition;

namespace Takt.Serial.Localization;

/// <summary>
/// 界面语言资源字典。
/// </summary>
/// <remarks>
/// 键为至少三段的全小写英文 TransKey。
/// WinUI 没有 WPF DynamicResource，由 TaktDynamicResource 在字典替换后回写已登记属性。
/// DataGridColumn 不是 FrameworkElement，列头只能走 DynamicResource，不能走 ThemeResource。
/// </remarks>
internal static class TaktCultureDictionary
{
    private static readonly List<ResourceBinding> Bindings = [];
    private static readonly object Gate = new();
    private static ITaktSerialTxtTranslationService? _translation;
    private static ITaktSerialTxtCultureService? _culture;
    private static ResourceDictionary? _current;

    /// <summary>
    /// 绑定翻译与语言服务，并装入当前语言字典。
    /// </summary>
    /// <param name="translation">
    /// 翻译服务。
    /// </param>
    /// <param name="culture">
    /// 语言服务。
    /// </param>
    public static void Attach(ITaktSerialTxtTranslationService translation, ITaktSerialTxtCultureService culture)
    {
        _translation = translation ?? throw new ArgumentNullException(nameof(translation));
        if (_culture is not null)
            _culture.CultureChanged -= OnCultureChanged;
        _culture = culture ?? throw new ArgumentNullException(nameof(culture));
        _culture.CultureChanged += OnCultureChanged;
        Apply();
    }

    /// <summary>
    /// 按当前语言重建界面字典，并刷新已登记的 DynamicResource。
    /// </summary>
    public static void Apply()
    {
        if (_translation is null || Application.Current is null)
            return;

        TaktLocalizer.InvalidateCache();
        var cultureCode = _culture?.CurrentCulture;
        if (TaktStringHelper.IsNullOrWhiteSpace(cultureCode))
            cultureCode = TaktLocalizer.CurrentCulture;
        var next = new ResourceDictionary();
        foreach (var row in _translation.GetSerialTxtTranslationListAsync(new TaktSerialTxtTranslationQueryDto { PageSize = 0, CultureCode = cultureCode }).GetAwaiter().GetResult().Items)
        {
            if (TaktStringHelper.IsNullOrEmpty(row.TransKey) || next.ContainsKey(row.TransKey))
                continue;
            next[row.TransKey] = ReadCultureText(row.TransKey, cultureCode, row.TransValue);
        }

        if (!_translation.IsDatabaseLoaded)
        {
            foreach (var key in TaktPreLoginText.Keys)
                next[key] = TaktPreLoginText.Text(cultureCode, key);
        }

        var merged = Application.Current.Resources.MergedDictionaries;
        if (_current is not null)
            merged.Remove(_current);
        merged.Add(next);
        _current = next;
        RefreshBindings();
    }

    /// <summary>
    /// 按指定语言取界面字典文案。
    /// </summary>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    /// <param name="cultureCode">
    /// 当前语言代码。
    /// </param>
    /// <param name="stored">
    /// 该语言已装入的译文。
    /// </param>
    /// <returns>
    /// 当前语言文案。
    /// </returns>
    /// <remarks>
    /// 先取指定语言译文。该语言没有而英文有时退回英文，全部没有则退回翻译键。
    /// </remarks>
    private static string ReadCultureText(string key, string cultureCode, string? stored)
    {
        if ((_translation is null || !_translation.IsDatabaseLoaded) && TaktPreLoginText.TryGet(cultureCode, key, out var preLogin))
            return preLogin;

        if (!TaktStringHelper.IsNullOrWhiteSpace(stored)
            && !string.Equals(stored, key, StringComparison.Ordinal)
            && !stored.Contains("ui.text.", StringComparison.Ordinal))
            return stored;

        var seed = TaktTranslationSeed.Text(cultureCode, key);
        return _translation is null
            ? seed
            : _translation.GetText(cultureCode, key, seed);
    }

    /// <summary>
    /// 按当前字典取文案。
    /// </summary>
    /// <param name="key">
    /// 英文翻译键。
    /// </param>
    /// <returns>
    /// 当前语言文案；没有时返回原文。
    /// </returns>
    public static string Get(string? key)
    {
        if (TaktStringHelper.IsNullOrEmpty(key))
            return key ?? string.Empty;
        var cultureCode = _culture?.CurrentCulture;
        if (TaktStringHelper.IsNullOrWhiteSpace(cultureCode))
            cultureCode = TaktPreLoginText.OsCulture();
        if ((_translation is null || !_translation.IsDatabaseLoaded) && TaktPreLoginText.TryGet(cultureCode, key, out var preLogin))
            return preLogin;
        if (_current is not null && _current.TryGetValue(key, out var value) && value is string text && !TaktStringHelper.IsNullOrWhiteSpace(text)
            && !string.Equals(text, key, StringComparison.Ordinal)
            && !text.Contains("ui.text.", StringComparison.Ordinal))
            return text;
        return TaktLocalizer.T(key);
    }

    /// <summary>
    /// 登记 DynamicResource 目标，并立即写入当前语言文案。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="targetProperty">
    /// 目标属性。
    /// </param>
    /// <param name="key">
    /// 翻译键。
    /// </param>
    public static void Bind(object? target, object? targetProperty, string key)
    {
        if (target is null || TaktStringHelper.IsNullOrEmpty(key))
            return;

        if (target is Window window && IsTitleProperty(targetProperty))
        {
            AddBinding(new ResourceBinding(window, null, key, value => window.Title = WithTitleSuffix(window.Title, value)));
            window.Title = WithTitleSuffix(window.Title, Get(key));
            return;
        }

        if (target is DataGridColumn column && IsHeaderProperty(targetProperty))
        {
            AddBinding(new ResourceBinding(column, null, key, value => column.Header = value));
            column.Header = Get(key);
            return;
        }

        if (target is TitleBar titleBar && IsTitleProperty(targetProperty))
        {
            AddBinding(new ResourceBinding(titleBar, TitleBar.TitleProperty, key, value => titleBar.Title = WithTitleSuffix(titleBar.Title, value)));
            titleBar.Title = WithTitleSuffix(titleBar.Title, Get(key));
            return;
        }

        if (target is not DependencyObject dependency || !TryResolveProperty(target, targetProperty, out var property))
            return;

        AddBinding(new ResourceBinding(dependency, property, key, value => dependency.SetValue(property, value)));
        dependency.SetValue(property, Get(key));
    }

    /// <summary>
    /// 判断窗口标题是否已由 DynamicResource 提供。
    /// </summary>
    /// <param name="window">
    /// 目标窗口。
    /// </param>
    /// <returns>
    /// 已登记时为 true。
    /// </returns>
    public static bool IsWindowTitleBound(Window window)
    {
        lock (Gate)
        {
            PruneLocked();
            foreach (var binding in Bindings)
            {
                if (binding.Property is null
                    && binding.Target.TryGetTarget(out var current)
                    && ReferenceEquals(current, window))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 判断依赖属性是否已由 DynamicResource 提供。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="property">
    /// 依赖属性。
    /// </param>
    /// <returns>
    /// 已登记时为 true。
    /// </returns>
    public static bool IsBound(DependencyObject target, DependencyProperty property)
    {
        lock (Gate)
        {
            PruneLocked();
            foreach (var binding in Bindings)
            {
                if (binding.Property == property
                    && binding.Target.TryGetTarget(out var current)
                    && ReferenceEquals(current, target))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 判断表格列头是否已由 DynamicResource 提供。
    /// </summary>
    /// <param name="column">
    /// 表格列。
    /// </param>
    /// <returns>
    /// 已登记时为 true。
    /// </returns>
    /// <remarks>
    /// DataGridColumn.Header 是普通属性，不是依赖属性。
    /// </remarks>
    public static bool IsDataGridHeaderBound(DataGridColumn column)
    {
        lock (Gate)
        {
            PruneLocked();
            foreach (var binding in Bindings)
            {
                if (binding.Property is null
                    && binding.Target.TryGetTarget(out var current)
                    && ReferenceEquals(current, column))
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 语言变更时替换字典。
    /// </summary>
    /// <param name="sender">
    /// 事件源。
    /// </param>
    /// <param name="e">
    /// 事件参数。
    /// </param>
    private static void OnCultureChanged(object? sender, EventArgs e)
    {
        try
        {
            Apply();
        }
        catch (Exception ex)
        {
            Serilog.Log.Warning(ex, "语言切换后刷新界面字典失败");
        }
    }

    /// <summary>
    /// 按当前字典回写全部已登记目标。
    /// </summary>
    private static void RefreshBindings()
    {
        List<ResourceBinding> snapshot;
        lock (Gate)
        {
            PruneLocked();
            snapshot = [.. Bindings];
        }

        foreach (var binding in snapshot)
        {
            if (!binding.Target.TryGetTarget(out _))
                continue;
            try
            {
                binding.Apply(Get(binding.Key));
            }
            catch (Exception ex)
            {
                Serilog.Log.Debug(ex, "刷新 DynamicResource 失败 Key={Key}", binding.Key);
            }
        }
    }

    /// <summary>
    /// 追加或替换同一目标属性的绑定。
    /// </summary>
    /// <param name="binding">
    /// 新绑定。
    /// </param>
    private static void AddBinding(ResourceBinding binding)
    {
        lock (Gate)
        {
            PruneLocked();
            Bindings.RemoveAll(existing => existing.IsSameTarget(binding));
            Bindings.Add(binding);
        }
    }

    /// <summary>
    /// 去掉已回收目标。
    /// </summary>
    private static void PruneLocked()
    {
        for (var i = Bindings.Count - 1; i >= 0; i--)
        {
            if (!Bindings[i].Target.TryGetTarget(out _))
                Bindings.RemoveAt(i);
        }
    }

    /// <summary>
    /// 保留窗口标题中的产品名后缀。
    /// </summary>
    /// <param name="current">
    /// 当前标题。
    /// </param>
    /// <param name="value">
    /// 当前语言标题。
    /// </param>
    /// <returns>
    /// 带产品名后缀的标题。
    /// </returns>
    private static string WithTitleSuffix(string? current, string value)
    {
        const string sep = " — ";
        if (TaktStringHelper.IsNullOrEmpty(current))
            return value;
        var index = current.IndexOf(sep, StringComparison.Ordinal);
        return index < 0 ? value : value + sep + TaktLocalizer.T(TaktBrand.ProductName);
    }

    /// <summary>
    /// 判断目标属性是否为窗口标题。
    /// </summary>
    /// <param name="targetProperty">
    /// 目标属性。
    /// </param>
    /// <returns>
    /// 标题属性时为 true。
    /// </returns>
    private static bool IsTitleProperty(object? targetProperty)
        => string.Equals(ReadPropertyName(targetProperty), "Title", StringComparison.Ordinal);

    /// <summary>
    /// 判断目标属性是否为表格列头。
    /// </summary>
    /// <param name="targetProperty">
    /// 目标属性。
    /// </param>
    /// <returns>
    /// 列头属性时为 true。
    /// </returns>
    private static bool IsHeaderProperty(object? targetProperty)
        => string.Equals(ReadPropertyName(targetProperty), "Header", StringComparison.Ordinal);

    /// <summary>
    /// 把标记扩展给出的目标属性解析为依赖属性。
    /// </summary>
    /// <param name="target">
    /// 目标对象。
    /// </param>
    /// <param name="targetProperty">
    /// 标记扩展目标属性。
    /// </param>
    /// <param name="property">
    /// 解析出的依赖属性。
    /// </param>
    /// <returns>
    /// 解析成功时为 true。
    /// </returns>
    private static bool TryResolveProperty(object target, object? targetProperty, out DependencyProperty property)
    {
        if (targetProperty is DependencyProperty dependencyProperty)
        {
            property = dependencyProperty;
            return true;
        }

        var name = ReadPropertyName(targetProperty);
        property = null!;
        if (TaktStringHelper.IsNullOrEmpty(name))
            return false;

        if (string.Equals(name, "ToolTip", StringComparison.Ordinal))
        {
            property = ToolTipService.ToolTipProperty;
            return true;
        }

        for (var type = target.GetType(); type is not null; type = type.BaseType)
        {
            var field = type.GetField(name + "Property", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            if (field?.GetValue(null) is DependencyProperty fromField)
            {
                property = fromField;
                return true;
            }

            var info = type.GetProperty(name + "Property", BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            if (info?.GetValue(null) is DependencyProperty fromProperty)
            {
                property = fromProperty;
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 读取标记扩展目标属性名。
    /// </summary>
    /// <param name="targetProperty">
    /// 目标属性。
    /// </param>
    /// <returns>
    /// 属性名；无法读取时为 null。
    /// </returns>
    private static string? ReadPropertyName(object? targetProperty)
    {
        if (targetProperty is null)
            return null;
        if (targetProperty is string name)
            return name;
        return targetProperty.GetType().GetProperty("Name")?.GetValue(targetProperty) as string;
    }

    /// <summary>
    /// 一条 DynamicResource 绑定。
    /// </summary>
    private sealed class ResourceBinding
    {
        /// <summary>
        /// 构造绑定。
        /// </summary>
        /// <param name="target">
        /// 目标对象。
        /// </param>
        /// <param name="property">
        /// 依赖属性；窗口标题为 null。
        /// </param>
        /// <param name="key">
        /// 翻译键。
        /// </param>
        /// <param name="apply">
        /// 写回当前语言文案。
        /// </param>
        public ResourceBinding(object target, DependencyProperty? property, string key, Action<string> apply)
        {
            Target = new WeakReference<object>(target);
            Property = property;
            Key = key;
            Apply = apply;
        }

        /// <summary>
        /// 目标弱引用。
        /// </summary>
        public WeakReference<object> Target { get; }

        /// <summary>
        /// 依赖属性。
        /// </summary>
        public DependencyProperty? Property { get; }

        /// <summary>
        /// 翻译键。
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// 写回当前语言文案。
        /// </summary>
        public Action<string> Apply { get; }

        /// <summary>
        /// 判断是否指向同一目标属性。
        /// </summary>
        /// <param name="other">
        /// 另一条绑定。
        /// </param>
        /// <returns>
        /// 同一目标属性时为 true。
        /// </returns>
        public bool IsSameTarget(ResourceBinding other)
        {
            if (!Target.TryGetTarget(out var left) || !other.Target.TryGetTarget(out var right))
                return false;
            return ReferenceEquals(left, right) && Property == other.Property;
        }
    }
}
