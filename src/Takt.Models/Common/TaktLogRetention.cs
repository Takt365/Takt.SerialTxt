// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktLogRetention.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：日志保留期与本地日志文件清理。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Globalization;

namespace Takt.Models.Common;

/// <summary>
/// 日志保留策略。
/// </summary>
/// <remarks>
/// 数据库日志表与本地日志文件统一保留一个月，早于保留期的日志被清除。
/// </remarks>
public static class TaktLogRetention
{
    /// <summary>
    /// 日志保留月数。
    /// </summary>
    /// <remarks>
    /// 取值固定为 1。
    /// </remarks>
    public const int RetentionMonths = 1;

    /// <summary>
    /// 过期日志清理间隔。
    /// </summary>
    /// <remarks>
    /// 程序运行期间每 6 小时清理一次。
    /// </remarks>
    public static readonly TimeSpan CleanupInterval = TimeSpan.FromHours(6);

    /// <summary>
    /// 本地日志目录。
    /// </summary>
    public static string LogDirectory => Path.Combine(AppContext.BaseDirectory, "Logs");

    /// <summary>
    /// 计算日志保留截止时间。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 早于该时间的日志视为过期。
    /// </returns>
    public static DateTime GetCutoff(DateTime now)
        => now.AddMonths(-RetentionMonths);

    /// <summary>
    /// 删除超过保留期的本地日志文件。
    /// </summary>
    /// <remarks>
    /// 按文件名末尾的 yyyyMMdd 日期判断；文件名不含日期时按最后写入时间判断。
    /// </remarks>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 删除的文件数。
    /// </returns>
    public static int DeleteExpiredFiles(DateTime now)
    {
        if (!Directory.Exists(LogDirectory))
            return 0;
        var cutoff = GetCutoff(now).Date;
        var count = 0;
        foreach (var file in Directory.GetFiles(LogDirectory, "*.log", SearchOption.AllDirectories))
        {
            if (GetFileDate(file) >= cutoff)
                continue;
            File.Delete(file);
            count++;
        }

        return count;
    }

    /// <summary>
    /// 读取日志文件所属日期。
    /// </summary>
    /// <param name="file">
    /// 日志文件路径。
    /// </param>
    /// <returns>
    /// 日志日期。
    /// </returns>
    private static DateTime GetFileDate(string file)
    {
        var name = Path.GetFileNameWithoutExtension(file).Split('_')[0];
        if (name.Length >= 8
            && DateTime.TryParseExact(name[^8..], "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            return date;
        return File.GetLastWriteTime(file).Date;
    }
}
