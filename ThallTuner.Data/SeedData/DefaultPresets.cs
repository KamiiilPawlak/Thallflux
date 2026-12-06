using ThallTuner.Core.Models;

namespace ThallTuner.Data.SeedData;

public static class DefaultPresets
{
    public static List<TuningPreset> Create() =>
        [
            new()
            {
                Name = "Standard E-A-D-G-B-E",
                Notes =
                [
                    new Note("E2", 82.41),
                    new Note("A2", 110.00),
                    new Note("D3", 146.83),
                    new Note("G3", 196.00),
                    new Note("B3", 246.94),
                    new Note("E4", 329.63),
                ],
            },
            new()
            {
                Name = "Drop D",
                Notes =
                [
                    new Note("D2", 73.42),
                    new Note("A2", 110.00),
                    new Note("D3", 146.83),
                    new Note("G3", 196.00),
                    new Note("B3", 246.94),
                    new Note("E4", 329.63),
                ],
            },
            new()
            {
                Name = "Drop C",
                Notes =
                [
                    new Note("C2", 65.41),
                    new Note("G2", 97.99),
                    new Note("C3", 130.81),
                    new Note("F3", 174.61),
                    new Note("A3", 220.00),
                    new Note("D4", 293.66),
                ],
            },
            new()
            {
                Name = "Open G",
                Notes =
                [
                    new Note("D2", 73.42),
                    new Note("G2", 97.99),
                    new Note("D3", 146.83),
                    new Note("G3", 196.00),
                    new Note("B3", 246.94),
                    new Note("D4", 293.66),
                ],
            },
            new()
            {
                Name = "DADGAD",
                Notes =
                [
                    new Note("D2", 73.42),
                    new Note("A2", 110.00),
                    new Note("D3", 146.83),
                    new Note("G3", 196.00),
                    new Note("A3", 220.00),
                    new Note("D4", 293.66),
                ],
            },
        ];
}
