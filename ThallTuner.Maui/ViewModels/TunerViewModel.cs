using ThallTuner.Core.Abstractions;

namespace ThallTuner.Maui.ViewModels;

public class TunerViewModel
{
    private readonly IPitchDetector _pitchDetector;
    private readonly IAudioCaptureService _audioCaptureService;

    public TunerViewModel(IPitchDetector pitchDetector, IAudioCaptureService audioCaptureService)
    {
        _pitchDetector = pitchDetector;
        _audioCaptureService = audioCaptureService;
    }
}
