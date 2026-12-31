using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace IranFreeNet;

public partial class MainWindow : Window
{
    private bool _isConnected;

    public MainWindow()
    {
        InitializeComponent();
        AppendLog(GetText("LogStartup"));
    }

    private string GetText(string key)
    {
        return ((App)Application.Current).GetString(key);
    }

    private void AppendLog(string message)
    {
        var timestamp = DateTime.Now.ToString("HH:mm:ss");
        LogTextBox.AppendText($"[{timestamp}] {message}{Environment.NewLine}");
        LogTextBox.ScrollToEnd();
    }

    private void LangToggleButton_Click(object sender, RoutedEventArgs e)
    {
        var app = (App)Application.Current;
        var nextLang = app.CurrentLanguage == "fa" ? "en" : "fa";
        app.SetLanguage(nextLang);
        FlowDirection = nextLang == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
        UpdateConnectionUi();
    }

    private void ConnectButton_Click(object sender, RoutedEventArgs e)
    {
        _isConnected = !_isConnected;
        UpdateConnectionUi();

        var selectedMethod = (MethodComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "auto";
        if (_isConnected)
        {
            AppendLog($"[{selectedMethod}] {GetText("LogPhase1Notice")}");
        }
        else
        {
            AppendLog(GetText("StatusDisconnected"));
        }
    }

    private void UpdateConnectionUi()
    {
        if (_isConnected)
        {
            StatusText.SetResourceReference(TextBlock.TextProperty, "StatusConnected");
            ConnectButton.SetResourceReference(ContentProperty, "BtnDisconnect");
            StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
            ConnectButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
        }
        else
        {
            StatusText.SetResourceReference(TextBlock.TextProperty, "StatusDisconnected");
            ConnectButton.SetResourceReference(ContentProperty, "BtnConnect");
            StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
            ConnectButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));
        }
    }

    private void CopyLogButton_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(LogTextBox.Text);
        AppendLog(GetText("LogCopied"));
    }

    private void ClearLogButton_Click(object sender, RoutedEventArgs e)
    {
        LogTextBox.Clear();
    }
}
