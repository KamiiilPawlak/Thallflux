using ThallTuner.Core.Abstractions;
using ThallTuner.Core.Models;
using ThallTuner.Data.Entities;

namespace ThallTuner.Data.Repositories;

public class SqliteSettingsRepository(TunerDatabase database) : ISettingsRepository
{
    private const int SettingsId = 1;

    public async Task<UserSettings> GetAsync()
    {
        var entity = await database.Connection.FindAsync<UserSettingsEntity>(SettingsId);
        return entity is null ? new UserSettings() : ToModel(entity);
    }

    public async Task SaveAsync(UserSettings settings)
    {
        await database.Connection.InsertOrReplaceAsync(ToEntity(settings));
    }

    private static UserSettings ToModel(UserSettingsEntity entity) =>
        new()
        {
            Id = entity.Id,
            ReferenceA4Hz = entity.ReferenceA4Hz,
            Sensitivity = entity.Sensitivity,
            Theme = entity.Theme,
        };

    private static UserSettingsEntity ToEntity(UserSettings settings) =>
        new()
        {
            Id = SettingsId,
            ReferenceA4Hz = settings.ReferenceA4Hz,
            Sensitivity = settings.Sensitivity,
            Theme = settings.Theme,
        };
}
