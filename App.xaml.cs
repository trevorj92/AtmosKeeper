using System.IO;
using System.Windows;
using System.Windows.Media;
using Microsoft.Win32;

namespace AtmosKeeper;

public partial class App : Application
{
    private MediaPlayer? _player;
    private Uri? _mediaUri;
    private bool _isShuttingDown;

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
        OpenPlayback();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _isShuttingDown = true;
        SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged;
        _player?.Close();
        base.OnExit(e);
    }

    private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
    {
        if (e.Mode == PowerModes.Resume && !_isShuttingDown)
        {
            Dispatcher.BeginInvoke(OpenPlayback);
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
