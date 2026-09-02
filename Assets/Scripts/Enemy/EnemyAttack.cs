using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VContainer;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private Transform body;

    [SerializeField] private float timeBetweenAttacks = 2.0f;

    [SerializeField] private List<AttackPattern> attackPatterns;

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

        attackResolver.StartAttack(attack, targetHitTime, body.transform.position);
        enemyVisuals.PlayWindUpAnimation(attack);

        yield return new WaitForSeconds(attack.windUpDuration);

        attackResolver.CheckPlayerHit();

        enemyVisuals.ResetVisuals();
        attackResolver.EndAttack();
    }
}

[Serializable]
public struct AttackPattern
{
    public string name;
    public float windUpDuration;
    public float hitRadius;
}
