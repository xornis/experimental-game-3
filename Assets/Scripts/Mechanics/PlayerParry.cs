using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private float playerParryDifficulty = 1.0f;

    private PlayerInputHandler playerInputHandler;
    private EnemyAttack enemyAttack;
    private PlayerVisuals playerVisuals;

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

    private void OnEnable() => playerInputHandler.Pressed += OnParryPressed;

    private void OnDisable() => playerInputHandler.Pressed -= OnParryPressed;

    private void OnParryPressed()
    {
        if (enemyAttack == null) return;
        if (enemyAttack.HasBeenParried) return;

        bool isEnemyAttacking = enemyAttack.IsAttackActive || (enemyAttack.TargetHitTime > Time.time && enemyAttack.CurrentActiveAttack.windUpDuration > 0);

        if (isEnemyAttacking)
        {
            ParryQuality quality = ParryTimingEvaluator.Evaluate(enemyAttack.TargetHitTime, enemyAttack.CurrentActiveAttack.totalParryWindow, playerParryDifficulty);

            if (quality != ParryQuality.Miss)
                enemyAttack.HasBeenParried = true;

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
