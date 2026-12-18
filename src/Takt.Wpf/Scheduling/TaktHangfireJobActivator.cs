using Hangfire;
using Microsoft.Extensions.DependencyInjection;

namespace Takt.Wpf.Scheduling;

public sealed class TaktHangfireJobActivator : JobActivator
{
    private readonly IServiceProvider _services;

    public TaktHangfireJobActivator(IServiceProvider services)
    {
        _services = services;
    }

    public override object ActivateJob(Type jobType)
        => _services.GetRequiredService(jobType);
}
