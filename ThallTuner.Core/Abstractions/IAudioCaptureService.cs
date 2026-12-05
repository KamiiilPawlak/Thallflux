namespace ThallTuner.Core.Abstractions;

public interface IAudioCaptureService
{
    event EventHandler<float[]> SamplesAvailable;

    Task StartAsync();

    Task StopAsync();
}
