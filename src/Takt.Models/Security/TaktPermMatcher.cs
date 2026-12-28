// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktPermMatcher.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：权限编码灵活匹配（精确、前缀 *、单独 *）。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Constants;

namespace Takt.Models.Security;

/// <summary>
/// 权限编码匹配。
/// </summary>
/// <remarks>
/// 支持 *、serialtxt:schedule:* 与精确码。
/// </remarks>
public static class TaktPermMatcher
{
    /// <summary>
    /// 判断已授予码是否覆盖所需码。
    /// </summary>
    /// <param name="granted">
    /// 已授予权限编码。
    /// </param>
    /// <param name="required">
    /// 当前校验权限编码。
    /// </param>
    /// <returns>
    /// 覆盖时为 true。
    /// </returns>
    public static bool Matches(string granted, string required)
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(granted) || TaktStringHelper.IsNullOrWhiteSpace(required))
            return false;

        granted = granted.Trim();
        required = required.Trim();
        if (granted == "*")
            return true;
        if (string.Equals(granted, required, StringComparison.OrdinalIgnoreCase))
            return true;
        if (granted.EndsWith('*'))
        {
            var prefix = granted[..^1];
            return required.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
        }

        return false;
    }
}
