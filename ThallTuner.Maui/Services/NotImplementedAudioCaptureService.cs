using ThallTuner.Core.Abstractions;

namespace ThallTuner.Maui.Services;

/// <summary>
/// Placeholder until Faza 4 adds a real platform-specific capture service (Android AudioRecord).
/// </summary>
public class NotImplementedAudioCaptureService : IAudioCaptureService
{
    public event EventHandler<float[]>? SamplesAvailable;

    public Task StartAsync() => throw new NotImplementedException("Real microphone capture arrives in Faza 4.");

    public Task StopAsync() => throw new NotImplementedException("Real microphone capture arrives in Faza 4.");
}
