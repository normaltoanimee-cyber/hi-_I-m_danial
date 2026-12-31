using System;
using System.Threading;
using System.Threading.Tasks;

namespace IranFreeNet.Core;

public sealed record ConnectivityResult(bool Success, long LatencyMs, string Detail);

public interface IVpnEngine : IDisposable
{
    string Id { get; }
    string DisplayName { get; }
    int SocksPort { get; }
    int HttpPort { get; }
    bool IsRunning { get; }
    int ProcessId { get; }

    event Action<string>? LogReceived;

    Task StartAsync(CancellationToken ct = default);
    Task<ConnectivityResult> TestConnectivityAsync(CancellationToken ct = default);
    Task StopAsync();
}
