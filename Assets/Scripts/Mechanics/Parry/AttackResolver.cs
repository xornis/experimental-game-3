using UnityEngine;

public class AttackResolver 
{
    private readonly LayerMask playerLayer;

    public AttackPattern CurrentAttack { get; private set; }
    public float CurrentTargetHitTime { get; private set; }
    public bool IsEnemyAttacking { get; private set; }
    public bool PlayerHasInteractedWithCurrentAttack { get; private set; }

    public AttackResolver(LayerMask playerLayer)
    {
        this.playerLayer = playerLayer;
    }

    public void StartAttack(AttackPattern attack, float targetHitTime)
    {
        CurrentAttack = attack;
        CurrentTargetHitTime = targetHitTime;
        IsEnemyAttacking = true;
        PlayerHasInteractedWithCurrentAttack = false;
    }

    public void RegisterParryAttempt()
    {
        PlayerHasInteractedWithCurrentAttack = true;
    }

    public void CheckPlayerHit(AttackPattern attack, Vector2 attackPosition)
    {
        Collider2D hit = Physics2D.OverlapCircle(
            attackPosition,
            attack.hitRadius,
            playerLayer
        );

        if (hit == null)
            return;

        if (PlayerHasInteractedWithCurrentAttack)
        {
            Debug.Log("Attack was parried!");
        }
        else
        {
            Debug.Log("Player was hit!");
        }
    }

    public void EndAttack()
    {
        IsEnemyAttacking = false;
    }
}
