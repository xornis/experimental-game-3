using VContainer;
using VContainer.Unity;
using UnityEngine;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private EnemyVisuals enemyVisuals;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private PlayerParry playerParry;
    [SerializeField] private ParryVisuals playerVisuals;

    [Header("For Attack Resolver")]
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private Health playerHealth, enemyHealth;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(enemyVisuals);
        builder.RegisterComponent(enemyAttack);
        builder.RegisterComponent(playerParry);
        builder.RegisterComponent(playerVisuals);

        builder.Register<AttackResolver>(container => new (playerLayer, playerHealth, enemyHealth), Lifetime.Scoped);
    }
}
