using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Patterns")]
    [SerializeField] private List<AttackPattern> attackPatterns;
    [SerializeField] private float timeBetweenAttacks = 2.0f;

    private EnemyVisuals enemyVisuals;
    private AttackResolver attackResolver;

    [Inject] 
    private void Construct(EnemyVisuals enemyVisuals, AttackResolver attackResolver)
    {
        this.enemyVisuals = enemyVisuals;
        this.attackResolver = attackResolver;
    }

    private void Start()
    {
        if (attackPatterns == null || attackPatterns.Count == 0) return;
        StartCoroutine(AttackLoopRoutine());
    }

    private IEnumerator AttackLoopRoutine()
    {
        yield return new WaitForSeconds(1f);

        while (true)
        {
            int randomIndex = UnityEngine.Random.Range(0, attackPatterns.Count);
            AttackPattern selectedAttack = attackPatterns[randomIndex];

            yield return StartCoroutine(ExecuteAttack(selectedAttack));

            yield return new WaitForSeconds(timeBetweenAttacks);
        }
    }

    private IEnumerator ExecuteAttack(AttackPattern attack)
    {
        float targetHitTime = Time.time + attack.windUpDuration;

        attackResolver.StartAttack(attack, targetHitTime);
        enemyVisuals.PlayWindUpAnimation(attack.windUpDuration);

        yield return new WaitForSeconds(attack.windUpDuration);

        attackResolver.CheckPlayerHit(attack, transform.position);

        enemyVisuals.ResetVisuals();
        attackResolver.EndAttack();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackPatterns.Count > 0 ? attackPatterns[0].hitRadius : 0f);
    }
}

[Serializable]
public struct AttackPattern
{
    public string name;
    public float windUpDuration;
    public float parryWindow;
    public float hitRadius;
}
