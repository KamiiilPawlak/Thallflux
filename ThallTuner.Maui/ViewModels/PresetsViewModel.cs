using ThallTuner.Core.Abstractions;

namespace ThallTuner.Maui.ViewModels;

public class PresetsViewModel
{
    private readonly IPresetRepository _presetRepository;

    public PresetsViewModel(IPresetRepository presetRepository)
    {
        _presetRepository = presetRepository;
    }
}
