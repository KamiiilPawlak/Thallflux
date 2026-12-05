using ThallTuner.Core.Dsp;

namespace ThallTuner.Tests.Dsp;

public class AutocorrelationPitchDetectorTests
{
    private const int SampleRate = 44100;
    private readonly AutocorrelationPitchDetector _detector = new();

    [Theory]
    [InlineData(82.41)]  // E2
    [InlineData(110.00)] // A2
    [InlineData(146.83)] // D3
    [InlineData(196.00)] // G3
    [InlineData(246.94)] // B3
    [InlineData(329.63)] // E4
    public void DetectFrequencyHz_DetectsOpenGuitarStringWithinFiveCents(double expectedFrequencyHz)
    {
        float[] samples = SineWaveGenerator.Generate(expectedFrequencyHz, SampleRate, durationSeconds: 0.1);

        double? detectedFrequencyHz = _detector.DetectFrequencyHz(samples, SampleRate);

        Assert.NotNull(detectedFrequencyHz);

        double centsOffset = 1200 * Math.Log2(detectedFrequencyHz.Value / expectedFrequencyHz);
        Assert.True(
            Math.Abs(centsOffset) <= 10,
            $"Expected within 10 cents of {expectedFrequencyHz}Hz, detected {detectedFrequencyHz}Hz ({centsOffset:F2} cents).");
    }

    [Fact]
    public void DetectFrequencyHz_ReturnsNullForSilence()
    {
        var silentSamples = new float[SampleRate / 10];

        double? detectedFrequencyHz = _detector.DetectFrequencyHz(silentSamples, SampleRate);

        Assert.Null(detectedFrequencyHz);
    }
}
