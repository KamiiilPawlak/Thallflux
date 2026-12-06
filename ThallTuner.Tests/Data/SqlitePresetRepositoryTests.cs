using ThallTuner.Core.Models;
using ThallTuner.Data;
using ThallTuner.Data.Entities;
using ThallTuner.Data.Repositories;

namespace ThallTuner.Tests.Data;

public class SqlitePresetRepositoryTests : IAsyncLifetime
{
    private readonly string _dbPath = Path.GetTempFileName();
    private TunerDatabase _database = null!;
    private SqlitePresetRepository _repository = null!;

    public async Task InitializeAsync()
    {
        _database = new TunerDatabase(_dbPath);
        await _database.Connection.CreateTableAsync<TuningPresetEntity>();
        _repository = new SqlitePresetRepository(_database);
    }

    public async Task DisposeAsync()
    {
        await _database.Connection.CloseAsync();
        File.Delete(_dbPath);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsEmptyList_WhenNoPresetsSaved()
    {
        var presets = await _repository.GetAllAsync();

        Assert.Empty(presets);
    }

    [Fact]
    public async Task SaveAsync_InsertsNewPreset_WhenIdIsZero()
    {
        var preset = CreateSamplePreset();

        await _repository.SaveAsync(preset);

        Assert.NotEqual(0, preset.Id);
        var presets = await _repository.GetAllAsync();
        Assert.Single(presets);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsMatchingPreset_WhenPresetExists()
    {
        var preset = CreateSamplePreset();
        await _repository.SaveAsync(preset);

        var found = await _repository.GetByIdAsync(preset.Id);

        Assert.NotNull(found);
        Assert.Equal(preset.Name, found!.Name);
        Assert.Equal(preset.Notes, found.Notes);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenPresetDoesNotExist()
    {
        var found = await _repository.GetByIdAsync(999);

        Assert.Null(found);
    }

    [Fact]
    public async Task SaveAsync_UpdatesExistingPreset_WhenIdIsNonZero()
    {
        var preset = CreateSamplePreset();
        await _repository.SaveAsync(preset);

        preset.Name = "Updated name";
        await _repository.SaveAsync(preset);

        var found = await _repository.GetByIdAsync(preset.Id);
        Assert.Equal("Updated name", found!.Name);
        var all = await _repository.GetAllAsync();
        Assert.Single(all);
    }

    [Fact]
    public async Task DeleteAsync_RemovesPreset()
    {
        var preset = CreateSamplePreset();
        await _repository.SaveAsync(preset);

        await _repository.DeleteAsync(preset.Id);

        var presets = await _repository.GetAllAsync();
        Assert.Empty(presets);
    }

    private static TuningPreset CreateSamplePreset() =>
        new()
        {
            Name = "Standard E-A-D-G-B-E",
            Notes = [new Note("E2", 82.41), new Note("A2", 110.00)],
            IsCustom = true,
            IsFavorite = false,
        };
}
