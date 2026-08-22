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

    [SerializeField] private LayerMask playerLayer;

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

        CheckPlayerHit(attack);

        yield return new WaitForSeconds(attack.totalParryWindow);

        enemyVisuals.ResetVisuals();
        OnAttackEnded?.Invoke();
    }

    private void CheckPlayerHit(AttackPattern attack)
    {
        Vector2 attackPosition = transform.position;

        Collider2D hit = Physics2D.OverlapCircle(
            attackPosition,
            attack.hitRadius,
            playerLayer
        );

        if (hit == null)
            return;

        PlayerParry parry = hit.GetComponentInParent<PlayerParry>();

        if (parry == null)
            return;

        Debug.Log("Player hit by attack: " + attack.name);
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
    public float totalParryWindow;
    public float hitRadius;
}
