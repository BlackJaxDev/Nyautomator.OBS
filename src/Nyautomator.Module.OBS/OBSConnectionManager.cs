using Nyautomator.OBS;

namespace Nyautomator.Modules.OBS;

public sealed record ObsActiveConnection(string? Url, bool UseMsgPack);

public interface IObsConnectionManager
{
    IReadOnlyList<ObsActiveConnection> ActiveConnections { get; }
    Task<bool> ConnectAsync(OBSConnection connection, CancellationToken cancellationToken);
    Task<bool> DisconnectAsync(string url, CancellationToken cancellationToken);
    Task<IReadOnlyList<OBSDiscovery.DiscoveredOBS>> DiscoverAsync(
        bool scanSubnet,
        int[]? extraPorts,
        IEnumerable<OBSConnection> configuredConnections,
        CancellationToken cancellationToken);
    Task<OBSInterface.RequestResponseMessage?> SendRequestAsync(
        string? url,
        string requestType,
        object? requestData,
        int timeoutMs,
        CancellationToken cancellationToken);
    Task<OBSInterface.RequestBatchResponseMessage?> SendBatchAsync(
        string? url,
        OBSInterface.RequestBatchExecutionType executionType,
        IEnumerable<object> requests,
        bool haltOnFailure,
        int timeoutMs,
        CancellationToken cancellationToken);
}

public sealed class ObsConnectionManager : IObsConnectionManager
{
    public IReadOnlyList<ObsActiveConnection> ActiveConnections
        => OBSInterface.ActiveOBSConnections
            .Select(static connection => new ObsActiveConnection(connection.ServerUrl, connection.UseMsgPack))
            .ToArray();

    public async Task<bool> ConnectAsync(OBSConnection connection, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await OBSInterface.Connect(connection).ConfigureAwait(false);
    }

    public async Task<bool> DisconnectAsync(string url, CancellationToken cancellationToken)
    {
        var target = ResolveConnection(url);
        if (target is null)
            return false;

        cancellationToken.ThrowIfCancellationRequested();
        await target.Disconnect().ConfigureAwait(false);
        return true;
    }

    public async Task<IReadOnlyList<OBSDiscovery.DiscoveredOBS>> DiscoverAsync(
        bool scanSubnet,
        int[]? extraPorts,
        IEnumerable<OBSConnection> configuredConnections,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return await OBSDiscovery.ScanAsync(scanSubnet, extraPorts, configuredConnections).ConfigureAwait(false);
    }

    public async Task<OBSInterface.RequestResponseMessage?> SendRequestAsync(
        string? url,
        string requestType,
        object? requestData,
        int timeoutMs,
        CancellationToken cancellationToken)
    {
        var connection = ResolveConnection(url);
        if (connection is null)
            return null;

        cancellationToken.ThrowIfCancellationRequested();
        return await connection.SendRequestAsync(requestType, requestData, timeoutMs).ConfigureAwait(false);
    }

    public async Task<OBSInterface.RequestBatchResponseMessage?> SendBatchAsync(
        string? url,
        OBSInterface.RequestBatchExecutionType executionType,
        IEnumerable<object> requests,
        bool haltOnFailure,
        int timeoutMs,
        CancellationToken cancellationToken)
    {
        var connection = ResolveConnection(url);
        if (connection is null)
            return null;

        cancellationToken.ThrowIfCancellationRequested();
        return await connection.SendBatchAsync(executionType, requests, haltOnFailure, timeoutMs).ConfigureAwait(false);
    }

    private static OBSInterface? ResolveConnection(string? url)
    {
        var active = OBSInterface.ActiveOBSConnections.ToArray();
        if (string.IsNullOrWhiteSpace(url))
            return active.FirstOrDefault();

        var normalized = NormalizeUrl(url);
        return active.FirstOrDefault(connection =>
            string.Equals(NormalizeUrl(connection.ServerUrl), normalized, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeUrl(string? url)
        => (url ?? string.Empty).Trim().TrimEnd('/').ToLowerInvariant();
}
