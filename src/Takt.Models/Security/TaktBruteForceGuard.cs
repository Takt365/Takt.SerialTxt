// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktBruteForceGuard.cs
// 创建时间：2026-12-23
// 创建人：Takt365(Cursor AI)
// 功能描述：登录防暴力破解。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

namespace Takt.Models.Security;

/// <summary>
/// 登录防暴力破解。
/// </summary>
/// <remarks>
/// 同一用户连续失败 5 次后锁定 5 分钟。成功登录后清零。
/// </remarks>
public static class TaktBruteForceGuard
{
    /// <summary>
    /// 允许的连续失败次数。
    /// </summary>
    public const int MaxFailures = 5;

    /// <summary>
    /// 锁定时长。
    /// </summary>
    public static readonly TimeSpan LockDuration = TimeSpan.FromMinutes(5);

    private static readonly object Gate = new();
    private static readonly Dictionary<string, Attempt> Attempts = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// 检查当前是否允许继续登录。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public static void EnsureAllowed(string? userName)
    {
        var key = Key(userName);
        lock (Gate)
        {
            if (!Attempts.TryGetValue(key, out var attempt))
                return;
            if (attempt.LockedUntil is { } until && until > DateTime.Now)
            {
                var seconds = Math.Max(1, (int)Math.Ceiling((until - DateTime.Now).TotalSeconds));
                throw new InvalidOperationException("登录失败次数过多，请 " + seconds + " 秒后再试。");
            }

            if (attempt.LockedUntil is not null)
                Attempts.Remove(key);
        }
    }

    /// <summary>
    /// 记录一次登录失败。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public static void RecordFailure(string? userName)
    {
        var key = Key(userName);
        lock (Gate)
        {
            if (!Attempts.TryGetValue(key, out var attempt))
            {
                attempt = new Attempt();
                Attempts[key] = attempt;
            }

            attempt.Failures++;
            if (attempt.Failures >= MaxFailures)
                attempt.LockedUntil = DateTime.Now.Add(LockDuration);
        }
    }

    /// <summary>
    /// 记录一次登录成功。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    public static void RecordSuccess(string? userName)
    {
        var key = Key(userName);
        lock (Gate)
            Attempts.Remove(key);
    }

    /// <summary>
    /// 生成计数键。
    /// </summary>
    /// <param name="userName">
    /// 应用用户名。
    /// </param>
    /// <returns>
    /// 用户名与本机用户组合。
    /// </returns>
    private static string Key(string? userName)
        => (userName ?? string.Empty).Trim() + "|" + Environment.UserName;

    /// <summary>
    /// 一次登录尝试计数。
    /// </summary>
    private sealed class Attempt
    {
        /// <summary>
        /// 连续失败次数。
        /// </summary>
        public int Failures { get; set; }

        /// <summary>
        /// 锁定截止时间。
        /// </summary>
        public DateTime? LockedUntil { get; set; }
    }
}
