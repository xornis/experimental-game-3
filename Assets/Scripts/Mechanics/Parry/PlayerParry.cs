using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private ParrySpamSettings spamSettings;

    private PlayerInputHandler playerInputHandler;

    private EnemyAttack enemyAttack;
    private ParryVisuals parryVisuals;

    private ParrySpamHandler spamHandler;

    public AttackPattern CurrentAttack { get; private set; }
    public float CurrentTargetHitTime { get; private set; }
    public bool IsEnemyAttacking { get; private set; }
    public bool HasInteractedWithCurrentAttack { get; private set; }

    [Inject]
    public void Construct(EnemyAttack enemyAttack, ParryVisuals parryVisuals)
    {
        this.enemyAttack = enemyAttack;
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

        if (enemyAttack != null)
        {
            enemyAttack.OnAttackStarted += HandleAttackStarted;
            enemyAttack.OnAttackEnded += HandleAttackEnded;
        }
    }

    private void OnDisable()
    {
        playerInputHandler.Pressed -= HandleParryPressed;

        if (enemyAttack != null)
        {
            enemyAttack.OnAttackStarted -= HandleAttackStarted;
            enemyAttack.OnAttackEnded -= HandleAttackEnded;
        }
    }

    private void Update()
    {
        spamHandler.RecoverDifficulty(Time.deltaTime);
    }

    private void HandleAttackStarted(AttackPattern attack, float hitTime)
    {
        CurrentAttack = attack;
        CurrentTargetHitTime = hitTime;
        IsEnemyAttacking = true;
        HasInteractedWithCurrentAttack = false;
    }

    private void HandleAttackEnded()
    {
        bool wasMissedPassive = !HasInteractedWithCurrentAttack;

        IsEnemyAttacking = false;

        if (wasMissedPassive)
        {
            HasInteractedWithCurrentAttack = true;
            parryVisuals.PlayParryFeedback(ParryQuality.Miss);
        }
    }

    private void HandleParryPressed()
    {
        spamHandler.ProcessClickPenalty();

        if (!IsEnemyAttacking) { parryVisuals.PlayParryFeedback(ParryQuality.Miss); return; }
        if (HasInteractedWithCurrentAttack) { parryVisuals.PlayParryFeedback(ParryQuality.Miss); return; }

        ParryQuality quality = Evaluate(CurrentTargetHitTime, Time.time, CurrentAttack.totalParryWindow, spamHandler.CurrentDifficulty);

        if (quality != ParryQuality.Miss)
            HasInteractedWithCurrentAttack = true;

        parryVisuals.PlayParryFeedback(quality);
    }

    private ParryQuality Evaluate(float hitTime, float pressTime, float totalWindow, float difficulty)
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
