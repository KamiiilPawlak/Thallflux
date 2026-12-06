using ThallTuner.Core.Models;

namespace ThallTuner.Core.Abstractions;

public interface ISettingsRepository
{
    Task<UserSettings> GetAsync();

    Task SaveAsync(UserSettings settings);
}
