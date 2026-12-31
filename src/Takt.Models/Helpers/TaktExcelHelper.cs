// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Helpers
// 文件名称：TaktExcelHelper.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：实体传输对象的 Excel 模板、导入读取与导出文件。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;
using System.Reflection;
using System.Xml.Linq;
using OfficeOpenXml;

namespace Takt.Models.Helpers;

/// <summary>
/// 实体传输对象的 Excel 文件读写。
/// </summary>
/// <remarks>
/// 表头优先使用传输对象属性的 XML 摘要，导入时同时识别属性名。
/// </remarks>
public static class TaktExcelHelper
{
    private static readonly object Gate = new();
    private static readonly Dictionary<string, Dictionary<string, string>> SummaryCache = new(StringComparer.Ordinal);

    /// <summary>
    /// 生成导入模板。
    /// </summary>
    /// <param name="importType">
    /// 导入传输对象类型。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用类型名。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用类型名加模板后缀。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public static (string fileName, byte[] content) BuildTemplate(Type importType, string? sheetName, string? fileName)
    {
        var columns = GetColumns(importType);
        var sheet = ResolveSheetName(sheetName, importType.Name);
        var bytes = WriteWorkbook(sheet, columns, []);
        return (ResolveFileName(fileName, importType.Name + "Template"), bytes);
    }

    /// <summary>
    /// 生成导出文件。
    /// </summary>
    /// <typeparam name="TExport">
    /// 导出传输对象。
    /// </typeparam>
    /// <param name="rows">
    /// 导出行。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用类型名。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用类型名加时间。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public static (string fileName, byte[] fileContent) BuildExport<TExport>(IReadOnlyList<TExport> rows, string? sheetName, string? fileName)
    {
        var columns = GetColumns(typeof(TExport));
        var cells = new List<object?[]>(rows.Count);
        foreach (var row in rows)
        {
            var values = new object?[columns.Count];
            for (var i = 0; i < columns.Count; i++)
                values[i] = columns[i].Property.GetValue(row);
            cells.Add(values);
        }

        var sheet = ResolveSheetName(sheetName, typeof(TExport).Name);
        var bytes = WriteWorkbook(sheet, columns, cells);
        return (ResolveFileName(fileName, typeof(TExport).Name + TaktDateHelper.FormatStamp(DateTime.Now, CultureInfo.InvariantCulture)), bytes);
    }

