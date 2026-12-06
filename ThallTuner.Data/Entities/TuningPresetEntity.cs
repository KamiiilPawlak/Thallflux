using SQLite;

namespace ThallTuner.Data.Entities;

public class TuningPresetEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string NotesJson { get; set; } = string.Empty;

    public bool IsCustom { get; set; }

    public bool IsFavorite { get; set; }
}
