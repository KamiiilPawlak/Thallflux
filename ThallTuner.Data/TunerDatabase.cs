using SQLite;
using ThallTuner.Data.Entities;
using ThallTuner.Data.Repositories;
using ThallTuner.Data.SeedData;

namespace ThallTuner.Data;

public class TunerDatabase(string dbPath)
{
    public SQLiteAsyncConnection Connection { get; } = new SQLiteAsyncConnection(dbPath);

    public async Task InitializeAsync()
    {
        await Connection.CreateTableAsync<TuningPresetEntity>();
        await Connection.CreateTableAsync<UserSettingsEntity>();

        var presetCount = await Connection.Table<TuningPresetEntity>().CountAsync();
        if (presetCount == 0)
        {
            var presetRepository = new SqlitePresetRepository(this);
            foreach (var preset in DefaultPresets.Create())
            {
                await presetRepository.SaveAsync(preset);
            }
        }
    }
}
