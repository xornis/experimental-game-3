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

    public event Action<AttackPattern, float> OnAttackStarted;
    public event Action OnAttackEnded;

    [Inject] 
    public void Construct(EnemyVisuals enemyVisuals)
    {
        this.enemyVisuals = enemyVisuals;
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

        OnAttackStarted?.Invoke(attack, targetHitTime);
        enemyVisuals.PlayWindUpAnimation(attack.windUpDuration);

        yield return new WaitForSeconds(attack.windUpDuration);

        Debug.Log($"<color=red>Attack: {attack.name}!</color> Window: {attack.totalParryWindow} sec.");

        yield return new WaitForSeconds(attack.totalParryWindow);

        enemyVisuals.ResetVisuals();
        OnAttackEnded?.Invoke();
    }
}

[Serializable]
public struct AttackPattern
{
    public string name;
    public float windUpDuration;
    public float totalParryWindow;
}
