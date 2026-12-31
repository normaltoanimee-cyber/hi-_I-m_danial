using System;
using System.Windows;

namespace IranFreeNet;

public partial class App : Application
{
    public string CurrentLanguage { get; private set; } = "fa";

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
