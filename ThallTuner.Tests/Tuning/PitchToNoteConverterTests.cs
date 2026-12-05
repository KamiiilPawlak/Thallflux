using ThallTuner.Core.Tuning;

namespace ThallTuner.Tests.Tuning;

public class PitchToNoteConverterTests
{
    [Theory]
    [InlineData(82.41, "E", 2)]  // E2
    [InlineData(110.00, "A", 2)] // A2
    [InlineData(146.83, "D", 3)] // D3
    [InlineData(196.00, "G", 3)] // G3
    [InlineData(246.94, "B", 3)] // B3
    [InlineData(329.63, "E", 4)] // E4
    [InlineData(440.00, "A", 4)] // A4, punkt odniesienia
    public void ToNote_RecognizesExactGuitarStringFrequency(
        double frequencyHz,
        string expectedNoteName,
        int expectedOctave)
    {
        var (noteName, octave, centsOffset) = PitchToNoteConverter.ToNote(frequencyHz);

        Assert.Equal(expectedNoteName, noteName);
        Assert.Equal(expectedOctave, octave);
        Assert.True(Math.Abs(centsOffset) < 0.1, $"Expected ~0 cents, got {centsOffset}.");
    }

    [Fact]
    public void ToNote_DetectsSharpOffsetWhenFrequencyIsAboveTheNote()
    {
        // E2 (82.41 Hz) nastrojone odrobinę za wysoko.
        var (noteName, _, centsOffset) = PitchToNoteConverter.ToNote(83.00);

        Assert.Equal("E", noteName);
        Assert.True(centsOffset > 0, "Wyższa częstotliwość od idealnej nuty powinna dać dodatnie centy.");
    }

    [Fact]
    public void ToNote_DetectsFlatOffsetWhenFrequencyIsBelowTheNote()
    {
        // E2 (82.41 Hz) nastrojone odrobinę za niska.
        var (noteName, _, centsOffset) = PitchToNoteConverter.ToNote(82.00);

        Assert.Equal("E", noteName);
        Assert.True(centsOffset < 0, "Niższa częstotliwość od idealnej nuty powinna dać ujemne centy.");
    }

    [Fact]
    public void ToNote_RespectsCustomReferenceA4Hz()
    {
        var (noteName, octave, centsOffset) = PitchToNoteConverter.ToNote(442.00, referenceA4Hz: 442.00);

        Assert.Equal("A", noteName);
        Assert.Equal(4, octave);
        Assert.True(Math.Abs(centsOffset) < 0.01, $"Expected ~0 cents, got {centsOffset}.");
    }

    [Fact]
    public void ToNote_ThrowsForNonPositiveFrequency()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => PitchToNoteConverter.ToNote(0));
    }
}
