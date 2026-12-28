// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Constants
// 文件名称：TaktFlagDict.cs
// 创建时间：2026-12-25
// 创建人：Takt365(Cursor AI)
// 功能描述：是否类标志字典：是否默认、是否内置、是否启用、是否授权。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Constants;

/// <summary>
/// 是否类标志字典。
/// </summary>
/// <remarks>
/// 库内取值：1=是，0=否。
/// 新增、编辑用开关，高级查询用单选。字典项顺序为 1、0。
/// </remarks>
public static class TaktFlagDict
{
    /// <summary>
    /// 是。
    /// </summary>
    public const string Yes = "1";

    /// <summary>
    /// 否。
    /// </summary>
    public const string No = "0";

    /// <summary>
    /// 字典取值。
    /// </summary>
    /// <remarks>
    /// 顺序：1、0。
    /// </remarks>
    public static readonly string[] Values = [Yes, No];

    /// <summary>
    /// 是的显示名称。
    /// </summary>
    public const string YesName = "ui.text.yes.message";

    /// <summary>
    /// 否的显示名称。
    /// </summary>
    public const string NoName = "ui.text.no2.message";

    /// <summary>
    /// 把标志值转成显示名称。
    /// </summary>
    /// <param name="value">
    /// 标志值。
    /// </param>
    /// <returns>
    /// 1 返回是，0 返回否；其他值原样返回。
    /// </returns>
    public static string DisplayName(string? value)
        => value switch
        {
            Yes => YesName,
            No => NoName,
            _ => value ?? string.Empty
        };
}
