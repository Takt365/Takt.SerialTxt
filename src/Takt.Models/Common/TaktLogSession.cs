// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Common
// 文件名称：TaktLogSession.cs
// 创建时间：2026-12-31
// 创建人：Takt365(Cursor AI)
// 功能描述：当前进程的日志会话标识与调用方解析。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using System.Diagnostics;
using System.Reflection;

namespace Takt.Models.Common;

/// <summary>
/// 当前进程的日志会话信息。
/// </summary>
/// <remarks>
/// SessionId 在进程启动时生成，登录日志与执行日志共用。
/// </remarks>
public static class TaktLogSession
{
    /// <summary>
    /// 会话标识。
    /// </summary>
    public static readonly string SessionId = Guid.NewGuid().ToString("N");

    /// <summary>
    /// 程序版本。
    /// </summary>
    public static readonly string AppVersion = Assembly.GetEntryAssembly()?.GetName().Version?.ToString() ?? string.Empty;

    /// <summary>
    /// 从调用栈解析写日志的类型名。
    /// </summary>
    /// <param name="skipped">
    /// 需要跳过的日志基础设施类型名。
    /// </param>
    /// <returns>
    /// 调用方类型名；未找到时为空字符串。
    /// </returns>
    public static string ResolveCaller(params string[] skipped)
    {
        foreach (var frame in new StackTrace(1, false).GetFrames())
        {
            var type = frame.GetMethod()?.DeclaringType;
            while (type?.DeclaringType is not null && type.Name.StartsWith('<'))
                type = type.DeclaringType;
            if (type?.FullName is null || !type.FullName.StartsWith("Takt.", StringComparison.Ordinal))
                continue;
            if (type == typeof(TaktLogSession) || skipped.Contains(type.Name))
                continue;
            return type.Name;
        }

        return string.Empty;
    }
}
