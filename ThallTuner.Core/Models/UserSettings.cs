namespace ThallTuner.Core.Models;

public class UserSettings
{
    public int Id { get; set; }

    public double ReferenceA4Hz { get; set; } = 440;

    public double Sensitivity { get; set; }

    public string Theme { get; set; } = "System";
}
