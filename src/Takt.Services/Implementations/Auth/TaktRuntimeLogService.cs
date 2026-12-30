// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Auth
// 文件名称：TaktRuntimeLogService.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：运行日志服务实现，读取本机 Serilog 滚动文件。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Linq.Expressions;
using System.Text.RegularExpressions;
using Mapster;
using Serilog;
using Takt.Models;
using Takt.Models.Dtos.Auth;
using Takt.Models.Dtos.Biz;
using Takt.Models.Common;
using Takt.Services.Validators;
using Takt.Services.Interfaces.Auth;
using Takt.Services.Interfaces.Biz;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Auth;

/// <summary>
/// 运行日志服务实现。
/// </summary>
/// <remarks>
/// 对应 TaktRuntimeLogDtos。读取 AppContext.BaseDirectory/Logs 下 takt-serialtxt-*.log。
/// </remarks>
public sealed class TaktRuntimeLogService : ITaktRuntimeLogService
{
    /// <summary>
    /// 运行日志文件匹配。
    /// </summary>
    private const string LogPattern = "takt-serialtxt-*.log";

    /// <summary>
    /// 运行日志行匹配。
    /// </summary>
    private static readonly Regex RuntimeLine = new(
        @"^(?<at>\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}\.\d{3} [^ ]+) \[(?<level>[A-Z]{3})\] (?<msg>.*)$",
        RegexOptions.Compiled);

    /// <summary>
    /// 分页查询运行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。日期条件使用 Start、End 后缀。
    /// </param>
    /// <returns>
    /// 分页结果，新记录在前。
    /// </returns>
    public Task<TaktPagedResult<TaktRuntimeLogDto>> GetRuntimeLogListAsync(TaktRuntimeLogQueryDto? query)
        => Task.Run(() =>
        {
            query ??= new TaktRuntimeLogQueryDto();
            var matched = LoadRows().Where(QueryExpression(query).Compile()).ToList();
            var pageIndex = query.PageIndex < 1 ? 1 : query.PageIndex;
            var pageSize = query.PageSize;
            var items = pageSize <= 0
                ? matched
                : matched.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            return new TaktPagedResult<TaktRuntimeLogDto>
            {
                Items = items,
                PageIndex = pageSize <= 0 ? 1 : pageIndex,
                PageSize = pageSize <= 0 ? items.Count : pageSize,
                TotalCount = matched.Count
            };
        });

    /// <summary>
    /// 下载导入模板。
    /// </summary>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] content)> GetRuntimeLogTemplateAsync(string? sheetName = null, string? fileName = null)
        => Task.Run(() => TaktExcelHelper.BuildTemplate(typeof(TaktRuntimeLogImportDto), sheetName, fileName));

    /// <summary>
    /// 导入运行日志。
    /// </summary>
    /// <param name="fileStream">
    /// 日志文件流。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。运行日志按文本读取，此参数不使用。
    /// </param>
    /// <returns>
    /// 成功数、失败数与错误说明。
    /// </returns>
    public Task<(int success, int fail, List<string> errors)> ImportRuntimeLogAsync(Stream fileStream, string? sheetName = null)
        => Task.Run(() =>
        {
            var success = 0;
            var fail = 0;
            var errors = new List<string>();
            var sourcePath = fileStream is FileStream local ? local.Name : string.Empty;
            TaktDtoValidator.EnsureValid(new TaktRuntimeLogImportDto { FilePath = sourcePath });
            using var reader = new StreamReader(fileStream, leaveOpen: true);
            var lineNo = 0;
            while (reader.ReadLine() is { } line)
            {
                lineNo++;
                if (TaktStringHelper.IsNullOrWhiteSpace(line))
                    continue;
                var match = RuntimeLine.Match(line);
                if (!match.Success)
                {
                    fail++;
                    if (errors.Count < 20)
                        errors.Add("ui.text.no.message" + lineNo + "ui.text.rowsarenotinruntimelogformat.message");
                    continue;
                }

                try
                {
                    TaktDtoValidator.EnsureValid(new TaktRuntimeLogCreateDto
                    {
                        Level = match.Groups["level"].Value,
                        Message = match.Groups["msg"].Value,
                    });
                }
                catch (InvalidOperationException ex)
                {
                    fail++;
                    if (errors.Count < 20)
                        errors.Add("ui.text.no.message" + lineNo + "ui.text.rows.message" + ex.Message);
                    continue;
                }

                Log.Information("导入运行日志 {LoggedAt} [{Level}] {Message}", match.Groups["at"].Value, match.Groups["level"].Value, match.Groups["msg"].Value);
                success++;
            }

            return (success, fail, errors);
        });

    /// <summary>
    /// 导出运行日志。
    /// </summary>
    /// <param name="query">
    /// 查询条件。
    /// </param>
    /// <param name="sheetName">
    /// 工作表名。为空时使用默认名称。
    /// </param>
    /// <param name="fileName">
    /// 文件名。为空时使用默认名称。
    /// </param>
    /// <returns>
    /// 文件名与文件内容。
    /// </returns>
    public Task<(string fileName, byte[] fileContent)> ExportRuntimeLogAsync(TaktRuntimeLogQueryDto? query = null, string? sheetName = null, string? fileName = null)
        => Task.Run(() =>
        {
            var rows = LoadRows().Where(QueryExpression(query).Compile()).ToList();
            return TaktExcelHelper.BuildExport(rows.Adapt<List<TaktRuntimeLogExportDto>>(), sheetName, fileName);
        });

