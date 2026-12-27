using System.IO;
using System.Windows;
using System.Windows.Media;

namespace AtmosKeeper;

public partial class App : Application
{
    private MediaPlayer? _player;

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

        _player = new MediaPlayer { Volume = 0.002 };
        _player.MediaEnded += Player_MediaEnded;
        _player.MediaFailed += Player_MediaFailed;
        _player.Open(new Uri(mediaPath, UriKind.Absolute));
        _player.Play();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _player?.Close();
        base.OnExit(e);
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
