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
    private enum State { Disconnected, Connecting, Connected }

    private State _state = State.Disconnected;
    private IVpnEngine? _engine;

    public MainWindow()
    {
        InitializeComponent();
        AppendLog(Text("LogStartup"));
        if (ProxyGuard.RecoverIfNeeded()) AppendLog(Text("LogProxyRecovered"));
    }

    private static string Text(string key) => ((App)Application.Current).GetString(key);

    private void AppendLog(string message)
    {
        if (!Dispatcher.CheckAccess())
        {
            Dispatcher.BeginInvoke(() => AppendLog(message));
            return;
        }
        LogTextBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
        LogTextBox.ScrollToEnd();
    }

    private void LangToggleButton_Click(object sender, RoutedEventArgs e)
    {
        var app = (App)Application.Current;
        var next = app.CurrentLanguage == "fa" ? "en" : "fa";
        app.SetLanguage(next);
        FlowDirection = next == "fa" ? FlowDirection.RightToLeft : FlowDirection.LeftToRight;
    }

    private async void ConnectButton_Click(object sender, RoutedEventArgs e)
    {
        if (_state == State.Connected)
        {
            await CleanupAsync();
            SetState(State.Disconnected);
            AppendLog(Text("LogProxyRestored"));
        }
        else if (_state == State.Disconnected)
        {
            await ConnectAsync();
        }
    }

    private async Task ConnectAsync()
    {
        var method = (MethodComboBox.SelectedItem as ComboBoxItem)?.Tag?.ToString();
        if (method is "masque" or "psiphon")
        {
            AppendLog(Text("LogMethodNotReady"));
            return;
        }

        SetState(State.Connecting);
        try
        {
            _engine = new XrayEngine();
            _engine.LogReceived += AppendLog;

            AppendLog(Text("LogStartingXray"));
            await _engine.StartAsync();

            AppendLog(Text("LogTesting"));
            var result = await _engine.TestConnectionAsync();
            AppendLog($"{Text(result.Success ? "LogTestSuccess" : "LogTestWarn")} {result.Message}");

            ProxyGuard.BackupAndEnable($"127.0.0.1:{_engine.HttpProxyPort}");
            ProxyGuard.StartWatchdog(Environment.ProcessId, _engine.ProcessId);

            SetState(State.Connected);
            AppendLog(Text("LogProxyEnabled"));
            AppendLog(Text("LogProxyLimitation"));
        }
        catch (Exception ex)
        {
            AppendLog($"{Text("LogErrorPrefix")} {ex.Message}");
            await CleanupAsync();
            SetState(State.Disconnected);
        }
    }

    private async Task CleanupAsync()
    {
        ProxyGuard.Restore();
        if (_engine is null) return;

        _engine.LogReceived -= AppendLog;
        await _engine.StopAsync();
        _engine.Dispose();
        _engine = null;
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        ProxyGuard.Restore();
        if (_engine is null) return;

        _engine.LogReceived -= AppendLog;
        _engine.Dispose();
        _engine = null;
    }

    private void SetState(State state)
    {
        _state = state;
        var (status, button, dot, back) = state switch
        {
            State.Connected => ("StatusConnected", "BtnDisconnect", Brushes.LimeGreen, Brushes.Firebrick),
            State.Connecting => ("StatusConnecting", "StatusConnecting", Brushes.Orange, Brushes.DarkOrange),
            _ => ("StatusDisconnected", "BtnConnect", Brushes.Red, Brushes.RoyalBlue)
        };

        StatusText.SetResourceReference(TextBlock.TextProperty, status);
        ConnectButton.SetResourceReference(ContentControl.ContentProperty, button);
        StatusDot.Fill = dot;
        ConnectButton.Background = back;
        ConnectButton.IsEnabled = state != State.Connecting;
        MethodComboBox.IsEnabled = state == State.Disconnected;
    }

    private void CopyLogButton_Click(object sender, RoutedEventArgs e)
    {
        Clipboard.SetText(LogTextBox.Text);
        AppendLog(Text("LogCopied"));
    }

    private void ClearLogButton_Click(object sender, RoutedEventArgs e) => LogTextBox.Clear();
}
