using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;

namespace IranFreeNet.SystemNet;

public sealed class ProxyBackup
{
    public int ProxyEnable { get; set; }
    public string? ProxyServer { get; set; }
    public string? ProxyOverride { get; set; }
    public string? AutoConfigURL { get; set; }
}

public static class ProxyGuard
{
    private const string InternetSettingsKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
    private const int InternetOptionSettingsChanged = 39;
    private const int InternetOptionRefresh = 37;

    private static readonly string[] KnownCoreProcessNames =
    {
        "xray",
        "usque",
        "sing-box",
        "tor",
        "psiphon-tunnel-core"
    };

    [DllImport("wininet.dll", SetLastError = true)]
    private static extern bool InternetSetOption(IntPtr hInternet, int dwOption, IntPtr lpBuffer, int dwBufferLength);

    private static string BackupFilePath
    {
        get
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "IranFreeNet");
            Directory.CreateDirectory(dir);
            return Path.Combine(dir, "proxy_backup.json");
        }
    }

    public static bool HasPendingBackup() => File.Exists(BackupFilePath);

    public static bool RecoverOnStartup()
    {
        if (!HasPendingBackup())
        {
            return false;
        }

        RestoreSystemProxyIfBackedUp();
        return true;
    }

    public static void EnableSystemProxy(int httpPort)
    {
        using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKeyPath, writable: true)
            ?? throw new InvalidOperationException("Cannot open Windows Internet Settings registry key.");

        if (!File.Exists(BackupFilePath))
        {
            var backup = new ProxyBackup
            {
                ProxyEnable = Convert.ToInt32(key.GetValue("ProxyEnable", 0)),
                ProxyServer = key.GetValue("ProxyServer") as string,
                ProxyOverride = key.GetValue("ProxyOverride") as string,
                AutoConfigURL = key.GetValue("AutoConfigURL") as string
            };

            var json = JsonSerializer.Serialize(backup, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(BackupFilePath, json);
        }

        key.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);
        key.SetValue("ProxyServer", $"127.0.0.1:{httpPort}", RegistryValueKind.String);
        key.SetValue(
            "ProxyOverride",
            "localhost;127.*;10.*;172.16.*;172.17.*;172.18.*;172.19.*;172.20.*;172.21.*;172.22.*;172.23.*;172.24.*;172.25.*;172.26.*;172.27.*;172.28.*;172.29.*;172.30.*;172.31.*;192.168.*;<local>",
            RegistryValueKind.String);

        if (key.GetValue("AutoConfigURL") != null)
        {
            key.DeleteValue("AutoConfigURL", throwOnMissingValue: false);
        }

        NotifySystemProxyChanged();
    }

    public static void RestoreSystemProxyIfBackedUp()
    {
        if (!File.Exists(BackupFilePath))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(BackupFilePath);
            var backup = JsonSerializer.Deserialize<ProxyBackup>(json) ?? new ProxyBackup();

            using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKeyPath, writable: true);
            if (key != null)
            {
                key.SetValue("ProxyEnable", backup.ProxyEnable, RegistryValueKind.DWord);

                if (backup.ProxyServer != null)
                {
                    key.SetValue("ProxyServer", backup.ProxyServer, RegistryValueKind.String);
                }
                else
                {
                    key.DeleteValue("ProxyServer", throwOnMissingValue: false);
                }

                if (backup.ProxyOverride != null)
                {
                    key.SetValue("ProxyOverride", backup.ProxyOverride, RegistryValueKind.String);
                }
                else
                {
                    key.DeleteValue("ProxyOverride", throwOnMissingValue: false);
                }

                if (backup.AutoConfigURL != null)
                {
                    key.SetValue("AutoConfigURL", backup.AutoConfigURL, RegistryValueKind.String);
                }
                else
                {
                    key.DeleteValue("AutoConfigURL", throwOnMissingValue: false);
                }

                NotifySystemProxyChanged();
            }
        }
        catch
        {
            // Fall back to safely disabling proxy if backup was corrupted
            ForceDisableProxy();
        }
        finally
        {
            try
            {
                if (File.Exists(BackupFilePath))
                {
                    File.Delete(BackupFilePath);
                }
            }
            catch
            {
                // Ignore deletion errors
            }
        }
    }

    public static Process? StartWatchdog(int parentPid, int corePid)
    {
        var exePath = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exePath) || !File.Exists(exePath))
        {
            return null;
        }

        var psi = new ProcessStartInfo
        {
            FileName = exePath,
            Arguments = $"--watchdog {parentPid} {corePid}",
            UseShellExecute = false,
            CreateNoWindow = true
        };

        return Process.Start(psi);
    }

    public static void RunWatchdog(int parentPid, int corePid)
    {
        try
        {
            using var parent = Process.GetProcessById(parentPid);
            parent.WaitForExit();
        }
        catch
        {
            // Parent already exited
        }

        if (HasPendingBackup())
        {
            RestoreSystemProxyIfBackedUp();
        }

        if (corePid > 0)
        {
            TryKillKnownCore(corePid);
        }
    }

    private static void TryKillKnownCore(int corePid)
    {
        try
        {
            using var coreProc = Process.GetProcessById(corePid);
            var procName = coreProc.ProcessName.ToLowerInvariant();
            foreach (var allowed in KnownCoreProcessNames)
            {
                if (procName == allowed)
                {
                    coreProc.Kill(entireProcessTree: true);
                    break;
                }
            }
        }
        catch
        {
            // Process already exited or inaccessible
        }
    }

    private static void ForceDisableProxy()
    {
        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(InternetSettingsKeyPath, writable: true);
            if (key != null)
            {
                key.SetValue("ProxyEnable", 0, RegistryValueKind.DWord);
                NotifySystemProxyChanged();
            }
        }
        catch
        {
            // Ignore
        }
    }

    private static void NotifySystemProxyChanged()
    {
        InternetSetOption(IntPtr.Zero, InternetOptionSettingsChanged, IntPtr.Zero, 0);
        InternetSetOption(IntPtr.Zero, InternetOptionRefresh, IntPtr.Zero, 0);
    }
}
