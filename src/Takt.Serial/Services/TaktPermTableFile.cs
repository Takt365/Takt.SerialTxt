// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Services
// 文件名称：TaktPermTableFile.cs
// 创建时间：2026-12-20
// 创建人：Takt365(Cursor AI)
// 功能描述：权限、语言、翻译表格的 xlsx 导入导出。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using OfficeOpenXml;
using Takt.Serial.Localization;

namespace Takt.Serial.Services;

/// <summary>
/// 表格 xlsx 读写。
/// </summary>
/// <remarks>
/// 只支持 .xlsx。首行为表头。空行跳过。
/// </remarks>
public static class TaktPermTableFile
{
    /// <summary>
    /// 写出 xlsx。
    /// </summary>
    /// <param name="path">
    /// 目标路径。
    /// </param>
    /// <param name="headers">
    /// 表头。
    /// </param>
    /// <param name="rows">
    /// 数据行。
    /// </param>
    public static void WriteXlsx(string path, IReadOnlyList<string> headers, IReadOnlyList<IReadOnlyList<string>> rows)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        ArgumentNullException.ThrowIfNull(headers);
        ArgumentNullException.ThrowIfNull(rows);

        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add("Sheet1");
        for (var i = 0; i < headers.Count; i++)
            sheet.Cells[1, i + 1].Value = TaktDownloadName.Text(headers[i]);
        if (headers.Count > 0)
        {
            using var header = sheet.Cells[1, 1, 1, headers.Count];
            header.Style.Font.Bold = true;
        }

        for (var r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            for (var c = 0; c < row.Count; c++)
                sheet.Cells[r + 2, c + 1].Value = row[c];
        }

        var lastRow = Math.Max(1, rows.Count + 1);
        var lastCol = Math.Max(1, headers.Count);
        sheet.Cells[1, 1, lastRow, lastCol].AutoFitColumns();
        package.SaveAs(new FileInfo(path));
    }

    /// <summary>
    /// 读取 xlsx 首个工作表，跳过空行。
    /// </summary>
    /// <param name="path">
    /// 源路径。
    /// </param>
    /// <returns>
    /// 含表头的行列表。
    /// </returns>
    public static List<string[]> ReadXlsx(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        if (!File.Exists(path))
            throw new FileNotFoundException("ui.text.theimportfiledoesnotexist.message", path);
        if (!string.Equals(Path.GetExtension(path), ".xlsx", StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("ui.text.xlsx.message");

        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage(new FileInfo(path));
        var sheet = package.Workbook.Worksheets.FirstOrDefault();
        if (sheet?.Dimension is null)
            throw new InvalidOperationException("ui.text.therearenoworksheetsavailableinexcel.message");

        var rows = new List<string[]>();
        var columnCount = sheet.Dimension.End.Column;
        for (var r = 1; r <= sheet.Dimension.End.Row; r++)
        {
            var values = new string[columnCount];
            var empty = true;
            for (var c = 1; c <= columnCount; c++)
            {
                values[c - 1] = sheet.Cells[r, c].Text?.Trim() ?? string.Empty;
                if (!TaktStringHelper.IsNullOrWhiteSpace(values[c - 1]))
                    empty = false;
            }

            if (!empty)
                rows.Add(values);
        }

        if (rows.Count == 0)
            throw new InvalidOperationException("ui.text.excel.message");
        return rows;
    }
}
