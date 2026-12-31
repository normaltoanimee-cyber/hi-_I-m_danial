using System;
using System.Threading;
using System.Threading.Tasks;

namespace IranFreeNet.Core;

public sealed record ConnectionTestResult(bool Success, long LatencyMs, string Message);

public interface IVpnEngine : IDisposable
{
    string Id { get; }
    string DisplayName { get; }
    int HttpProxyPort { get; }
    int SocksProxyPort { get; }
    bool IsRunning { get; }
    int? ProcessId { get; }

    event Action<string>? LogReceived;

    Task StartAsync(CancellationToken cancellationToken = default);
    Task StopAsync();
    Task<ConnectionTestResult> TestConnectionAsync(CancellationToken cancellationToken = default);
}
