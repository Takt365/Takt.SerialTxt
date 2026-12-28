// ========================================
// 项目名称：节拍·Takt.SerialTxt
// 命名空间：Takt.Infrastructure.DependencyInjection
// 文件名称：TaktInfrastructureServiceCollectionExtensions.cs
// 创建时间：2026-12-19
// 创建人：Takt365(Cursor AI)
// 功能描述：Infrastructure 层 Microsoft.Extensions.DependencyInjection 注册。
//
// 版权信息：Copyright (c) 2026 Takt  All rights reserved.
// 免责声明：此软件使用 MIT License，作者不承担任何使用风险。
// ========================================

using Microsoft.Extensions.DependencyInjection;
using Takt.Infrastructure.Repositories;
using Takt.Models.Repositories;
using Takt.Infrastructure.Config;
using Takt.Infrastructure.Db;
using Takt.Infrastructure.Ftp;
using Takt.Infrastructure.Mail;
using Takt.Models.Ports;
using Takt.Infrastructure.Security;

namespace Takt.Infrastructure.DependencyInjection;

/// <summary>
/// Infrastructure 服务注册扩展。
/// </summary>
public static class TaktInfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// 注册基础设施单例（FTP、邮件）。
    /// </summary>
    /// <param name="services">
    /// 服务集合。
    /// </param>
    /// <returns>
    /// 同一服务集合。
    /// </returns>
    public static IServiceCollection AddTaktInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<TaktDbContext>();
        services.AddSingleton<ITaktDbContext>(sp => sp.GetRequiredService<TaktDbContext>());
        services.AddSingleton<ITaktFtpClient, TaktFtpClient>();
        services.AddSingleton<ITaktMailClient, TaktMailClient>();
        services.AddSingleton<ITaktXmlConfig, TaktXmlConfigStore>();
        services.AddSingleton(typeof(ITaktRepository<>), typeof(TaktRepository<>));
        services.AddSingleton<ITaktRbacStore, TaktRbacStore>();
        services.AddSingleton<ITaktCurrentUser, TaktCurrentUser>();
        return services;
    }
}
