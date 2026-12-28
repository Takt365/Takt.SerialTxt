// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Options
// 文件名称：TaktTaskOptions.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：定时任务，对应程序目录 SerialTxtTask.xml。周期与 Windows 计划任务一致：一次、每天、每周、每月。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Helpers;
using Takt.Models.Common;

namespace Takt.Models.Options;

/// <summary>
/// 定时任务，对应程序目录 SerialTxtTask.xml。周期与 Windows 计划任务一致：一次、每天、每周、每月。
/// </summary>
public sealed class TaktTaskOptions
{
    /// <summary>
    /// 一次任务。
    /// </summary>
    public const string ModeOnce = "Once";
    /// <summary>
    /// 每天任务。
    /// </summary>
    public const string ModeDaily = "Daily";
    /// <summary>
    /// 每周任务。
    /// </summary>
    public const string ModeWeekly = "Weekly";
    /// <summary>
    /// 每月任务。
    /// </summary>
    public const string ModeMonthly = "Monthly";

    /// <summary>
    /// Once / Daily / Weekly / Monthly。
    /// </summary>
    public string Mode { get; set; } = ModeDaily;

    /// <summary>
    /// 开始日期，本机时区。
    /// </summary>
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>
    /// 执行时刻，本机时区。
    /// </summary>
    public TimeSpan Time { get; set; } = new(5, 0, 0);

    /// <summary>
    /// 每周执行的星期，0=星期日 … 6=星期六，逗号分隔。
    /// </summary>
    public string WeekDays { get; set; } = string.Empty;

    /// <summary>
    /// 每月执行的日期，1–31。
    /// </summary>
    public int MonthDay { get; set; } = 1;
    /// <summary>
    /// 开始日期时间。
    /// </summary>

    public DateTime StartAt => Date.Date + Time;

    /// <summary>
    /// 是否为一次任务。
    /// </summary>
    public bool IsOnce => string.Equals(Mode, ModeOnce, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 是否为每天任务。
    /// </summary>
    public bool IsDaily => string.Equals(Mode, ModeDaily, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 是否为每周任务。
    /// </summary>
    public bool IsWeekly => string.Equals(Mode, ModeWeekly, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// 是否为每月任务。
    /// </summary>
    public bool IsMonthly => string.Equals(Mode, ModeMonthly, StringComparison.OrdinalIgnoreCase);
    /// <summary>
    /// 是否为已知周期模式。
    /// </summary>

    public bool IsKnownMode => IsOnce || IsDaily || IsWeekly || IsMonthly;

    /// <summary>
    /// Hangfire Cron。一次任务不用 Cron。
    /// </summary>
    /// <returns>
    /// Cron 表达式。
    /// </returns>
    public string ToCron()
    {
        var minute = Time.Minutes;
        var hour = Time.Hours;
        if (IsWeekly)
            return $"{minute} {hour} * * {NormalizeWeekDays()}";
        if (IsMonthly)
            return $"{minute} {hour} {MonthDay} * *";
        return $"{minute} {hour} * * *";
    }

    /// <summary>
    /// 解析每周执行日。
    /// </summary>
    /// <returns>
    /// 0–6 的星期数组。
    /// </returns>
    public int[] ParseWeekDays()
    {
        if (TaktStringHelper.IsNullOrWhiteSpace(WeekDays))
            return [];

        return WeekDays
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => int.TryParse(x, out var day) ? day : -1)
            .Where(x => x is >= 0 and <= 6)
            .Distinct()
            .OrderBy(x => x == 0 ? 7 : x)
            .ToArray();
    }

    /// <summary>
    /// 规范化每周执行日。
    /// </summary>
    /// <returns>
    /// 逗号分隔的星期。
    /// </returns>
    public string NormalizeWeekDays()
    {
        var days = ParseWeekDays();
        return days.Length == 0 ? ((int)Date.DayOfWeek).ToString() : string.Join(",", days);
    }

    /// <summary>
    /// 判断是否匹配星期。
    /// </summary>
    /// <param name="dayOfWeek">
    /// 星期。
    /// </param>
    /// <returns>
    /// 匹配为 true。
    /// </returns>
    public bool MatchesWeekDay(DayOfWeek dayOfWeek)
        => ParseWeekDays().Contains((int)dayOfWeek);

    /// <summary>
    /// 未到开始日期时间时，本次周期触发跳过。
    /// </summary>
    /// <param name="now">
    /// 当前时间。
    /// </param>
    /// <returns>
    /// 未到开始时间为 true。
    /// </returns>
    public bool IsBeforeStart(DateTime now) => now < StartAt;

    /// <summary>
    /// 界面展示。
    /// </summary>
    /// <returns>
    /// 定时任务展示文本。
    /// </returns>
    public string ToDisplayText()
    {
        var clock = TaktDateHelper.FormatClock(Time);
        if (IsOnce)
            return TaktUiRuntime.Fill(
                "ui.text.oncedateyyyymmddclock.message",
                ("Date:yyyy-MM-dd", TaktDateHelper.FormatDate(Date)),
                ("clock", clock));
        if (IsWeekly)
            return TaktUiRuntime.Fill(
                "ui.text.weeklyformatweekdaysclockstartsdateyyyymmdd.message",
                ("FormatWeekDays()", FormatWeekDays()),
                ("clock", clock),
                ("Date:yyyy-MM-dd", TaktDateHelper.FormatDate(Date)));
        if (IsMonthly)
            return TaktUiRuntime.Fill(
                "ui.text.everymonthmonthdaystartsdateyyyymmddonclock.message",
                ("MonthDay", MonthDay.ToString()),
                ("clock", clock),
                ("Date:yyyy-MM-dd", TaktDateHelper.FormatDate(Date)));
        return TaktUiRuntime.Fill(
            "ui.text.everydayclockstartsdateyyyymmdd.message",
            ("clock", clock),
            ("Date:yyyy-MM-dd", TaktDateHelper.FormatDate(Date)));
    }

    /// <summary>
    /// 格式化每周执行日。
    /// </summary>
    /// <returns>
    /// 当前语言的星期展示。
    /// </returns>
    public string FormatWeekDays()
    {
        var keys = new[]
        {
            "ui.text.sunday.message",
            "ui.text.monday.message",
            "ui.text.tuesday.message",
            "ui.text.wednesday.message",
            "ui.text.thursday.message",
            "ui.text.friday.message",
            "ui.text.saturday.message"
        };
        var days = ParseWeekDays();
        var names = days.Length == 0
            ? [TaktUiRuntime.T(keys[(int)Date.DayOfWeek])]
            : days.Select(x => TaktUiRuntime.T(keys[x])).ToArray();
        var separator = names[0].Any(ch => ch > 0x2E80) ? "、" : ", ";
        return string.Join(separator, names);
    }

    /// <summary>
    /// 校验定时任务。
    /// </summary>
    /// <returns>
    /// 失败原因；通过则为 null。
    /// </returns>
    public string? Validate()
    {
        if (!IsKnownMode)
            return "请选择一次、每天、每周或每月。";
        if (Time < TimeSpan.Zero || Time >= TimeSpan.FromDays(1))
            return "请选择有效时间。";
        if (IsOnce && StartAt <= DateTime.Now)
            return "一次任务的日期时间必须晚于当前时间。";
        if (IsWeekly && ParseWeekDays().Length == 0)
            return "每周任务请至少选择一个星期。";
        if (IsMonthly && MonthDay is < 1 or > 31)
            return "每月任务的日期必须是 1 到 31。";
        return null;
    }
}
