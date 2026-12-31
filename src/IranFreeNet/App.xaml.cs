using System;
using System.Windows;
using IranFreeNet.SystemNet;

namespace IranFreeNet;

public partial class App : Application
{
    public string CurrentLanguage { get; private set; } = "fa";

    protected override void OnStartup(StartupEventArgs e)
    {
        if (e.Args.Length >= 2 && string.Equals(e.Args[0], "--watchdog", StringComparison.OrdinalIgnoreCase))
        {
            ProxyGuard.RunWatchdogMode(e.Args);
            Shutdown(0);
            return;
        }

        base.OnStartup(e);

        var mainWindow = new MainWindow();
        MainWindow = mainWindow;
        mainWindow.Show();
    }

    public void SetLanguage(string langCode)
    {
        var dictUri = langCode == "en"
            ? new Uri("Resources/Strings.en.xaml", UriKind.Relative)
            : new Uri("Resources/Strings.fa.xaml", UriKind.Relative);

        var newDict = new ResourceDictionary { Source = dictUri };

        Resources.MergedDictionaries.Clear();
        Resources.MergedDictionaries.Add(newDict);
        CurrentLanguage = langCode;
    }

    public string GetString(string key)
    {
        return TryFindResource(key) as string ?? key;
    }
}