    /// <summary>
    /// 读取本机运行日志。
    /// </summary>
    /// <returns>
    /// 运行日志行，新记录在前。
    /// </returns>
    private static List<TaktRuntimeLogDto> LoadRows()
    {
        var logsDir = Path.Combine(AppContext.BaseDirectory, "Logs");
        if (!Directory.Exists(logsDir))
            return [];

        var files = Directory.GetFiles(logsDir, LogPattern)
            .Select(x => new FileInfo(x))
            .OrderByDescending(x => x.LastWriteTimeUtc)
            .ToList();
        var rows = new List<TaktRuntimeLogDto>();
        foreach (var file in files)
        {
            var parsed = ParseRuntimeFile(file.FullName, file.Name);
            for (var i = parsed.Count - 1; i >= 0; i--)
                rows.Add(parsed[i]);
        }

        for (var i = 0; i < rows.Count; i++)
            rows[i].Id = i + 1;

        return rows;
    }

    /// <summary>
    /// 解析一个运行日志文件。
    /// </summary>
    /// <param name="path">
    /// 日志文件路径。
    /// </param>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <returns>
    /// 解析后的运行日志行，按文件顺序。
    /// </returns>
    private static List<TaktRuntimeLogDto> ParseRuntimeFile(string path, string fileName)
    {
        var (lines, startLine) = ReadTailLines(path, 2000);
        var rows = new List<TaktRuntimeLogDto>();
        for (var i = 0; i < lines.Count; i++)
        {
            var parsed = ParseRuntimeLine(fileName, startLine + i, lines[i], rows);
            if (parsed is not null)
                rows.Add(parsed);
        }

        return rows;
    }

    /// <summary>
    /// 读取文件末尾行。
    /// </summary>
    /// <param name="path">
    /// 日志文件路径。
    /// </param>
    /// <param name="maxLines">
    /// 最多保留行数。
    /// </param>
    /// <returns>
    /// 末尾行及起始行号。
    /// </returns>
    private static (List<string> Lines, int StartLine) ReadTailLines(string path, int maxLines)
    {
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var reader = new StreamReader(stream);
        var buffer = new Queue<string>(maxLines);
        var total = 0;
        while (reader.ReadLine() is { } line)
        {
            total++;
            if (buffer.Count == maxLines)
                buffer.Dequeue();
            buffer.Enqueue(line);
        }

        return ([.. buffer], Math.Max(1, total - buffer.Count + 1));
    }

    /// <summary>
    /// 解析一行运行日志；续行并入上一行。
    /// </summary>
    /// <param name="fileName">
    /// 文件名。
    /// </param>
    /// <param name="lineNo">
    /// 行号。
    /// </param>
    /// <param name="line">
    /// 原文。
    /// </param>
    /// <param name="rows">
    /// 已按文件顺序收集的行。
    /// </param>
    /// <returns>
    /// 新行；续行返回 null。
    /// </returns>
    private static TaktRuntimeLogDto? ParseRuntimeLine(
        string fileName,
        int lineNo,
        string line,
        List<TaktRuntimeLogDto> rows)
    {
        var match = RuntimeLine.Match(line);
        if (!match.Success)
        {
            if (rows.Count > 0 && !TaktStringHelper.IsNullOrWhiteSpace(line))
                rows[^1].Message += Environment.NewLine + line;
            return null;
        }

        return new TaktRuntimeLogDto
        {
            FileName = fileName,
            LineNo = lineNo,
            LoggedAt = match.Groups["at"].Value,
            Level = match.Groups["level"].Value,
            Message = match.Groups["msg"].Value
        };
    }

    /// <summary>
    /// 组装查询表达式。
    /// </summary>
    /// <param name="queryDto">
    /// 查询条件。空值不过滤。
    /// </param>
    /// <returns>
    /// 运行日志查询表达式。
    /// </returns>
    /// <remarks>
    /// Keyword 匹配文件名、级别、时间与内容。日期条件使用 Start、End 后缀。
    /// </remarks>
    private static Expression<Func<TaktRuntimeLogDto, bool>> QueryExpression(TaktRuntimeLogQueryDto? queryDto)
    {
        queryDto ??= new TaktRuntimeLogQueryDto();
        var keyword = TaktKeyword.Normalize(queryDto.Keyword);
        var fileName = (queryDto.FileName ?? string.Empty).Trim();
        var level = (queryDto.Level ?? string.Empty).Trim();
        var message = (queryDto.Message ?? string.Empty).Trim();
        var start = (queryDto.LoggedAtStart ?? string.Empty).Trim();
        var end = (queryDto.LoggedAtEnd ?? string.Empty).Trim();
        var lineNo = queryDto.LineNo;
        return row =>
            (keyword.Length == 0
                || TaktKeyword.Contains(row.Message, keyword)
                || TaktKeyword.Contains(row.Level, keyword)
                || TaktKeyword.Contains(row.FileName, keyword)
                || TaktKeyword.Contains(row.LoggedAt, keyword))
            && (fileName.Length == 0 || TaktKeyword.Contains(row.FileName, fileName))
            && (level.Length == 0 || string.Equals(row.Level, level, StringComparison.OrdinalIgnoreCase))
            && (message.Length == 0 || TaktKeyword.Contains(row.Message, message))
            && (!lineNo.HasValue || row.LineNo == lineNo.Value)
            && (start.Length == 0 || string.CompareOrdinal(row.LoggedAt, start) >= 0)
            && (end.Length == 0 || string.CompareOrdinal(row.LoggedAt, end) <= 0 || row.LoggedAt.StartsWith(end, StringComparison.Ordinal));
    }
}
