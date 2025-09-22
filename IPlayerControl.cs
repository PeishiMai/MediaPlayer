using System;

namespace AudioPlayer;

public interface IPlayerControl
{
    public bool CanOpen { get; set; }
    public void OpenMedia(string filePath);
    public void Play();
    public void Pause();
    public void Stop();
    public void SetPosition(long second);
    public void SetVolume(float volume);
}
