// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktDialogField.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：字段录入对话框中的一项。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Common;

namespace Takt.Serial.Services;

/// <summary>
/// 字段录入对话框中的一项。
/// </summary>
/// <remarks>
/// IsReadOnly：true=只读。
/// IsRequired：true=确认前不可空白。
/// Dict 非空时按字典录入：是否字典用开关，其余 IsRadio=true 用单选，否则用下拉按钮，保存时返回字典值。
/// Options 非空时用下拉按钮选择字典项。
/// IsAvatar：true=头像选择，空值显示默认图标。
/// </remarks>
public sealed class TaktDialogField
{
    /// <summary>
    /// 构造字段项。
    /// </summary>
    /// <param name="label">
    /// 标签。
    /// </param>
    /// <param name="value">
    /// 初始值。
    /// </param>
    /// <param name="isReadOnly">
    /// 是否只读。
    /// </param>
    /// <param name="isRequired">
    /// 是否必填。
    /// </param>
    /// <param name="options">
    /// 字典选项。为空时使用文本框。
    /// </param>
    /// <param name="isAvatar">
    /// 是否为头像选择。
    /// </param>
    /// <param name="pattern">
    /// 确认时使用的正则。为空时按字段标签关联 TaktRegexHelper。
    /// </param>
    /// <param name="dict">
    /// 字典。非空时是否字典用开关，其余单选用单选，否则用下拉按钮。
    /// </param>
    public TaktDialogField(
        string label,
        string value,
        bool isReadOnly = false,
        bool isRequired = false,
        IReadOnlyList<string>? options = null,
        bool isAvatar = false,
        string? pattern = null,
        TaktQueryDict? dict = null)
    {
        Label = label ?? string.Empty;
        Value = value ?? string.Empty;
        IsReadOnly = isReadOnly;
        IsRequired = isRequired;
        Options = options ?? [];
        IsAvatar = isAvatar;
        Pattern = pattern ?? string.Empty;
        Dict = dict;
    }

    /// <summary>
    /// 标签。
    /// </summary>
    public string Label { get; }

    /// <summary>
    /// 初始值。
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// 是否只读。
    /// </summary>
    /// <remarks>
    /// true=只读，false=可改。
    /// </remarks>
    public bool IsReadOnly { get; }

    /// <summary>
    /// 是否必填。
    /// </summary>
    /// <remarks>
    /// true=确认前不可空白，false=可空。
    /// </remarks>
    public bool IsRequired { get; }

    /// <summary>
    /// 字典选项。
    /// </summary>
    /// <remarks>
    /// 非空时录入框显示为下拉按钮，保存时返回所选字典名称。
    /// </remarks>
    public IReadOnlyList<string> Options { get; }

    /// <summary>
    /// 是否为头像选择。
    /// </summary>
    /// <remarks>
    /// true=显示默认图标或本地图片，并提供选择与清除。
    /// 支持 svg、gif、png、jpg。空值表示默认图标。
    /// </remarks>
    public bool IsAvatar { get; }

    /// <summary>
    /// 字段格式正则。
    /// </summary>
    /// <remarks>
    /// 来自 TaktRegexHelper。空字符串表示按标签自动关联。
    /// </remarks>
    public string Pattern { get; }

    /// <summary>
    /// 字典。
    /// </summary>
    /// <remarks>
    /// 是否字典用开关；其余 IsRadio=true 用单选，false 用下拉按钮。初始值与返回值都是字典值。
    /// </remarks>
    public TaktQueryDict? Dict { get; }
}
