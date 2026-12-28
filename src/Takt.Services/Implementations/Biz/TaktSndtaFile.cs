// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Services.Implementations.Biz
// 文件名称：TaktSndtaFile.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：从 DTASSET_SCANNER_UP 查出定长行并写入 sndta.txt。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Data;
using System.Text;
using Serilog;
using SqlSugar;
using Takt.Models.Entities;
using Takt.Models.Entities.Auth;
using Takt.Models.Repositories;

using Takt.Models.Common;
using Takt.Models.Constants;
using Takt.Models.Helpers;

namespace Takt.Services.Implementations.Biz;

/// <summary>
/// 从 DTASSET_SCANNER_UP 查出定长行，写入本地 txt。一行 107 个字符。
/// </summary>
/// <remarks>
/// 拼接顺序与宽度按上传 layout：日付 8、出荷伝票番号 9、明細番号 3、品目コード 10、合計数量 7、シリアルNO 7、箱の入り数 3、仕入先 20、品番テキスト 40。
/// 明細番号取 OUTS006 右侧 3 位，不补零。
/// </remarks>
internal static class TaktSndtaFile
{
    /// <summary>
    /// 定长行字符数。
    /// </summary>
    public const int LineLength = 8 + 9 + 3 + 10 + 7 + 7 + 3 + 20 + 40;

    /// <summary>
    /// 按出库时间查出定长 layout 行。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="dbType">
    /// SqlSugar 数据库类型，来自 Database:DbType。
    /// </param>
    /// <param name="stime">
    /// 开始时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="etime">
    /// 结束时间 yyyyMMddHHmmss。
    /// </param>
    /// <returns>
    /// 定长 layout 行。
    /// </returns>
    public static List<TaktSerialTxt> Query(ITaktRepository<TaktSerialTxt> repository, SqlSugar.DbType dbType, string stime, string etime)
    {
        var sql = ExpandSeedSql(
            "ui.text.selectleftltrimouts001asdailypayment.fragment" +
            "ui.text.leftltrimouts002asoutgoingticketnumber.fragment" +
            "ui.text.rightouts006asdetailnumber.fragment" +
            "ui.text.leftltrimouts005asitem.fragment" +
            " RIGHT('0000000' + CAST(CASE WHEN RIGHT(OUTS004, 2) = '' THEN 1" +
            " WHEN RIGHT(OUTS004, 2) = 1 THEN 1" +
            " WHEN RIGHT(OUTS004, 2) = 2 THEN 2" +
            " WHEN RIGHT(OUTS004, 2) = 3 THEN 3" +
            " WHEN RIGHT(OUTS004, 2) = 4 THEN 4" +
            " WHEN RIGHT(OUTS004, 2) = 5 THEN 5" +
            " WHEN RIGHT(OUTS004, 2) = 6 THEN 6" +
            " WHEN RIGHT(OUTS004, 2) = 7 THEN 7" +
            " WHEN RIGHT(OUTS004, 2) = 8 THEN 8" +
            " WHEN RIGHT(OUTS004, 2) = 9 THEN 9" +
            " WHEN RIGHT(OUTS004, 2) = 10 THEN 10" +
            " WHEN RIGHT(OUTS004, 2) = 0 THEN 100" +
            "ui.text.elseendasnvarcharastotalquantity.fragment" +
            " RIGHT('0000000' + CAST(OUTS006 AS nvarchar(50)), 7) AS シリアルNO," +
            "ui.text.asqtyperbox.fragment" +
            "ui.text.leftltrimouts007asenterfirst.fragment" +
            "ui.text.leftreplacemb002aspinban.fragment" +
            " FROM [LeanSerial].[dbo].[DTASSET_SCANNER_UP] LEFT JOIN [LeanSerial].[dbo].[DTASSET_INVMB] ON MB001 = OUTS005" +
            " WHERE [OUTDTIME] >= @stime AND [OUTDTIME] <= @etime AND OUTS006 <> '0000000'" +
            "ui.text.orderbydailypayment.fragment");

        List<TaktSerialTxt> list;
        if (dbType == SqlSugar.DbType.SqlServer)
        {
            list = [];
            var table = repository.QueryDataTableAsync(sql, new
            {
                stime = stime ?? string.Empty,
                etime = etime ?? string.Empty
            }).GetAwaiter().GetResult();
            foreach (DataRow row in table.Rows)
            {
                list.Add(new TaktSerialTxt
                {
                    OutboundDate = Read(row, LayoutColumn("ui.text.dailypayment.message")),
                    DeliveryNo = Read(row, LayoutColumn("ui.text.shippingticketnumber.message")),
                    LineNumber = Read(row, LayoutColumn("ui.text.detailnumber.message")),
                    MaterialCode = Read(row, LayoutColumn("ui.text.item.message")),
                    TotalQuantity = Read(row, LayoutColumn("ui.text.totalquantity2.message")),
                    SerialCode = Read(row, "シリアルNO"),
                    PackingQuantity = Read(row, LayoutColumn("ui.text.qtyperbox.message")),
                    TransportMode = Read(row, LayoutColumn("ui.text.becomeanofficialfirst.message")),
                    MaterialDescription = Read(row, LayoutColumn("ui.text.pinban.message"))
                });
            }
        }
        else
        {
            list = QueryPortable(repository, stime, etime);
        }

        Log.Information("定长查询完成 行数={Rows} stime={Stime} etime={Etime}", list.Count, stime, etime);
        return list;
    }

