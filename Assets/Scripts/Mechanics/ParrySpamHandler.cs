using System;
using UnityEngine;

public class ParrySpamHandler
{
    private readonly float baseDifficulty;
    private readonly float spamPenalty;
    private readonly float maxDifficulty;
    private readonly float safeClickInterval;
    private readonly float coolingSpeed;

    private float lastClickTime;

    public float CurrentDifficulty { get; private set; }

    public ParrySpamHandler(float baseDifficulty, float spamPenalty, float maxDifficulty, float safeClickInterval, float coolingSpeed)
    {
        this.baseDifficulty = baseDifficulty;
        this.spamPenalty = spamPenalty;
        this.maxDifficulty = maxDifficulty;
        this.safeClickInterval = safeClickInterval;
        this.coolingSpeed = coolingSpeed;

        CurrentDifficulty = baseDifficulty;
    }

    public void ProcessClickPenalty()
    {
        float timeSinceLastClick = Time.time - lastClickTime;
        lastClickTime = Time.time;

        if (timeSinceLastClick < safeClickInterval)
        {
            CurrentDifficulty = Mathf.Min(maxDifficulty, CurrentDifficulty + spamPenalty);
            Debug.Log($"<color=purple>Spamming detected! Current difficulty: {CurrentDifficulty:F2}</color>");
        }
    }

    public void RecoverDifficulty(float deltaTime)
    {
        if (CurrentDifficulty > baseDifficulty)
        {
            CurrentDifficulty -= coolingSpeed * deltaTime;

            if (CurrentDifficulty < baseDifficulty)
                CurrentDifficulty = baseDifficulty;
        }
    }
}

[Serializable]
public struct ParrySpamSettings
{
    public float baseParryDifficulty;
    public float spamPenalty;
    public float maxDifficulty;
    public float safeClickInterval;
    public float coolingSpeed;
}
