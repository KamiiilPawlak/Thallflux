namespace ThallTuner.Core.Tuning;

public static class PitchToNoteConverter
{
    private static readonly string[] NoteNames =
        ["C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A", "A#", "B"];

    public static (string NoteName, int Octave, double CentsOffset) ToNote(
        double frequencyHz,
        double referenceA4Hz = 440.0)
    {
        if (frequencyHz <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(frequencyHz), "Częstotliwość musi być większa od zera.");
        }

        double midiNumber = (12 * Math.Log2(frequencyHz / referenceA4Hz)) + 69;
        int nearestMidiNumber = (int)Math.Round(midiNumber);

        double nearestNoteFrequencyHz = referenceA4Hz * Math.Pow(2, (nearestMidiNumber - 69) / 12.0);
        double centsOffset = 1200 * Math.Log2(frequencyHz / nearestNoteFrequencyHz);

        string noteName = NoteNames[((nearestMidiNumber % 12) + 12) % 12];
        int octave = (nearestMidiNumber / 12) - 1;

        return (noteName, octave, centsOffset);
    }
}
