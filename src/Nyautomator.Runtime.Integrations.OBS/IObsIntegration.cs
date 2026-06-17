using Nyautomator.OBS;
using Nyautomator.Runtime.Abstractions;

namespace Nyautomator.Runtime.Integrations.OBS;

public interface IObsIntegration : IRuntimeParticipant
{
    int ActiveConnectionCount { get; }
    IReadOnlyList<OBSInterface> ActiveConnections { get; }
}
