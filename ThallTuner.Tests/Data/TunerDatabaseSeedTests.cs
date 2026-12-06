using ThallTuner.Data;
using ThallTuner.Data.Entities;

namespace ThallTuner.Tests.Data;

public class TunerDatabaseSeedTests : IAsyncLifetime
{
    private readonly string _dbPath = Path.GetTempFileName();
    private TunerDatabase _database = null!;

    public Task InitializeAsync()
    {
        _database = new TunerDatabase(_dbPath);
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        await _database.Connection.CloseAsync();
        File.Delete(_dbPath);
    }

    [Fact]
    public async Task InitializeAsync_SeedsFiveDefaultPresets_WhenDatabaseIsEmpty()
    {
        await _database.InitializeAsync();

        var presets = await _database.Connection.Table<TuningPresetEntity>().ToListAsync();

        Assert.Equal(5, presets.Count);
    }

    [Fact]
    public async Task InitializeAsync_DoesNotDuplicateSeed_WhenCalledTwice()
    {
        await _database.InitializeAsync();
        await _database.InitializeAsync();

        var presets = await _database.Connection.Table<TuningPresetEntity>().ToListAsync();

        Assert.Equal(5, presets.Count);
    }
}
