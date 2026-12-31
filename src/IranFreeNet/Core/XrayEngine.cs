using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace IranFreeNet.Core;

public sealed class XrayEngine : IVpnEngine
{
    private Process? _process;

    public string Id => "xray";
    public string DisplayName => "Xray-core (Serverless / Fragment)";
    public int SocksPort => 10808;
    public int HttpPort => 10809;
    public bool IsRunning => _process != null && !_process.HasExited;
    public int ProcessId => IsRunning ? _process!.Id : 0;

    public event Action<string>? LogReceived;

    public async Task StartAsync(CancellationToken ct = default)
    {
        if (IsRunning)
        {
            return;
        }

        var baseDir = AppContext.BaseDirectory;
        var binaryPath = Path.Combine(baseDir, "bin", "xray", "xray.exe");
        var configPath = Path.Combine(baseDir, "configs", "xray-serverless.json");

        if (!File.Exists(binaryPath))
        {
            throw new FileNotFoundException($"Xray binary not found at: {binaryPath}");
        }

        if (!File.Exists(configPath))
        {
            throw new FileNotFoundException($"Xray config not found at: {configPath}");
        }

        var psi = new ProcessStartInfo
        {
            FileName = binaryPath,
            Arguments = $"run -c \"{configPath}\"",
            WorkingDirectory = Path.GetDirectoryName(binaryPath),
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        _process = new Process
        {
            StartInfo = psi,
            EnableRaisingEvents = true
        };

        _process.OutputDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
            {
                LogReceived?.Invoke($"[xray] {e.Data}");
            }
        };

        _process.ErrorDataReceived += (_, e) =>
        {
            if (!string.IsNullOrWhiteSpace(e.Data))
            {
                LogReceived?.Invoke($"[xray:err] {e.Data}");
            }
        };

        if (!_process.Start())
        {
            throw new InvalidOperationException("Failed to start xray.exe process.");
        }

        _process.BeginOutputReadLine();
        _process.BeginErrorReadLine();

        var ready = await WaitForLocalPortAsync(HttpPort, TimeSpan.FromSeconds(5), ct);
        if (!ready)
        {
            await StopAsync();
            throw new TimeoutException($"Xray did not open local HTTP port {HttpPort} in time.");
        }
    }

    public async Task<ConnectivityResult> TestConnectivityAsync(CancellationToken ct = default)
    {
        var handler = new HttpClientHandler
        {
            Proxy = new WebProxy($"http://127.0.0.1:{HttpPort}"),
            UseProxy = true
        };

        using var client = new HttpClient(handler)
        {
            Timeout = TimeSpan.FromSeconds(8)
        };

        var sw = Stopwatch.StartNew();
        try
        {
            using var response = await client.GetAsync("https://cp.cloudflare.com/generate_204", ct);
            sw.Stop();
            var ok = response.IsSuccessStatusCode || response.StatusCode == HttpStatusCode.NoContent;
            return new ConnectivityResult(ok, sw.ElapsedMilliseconds, $"HTTP {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            sw.Stop();
            return new ConnectivityResult(false, sw.ElapsedMilliseconds, ex.Message);
        }
    }

    public async Task StopAsync()
    {
        if (_process == null)
        {
            return;
        }

        try
        {
            if (!_process.HasExited)
            {
                _process.Kill(entireProcessTree: true);
                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
                await _process.WaitForExitAsync(cts.Token);
            }
        }
        catch
        {
            // Ignore shutdown errors
        }
        finally
        {
            _process.Dispose();
            _process = null;
        }
    }

    private async Task<bool> WaitForLocalPortAsync(int port, TimeSpan timeout, CancellationToken ct)
    {
        var deadline = DateTime.UtcNow + timeout;
        while (DateTime.UtcNow < deadline && !ct.IsCancellationRequested)
        {
            ifعالی. وارد **فاز ۲** می‌شویم: اضافه کردن **محافظ پروکسی ویندوز (`ProxyGuard`) همراه با Watchdog و بازیابی خودکار در اجرای بعدی**، و **اتصال واقعی با هسته‌ی `Xray-core` (حالت Serverless/Fragment بدون گواهی ریشه)**.

### یک نکته‌ی مهم امنیتی پیش از شروع (SHA256 رسمی Xray-core)
چون من به اینترنت زنده دسترسی ندارم و طبق قوانین امنیتی شما نباید هیچ هش SHA256 حدسی یا تقلبی در پروژه بگذاریم، در فایل `configs/manifest.json` جای لینک و SHA256 رسمی Xray-core را مشخص کرده‌ام و در پایان همین پیام، روش ۳۰ ثانیه‌ایِ کپی کردن لینک و هش رسمی از صفحه‌ی `XTLS/Xray-core` را قدم‌به‌قدم توضیح داده‌ام.

---

## فهرست فایل‌های فاز ۲ (همه کامل با مسیر دقیق)

در این فاز **۵ فایل جدید** اضافه می‌شوند و **۷ فایل قبلی** به‌روزرسانی می‌شوند.

---

### فایل‌های جدید (Create new file)

#### ۱. مسیر فایل: `configs/xray-serverless.json`
کانفیگ پیش‌فرض Serverless با تکه‌تکه کردن `tlshello` (Fragment)، بدون نیاز به گواهی ریشه، با DNS امن (DoH) و مسدودسازی QUIC (پورت ۴۴۳ UDP) تا مرورگر روی TCP برگردد و Fragment عمل کند.

```json
{
  "log": {
    "loglevel": "warning"
  },
  "dns": {
    "servers": [
      "https+local://1.1.1.1/dns-query",
      "https+local://8.8.8.8/dns-query"
    ],
    "queryStrategy": "UseIPv4"
  },
  "inbounds": [
    {
      "tag": "socks-in",
      "listen": "127.0.0.1",
      "port": 10808,
      "protocol": "socks",
      "settings": {
        "auth": "noauth",
        "udp": true
      },
      "sniffing": {
        "enabled": true,
        "destOverride": ["http", "tls", "quic"]
      }
    },
    {
      "tag": "http-in",
      "listen": "127.0.0.1",
      "port": 10809,
      "protocol": "http",
      "sniffing": {
        "enabled": true,
        "destOverride": ["http", "tls", "quic"]
      }
    }
  ],
  "outbounds": [
    {
      "tag": "fragment-out",
      "protocol": "freedom",
      "settings": {
        "domainStrategy": "UseIPv4",
        "fragment": {
          "packets": "tlshello",
          "length": "10-20",
          "interval": "10-20"
        }
      },
      "streamSettings": {
        "sockopt": {
          "tcpNoDelay": true
        }
      }
    },
    {
      "tag": "direct",
      "protocol": "freedom",
      "settings": {}
    },
    {
      "tag": "block",
      "protocol": "blackhole",
      "settings": {}
    }
  ],
  "routing": {
    "domainStrategy": "IPIfNonMatch",
    "rules": [
      {
        "type": "field",
        "network": "udp",
        "port": "443",
        "outboundTag": "block"
      },
      {
        "type": "field",
        "ip": [
          "127.0.0.0/8",
          "10.0.0.0/8",
          "172.16.0.0/12",
          "192.168.0.0/16",
          "fc00::/7",
          "::1/128"
        ],
        "outboundTag": "direct"
      },
      {
        "type": "field",
        "network": "tcp,udp",
        "outboundTag": "fragment-out"
      }
    ]
  }
}