    /// <summary>
    /// 非 SqlServer 时按同一 layout 规则在内存中拼定长行。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <param name="stime">
    /// 开始时间 yyyyMMddHHmmss。
    /// </param>
    /// <param name="etime">
    /// 结束时间 yyyyMMddHHmmss。
    /// </param>
    /// <returns>
    /// 定长 layout 行。
    /// </returns>
    private static List<TaktSerialTxt> QueryPortable(ITaktRepository<TaktSerialTxt> repository, string stime, string etime)
    {
        var up = repository.QuoteIdentifier("DTASSET_SCANNER_UP");
        var sql =
            "SELECT " + repository.QuoteIdentifier("OUTS001") + ", " + repository.QuoteIdentifier("OUTS002") + ", "
            + repository.QuoteIdentifier("OUTS004") + ", " + repository.QuoteIdentifier("OUTS005") + ", "
            + repository.QuoteIdentifier("OUTS006") + ", " + repository.QuoteIdentifier("OUTS007")
            + " FROM " + up
            + " WHERE " + repository.QuoteIdentifier("OUTDTIME") + " >= @stime AND "
            + repository.QuoteIdentifier("OUTDTIME") + " <= @etime AND "
            + repository.QuoteIdentifier("OUTS006") + " <> '0000000'";
        var table = repository.QueryDataTableAsync(sql, new
        {
            stime = stime ?? string.Empty,
            etime = etime ?? string.Empty
        }).GetAwaiter().GetResult();
        var names = LoadMaterialNames(repository);
        var list = new List<TaktSerialTxt>(table.Rows.Count);
        foreach (DataRow row in table.Rows)
        {
            var outs004 = Raw(row, "OUTS004");
            var outs005 = Raw(row, "OUTS005");
            var outs006 = Raw(row, "OUTS006");
            names.TryGetValue(outs005.Trim(), out var mb002);
            list.Add(new TaktSerialTxt
            {
                OutboundDate = FitLeft(Raw(row, "OUTS001"), 8),
                DeliveryNo = FitLeft(Raw(row, "OUTS002"), 9),
                LineNumber = Right(outs006, 3),
                MaterialCode = FitLeft(outs005, 10),
                TotalQuantity = Right("0000000" + MapQuantity(outs004), 7),
                SerialCode = Right("0000000" + outs006, 7),
                PackingQuantity = "001",
                TransportMode = FitLeft(Raw(row, "OUTS007"), 20),
                MaterialDescription = FitPlain(mb002 ?? string.Empty, 40)
            });
        }

        return list.OrderBy(x => x.OutboundDate, StringComparer.Ordinal).ToList();
    }