    /// <summary>
    /// 从 Excel 流读取导入行。
    /// </summary>
    /// <typeparam name="TImport">
    /// 导入传输对象。
    /// </typeparam>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时读取第一张工作表。
    /// </param>
    /// <returns>
    /// 行号、导入对象与解析错误。
    /// </returns>
    public static List<(int RowNumber, TImport? Row, string? Error)> ReadImport<TImport>(Stream fileStream, string? sheetName)
        where TImport : new()
    {
        ArgumentNullException.ThrowIfNull(fileStream);
        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage(fileStream);
        var sheet = TaktStringHelper.IsNullOrWhiteSpace(sheetName)
            ? package.Workbook.Worksheets.FirstOrDefault()
            : package.Workbook.Worksheets[sheetName.Trim()];
        if (sheet?.Dimension is null)
            throw new InvalidOperationException("ui.text.therearenoworksheetsavailableinexcel.message");

        var columns = GetColumns(typeof(TImport));
        var map = new Dictionary<int, ExcelColumn>();
        for (var c = 1; c <= sheet.Dimension.End.Column; c++)
        {
            var header = Convert.ToString(sheet.Cells[1, c].Value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
            if (header.Length == 0)
                continue;
            var column = columns.FirstOrDefault(x =>
                string.Equals(x.Header, header, StringComparison.OrdinalIgnoreCase)
                || string.Equals(x.Property.Name, header, StringComparison.OrdinalIgnoreCase));
            if (column is not null)
                map[c] = column;
        }

        if (map.Count == 0)
            throw new InvalidOperationException("ui.text.excelheadermismatch.invalid");

        var result = new List<(int RowNumber, TImport? Row, string? Error)>();
        for (var r = 2; r <= sheet.Dimension.End.Row; r++)
        {
            var blank = true;
            foreach (var c in map.Keys)
            {
                var text = Convert.ToString(sheet.Cells[r, c].Value, CultureInfo.InvariantCulture);
                if (!TaktStringHelper.IsNullOrWhiteSpace(text))
                {
                    blank = false;
                    break;
                }
            }

            if (blank)
                continue;

            try
            {
                var row = new TImport();
                foreach (var pair in map)
                {
                    var value = ConvertCell(sheet.Cells[r, pair.Key].Value, pair.Value.Property.PropertyType);
                    if (value is not null || Nullable.GetUnderlyingType(pair.Value.Property.PropertyType) is not null)
                        pair.Value.Property.SetValue(row, value);
                }

                result.Add((r, row, null));
            }
            catch (Exception ex)
            {
                result.Add((r, default, ex.Message));
            }
        }

        return result;
    }

    /// <summary>
    /// 逐行导入，单行失败不影响其余行。
    /// </summary>
    /// <typeparam name="TImport">
    /// 导入传输对象。
    /// </typeparam>
    /// <param name="fileStream">
    /// Excel 文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="validate">
    /// 校验一行导入数据。
    /// </param>
    /// <param name="write">
    /// 写入一行。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public static (int success, int fail, List<string> errors) ImportFile<TImport>(Stream fileStream, string? sheetName, Action<TImport> validate, Action<TImport> write)
        where TImport : new()
    {
        var parsed = ReadImport<TImport>(fileStream, sheetName);
        var success = 0;
        var fail = 0;
        var errors = new List<string>();
        foreach (var item in parsed)
        {
            if (item.Error is not null || item.Row is null)
            {
                fail++;
                errors.Add("第 " + item.RowNumber + " 行：" + (item.Error ?? "无法读取。"));
                continue;
            }

            try
            {
                validate(item.Row);
                write(item.Row);
                success++;
            }
            catch (Exception ex)
            {
                fail++;
                errors.Add("第 " + item.RowNumber + " 行：" + ex.Message);
            }
        }

        return (success, fail, errors);
    }

    /// <summary>
    /// 写出工作簿。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。
    /// </param>
    /// <param name="columns">
    /// 列定义。
    /// </param>
    /// <param name="rows">
    /// 数据行。
    /// </param>
    /// <returns>
    /// xlsx 内容。
    /// </returns>
    private static byte[] WriteWorkbook(string sheetName, List<ExcelColumn> columns, List<object?[]> rows)
    {
        ExcelPackage.License.SetNonCommercialOrganization("Takt");
        using var package = new ExcelPackage();
        var sheet = package.Workbook.Worksheets.Add(sheetName);
        for (var i = 0; i < columns.Count; i++)
            sheet.Cells[1, i + 1].Value = columns[i].Header;
        if (columns.Count > 0)
        {
            using var header = sheet.Cells[1, 1, 1, columns.Count];
            header.Style.Font.Bold = true;
        }

        for (var r = 0; r < rows.Count; r++)
        {
            for (var c = 0; c < columns.Count; c++)
            {
                var value = rows[r][c];
                if (value is DateTime date)
                {
                    sheet.Cells[r + 2, c + 1].Value = date;
                    sheet.Cells[r + 2, c + 1].Style.Numberformat.Format = "yyyy-mm-dd hh:mm:ss";
                }
                else
                {
                    sheet.Cells[r + 2, c + 1].Value = value;
                }
            }
        }

        if (columns.Count > 0)
            sheet.Cells[1, 1, Math.Max(1, rows.Count + 1), columns.Count].AutoFitColumns();
        return package.GetAsByteArray();
    }

    /// <summary>
    /// 读取传输对象的 Excel 列。
    /// </summary>
    /// <param name="type">
    /// 传输对象类型。
    /// </param>
    /// <returns>
    /// 列定义。
    /// </returns>
    private static List<ExcelColumn> GetColumns(Type type)
    {
        var summaries = LoadSummaries(type.Assembly);
        var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var columns = new List<ExcelColumn>();
        foreach (var property in type.GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (!property.CanRead || !property.CanWrite)
                continue;
            if (property.PropertyType == typeof(byte[]))
                continue;
            var key = "P:" + type.FullName + "." + property.Name;
            var header = summaries.TryGetValue(key, out var summary) && summary.Length > 0 ? summary : property.Name;
            if (!used.Add(header))
            {
                header = header + "(" + property.Name + ")";
                used.Add(header);
            }

            columns.Add(new ExcelColumn(property, header));
        }

        return columns;
    }

    /// <summary>
    /// 读取程序集 XML 文档中的属性摘要。
    /// </summary>
    /// <param name="assembly">
    /// 传输对象所在程序集。
    /// </param>
    /// <returns>
    /// 成员名到摘要。
    /// </returns>
    private static Dictionary<string, string> LoadSummaries(Assembly assembly)
    {
        var name = assembly.GetName().Name ?? string.Empty;
        lock (Gate)
        {
            if (SummaryCache.TryGetValue(name, out var cached))
                return cached;

            var map = new Dictionary<string, string>(StringComparer.Ordinal);
            var path = Path.Combine(AppContext.BaseDirectory, name + ".xml");
            if (!File.Exists(path) && !TaktStringHelper.IsNullOrWhiteSpace(assembly.Location))
                path = Path.ChangeExtension(assembly.Location, ".xml");
            if (File.Exists(path))
            {
                var doc = XDocument.Load(path);
                foreach (var member in doc.Descendants("member"))
                {
                    var memberName = (string?)member.Attribute("name");
                    if (memberName is null || !memberName.StartsWith("P:", StringComparison.Ordinal))
                        continue;
                    var summary = member.Element("summary")?.Value ?? string.Empty;
                    summary = string.Join(string.Empty, summary.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries).Select(x => x.Trim()));
                    summary = summary.Trim().TrimEnd('。');
                    if (summary.Length > 0)
                        map[memberName] = summary;
                }
            }

            SummaryCache[name] = map;
            return map;
        }
    }

