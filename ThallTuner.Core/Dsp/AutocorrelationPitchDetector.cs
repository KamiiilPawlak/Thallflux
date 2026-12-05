using ThallTuner.Core.Abstractions;

namespace ThallTuner.Core.Dsp;

public class AutocorrelationPitchDetector : IPitchDetector
{
    private const double MinFrequencyHz = 70.0;
    private const double MaxFrequencyHz = 1000.0;
    private const double SilenceRmsThreshold = 0.01;

    public double? DetectFrequencyHz(float[] samples, int sampleRate)
    {
        if (samples.Length == 0 || sampleRate <= 0)
        {
            return null;
        }

        if (RootMeanSquare(samples) < SilenceRmsThreshold)
        {
            return null;
        }

        int minLag = (int)(sampleRate / MaxFrequencyHz);
        int maxLag = Math.Min((int)(sampleRate / MinFrequencyHz), samples.Length - 1);

        if (minLag < 1 || minLag >= maxLag)
        {
            return null;
        }

        int bestLag = -1;
        double bestCorrelation = 0;

        for (int lag = minLag; lag <= maxLag; lag++)
        {
            double correlation = 0;

            for (int i = 0; i < samples.Length - lag; i++)
            {
                correlation += samples[i] * samples[i + lag];
            }

            if (correlation > bestCorrelation)
            {
                bestCorrelation = correlation;
                bestLag = lag;
            }
        }

        if (bestLag <= 0)
        {
            return null;
        }

        return (double)sampleRate / bestLag;
    }

    private static double RootMeanSquare(float[] samples)
    {
        double sumOfSquares = 0;

        foreach (float sample in samples)
        {
            sumOfSquares += sample * sample;
        }

        return Math.Sqrt(sumOfSquares / samples.Length);
    }
}
