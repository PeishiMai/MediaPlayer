using FFMpegCore;
using FFMpegCore.Pipes;
using NAudio.Wave;
using System.IO;

namespace AudioPlayer;
public class NAudioControl : IPlayerControl
{
    public MemoryStream MicStream { get; set; }
    public WaveOutEvent WavDevice { get; set; }
    public bool CanOpen { get; set; }
    public void OpenMedia(string filePath)
    {
        if (!CanOpen)
            return;

        FFMpegArguments.FromFileInput(filePath)
                .OutputToPipe(new StreamPipeSink(MicStream), options => options.WithAudioCodec("pcm_s16le")
                                                                              .SelectStream(1)
                                                                              .ForceFormat("s16le")
                ).ProcessSynchronously();
        MicStream.Position = 0;

        WavDevice.Init(new RawSourceWaveStream(MicStream, new WaveFormat(48000, 16, 2)));
    }

    public void Pause()
    {
        if (!CanOpen)
            return;
        WavDevice.Pause();
    }

    public void Play()
    {
        if (!CanOpen)
            return;
        WavDevice.Play();
    }

    public void Stop()
    {
        if (!CanOpen)
            return;
        WavDevice.Stop();
    }

    public void SetPosition(long second)
    {
        if (!CanOpen)
            return;
        MicStream.Position = second * 48000 * 2 * 2;
    }

    public void SetVolume(float volume)
    {
        if (!CanOpen)
            return;
        WavDevice.Volume = volume;
    }

    public NAudioControl(MemoryStream micStream, WaveOutEvent wavDevice)
    {
        MicStream = micStream;
        WavDevice = wavDevice;
    }
}