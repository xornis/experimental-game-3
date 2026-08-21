using UnityEngine;

public static class ParryTimingEvaluator
{
    public static ParryQuality Evaluate(float hitTime, float pressTime, float totalWindow, float difficulty)
    {
        float timeDifference = Mathf.Abs(hitTime - pressTime);

        if (timeDifference > totalWindow)
            return ParryQuality.Miss;

        float normalizedError = timeDifference / totalWindow;

        float scaledError = (float)Mathf.Pow(normalizedError, 1f / difficulty);

        int zone = (int)(scaledError * 4);

        return zone switch
        {
            0 => ParryQuality.Perfect,
            1 => ParryQuality.Great,
            2 => ParryQuality.Okay,
            _ => ParryQuality.Bad
        };
    }
}

public enum ParryQuality { Miss, Bad, Okay, Great, Perfect }
