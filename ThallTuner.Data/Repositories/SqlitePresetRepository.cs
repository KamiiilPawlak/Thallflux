using System.Text.Json;
using SQLite;
using ThallTuner.Core.Abstractions;
using ThallTuner.Core.Models;
using ThallTuner.Data.Entities;

namespace ThallTuner.Data.Repositories;

public class SqlitePresetRepository(TunerDatabase database) : IPresetRepository
{
    public async Task<List<TuningPreset>> GetAllAsync()
    {
        var entities = await database.Connection.Table<TuningPresetEntity>().ToListAsync();
        return entities.Select(ToModel).ToList();
    }

    public async Task<TuningPreset?> GetByIdAsync(int id)
    {
        var entity = await database
            .Connection.Table<TuningPresetEntity>()
            .Where(e => e.Id == id)
            .FirstOrDefaultAsync();
        return entity is null ? null : ToModel(entity);
    }

    public async Task SaveAsync(TuningPreset preset)
    {
        var entity = ToEntity(preset);
        if (entity.Id == 0)
        {
            await database.Connection.InsertAsync(entity);
            preset.Id = entity.Id;
        }
        else
        {
            await database.Connection.UpdateAsync(entity);
        }
    }

    public async Task DeleteAsync(int id)
    {
        await database.Connection.DeleteAsync<TuningPresetEntity>(id);
    }

    private static TuningPreset ToModel(TuningPresetEntity entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Notes = JsonSerializer.Deserialize<List<Note>>(entity.NotesJson) ?? [],
            IsCustom = entity.IsCustom,
            IsFavorite = entity.IsFavorite,
        };

    private static TuningPresetEntity ToEntity(TuningPreset preset) =>
        new()
        {
            Id = preset.Id,
            Name = preset.Name,
            NotesJson = JsonSerializer.Serialize(preset.Notes),
            IsCustom = preset.IsCustom,
            IsFavorite = preset.IsFavorite,
        };
}
