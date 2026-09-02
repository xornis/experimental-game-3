using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private ParrySpamSettings spamSettings;

    [Header("Parry Settings")]
    [SerializeField, Min(0)] private int baseParryDamage = 10;
    [SerializeField] private float parryWindowRatio = 0.1f;

    private PlayerInputHandler playerInputHandler;

    private AttackResolver attackResolver;
    private ParryVisuals parryVisuals;

    private ParrySpamHandler spamHandler;

    [Inject]
    private void Construct(AttackResolver attackResolver, ParryVisuals parryVisuals)
    {
        this.attackResolver = attackResolver;
        this.parryVisuals = parryVisuals;

        spamHandler = new ParrySpamHandler(
            spamSettings.baseParryDifficulty,
            spamSettings.spamPenalty,
            spamSettings.maxDifficulty,
            spamSettings.safeClickInterval,
            spamSettings.coolingSpeed
        );
    }

    private void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        playerInputHandler.Pressed += HandleParryPressed;
    }

    private void OnDisable()
    {
        playerInputHandler.Pressed -= HandleParryPressed;
    }

    private void Update()
    {
        spamHandler.RecoverDifficulty(Time.deltaTime);
    }

    private void HandleParryPressed()
    {
        if (!attackResolver.IsEnemyAttacking)
        {
            parryVisuals.PlayNoParryFeedback();
            return;
        }

        spamHandler.ProcessClickPenalty();

        if (attackResolver.PlayerHasInteractedWithCurrentAttack) 
            return;

        ParryQuality quality = Evaluate(attackResolver.CurrentTargetHitTime, Time.time, attackResolver.CurrentAttack.windUpDuration * parryWindowRatio, spamHandler.CurrentDifficulty);

        attackResolver.RegisterParryAttempt(quality, baseParryDamage);

        parryVisuals.PlayParryFeedback(quality);

        Debug.Log($"Parry Quality: {quality}");
    }

    private ParryQuality Evaluate(float hitTime, float perfectPressTime, float parryWindow, float difficulty)
    {
        float timeDifference = hitTime - perfectPressTime;

        if (timeDifference < 0f)
            return ParryQuality.Miss;

        if (timeDifference > parryWindow)
            return ParryQuality.Miss;

        float normalizedError = timeDifference / parryWindow;

        float scaledError = Mathf.Pow(normalizedError, 1f / difficulty);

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
