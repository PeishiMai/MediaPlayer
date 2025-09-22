using FFMpegCore;
using Microsoft.Win32;
using NAudio.Wave;
using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace AudioPlayer;
public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public MediaElement MediaElement;
    public Uri MediaSource { get; set; }
    public IPlayerControl MultipleAudioControl { get; set; }
    public bool HasMultipleSounds { get; set; }
    //public double[] Speeds => new[] { 0.5, 0.75, 1, 1.5, 1.75, 2 };
    public bool IsVideo { get; set; }
    public string Countdown => MediaElement?.Position.ToString("c");
    public double Duration => MediaElement != null && MediaElement.NaturalDuration.HasTimeSpan ?
        MediaElement.NaturalDuration.TimeSpan.TotalSeconds : 0;
    private double _musicVolume = 1;
    public double MusicVolume
    {
        get => _musicVolume;
        set
        {
            _musicVolume = value;
            MediaElement.Volume = _musicVolume;
            OnPropertyChanged(nameof(MusicVolume));
        }
    }
    private double _micVolume = 1;
    public double MicVolume
    {
        get => _micVolume;
        set
        {
            _micVolume = value;
            MultipleAudioControl.SetVolume((float)value);
            OnPropertyChanged(nameof(MicVolume));
        }
    }
    public double Position
    {
        get => MediaElement?.Position.TotalSeconds ?? 0;
        set
        {
            if (MediaElement == null)
                return;
            MediaElement.Position = TimeSpan.FromSeconds(value);
            MultipleAudioControl.SetPosition((long)value);
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(Countdown));
        }
    }

    private DispatcherTimer positionTimer = new()
    {
        Interval = TimeSpan.FromSeconds(1)
    };
    public Visibility PositionVisibility => MediaElement != null ? Visibility.Visible : Visibility.Collapsed;

    private ICommand? _playCommand;
    public ICommand PlayCommand => _playCommand ??= new Command(obj =>
    {
        if(MediaElement == null)
            return;
        MediaElement.Play();
        MultipleAudioControl.Play();
        StartPositionTimer();
    });
    private ICommand? _pauseCommand;
    public ICommand PauseCommand => _pauseCommand ??= new Command(obj =>
    {
        MediaElement?.Pause();
        MultipleAudioControl.Pause();
    });
    private ICommand? _stopCommand;
    public ICommand StopCommand => _stopCommand ??= new Command(obj =>
    {
        if (MediaElement == null)
            return;
        MediaElement.Stop();
        MediaSource = null;
        MultipleAudioControl.Stop();
        StopPositionTimer();
    });

    private ICommand? _openVideoCommand;
    public ICommand OpenVideoCommand => _openVideoCommand ??= new Command(_ => OpenVideo());


    public async void OpenVideo()
    {
        var openFileDialog = new OpenFileDialog();
        if (!openFileDialog.ShowDialog().GetValueOrDefault(false))
            return;
        var filePath = openFileDialog.FileName;

        var mediaInfo = FFProbe.Analyse(filePath);
        IsVideo = mediaInfo.VideoStreams.Count() > 0;
        HasMultipleSounds = mediaInfo.AudioStreams.Count() >= 2;
        MultipleAudioControl.CanOpen = IsVideo && HasMultipleSounds;
        MultipleAudioControl.OpenMedia(filePath);
        MultipleAudioControl.SetVolume((float)MicVolume);

        MediaSource = new Uri(filePath, UriKind.Absolute);
        MediaElement.MediaOpened += MediaElement_MediaOpened;
        MediaElement.MediaEnded += MediaElement_MediaEnded;
        OnPropertyChanged(nameof(MediaSource));
        OnPropertyChanged(nameof(PositionVisibility));
        OnPropertyChanged(nameof(IsVideo));
        OnPropertyChanged(nameof(HasMultipleSounds));
    }

    private void MediaElement_MediaEnded(object sender, RoutedEventArgs e)
    {
        MediaElement?.Stop();
        MultipleAudioControl.Stop();
        StopPositionTimer();
    }

    private void MediaElement_MediaOpened(object sender, RoutedEventArgs e)
    {
        OnPropertyChanged(nameof(Duration));
    }

    private void StartPositionTimer()
    {
        if (!positionTimer.IsEnabled)
            positionTimer.Start();
    }
    private void StopPositionTimer()
    {
        if (positionTimer.IsEnabled)
        {
            positionTimer.Stop();
            Position = 0;
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(Countdown));
        }
    }

    private void OnPropertyChanged(string info) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(info));
    public MainViewModel()
    {
        MultipleAudioControl = new NAudioControl(new MemoryStream(), new WaveOutEvent());
        positionTimer.Tick += (sender, e) =>
        {
            OnPropertyChanged(nameof(Position));
            OnPropertyChanged(nameof(Countdown));
        };
    }
}
