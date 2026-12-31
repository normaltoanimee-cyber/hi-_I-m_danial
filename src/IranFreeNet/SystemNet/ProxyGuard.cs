using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.Win32;

namespace IranFreeNet.SystemNet;

public sealed class ProxyBackupState
{
    public int ProxyEnable { get; set; }
    public string? ProxyServer { get; set; }
    public string? ProxyOverride { get; set; }
    public string? AutoConfigURL { get; set; }
}

public static class ProxyGuard
{
    private const string KeyPath = @"Software\Microsoft\Windows\CurrentVersion\Internet Settings";
    private static Process? _watchdog;

    private static string BackupDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "IranFreeNet");
    private static string BackupFilePath => Path.Combine(BackupDirectory, "proxy_backup.json");

    [DllImport("wininet.dll", SetLastError = true)]
    private static extern bool InternetSetOption(IntPtr hInternet, int option, IntPtr buffer, int length);

    public static bool RecoverIfNeeded() => File.Exists(BackupFilePath) && Restore();

    public static void BackupAndEnable(string proxyAddress)
    {
        Directory.CreateDirectory(BackupDirectory);
        using var key = Registry.CurrentUser.OpenSubKey(KeyPath, writable: true)
            ?? throw new InvalidOperationException("Cannot open Internet Settings.");

        if (!File.Exists(BackupFilePath))
        {
            var backup = new ProxyBackupState
            {
                ProxyEnable = key.GetValue("ProxyEnable") is int v ? v : 0,
                ProxyServer = key.GetValue("ProxyServer") as string,
                ProxyOverride = key.GetValue("ProxyOverride") as string,
                AutoConfigURL = key.GetValue("AutoConfigURL") as string
            };
            File.WriteAllText(BackupFilePath, JsonSerializer.Serialize(backup));
        }

        key.SetValue("ProxyEnable", 1, RegistryValueKind.DWord);
        key.SetValue("ProxyServer", proxyAddress, RegistryValueKind.String);
        key.SetValue("ProxyOverride", "<local>;localhost;127.*;10.*;172.16.*;192.168.*", RegistryValueKind.String);
        key.DeleteValue("AutoConfigURL", throwOnMissingValue: false);
        Notify();
    }

    public static bool Restore()
    {
        StopWatchdog();
        if (!File.Exists(BackupFilePath)) return false;

        try
        {
            using var key = Registry.CurrentUser.OpenSubKey(KeyPath, writable: true);
            if (key is null) return false;

            ProxyBackupState backup;
            try
            {
                backup = JsonSerializer.Deserialize<ProxyBackupState>(File.ReadAllText(BackupFilePath))
                         ?? new ProxyBackupState();
            }
            catch (JsonException)
            {
                backup = new ProxyBackupState();
            }

            key.SetValue("ProxyEnable", backup.ProxyEnable, RegistryValueKind.DWord);
            SetOrDelete(key, "ProxyServer", backup.ProxyServer);
            SetOrDelete(key, "ProxyOverride", backup.ProxyOverride);
            SetOrDelete(key, "AutoConfigURL", backup.AutoConfigURL);
            Notify();
            File.Delete(BackupFilePath);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public static void StartWatchdog(int mainPid, int? enginePid)
    {
        StopWatchdog();
        var exe = Environment.ProcessPath;
        if (string.IsNullOrWhiteSpace(exe)) return;

        _watchdog = Process.Start(new ProcessStartInfo
        {
            FileName = exe,
            Arguments = $"--watchdog {mainPid} {enginePid ?? 0}",
            UseShellExecute = false,
            CreateNoWindow = true
        });
    }

    public static void RunWatchdogMode(string[] args)
    {
        if (args.Length < 2 || !int.TryParse(args[1], out var mainPid)) return;
        var enginePid = args.Length >= 3 && int.TryParse(args[2], out var p) ? p : 0;

        try
        {
            using var main = Process.GetProcessById(mainPid);
            main.WaitForExit();
        }
        catch
        {
            // Main process already exited
        }

        if (!File.Exists(BackupFilePath)) return;

        try
        {
            using var engine = Process.GetProcessById(enginePid);
            if (engine.ProcessName.Equals("xray", StringComparison.OrdinalIgnoreCase))
                engine.Kill(entireProcessTree: true);
        }
        catch
        {
            // Engine already exited
        }

        Restore();
    }

    private static void StopWatchdog()
    {
        if (_watchdog is null) return;
        try
        {
            if (!_watchdog.HasExited) _watchdog.Kill();
        }
        catch
        {
            // Already exited
        }
        _watchdog.Dispose();
        _watchdog = null;
    }

    private static void SetOrDelete(RegistryKey key, string name, string? value)
    {
        if (value is null) key.DeleteValue(name, throwOnMissingValue: false);
        else key.SetValue(name, value, RegistryValueKind.String);
    }

    private static void Notify()
    {
        InternetSetOption(IntPtr.Zero, 39, IntPtr.Zero, 0);
        InternetSetOption(IntPtr.Zero, 37, IntPtr.Zero, 0);
    }
}
