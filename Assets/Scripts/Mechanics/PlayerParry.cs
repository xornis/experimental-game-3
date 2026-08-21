using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private float playerParryDifficulty = 1.0f;

    private PlayerInputHandler playerInputHandler;
    private EnemyAttack enemyAttack;
    private PlayerVisuals playerVisuals;

    private AttackPattern currentAttack;
    private float currentTargetHitTime;
    private bool isEnemyAttacking;
    private bool hasInteractedWithCurrentAttack;

    [Inject]
    public void Construct(EnemyAttack enemyAttack, PlayerVisuals playerVisuals)
    {
        this.enemyAttack = enemyAttack;
        this.playerVisuals = playerVisuals;
    }

    private void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
    }

    private void OnEnable()
    {
        playerInputHandler.Pressed += OnParryPressed;

        if (enemyAttack != null)
        {
            enemyAttack.OnAttackStarted += HandleAttackStarted;
            enemyAttack.OnAttackEnded += HandleAttackEnded;
        }
    }

    private void OnDisable()
    {
        playerInputHandler.Pressed -= OnParryPressed;

        if (enemyAttack != null)
        {
            enemyAttack.OnAttackStarted -= HandleAttackStarted;
            enemyAttack.OnAttackEnded -= HandleAttackEnded;
        }
    }

    private void HandleAttackStarted(AttackPattern attack, float hitTime)
    {
        currentAttack = attack;
        currentTargetHitTime = hitTime;
        isEnemyAttacking = true;
        hasInteractedWithCurrentAttack = false;
    }

    private void HandleAttackEnded()
    {
        isEnemyAttacking = false;

        if (!hasInteractedWithCurrentAttack)
        {
            hasInteractedWithCurrentAttack = true;
            playerVisuals.PlayParryFeedback(ParryQuality.Miss);
        }
    }

    private void OnParryPressed()
    {
        if (isEnemyAttacking)
        {
            if (hasInteractedWithCurrentAttack) return;

            ParryQuality quality = ParryTimingEvaluator.Evaluate(currentTargetHitTime, currentAttack.totalParryWindow, playerParryDifficulty);

            if (quality != ParryQuality.Miss)
                hasInteractedWithCurrentAttack = true;

            playerVisuals.PlayParryFeedback(quality);
            ProcessResult(quality);
        }
        else
        {
            playerVisuals.PlayParryFeedback(ParryQuality.Miss); 
        }
    }

    private void ProcessResult(ParryQuality quality)
    {
        string color = quality switch
        {
            ParryQuality.Perfect => "cyan",
            ParryQuality.Great => "green",
            ParryQuality.Okay => "yellow",
            ParryQuality.Bad => "orange",
            _ => "red"
        };

        Debug.Log($"<color={color}>Parry Quality: {quality}</color>");
    }
}
