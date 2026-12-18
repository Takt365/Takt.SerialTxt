namespace Takt.Models.Options;

/// <summary>
/// 定时任务，对应程序目录 MesAccdbTask.xml。周期与 Windows 计划任务一致：一次、每天、每周、每月。
/// </summary>
public sealed class TaktTaskOptions
{
    public const string ModeOnce = "Once";
    public const string ModeDaily = "Daily";
    public const string ModeWeekly = "Weekly";
    public const string ModeMonthly = "Monthly";

    /// <summary>Once / Daily / Weekly / Monthly。</summary>
    public string Mode { get; set; } = ModeDaily;

    /// <summary>开始日期，本机时区。</summary>
    public DateTime Date { get; set; } = DateTime.Today;

    /// <summary>执行时刻，本机时区。</summary>
    public TimeSpan Time { get; set; } = new(5, 0, 0);

    /// <summary>每周执行的星期，0=星期日 … 6=星期六，逗号分隔。</summary>
    public string WeekDays { get; set; } = string.Empty;

    /// <summary>每月执行的日期，1–31。</summary>
    public int MonthDay { get; set; } = 1;

    public DateTime StartAt => Date.Date + Time;

    public bool IsOnce => string.Equals(Mode, ModeOnce, StringComparison.OrdinalIgnoreCase);
    public bool IsDaily => string.Equals(Mode, ModeDaily, StringComparison.OrdinalIgnoreCase);
    public bool IsWeekly => string.Equals(Mode, ModeWeekly, StringComparison.OrdinalIgnoreCase);
    public bool IsMonthly => string.Equals(Mode, ModeMonthly, StringComparison.OrdinalIgnoreCase);

    public bool IsKnownMode => IsOnce || IsDaily || IsWeekly || IsMonthly;

    /// <summary>Hangfire Cron。一次任务不用 Cron。</summary>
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

    public int[] ParseWeekDays()
    {
        if (string.IsNullOrWhiteSpace(WeekDays))
            return [];

        return WeekDays
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => int.TryParse(x, out var day) ? day : -1)
            .Where(x => x is >= 0 and <= 6)
            .Distinct()
            .OrderBy(x => x == 0 ? 7 : x)
            .ToArray();
    }

    public string NormalizeWeekDays()
    {
        var days = ParseWeekDays();
        return days.Length == 0 ? ((int)Date.DayOfWeek).ToString() : string.Join(",", days);
    }

    public bool MatchesWeekDay(DayOfWeek dayOfWeek)
        => ParseWeekDays().Contains((int)dayOfWeek);

    /// <summary>未到开始日期时间时，本次周期触发跳过。</summary>
    public bool IsBeforeStart(DateTime now) => now < StartAt;

    /// <summary>界面展示。</summary>
    public string ToDisplayText()
    {
        var clock = Time.ToString(@"hh\:mm\:ss");
        if (IsOnce)
            return $"一次  {Date:yyyy-MM-dd} {clock}";
        if (IsWeekly)
            return $"每周 {FormatWeekDays()}  {clock}  开始 {Date:yyyy-MM-dd}";
        if (IsMonthly)
            return $"每月 {MonthDay} 日  {clock}  开始 {Date:yyyy-MM-dd}";
        return $"每天  {clock}  开始 {Date:yyyy-MM-dd}";
    }

    public string FormatWeekDays()
    {
        var names = new[] { "日", "一", "二", "三", "四", "五", "六" };
        var days = ParseWeekDays();
        if (days.Length == 0)
            return names[(int)Date.DayOfWeek];
        return string.Join("、", days.Select(x => names[x]));
    }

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
