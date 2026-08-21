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

    public float TargetHitTime { get; private set; }
    public bool IsAttackActive { get; private set; }
    public AttackPattern CurrentActiveAttack { get; private set; }

    public bool HasBeenParried { get; set; }

    [Inject] 
    public void Construct(EnemyVisuals enemyVisuals)
    {
        this.enemyVisuals = enemyVisuals;
    }

    private void Start()
    {
        if (attackPatterns == null || attackPatterns.Count == 0)
        {
            Debug.LogError("No patterns found!");
            return;
        }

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
        CurrentActiveAttack = attack;
        HasBeenParried = false;

        TargetHitTime = Time.time + attack.windUpDuration;
        enemyVisuals.PlayWindUpAnimation(attack.windUpDuration);

        yield return new WaitForSeconds(attack.windUpDuration);

        IsAttackActive = true;
        Debug.Log($"<color=red>Attack: {attack.name}!</color> Window: {attack.totalParryWindow} sec.");

        yield return new WaitForSeconds(attack.totalParryWindow);

        IsAttackActive = false;
        enemyVisuals.ResetVisuals();

        if (!HasBeenParried)
            Debug.Log("<color=red>Parry Quality: Miss</color>");
    }
}

[Serializable]
public struct AttackPattern
{
    public string name;
    public float windUpDuration;
    public float totalParryWindow;
}
