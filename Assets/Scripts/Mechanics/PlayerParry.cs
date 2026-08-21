using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private float baseParryDifficulty = 1.0f;

    [Header("Parry Spamming Settings")]
    [SerializeField] private float spamPenalty = 0.5f;
    [SerializeField] private float maxDifficulty = 3.5f;
    [SerializeField] private float safeClickInterval = 0.4f;
    [SerializeField] private float coolingSpeed = 1.5f;

    private PlayerInputHandler playerInputHandler;
    private EnemyAttack enemyAttack;
    private PlayerVisuals playerVisuals;

    private AttackPattern currentAttack;
    private float currentTargetHitTime;
    private bool isEnemyAttacking;
    private bool hasInteractedWithCurrentAttack;

    private float currentDynamicDifficulty;
    private float lastClickTime;

    [Inject]
    public void Construct(EnemyAttack enemyAttack, PlayerVisuals playerVisuals)
    {
        this.enemyAttack = enemyAttack;
        this.playerVisuals = playerVisuals;
    }

    private void Awake()
    {
        playerInputHandler = GetComponent<PlayerInputHandler>();
        currentDynamicDifficulty = baseParryDifficulty;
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

    private void Update()
    {
        RecoverParryDifficulty();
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
        ProcessParryPenalty();
        ProcessParryActivation();
    }

    private void ProcessParryQuality(ParryQuality quality)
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

    private void RecoverParryDifficulty()
    {
        if (currentDynamicDifficulty > baseParryDifficulty)
        {
            currentDynamicDifficulty -= coolingSpeed * Time.deltaTime;
            
            if (currentDynamicDifficulty < baseParryDifficulty)
                currentDynamicDifficulty = baseParryDifficulty;
        }
    }

    private void ProcessParryPenalty()
    {
        float timeSinceLastClick = Time.time - lastClickTime;
        lastClickTime = Time.time;

        if (timeSinceLastClick < safeClickInterval)
        {
            currentDynamicDifficulty = Mathf.Min(maxDifficulty, currentDynamicDifficulty + spamPenalty);
            Debug.Log($"<color=purple>Spamming detected! Current parry difficulty: {currentDynamicDifficulty:F2}</color>");
        }
    }

    private void ProcessParryActivation()
    {
        if (isEnemyAttacking)
        {
            if (hasInteractedWithCurrentAttack) return;

            ParryQuality quality = ParryTimingEvaluator.Evaluate(currentTargetHitTime, currentAttack.totalParryWindow, currentDynamicDifficulty);

            if (quality != ParryQuality.Miss)
                hasInteractedWithCurrentAttack = true;

            playerVisuals.PlayParryFeedback(quality);
            ProcessParryQuality(quality);
        }
        else
        {
            playerVisuals.PlayParryFeedback(ParryQuality.Miss);
        }
    }
}
