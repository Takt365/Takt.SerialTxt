// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.ViewModels
// 文件名称：TaktTransposeRow.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：通用表格转置后的一行，对应原表的一列。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Serial.ViewModels;

/// <summary>
/// 通用表格转置行。
/// </summary>
/// <remarks>
/// FieldName 为原列标题。索引器按转置列键取原行单元格文本。
/// </remarks>
public sealed class TaktTransposeRow
{
    private readonly Dictionary<string, string> _values;

    /// <summary>
    /// 构造转置行。
    /// </summary>
    /// <param name="fieldName">
    /// 原列标题。
    /// </param>
    /// <param name="values">
    /// 转置列键到单元格文本。
    /// </param>
    public TaktTransposeRow(string fieldName, IReadOnlyDictionary<string, string> values)
    {
        FieldName = fieldName;
        _values = new Dictionary<string, string>(values, StringComparer.Ordinal);
    }

    /// <summary>
    /// 原列标题。
    /// </summary>
    public string FieldName { get; }

    /// <summary>
    /// 按转置列键取单元格文本。
    /// </summary>
    /// <param name="columnKey">
    /// 转置列键，例如 C0。
    /// </param>
    /// <returns>
    /// 单元格文本；没有则为空字符串。
    /// </returns>
    public string this[string columnKey]
        => _values.TryGetValue(columnKey, out var value) ? value : string.Empty;

    /// <summary>
    /// 读取指定转置列的单元格文本。
    /// </summary>
    /// <param name="columnKey">
    /// 转置列键。
    /// </param>
    /// <returns>
    /// 单元格文本；没有则为空字符串。
    /// </returns>
    public string GetValue(string columnKey) => this[columnKey];
}
