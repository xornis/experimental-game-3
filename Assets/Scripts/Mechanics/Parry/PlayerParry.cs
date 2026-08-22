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
        if (!IsEnemyAttacking)
        {
            parryVisuals.PlayNoParryFeedback();
            return;
        }

        spamHandler.ProcessClickPenalty();

        if (HasInteractedWithCurrentAttack) { parryVisuals.PlayParryFeedback(ParryQuality.Miss); return; }

        ParryQuality quality = Evaluate(CurrentTargetHitTime, Time.time, CurrentAttack.parryWindow, spamHandler.CurrentDifficulty);

        if (quality != ParryQuality.Miss)
            HasInteractedWithCurrentAttack = true;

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
