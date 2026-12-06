using SQLite;

namespace ThallTuner.Data.Entities;

public class UserSettingsEntity
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public double ReferenceA4Hz { get; set; } = 440;

    public double Sensitivity { get; set; }

    public string Theme { get; set; } = "System";
}
