using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using IranFreeNet.Core;
using IranFreeNet.SystemNet;

namespace IranFreeNet;

public partial class MainWindow : Window
{
    private enum UiConnectionState
    {
        Disconnected,
        Connecting,
        Connected
    }

    private UiConnectionState _state = UiConnectionState.Disconnected;
    private IVpnEngine? _activeEngine;

    public MainWindow()
    {
        InitializeComponent();
        AppendLog(GetText("LogStartup"));

        if (ProxyGuard.RecoverIfNeeded())
        {
            AppendLog(GetText("LogProxyRecovered"));
        }
    }

    private string GetText(string key)
    {
        return ((App)Application.Current).GetString(key);
    }

    private void AppendLog(string message)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.Invoke(() => AppendLog(message));
            return;
        }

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

    private async void ConnectButton_Click(object sender, RoutedEventArgs e)
    {
        if (_state == UiConnectionState.Connecting)
        {
            return;
        }

        if (_state == UiConnectionState.Connected)
        {
            await DisconnectAsync();
            return;
        }

        await ConnectAsync();
    }

    private async Task ConnectAsync()
    {
        var selectedMethod = (MethodComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString() ?? "auto";
        if (selectedMethod is "masque" or "psiphon")
        {
            AppendLog(GetText("LogMethodNotReady"));
            return;
        }

        _state = UiConnectionState.Connecting;
        UpdateConnectionUi();

        try
        {
            var engine = new XrayEngine();
            engine.LogReceived += AppendLog;
            _activeEngine = engine;

            AppendLog(GetText("LogStartingXray"));
            await engine.StartAsync();

            AppendLog(GetText("LogTesting"));
            var testResult = await engine.TestConnectionAsync();
            if (testResult.Success)
            {
                AppendLog($"{GetText("LogTestSuccess")} {testResult.Message}");
            }
            else
            {
                AppendLog($"{GetText("LogTestWarn")} ({testResult.Message})");
            }

            ProxyGuard.BackupAndEnable($"127.0.0.1:{engine.HttpProxyPort}");
            ProxyGuard.StartWatchdog(Environment.ProcessId, engine.ProcessId);

            _state = UiConnectionState.Connected;
            UpdateConnectionUi();

            AppendLog(GetText("LogProxyEnabled"));
            AppendLog(GetText("LogProxyLimitation"));
        }
        catch (Exception ex)
        {
            AppendLog($"{GetText("LogErrorPrefix")} {ex.Message}");
            await CleanupAsync();
            _state = UiConnectionState.Disconnected;
            UpdateConnectionUi();
        }
    }

    private async Task DisconnectAsync()
    {
        ConnectButton.IsEnabled = false;
        await CleanupAsync();
        _state = UiConnectionState.Disconnected;
        UpdateConnectionUi();
        AppendLog(GetText("LogProxyRestored"));
    }

    private async Task CleanupAsync()
    {
        ProxyGuard.Restore();

        if (_activeEngine is not null)
        {
            _activeEngine.LogReceived -= AppendLog;
            await _activeEngine.StopAsync();
            _activeEngine.Dispose();
            _activeEngine = null;
        }
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        ProxyGuard.Restore();
        if (_activeEngine is not null)
        {
            _activeEngine.LogReceived -= AppendLog;
            _activeEngine.Dispose();
            _activeEngine = null;
        }
    }

    private void UpdateConnectionUi()
    {
        switch (_state)
        {
            case UiConnectionState.Connected:
                StatusText.SetResourceReference(TextBlock.TextProperty, "StatusConnected");
                ConnectButton.SetResourceReference(ContentProperty, "BtnDisconnect");
                StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#22C55E"));
                ConnectButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#DC2626"));
                ConnectButton.IsEnabled = true;
                MethodComboBox.IsEnabled = false;
                break;

            case UiConnectionState.Connecting:
                StatusText.SetResourceReference(TextBlock.TextProperty, "StatusConnecting");
                ConnectButton.SetResourceReference(ContentProperty, "StatusConnecting");
                StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F59E0B"));
                ConnectButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#D97706"));
                ConnectButton.IsEnabled = false;
                MethodComboBox.IsEnabled = false;
                break;

            default:
                StatusText.SetResourceReference(TextBlock.TextProperty, "StatusDisconnected");
                ConnectButton.SetResourceReference(ContentProperty, "BtnConnect");
                StatusDot.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#EF4444"));
                ConnectButton.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2563EB"));
                ConnectButton.IsEnabled = true;
                MethodComboBox.IsEnabled = true;
                break;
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
