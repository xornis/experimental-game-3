using VContainer;
using VContainer.Unity;
using UnityEngine;

public class GameLifetimeScope : LifetimeScope
{
    [Header("For Player")]
    [SerializeField] private PlayerInputHandler playerInputHandler;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private PlayerParry playerParry;
    [SerializeField] private ParryVisuals playerVisuals;

    [Header("For Enemy")]
    [SerializeField] private EnemyVisuals enemyVisuals;
    [SerializeField] private EnemyAttack enemyAttack;

    [Header("For Attack Resolver")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Health playerHealth, enemyHealth;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(playerInputHandler);
        builder.RegisterComponent(playerMovement);
        builder.RegisterComponent(playerParry);
        builder.RegisterComponent(playerVisuals);

        builder.RegisterComponent(enemyVisuals);
        builder.RegisterComponent(enemyAttack);

        builder.Register<AttackResolver>(container => new (playerLayer, playerHealth, enemyHealth), Lifetime.Scoped);
    }
}
