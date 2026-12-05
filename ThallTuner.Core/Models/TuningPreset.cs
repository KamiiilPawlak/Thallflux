namespace ThallTuner.Core.Models;

public class TuningPreset
{
    public int Id { get; set; }

    public required string Name { get; set; }

    public List<Note> Notes { get; set; } = [];

    public bool IsCustom { get; set; }

    public bool IsFavorite { get; set; }
}
