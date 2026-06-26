using System;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using LibVLCSharp.Shared;
// The project namespace ("MediaPlayer") collides with LibVLCSharp's MediaPlayer
// type, so alias the player type to disambiguate.
using VlcMediaPlayer = LibVLCSharp.Shared.MediaPlayer;

namespace MediaPlayer;

public partial class MainWindow : Window
{
    private readonly LibVLC _libVlc;
    private readonly VlcMediaPlayer _mediaPlayer;
    private readonly DispatcherTimer _timer;

    private Media? _currentMedia;

    // Guards against the position slider's ValueChanged firing while the timer
    // is writing the current playback position back into it (feedback loop).
    private bool _updatingPositionFromTimer;

    public MainWindow()
    {
        // Create the player before InitializeComponent so the volume slider's
        // initial ValueChanged (raised during XAML load) has a player to talk to.
        _libVlc = new LibVLC();
        _mediaPlayer = new VlcMediaPlayer(_libVlc) { Volume = 100 };

        InitializeComponent();

        VideoView.MediaPlayer = _mediaPlayer;

        _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _timer.Tick += (_, _) => UpdatePosition();
        _timer.Start();

        Closing += OnClosing;
    }

    private async void OnOpen(object? sender, RoutedEventArgs e)
    {
        var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Open media file",
            AllowMultiple = false,
            FileTypeFilter =
            [
                new FilePickerFileType("Media files")
                {
                    Patterns =
                    [
                        "*.mp4", "*.mkv", "*.avi", "*.mov", "*.webm", "*.flv", "*.wmv",
                        "*.mp3", "*.flac", "*.wav", "*.aac", "*.ogg", "*.m4a"
                    ]
                },
                FilePickerFileTypes.All
            ]
        });

        if (files.Count == 0)
        {
            return;
        }

        var media = new Media(_libVlc, files[0].Path);

        _currentMedia?.Dispose();
        _currentMedia = media;

        _mediaPlayer.Play(media);
    }

    private void OnPlay(object? sender, RoutedEventArgs e)
    {
        if (_mediaPlayer.Media is not null)
        {
            _mediaPlayer.Play();
        }
    }

    private void OnPause(object? sender, RoutedEventArgs e) => _mediaPlayer.SetPause(true);

    private void OnStop(object? sender, RoutedEventArgs e) => _mediaPlayer.Stop();

    private void OnPositionChanged(object? sender, RangeBaseValueChangedEventArgs e)
    {
        if (_updatingPositionFromTimer || _mediaPlayer.Media is null)
        {
            return;
        }

        _mediaPlayer.Time = (long)(e.NewValue * 1000);
    }

    private void OnVolumeChanged(object? sender, RangeBaseValueChangedEventArgs e)
        => _mediaPlayer.Volume = (int)(e.NewValue * 100);

    private void UpdatePosition()
    {
        var length = _mediaPlayer.Length; // milliseconds, -1 when unknown
        var time = _mediaPlayer.Time;      // milliseconds

        if (length > 0)
        {
            _updatingPositionFromTimer = true;
            PositionSlider.Maximum = length / 1000.0;
            PositionSlider.Value = Math.Clamp(time / 1000.0, 0, PositionSlider.Maximum);
            _updatingPositionFromTimer = false;
        }

        TimeText.Text = $"{Format(time)} / {Format(length)}";
    }

    private static string Format(long milliseconds)
    {
        if (milliseconds < 0)
        {
            milliseconds = 0;
        }

        var span = TimeSpan.FromMilliseconds(milliseconds);
        return span.ToString(span.TotalHours >= 1 ? @"h\:mm\:ss" : @"m\:ss");
    }

    private void OnClosing(object? sender, WindowClosingEventArgs e)
    {
        _timer.Stop();
        _mediaPlayer.Dispose();
        _currentMedia?.Dispose();
        _libVlc.Dispose();
    }
}
