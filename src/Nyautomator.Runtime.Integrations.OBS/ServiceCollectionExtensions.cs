using Microsoft.Extensions.DependencyInjection;
using Nyautomator.Runtime.Abstractions;

namespace Nyautomator.Runtime.Integrations.OBS;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddNyautomatorObsIntegration(this IServiceCollection services)
    {
        services.AddSingleton<IObsIntegration, ObsIntegration>();
        services.AddSingleton<IRuntimeParticipant>(sp => (IRuntimeParticipant)sp.GetRequiredService<IObsIntegration>());
        return services;
    }
}
