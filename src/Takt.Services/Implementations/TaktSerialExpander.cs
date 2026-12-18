using System.Text.RegularExpressions;

namespace Takt.Services;

/// <summary>
/// 按 Lean.Serial SerialMain.GetSerialData 展开 OUTSERIAL。
/// 末两位为 0 时取末三位作条数，字母位置用第一次出现；否则取末两位，字母位置用最后一次出现。
/// </summary>
internal static class TaktSerialExpander
{
    private static readonly Regex Digits = new("^[0-9]+$", RegexOptions.CultureInvariant);

    public static IReadOnlyList<string> Expand(string outSerial)
    {
        if (string.IsNullOrEmpty(outSerial))
            return [];

        var fs = outSerial.Length;
        var tail2 = int.Parse(outSerial.Substring(fs - 2, 2));
        if (tail2 == 0)
            return ExpandCount(outSerial, fs, int.Parse(outSerial.Substring(fs - 3, 3)), 3);

        return ExpandCount(outSerial, fs, int.Parse(outSerial.Substring(fs - 2, 2)), 2);
    }

    private static List<string> ExpandCount(string serial, int fs, int count, int suffixLen)
    {
        var list = new List<string>(Math.Max(count, 0));
        for (var i = 0; i < count; i++)
        {
            var body = serial.Substring(10, fs - 10 - suffixLen);
            if (Digits.IsMatch(body))
            {
                var len = int.Parse(serial.Substring(10, fs - 10 - suffixLen)) + i;
                list.Add(len.ToString().Length != 7 ? len.ToString("D7") : len.ToString());
                continue;
            }

            var cc = body.Last(c => (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'));
            var index = suffixLen == 3 ? body.IndexOf(cc) + 1 : body.LastIndexOf(cc) + 1;
            var prefix = body.Substring(0, index);
            var digits = body.Substring(index, body.Length - index);
            var value = int.Parse(digits) + i;
            var width = digits.Length;
            var formatted = value.ToString().Length != width ? value.ToString("D" + width) : value.ToString();
            list.Add(prefix + formatted);
        }

        return list;
    }
}
