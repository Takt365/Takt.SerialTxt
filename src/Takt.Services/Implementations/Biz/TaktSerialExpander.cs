// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSerialExpander.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：按 Lean.Serial SerialMain.GetSerialData 展开 OUTSERIAL。 末两位为 0 时取末三位作条数，字母位置用第一次出现；否则取末两位，字母位置用最后一次出现。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 按 Lean.Serial SerialMain.GetSerialData 展开 OUTSERIAL。
/// 末两位为 0 时取末三位作条数，字母位置用第一次出现；否则取末两位，字母位置用最后一次出现。
/// </summary>
internal static class TaktSerialExpander
{
    /// <summary>
    /// 展开出库序号。
    /// </summary>
    /// <param name="outSerial">
    /// 出库序号。
    /// </param>
    /// <returns>
    /// 展开后的中间序号。
    /// </returns>
    public static IReadOnlyList<string> Expand(string outSerial)
    {
        if (TaktStringHelper.IsNullOrEmpty(outSerial))
            return [];

        var fs = outSerial.Length;
        var tail2 = int.Parse(TaktStringHelper.Right(outSerial, 2));
        if (tail2 == 0)
            return ExpandCount(outSerial, fs, int.Parse(TaktStringHelper.Right(outSerial, 3)), 3);

        return ExpandCount(outSerial, fs, int.Parse(TaktStringHelper.Right(outSerial, 2)), 2);
    }

    /// <summary>
    /// 按条数展开中间序号。
    /// </summary>
    /// <param name="serial">
    /// 出库序号。
    /// </param>
    /// <param name="fs">
    /// 序号长度。
    /// </param>
    /// <param name="count">
    /// 展开条数。
    /// </param>
    /// <param name="suffixLen">
    /// 数量后缀长度。
    /// </param>
    /// <returns>
    /// 展开后的中间序号。
    /// </returns>

    private static List<string> ExpandCount(string serial, int fs, int count, int suffixLen)
    {
        var list = new List<string>(Math.Max(count, 0));
        for (var i = 0; i < count; i++)
        {
            var body = TaktStringHelper.Mid(serial, 10, fs - 10 - suffixLen);
            if (TaktStringHelper.IsDigits(body))
            {
                var len = int.Parse(body) + i;
                list.Add(TaktStringHelper.PadDigits(len, 7));
                continue;
            }

            var cc = body.Last(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));
            var index = suffixLen == 3 ? body.IndexOf(cc) + 1 : body.LastIndexOf(cc) + 1;
            var prefix = TaktStringHelper.Left(body, index);
            var digits = TaktStringHelper.Mid(body, index, body.Length - index);
            var value = int.Parse(digits) + i;
            var width = digits.Length;
            list.Add(prefix + TaktStringHelper.PadDigits(value, width));
        }

        return list;
    }
}
