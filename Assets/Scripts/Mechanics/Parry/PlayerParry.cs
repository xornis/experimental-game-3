using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private Transform body;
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
        spamHandler.ProcessClickPenalty();

        if (!attackResolver.IsEnemyAttacking)
        {
            parryVisuals.PlayNoParryFeedback();
            return;
        }

        float timing = EvaluateCurrentAttackTiming();

        if (!attackResolver.IsPlayerInAttackRange(body.position))
        {
            HandleSafeParry(timing);
            return;
        }

        HandleParry(timing);
    }

    private void HandleParry(float timing)
    {
        ParryQuality quality = EvaluateQuality(timing);

        attackResolver.RegisterParryAttempt(quality, baseParryDamage);

        parryVisuals.PlayParryFeedback(quality);
    }

    private void HandleSafeParry(float timing)
    {
        SafeParryResult result = EvaluateSafeResult(timing);
        parryVisuals.PlaySafeParryFeedback(result);
    }

    private float EvaluateCurrentAttackTiming()
    {
        return EvaluateTiming(
            attackResolver.CurrentTargetHitTime,
            Time.time,
            attackResolver.CurrentAttack.windUpDuration * parryWindowRatio,
            spamHandler.CurrentDifficulty);
    }

    private ParryQuality EvaluateQuality(float timing)
    {
        if (timing < 0f)
            return ParryQuality.Miss;

        int zoneCount = EnumCount<ParryQuality>() - 1;
        int zone = Mathf.Min((int)(timing * zoneCount), zoneCount - 1);

        return zone switch
        {
            0 => ParryQuality.Perfect,
            1 => ParryQuality.Great,
            2 => ParryQuality.Okay,
            _ => ParryQuality.Bad
        };
    }

    private SafeParryResult EvaluateSafeResult(float timing)
    {
        ParryQuality quality = EvaluateQuality(timing);

        return quality == ParryQuality.Miss
            ? SafeParryResult.Failure
            : SafeParryResult.Success;
    }

    private float EvaluateTiming(float hitTime, float perfectPressTime, float parryWindow, float difficulty)
    {
        float timeDifference = hitTime - perfectPressTime;

        if (timeDifference < 0f || timeDifference > parryWindow)
            return -1f;

        float normalizedError = timeDifference / parryWindow;

        return Mathf.Pow(normalizedError, 1f / difficulty);
    }

    private int EnumCount<T>() where T : System.Enum => System.Enum.GetNames(typeof(T)).Length;
}

public enum ParryQuality { Miss, Bad, Okay, Great, Perfect }
public enum SafeParryResult { Success, Failure }
