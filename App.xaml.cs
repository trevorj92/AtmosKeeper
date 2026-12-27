using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;

namespace AtmosKeeper;

public partial class App : Application
{
    private MediaPlayer? _player;
    private Uri? _mediaUri;
    private DispatcherTimer? _resumeTimer;
    private DispatcherTimer? _startupDelayTimer;
    private bool _isShuttingDown;
    private bool _restartScheduled;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        ShutdownMode = ShutdownMode.OnExplicitShutdown;

        var mediaPath = Path.Combine(AppContext.BaseDirectory, "atmos.mp4");
        if (!File.Exists(mediaPath))
        {
            LogError($"Playback file not found: {mediaPath}");
            Shutdown(1);
            return;
        }

        _mediaUri = new Uri(mediaPath, UriKind.Absolute);
        SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;

        if (e.Args.Contains("--after-resume", StringComparer.OrdinalIgnoreCase))
        {
            _startupDelayTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
            _startupDelayTimer.Tick += StartupDelayTimer_Tick;
            _startupDelayTimer.Start();
        }
        else
        {
            OpenPlayback();
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _isShuttingDown = true;
        SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged;
        _resumeTimer?.Stop();
        _startupDelayTimer?.Stop();
        _player?.Close();
        base.OnExit(e);
    }

    private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume && !_isShuttingDown && !_restartScheduled)
        {
            Dispatcher.BeginInvoke(ScheduleProcessRestart);
        }
    }

    private void StartupDelayTimer_Tick(object? sender, EventArgs e)
    {
        _startupDelayTimer?.Stop();
        OpenPlayback();
    }

    private void ScheduleProcessRestart()
    {
        if (_isShuttingDown || _restartScheduled)
        {
            return;
        }

        _restartScheduled = true;
        _resumeTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(5) };
        _resumeTimer.Tick += ResumeTimer_Tick;
        _resumeTimer.Start();
    }

    private void ResumeTimer_Tick(object? sender, EventArgs e)
    {
        _resumeTimer?.Stop();

        var executablePath = Environment.ProcessPath;
        if (string.IsNullOrEmpty(executablePath))
        {
            LogError("Could not restart after resume: executable path is unavailable.");
            _restartScheduled = false;
            OpenPlayback();
            return;
        }

        try
        {
            var process = Process.Start(new ProcessStartInfo
            {
                FileName = executablePath,
                Arguments = "--after-resume",
                WorkingDirectory = AppContext.BaseDirectory,
                UseShellExecute = true
            });

            if (process is null)
            {
                LogError("Could not restart after resume: Windows did not start a new process.");
                _restartScheduled = false;
                OpenPlayback();
                return;
            }

            Shutdown();
        }
        catch (Win32Exception ex)
        {
            LogError($"Could not restart after resume: {ex.Message}");
            _restartScheduled = false;
            OpenPlayback();
        }
        catch (InvalidOperationException ex)
        {
            LogError($"Could not restart after resume: {ex.Message}");
            _restartScheduled = false;
            OpenPlayback();
        }
    }

    private void OpenPlayback()
    {
        if (_isShuttingDown || _mediaUri is null)
        {
            return;
        }

        if (_player is not null)
        {
            _player.MediaEnded -= Player_MediaEnded;
            _player.MediaFailed -= Player_MediaFailed;
            _player.MediaOpened -= Player_MediaOpened;
            _player.Close();
        }

        _player = new MediaPlayer { Volume = 0.002 };
        _player.MediaEnded += Player_MediaEnded;
        _player.MediaFailed += Player_MediaFailed;
        _player.MediaOpened += Player_MediaOpened;
        _player.Open(_mediaUri);
    }

    private void Player_MediaOpened(object? sender, EventArgs e)
    {
        if (!_isShuttingDown)
        {
            _player?.Play();
        }
    }

    private void Player_MediaEnded(object? sender, EventArgs e)
    {
        if (_player is null)
        {
            return;
        }

        _player.Position = TimeSpan.Zero;
        _player.Play();
    }

    private void Player_MediaFailed(object? sender, ExceptionEventArgs e)
    {
        LogError($"Could not play atmos.mp4: {e.ErrorException.Message}");
        Shutdown(1);
    }

    private static void LogError(string message)
    {
        var logDirectory = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "AtmosKeeper");
        Directory.CreateDirectory(logDirectory);
        File.AppendAllText(
            Path.Combine(logDirectory, "AtmosKeeper.log"),
            $"{DateTimeOffset.Now:O} {message}{Environment.NewLine}");
    }
}
