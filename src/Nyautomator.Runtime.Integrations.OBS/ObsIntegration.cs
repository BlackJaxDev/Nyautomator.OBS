using Nyautomator;
using Nyautomator.OBS;
using Nyautomator.Runtime.Abstractions;
using System.Text.Json;

namespace Nyautomator.Runtime.Integrations.OBS;

public sealed class ObsIntegration : IObsIntegration, ILocalOnlyRuntimeParticipant
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly object _sync = new();
    private IReadOnlyList<OBSConnection> _configuredConnections = [];
    private bool _disposed;

    public string Name => "OBS";

    public int ActiveConnectionCount => OBSInterface.ActiveOBSConnections.Count;

    public IReadOnlyList<OBSInterface> ActiveConnections => OBSInterface.ActiveOBSConnections;

    public Task ConfigureAsync(AppConfiguration config, CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        var normalized = ResolveConfiguredConnections(config)
            .Where(c => c is not null && !string.IsNullOrWhiteSpace(c.Url))
            .Select(c => new OBSConnection
            {
                Url = c!.Url,
                Pass = c.Pass,
                UseMsgPack = c.UseMsgPack
            })
            .ToArray();

        lock (_sync)
        {
            _configuredConnections = normalized;
        }

        return Task.CompletedTask;
    }

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        OBSConnection[] connections;
        lock (_sync)
        {
            connections = _configuredConnections.ToArray();
        }

        foreach (var connection in connections)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await OBSInterface.Connect(connection).ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OBS ] OBS connection error: {ex.Message}");
            }
        }
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        ThrowIfDisposed();

        var active = OBSInterface.ActiveOBSConnections.ToArray();
        foreach (var connection in active)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await connection.Disconnect().ConfigureAwait(false);
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[OBS ] Failed to disconnect OBS connection: {ex.Message}");
            }
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_disposed)
            return;

        _disposed = true;
        await StopAsync(CancellationToken.None).ConfigureAwait(false);
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(ObsIntegration));
    }

    private static IReadOnlyList<OBSConnection> ResolveConfiguredConnections(AppConfiguration config)
    {
        if (config.Modules.TryGetValue("obs", out var moduleOptions)
            && moduleOptions.ValueKind == JsonValueKind.Object)
        {
            try
            {
                var options = JsonSerializer.Deserialize<ObsModuleOptions>(moduleOptions.GetRawText(), JsonOptions);
                if (options?.Connections is { Count: > 0 })
                    return options.Connections;
            }
            catch
            {
                return [];
            }
        }

        return [];
    }

    private sealed class ObsModuleOptions
    {
        public List<OBSConnection> Connections { get; set; } = [];
    }
}
