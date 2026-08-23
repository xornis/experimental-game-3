using VContainer;
using VContainer.Unity;
using UnityEngine;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private EnemyVisuals enemyVisuals;
    [SerializeField] private EnemyAttack enemyAttack;
    [SerializeField] private PlayerParry playerParry;
    [SerializeField] private ParryVisuals playerVisuals;
    [SerializeField] private AttackResolver attackResolver;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(enemyVisuals);
        builder.RegisterComponent(enemyAttack);
        builder.RegisterComponent(playerParry);
        builder.RegisterComponent(playerVisuals);
        builder.RegisterComponent(attackResolver);
    }
}
