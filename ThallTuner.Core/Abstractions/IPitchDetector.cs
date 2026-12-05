namespace ThallTuner.Core.Abstractions;

public interface IPitchDetector
{
    double? DetectFrequencyHz(float[] samples, int sampleRate);
}
