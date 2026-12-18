using Microsoft.Extensions.DependencyInjection;
using Takt.Infrastructure.Ftp;
using Takt.Infrastructure.Mail;

namespace Takt.Infrastructure.DependencyInjection;

public static class TaktInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddTaktInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<TaktFtpClient>();
        services.AddSingleton<TaktMailClient>();
        return services;
    }
}