    /// <summary>
    /// 把单元格值转成属性类型。
    /// </summary>
    /// <param name="value">
    /// 单元格值。
    /// </param>
    /// <param name="target">
    /// 属性类型。
    /// </param>
    /// <returns>
    /// 转换后的值。空单元格返回 null。
    /// </returns>
    private static object? ConvertCell(object? value, Type target)
    {
        var underlying = Nullable.GetUnderlyingType(target) ?? target;
        if (value is null)
            return underlying == typeof(string) && Nullable.GetUnderlyingType(target) is null ? string.Empty : null;
        var text = Convert.ToString(value, CultureInfo.InvariantCulture)?.Trim() ?? string.Empty;
        if (text.Length == 0)
            return underlying == typeof(string) && Nullable.GetUnderlyingType(target) is null ? string.Empty : null;

        if (underlying == typeof(string))
            return text;
        if (underlying == typeof(DateTime))
        {
            if (value is DateTime date)
                return date;
            if (value is double oa)
                return DateTime.FromOADate(oa);
            return DateTime.Parse(text, CultureInfo.InvariantCulture);
        }

        if (underlying == typeof(Guid))
            return Guid.Parse(text);
        if (underlying == typeof(bool))
        {
            if (text is "1" or "是" or "true" or "True")
                return true;
            if (text is "0" or "否" or "false" or "False")
                return false;
            return bool.Parse(text);
        }

        if (underlying.IsEnum)
            return Enum.Parse(underlying, text, ignoreCase: true);
        return Convert.ChangeType(value, underlying, CultureInfo.InvariantCulture);
    }

    /// <summary>
    /// 确定工作表名。
    /// </summary>
    /// <param name="sheetName">
    /// 调用方指定的工作表名。
    /// </param>
    /// <param name="fallback">
    /// 缺省工作表名。
    /// </param>
    /// <returns>
    /// 合法工作表名。
    /// </returns>
    private static string ResolveSheetName(string? sheetName, string fallback)
    {
        var name = TaktStringHelper.IsNullOrWhiteSpace(sheetName) ? fallback : sheetName.Trim();
        foreach (var ch in new[] { ':', '\\', '/', '?', '*', '[', ']' })
            name = name.Replace(ch, '_');
        return name.Length > 31 ? name[..31] : name;
    }

    /// <summary>
    /// 确定导出文件名。
    /// </summary>
    /// <param name="fileName">
    /// 调用方指定的文件名。
    /// </param>
    /// <param name="fallback">
    /// 缺省文件名，不含扩展名。
    /// </param>
    /// <returns>
    /// 带 .xlsx 的文件名。
    /// </returns>
    private static string ResolveFileName(string? fileName, string fallback)
    {
        var name = TaktStringHelper.IsNullOrWhiteSpace(fileName) ? fallback : Path.GetFileName(fileName.Trim());
        name = Takt.Models.Security.TaktPathGuard.RequireFileName(name);
        return name.EndsWith(".xlsx", StringComparison.OrdinalIgnoreCase) ? name : name + ".xlsx";
    }

    /// <summary>
    /// Excel 列。
    /// </summary>
    private sealed class ExcelColumn
    {
        /// <summary>
        /// 构造 Excel 列。
        /// </summary>
        /// <param name="property">
        /// 传输对象属性。
        /// </param>
        /// <param name="header">
        /// 表头。
        /// </param>
        public ExcelColumn(PropertyInfo property, string header)
        {
            Property = property;
            Header = header;
        }

        /// <summary>
        /// 传输对象属性。
        /// </summary>
        public PropertyInfo Property { get; }

        /// <summary>
        /// 表头。
        /// </summary>
        public string Header { get; }
    }
}
