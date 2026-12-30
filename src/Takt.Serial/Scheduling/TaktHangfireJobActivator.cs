// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Serial.Scheduling
// 文件名称：TaktHangfireJobActivator.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Hangfire 作业激活器，从 DI 解析作业实例。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Takt.Serial.Scheduling;

/// <summary>
/// Hangfire 作业激活器，从 DI 解析作业实例。
/// </summary>
public sealed class TaktHangfireJobActivator : JobActivator
{
    private readonly IServiceProvider _services;

    /// <summary>
    /// 构造函数。
    /// </summary>
    /// <param name="services">
    /// 应用服务提供器。
    /// </param>
    public TaktHangfireJobActivator(IServiceProvider services)
    {
        _services = services;
    }

    /// <summary>
    /// 按作业类型从 DI 解析实例。
    /// </summary>
    /// <param name="jobType">
    /// 作业类型。
    /// </param>
    /// <returns>
    /// 作业实例。
    /// </returns>
    public override object ActivateJob(Type jobType)
        => _services.GetRequiredService(jobType);
}
