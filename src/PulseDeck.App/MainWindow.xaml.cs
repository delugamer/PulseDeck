using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace PulseDeck.App;

public partial class MainWindow : Window
{
    private readonly DispatcherTimer _monitorTimer;
    private readonly List<long> _pingHistory = new();
    private bool _unlimitedFpsProfileEnabled;
    private bool _rtxVisualProfileEnabled;

    public MainWindow()
    {
        InitializeComponent();
        ScanRunningApps();

        _monitorTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(2)
        };
        _monitorTimer.Tick += async (_, _) => await UpdateTelemetryAsync();
        _monitorTimer.Start();
    }

    private void ScanRunningApps_Click(object sender, RoutedEventArgs e) => ScanRunningApps();

    private void RefreshScan_Click(object sender, RoutedEventArgs e) => ScanRunningApps();

    private void ScanRunningApps()
    {
        string selected = DetectedAppsList.SelectedItem?.ToString() ?? string.Empty;
        var processes = Process.GetProcesses()
            .Where(p => !string.IsNullOrWhiteSpace(p.MainWindowTitle) ||
                        p.ProcessName.Contains("Roblox", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.ProcessName)
            .Distinct()
            .OrderBy(name => name)
            .ToList();

        DetectedAppsList.ItemsSource = processes;

        if (processes.Any(p => p.Contains("Roblox", StringComparison.OrdinalIgnoreCase)))
        {
            var robloxProc = processes.First(p => p.Contains("Roblox", StringComparison.OrdinalIgnoreCase));
            DetectedAppsList.SelectedItem = string.IsNullOrEmpty(selected) ? robloxProc : selected;
            ProcessStatusBadge.Text = "Roblox Detected";
        }
        else
        {
            ProcessStatusBadge.Text = "Roblox Not Running";
        }
    }

    private void DetectedAppsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (DetectedAppsList.SelectedItem is string appName)
        {
            ActiveModuleTitle.Text = appName.Contains("Roblox", StringComparison.OrdinalIgnoreCase)
                ? "[ROBLOX] Module"
                : $"[{appName.ToUpperInvariant()}] Profile";
            AppendLog($"Selected app profile: {appName}");
        }
    }

    private async Task UpdateTelemetryAsync()
    {
        ScanRunningApps();

        try
        {
            using var ping = new Ping();
            PingReply reply = await ping.SendPingAsync("www.roblox.com", 1500);

            if (reply.Status == IPStatus.Success)
            {
                long rtt = reply.RoundtripTime;
                _pingHistory.Add(rtt);
                if (_pingHistory.Count > 8)
                {
                    _pingHistory.RemoveAt(0);
                }

                PingValueText.Text = $"{rtt} ms";
                PingHistoryText.Text = $"History: {string.Join(" -> ", _pingHistory)} ms";
            }
            else
            {
                PingValueText.Text = "Timeout";
                PingHistoryText.Text = "History: No response";
            }
        }
        catch
        {
            PingValueText.Text = "Error";
        }
    }

    private void CloseRoblox_Click(object sender, RoutedEventArgs e)
    {
        var targets = Process.GetProcesses()
            .Where(p => p.ProcessName.Contains("Roblox", StringComparison.OrdinalIgnoreCase))
            .ToList();

        if (targets.Count == 0)
        {
            AppendLog("Salir: No active Roblox process found.");
            return;
        }

        foreach (var proc in targets)
        {
            try
            {
                proc.Kill(entireProcessTree: true);
                AppendLog($"Salir: Closed {proc.ProcessName} (PID {proc.Id}).");
            }
            catch (Exception ex)
            {
                AppendLog($"Salir error on {proc.ProcessName}: {ex.Message}");
            }
        }
    }

    private async void ServerStatus_Click(object sender, RoutedEventArgs e)
    {
        AppendLog("ServerStatus: Checking endpoint reachability...");
        try
        {
            using var ping = new Ping();
            var reply = await ping.SendPingAsync("www.roblox.com", 2000);
            AppendLog(reply.Status == IPStatus.Success
                ? $"ServerStatus: Reachable ({reply.RoundtripTime} ms)."
                : $"ServerStatus: Status {reply.Status}.");
        }
        catch (Exception ex)
        {
            AppendLog($"ServerStatus error: {ex.Message}");
        }
    }

    private void ToggleUnlimitedFps_Click(object sender, RoutedEventArgs e)
    {
        _unlimitedFpsProfileEnabled = !_unlimitedFpsProfileEnabled;
        if (_unlimitedFpsProfileEnabled)
        {
            FpsModeText.Text = "Uncapped Profile";
            FpsDetailText.Text = "Ensure FPS cap is set to max in Roblox settings";
            ToggleFpsBtn.Content = "FPS: Uncapped Active";
            AppendLog("Desbloquear FPS ilimitados: Uncapped profile flag enabled in PulseDeck.");
        }
        else
        {
            FpsModeText.Text = "Standard Cap";
            FpsDetailText.Text = "Target: Default Client";
            ToggleFpsBtn.Content = "Desbloquear FPS ilimitados";
            AppendLog("FPS profile returned to Standard Cap.");
        }
    }

    private void ToggleRtxMode_Click(object sender, RoutedEventArgs e)
    {
        _rtxVisualProfileEnabled = !_rtxVisualProfileEnabled;
        if (_rtxVisualProfileEnabled)
        {
            ToggleRtxBtn.Content = "RTX: Realistic Active";
            AppendLog("RTX (Modo Realista): Realistic visual/display profile activated.");
        }
        else
        {
            ToggleRtxBtn.Content = "RTX (Modo Realista)";
            AppendLog("RTX (Modo Realista): Realistic visual profile deactivated.");
        }
    }

    private void AppendLog(string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss");
        LogOutputBox.AppendText($"{Environment.NewLine}[{timestamp}] {message}");
        LogOutputBox.ScrollToEnd();
    }
}