    /// <summary>
    /// 读取品号到品名。
    /// </summary>
    /// <param name="repository">
    /// 通用实体仓储。
    /// </param>
    /// <returns>
    /// MB001 到 MB002。
    /// </returns>
    private static Dictionary<string, string> LoadMaterialNames(ITaktRepository<TaktSerialTxt> repository)
    {
        var sql = "SELECT " + repository.QuoteIdentifier("MB001") + ", " + repository.QuoteIdentifier("MB002")
            + " FROM " + repository.QuoteIdentifier("DTASSET_INVMB");
        var table = repository.QueryDataTableAsync(sql).GetAwaiter().GetResult();
        var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (DataRow row in table.Rows)
        {
            var key = Raw(row, "MB001").Trim();
            if (key.Length == 0)
                continue;
            map[key] = Raw(row, "MB002");
        }

        return map;
    }

    /// <summary>
    /// 按原 SQL 的 RIGHT(OUTS004, 2) 规则换算合计数量。
    /// </summary>
    /// <param name="outs004">
    /// 原始序号串。
    /// </param>
    /// <returns>
    /// 数量文本。
    /// </returns>
    private static string MapQuantity(string outs004)
    {
        var tail = Right(outs004, 2);
        if (tail.Length == 0)
            return "1";
        if (!int.TryParse(tail, out var value))
            return "1";
        if (value == 0)
            return "100";
        if (value is >= 1 and <= 10)
            return value.ToString();
        return "1";
    }

    /// <summary>
    /// 左侧去空格后右侧补空格并截到指定宽度。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="width">
    /// layout 宽度。
    /// </param>
    /// <returns>
    /// 定宽文本。
    /// </returns>
    private static string FitLeft(string value, int width)
    {
        return TaktStringHelper.FitWidth(value.TrimStart(), width);
    }

    /// <summary>
    /// 去掉全部空格后右侧补空格并截到指定宽度。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="width">
    /// layout 宽度。
    /// </param>
    /// <returns>
    /// 定宽文本。
    /// </returns>
    private static string FitPlain(string value, int width)
    {
        return TaktStringHelper.FitWidth(TaktStringHelper.RemoveWhitespace(value), width);
    }

    /// <summary>
    /// 取右侧指定长度；不足时返回原文。
    /// </summary>
    /// <param name="value">
    /// 原文本。
    /// </param>
    /// <param name="length">
    /// 右侧长度。
    /// </param>
    /// <returns>
    /// 右侧文本。
    /// </returns>
    private static string Right(string value, int length)
    {
        return TaktStringHelper.Right(value, length);
    }

    /// <summary>
    /// 按列名忽略大小写读取原文，不去两侧空白。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <param name="name">
    /// 列名。
    /// </param>
    /// <returns>
    /// 原文；空值为空串。
    /// </returns>
    private static string Raw(DataRow row, string name)
    {
        foreach (DataColumn column in row.Table.Columns)
        {
            if (!string.Equals(column.ColumnName, name, StringComparison.OrdinalIgnoreCase))
                continue;
            var value = row[column];
            return value == DBNull.Value ? string.Empty : Convert.ToString(value) ?? string.Empty;
        }

        return string.Empty;
    }

