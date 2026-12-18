using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;
using Serilog;
using Takt.Models.Entities;

namespace Takt.Services;

/// <summary>
/// 从 DTASSET_SCANNER_UP 查出定长行，写入本地 txt。一行 107 个字符。
/// 拼接顺序与宽度按上传 layout：日付 8、出荷伝票番号 9、明細番号 3、品目コード 10、合計数量 7、シリアルNO 7、箱の入り数 3、仕入先 20、品番テキスト 40。
/// 明細番号取 OUTS006 右侧 3 位，不补零。
/// </summary>
internal static class TaktSndtaFile
{
    public const int LineLength = 8 + 9 + 3 + 10 + 7 + 7 + 3 + 20 + 40;

    public static List<TaktSerialTxt> Query(string connectionString, string stime, string etime)
    {
        const string sql =
            "SELECT LEFT(LTRIM([OUTS001]) + '        ', 8) AS 日付," +
            " LEFT(LTRIM(OUTS002) + '         ', 9) AS 出荷伝票番号," +
            " RIGHT(OUTS006, 3) AS 明細番号," +
            " LEFT(LTRIM([OUTS005]) + '          ', 10) AS 品目コード," +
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
            " ELSE 1 END AS nvarchar(50)), 7) AS 合計数量," +
            " RIGHT('0000000' + CAST(OUTS006 AS nvarchar(50)), 7) AS シリアルNO," +
            " '001' AS 箱の入り数," +
            " LEFT(LTRIM(OUTS007) + '                    ', 20) AS 仕入先," +
            " LEFT(REPLACE(MB002, ' ', '') + '                                        ', 40) AS 品番テキスト" +
            " FROM [LeanSerial].[dbo].[DTASSET_SCANNER_UP] LEFT JOIN [LeanSerial].[dbo].[DTASSET_INVMB] ON MB001 = OUTS005" +
            " WHERE [OUTDTIME] >= @stime AND [OUTDTIME] <= @etime AND OUTS006 <> '0000000'" +
            " ORDER BY 日付;";

        var list = new List<TaktSerialTxt>();
        using var connection = new SqlConnection(connectionString);
        using var command = new SqlCommand(sql, connection);
        command.CommandTimeout = 0;
        command.Parameters.Add("@stime", SqlDbType.NVarChar, 20).Value = stime ?? string.Empty;
        command.Parameters.Add("@etime", SqlDbType.NVarChar, 20).Value = etime ?? string.Empty;
        connection.Open();
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TaktSerialTxt
            {
                OutboundDate = Read(reader, "日付"),
                DeliveryNo = Read(reader, "出荷伝票番号"),
                LineNumber = Read(reader, "明細番号"),
                MaterialCode = Read(reader, "品目コード"),
                TotalQuantity = Read(reader, "合計数量"),
                SerialCode = Read(reader, "シリアルNO"),
                PackingQuantity = Read(reader, "箱の入り数"),
                TransportMode = Read(reader, "仕入先"),
                MaterialDescription = Read(reader, "品番テキスト")
            });
        }

        Log.Information("定长查询完成 行数={Rows} stime={Stime} etime={Etime}", list.Count, stime, etime);
        return list;
    }

    /// <summary>覆盖写入。每行必须是 107 个字符，换行为 Windows CRLF。编码 GB2312。</summary>
    public static int Save(string fullPath, IReadOnlyList<TaktSerialTxt>? rows)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var dir = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(dir))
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
                    throw new InvalidDataException("第 " + (count + 1) + " 行长度是 " + line.Length + "，要求 " + LineLength + "。");
                }

                writer.WriteLine(line);
                count++;
            }
        }

        Log.Information("sndta 已保存 Path={Path} 行数={Rows} 行宽={Width}", fullPath, count, LineLength);
        return count;
    }

    private static string Read(SqlDataReader reader, string name)
    {
        var value = reader.GetValue(reader.GetOrdinal(name));
        return value == DBNull.Value ? string.Empty : Convert.ToString(value) ?? string.Empty;
    }
}
