using System;
using System.Windows;
using IranFreeNet.SystemNet;

namespace IranFreeNet;

public partial class App : Application
{
    public string CurrentLanguage { get; private set; } = "fa";

    protected override void OnStartup(StartupEventArgs e)
    {
        if (e.Args.Length >= 2 && e.Args[0] == "--watchdog")
        {
            ProxyGuard.RunWatchdogMode(e.Args);
            Shutdown(0);
            return;
        }

        base.OnStartup(e);
        MainWindow = new MainWindow();
        MainWindow.Show();
    }

    public void SetLanguage(string lang)
    {
        var file = lang == "en" ? "Resources/Strings.en.xaml" : "Resources/Strings.fa.xaml";
        Resources.MergedDictionaries.Clear();
        Resources.MergedDictionaries.Add(new ResourceDictionary { Source = new Uri(file, UriKind.Relative) });
        CurrentLanguage = lang;
    }

    public string GetString(string key) => TryFindResource(key) as string ?? key;
}