    /// <summary>
    /// 覆盖写入 sndta.txt。
    /// </summary>
    /// <param name="fullPath">
    /// 目标文件完整路径。
    /// </param>
    /// <param name="rows">
    /// 待写入行；null 时写空文件。
    /// </param>
    /// <returns>
    /// 写入行数。
    /// </returns>
    /// <remarks>
    /// 每行必须是 107 个字符，换行为 Windows CRLF。编码 GB2312。
    /// </remarks>
    public static int Save(string fullPath, IReadOnlyList<TaktSerialTxt>? rows)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var dir = Path.GetDirectoryName(fullPath);
        if (!TaktStringHelper.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        var count = 0;
        using (var writer = new StreamWriter(fullPath, false, Encoding.GetEncoding("GB2312")))
        {
            if (rows is null)
            {
                Log.Information("sndta 无数据，写入空文件 Path={Path}", fullPath);
                return 0;
            }

            foreach (var row in rows)
            {
                var line = row.ToLine();
                if (line.Length != LineLength)
                {
                    Log.Error("sndta 行长度不符 第{Index}行 实际={Actual} 要求={Required}", count + 1, line.Length, LineLength);
                    throw new InvalidDataException("ui.text.no.message" + (count + 1) + "ui.text.thelinelengthis.fragment" + line.Length + "ui.text.request.fragment" + LineLength + "。");
                }

                writer.WriteLine(line);
                count++;
            }
        }

        Log.Information("sndta 已保存 Path={Path} 行数={Rows} 行宽={Width}", fullPath, count, LineLength);
        return count;
    }

    /// <summary>
    /// 读取可空文本列。
    /// </summary>
    /// <param name="row">
    /// 数据行。
    /// </param>
    /// <param name="name">
    /// 列名。
    /// </param>
    /// <returns>
    /// 文本；空值为空串。
    /// </returns>
    private static string Read(DataRow row, string name)
    {
        var value = row[name];
        return value == DBNull.Value ? string.Empty : Convert.ToString(value) ?? string.Empty;
    }

    /// <summary>
    /// 把 SQL 中的翻译键展开为 layout 原文。
    /// </summary>
    /// <param name="sql">
    /// 含 ui.text 片段键的 SQL。
    /// </param>
    /// <returns>
    /// 可执行的 SELECT 语句。
    /// </returns>
    /// <remarks>
    /// sndta layout 列名固定为日文别名，展开时固定取 ja-JP 种子，避免随界面语言改列名。
    /// </remarks>
    private static string ExpandSeedSql(string sql)
    {
        if (TaktStringHelper.IsNullOrEmpty(sql) || !sql.Contains("ui.text.", StringComparison.Ordinal))
            return sql;

        var builder = new StringBuilder(sql.Length);
        var index = 0;
        while (index < sql.Length)
        {
            var start = sql.IndexOf("ui.text.", index, StringComparison.Ordinal);
            if (start < 0)
            {
                builder.Append(sql, index, sql.Length - index);
                break;
            }

            builder.Append(sql, index, start - index);
            var key = MatchSeedKey(sql, start);
            if (key is null)
            {
                builder.Append(sql, start, "ui.text.".Length);
                index = start + "ui.text.".Length;
                continue;
            }

            builder.Append(TaktTranslationSeed.Text("ja-JP", key));
            index = start + key.Length;
        }

        return builder.ToString();
    }

    /// <summary>
    /// 从指定位置匹配最长的已知翻译键。
    /// </summary>
    /// <param name="text">
    /// 拼接文本。
    /// </param>
    /// <param name="start">
    /// ui.text. 的起始下标。
    /// </param>
    /// <returns>
    /// 已知翻译键；没有命中时为 null。
    /// </returns>
    private static string? MatchSeedKey(string text, int start)
    {
        var end = start;
        while (end < text.Length)
        {
            var ch = text[end];
            if ((ch >= 'a' && ch <= 'z') || (ch >= '0' && ch <= '9') || ch == '.')
                end++;
            else
                break;
        }

        for (var length = end - start; length > "ui.text.".Length; length--)
        {
            var candidate = text.Substring(start, length);
            if (TaktTranslationSeed.ContainsKey(candidate))
                return candidate;
        }

        return null;
    }

    /// <summary>
    /// 取 sndta layout 的日文列名。
    /// </summary>
    /// <param name="key">
    /// 列对应的翻译键。
    /// </param>
    /// <returns>
    /// ja-JP 种子列名。
    /// </returns>
    private static string LayoutColumn(string key)
        => TaktTranslationSeed.Text("ja-JP", key);
}
