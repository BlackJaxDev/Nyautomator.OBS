using Microsoft.Extensions.DependencyInjection;
using Nyautomator.Module.Abstractions;
using Nyautomator.Runtime.Abstractions;
using Nyautomator.Runtime.Integrations.OBS;
using NyautomatorUI.Server.Automation;

namespace Nyautomator.Modules.OBS;

public sealed class OBSModule : INyautomatorModule
{
    public NyautomatorModuleDescriptor Descriptor { get; } = new(
        "obs",
        "OBS Studio",
        "OBS Studio WebSocket control, events, automation nodes, and runtime connection management.",
        "0.1.0");

    public void ConfigureServices(NyautomatorModuleServiceContext context, IServiceCollection services)
    {
        services.AddSingleton<ObsIntegration>();
        services.AddSingleton<IObsIntegration>(sp => sp.GetRequiredService<ObsIntegration>());
        services.AddSingleton<IObsConnectionManager, ObsConnectionManager>();
        services.AddSingleton<OBSModuleApiHandler>();
    }

    public void ConfigureRuntime(NyautomatorModuleRuntimeContext context)
    {
        OBSAutomationIntegration.Register();

        var handler = context.Services.GetService<OBSModuleApiHandler>()
            ?? new OBSModuleApiHandler(
                context.Services.GetService<IModuleOptionsProvider>(),
                context.Services.GetService<IObsConnectionManager>());
        context.ApiHandlers.Register(handler);
    }
}
