// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktTransModuleDict.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：翻译模块字典。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 翻译模块字典。
/// </summary>
/// <remarks>
/// 对应翻译表 Module。
/// Frontend=前端，Ui=界面文案，Entity=实体与字段，Dict=字典数据，User=角色与用户，Culture=语言名称。
/// </remarks>
public static class TaktTransModuleDict
{
    /// <summary>
    /// 默认模块。
    /// </summary>
    /// <remarks>
    /// 新增翻译未指定模块时使用。
    /// </remarks>
    public const string Frontend = "Frontend";

    /// <summary>
    /// 字典项。
    /// </summary>
    /// <remarks>
    /// Value 为库内取值，Label 为翻译键 dict.transmodule.*。
    /// </remarks>
    public static readonly IReadOnlyList<(string Value, string Label)> Options =
    [
        ("Frontend", "dict.transmodule.frontend"),
        ("Ui", "dict.transmodule.ui"),
        ("Entity", "dict.transmodule.entity"),
        ("Dict", "dict.transmodule.dict"),
        ("User", "dict.transmodule.user"),
        ("Culture", "dict.transmodule.culture")
    ];

    /// <summary>
    /// 判断取值是否在字典内。
    /// </summary>
    /// <param name="value">
    /// 待判断的取值。
    /// </param>
    /// <returns>
    /// 在字典内时为 true。
    /// </returns>
    /// <remarks>
    /// 比较时忽略大小写。
    /// </remarks>
    public static bool Contains(string? value)
        => Options.Any(option => string.Equals(option.Value, value, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// 把取值转成字典内的标准写法。
    /// </summary>
    /// <param name="value">
    /// 待转换的取值。
    /// </param>
    /// <returns>
    /// 字典内的标准写法。
    /// </returns>
    /// <remarks>
    /// 不在字典内时抛出 InvalidOperationException。
    /// </remarks>
    public static string Normalize(string value)
        => Options.FirstOrDefault(option => string.Equals(option.Value, value.Trim(), StringComparison.OrdinalIgnoreCase)).Value
            ?? throw new InvalidOperationException("ui.text.module.invalid");
}
