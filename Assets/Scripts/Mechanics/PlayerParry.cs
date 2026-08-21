using UnityEngine;
using VContainer;

[RequireComponent(typeof(PlayerInputHandler))]
public class PlayerParry : MonoBehaviour
{
    [SerializeField] private ParrySpamSettings spamSettings;

    private PlayerInputHandler playerInputHandler;
    private EnemyAttack enemyAttack;
    private PlayerVisuals playerVisuals;
    private ParryService parryService;

    [Inject]
    public void Construct(EnemyAttack enemyAttack, PlayerVisuals playerVisuals)
    {
        this.enemyAttack = enemyAttack;
        this.playerVisuals = playerVisuals;

        parryService = new ParryService(spamSettings);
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

    private void Update()
    {
        parryService.UpdateTick(Time.deltaTime);
    }

    private void HandleAttackStarted(AttackPattern attack, float hitTime)
    {
        parryService.StartAttack(attack, hitTime);
    }

    private void HandleAttackEnded()
    {
        if (parryService.EndAttack())
            playerVisuals.PlayParryFeedback(ParryQuality.Miss);
    }

    private void OnParryPressed()
    {
        ParryQuality quality = parryService.ExecuteParry();

        playerVisuals.PlayParryFeedback(quality);
        ProcessParryQuality(quality);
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
}
