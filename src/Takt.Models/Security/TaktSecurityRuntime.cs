// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Models.Security
// 文件名称：TaktSecurityRuntime.cs
// 创建时间：2026-12-26
// 创建人：Takt365(Cursor AI)
// 功能描述：运行时安全防护开关。
//
// 版权信息：Copyright (c) 2026 Takt All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Takt.Models.Options;

namespace Takt.Models.Security;

/// <summary>
/// 运行时安全防护开关。
/// </summary>
/// <remarks>
/// 启动时由 appsettings.json 的 Security 节写入。
/// 未写入前各开关默认启用。
/// </remarks>
public static class TaktSecurityRuntime
{
    /// <summary>
    /// 当前安全配置。
    /// </summary>
    /// <remarks>
    /// 缺省全部启用。
    /// </remarks>
    public static TaktSecurityOptions Current { get; private set; } = new();

    /// <summary>
    /// 应用安全配置。
    /// </summary>
    /// <param name="options">
    /// 安全配置。为空时恢复默认启用。
    /// </param>
    public static void Apply(TaktSecurityOptions? options)
        => Current = options ?? new TaktSecurityOptions();
}
