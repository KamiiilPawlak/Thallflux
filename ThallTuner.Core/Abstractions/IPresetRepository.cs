using ThallTuner.Core.Models;

namespace ThallTuner.Core.Abstractions;

public interface IPresetRepository
{
    Task<List<TuningPreset>> GetAllAsync();

    Task<TuningPreset?> GetByIdAsync(int id);

    Task SaveAsync(TuningPreset preset);

    Task DeleteAsync(int id);
}
