using VContainer;
using VContainer.Unity;
using UnityEngine;

public class GameLifetimeScope : LifetimeScope
{
    [SerializeField] private EnemyVisuals enemyVisuals;
    [SerializeField] private EnemyAttack enemyAttack;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(enemyVisuals);
        builder.RegisterComponent(enemyAttack);
    }
}
