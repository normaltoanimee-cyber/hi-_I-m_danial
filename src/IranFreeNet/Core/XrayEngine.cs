using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace IranFreeNet.Core;

public sealed class XrayEngine : IVpnEngine
{
    private Process? _process;
    private readonly string _xrayExePath = Path.Combine(AppContext.BaseDirectory, "bin", "xray", "xray.exe");
    private readonly string _configPath = Path.Combine(AppContext.BaseDirectory, "configs", "xray-serverless.json");

    public string Id => "xray";
    public string DisplayName => "Xray-core (Serverless / Fragment)";
    public int HttpProxyPort => 10809;
    public int SocksProxyPort => 10808;
    public bool IsRunning => _process is not null && !_process.HasExited;
    public int? ProcessId => IsRunning ? _process?.Id : null;

    public event Action<string>? LogReceived;

    public async Task StartAsync(CancellationToken cancellationToken = default)
    {
        if (IsRunning) return;

        if (!File.Exists(_xrayExePath))
            throw new FileNotFoundException($"Xray binary not found at: {_xrayExePath}");
        if (!File.Exists(_configPath))
            throw new FileNotFoundException($"Xray config not found at: {_configPath}");

        var startInfo = new ProcessStartInfo
        {
            FileName = _xrayExePath,
            Arguments = $"run -c \"{_configPath}\"",
            WorkingDirectory = Path.GetDirectoryName(_xrayExePath) ?? AppContext.BaseDirectory,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        _process = new Process { StartInfo = startInfo, EnableRaisingEvents = true };
        _process.OutputDataReceived += OnOutput;
        _process.ErrorDataReceived += OnOutput;

        if (!_process.Start())
            throw new InvalidOperationException("Failed to start xray.exe process.");

        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        await Task.Delay(700, cancellationToken);

        if (_process.HasExited)
        {
            var code = _process.ExitCode;
            await StopAsync();
            throw new InvalidOperationException($"xray.exe exited immediately with code {code}.");
        }

        LogReceived?.Invoke($"[Xray] Core started on 127.0.0.1:{HttpProxyPort} (HTTP) / {SocksProxyPort} (SOCKS5).");
    }

    private void OnOutput(object sender, DataReceivedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(e.Data))
            LogReceived?.Invoke($"[Xray] {e.Data}");
    }

    public async Task<ConnectionTestResult> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        if (!IsRunning)
            return new ConnectionTestResult(false, 0, "Xray is not running.");

        var sw = Stopwatch.StartNew();
        try
        {
            using var handler = new HttpClientHandler
            {
                Proxy = new WebProxy($"http://127.0.0.1:{HttpProxyPort}"),
                UseProxy = true
            };
            using var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };
            using var response = await client.GetAsync("https://www.gstatic.com/generate_204", cancellationToken);
            sw.Stop();

            return new ConnectionTestResult(response.IsSuccessStatusCode, sw.ElapsedMilliseconds,
                $"HTTP {(int)response.StatusCode} ({sw.ElapsedMilliseconds} ms)");
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new ConnectionTestResult(false, sw.ElapsedMilliseconds, ex.Message);
        }
    }

    public Task StopAsync()
    {
        if (_process is null) return Task.CompletedTask;

        try
        {
            if (!_process.HasExited)
            {
                _process.Kill(entireProcessTree: true);
                _process.WaitForExit(3000);
            }
        }
        catch
        {
            // Process already exited
        }
        finally
        {
            _process.Dispose();
            _process = null;
        }

        return Task.CompletedTask;
    }

    public void Dispose() => StopAsync().GetAwaiter().GetResult();
}
