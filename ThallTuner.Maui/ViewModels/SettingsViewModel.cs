using ThallTuner.Core.Abstractions;

namespace ThallTuner.Maui.ViewModels;

public class SettingsViewModel
{
    private readonly ISettingsRepository _settingsRepository;

    public SettingsViewModel(ISettingsRepository settingsRepository)
    {
        _settingsRepository = settingsRepository;
    }
}
