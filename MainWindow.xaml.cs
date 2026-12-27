using System.ComponentModel;
using System.Windows;
using Microsoft.Win32;

namespace AtmosKeeper;

public partial class MainWindow : Window
{
    private string? _selectedFile;

    public MainWindow()
    {
        InitializeComponent();
        Player.Volume = VolumeSlider.Value / 100;
    }

    private void BrowseButton_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Choose an MP4 file",
            Filter = "MP4 files (*.mp4)|*.mp4|All files (*.*)|*.*",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        StopPlayback();
        _selectedFile = dialog.FileName;
        FileNameText.Text = _selectedFile;
        PlayButton.IsEnabled = true;
        StatusText.Text = "Ready to play.";
    }

    private void PlayButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedFile is null)
        {
            return;
        }

        Player.Stop();
        Player.Source = new Uri(_selectedFile);
        Player.Volume = VolumeSlider.Value / 100;
        Player.Play();
        PlayButton.IsEnabled = false;
        StopButton.IsEnabled = true;
        StatusText.Text = "Playing in a loop.";
    }

    private void StopButton_Click(object sender, RoutedEventArgs e)
    {
        StopPlayback();
        StatusText.Text = _selectedFile is null ? "Choose an MP4 file to begin." : "Playback stopped.";
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (Player is not null)
        {
            Player.Volume = e.NewValue / 100;
        }

        if (VolumeValueText is not null)
        {
            VolumeValueText.Text = $"{e.NewValue:0}%";
        }
    }

    private void Player_MediaEnded(object sender, RoutedEventArgs e)
    {
        Player.Position = TimeSpan.Zero;
        Player.Play();
    }

    private void Player_MediaFailed(object sender, ExceptionRoutedEventArgs e)
    {
        StopPlayback();
        StatusText.Text = $"Could not play this file: {e.ErrorException.Message}";
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        StopPlayback();
    }

    private void StopPlayback()
    {
        Player.Stop();
        PlayButton.IsEnabled = _selectedFile is not null;
        StopButton.IsEnabled = false;
    }
}
