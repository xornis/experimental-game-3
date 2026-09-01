using UnityEngine;

public class AttackResolver 
{
    private readonly LayerMask playerLayer;

    public AttackPattern CurrentAttack { get; private set; }
    public float CurrentTargetHitTime { get; private set; }
    public bool IsEnemyAttacking { get; private set; }
    public bool PlayerHasInteractedWithCurrentAttack { get; private set; }

    private Health playerHealth, enemyHealth;
    private ParryQuality currentPlayerParryQuality;
    private int baseParryDamage;

    public AttackResolver(LayerMask playerLayer, Health playerHealth, Health enemyHealth)
    {
        this.playerLayer = playerLayer;
        this.playerHealth = playerHealth;
        this.enemyHealth = enemyHealth;
    }

    public void StartAttack(AttackPattern attack, float targetHitTime)
    {
        CurrentAttack = attack;
        CurrentTargetHitTime = targetHitTime;
        IsEnemyAttacking = true;
        PlayerHasInteractedWithCurrentAttack = false;
    }

    public void RegisterParryAttempt(ParryQuality quality, int parryDamage)
    {
        PlayerHasInteractedWithCurrentAttack = true;
        currentPlayerParryQuality = quality;
        baseParryDamage = parryDamage;
    }

    public void EndAttack()
    {
        IsEnemyAttacking = false;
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

        ApplyDamage();
    }

    private void ApplyDamage()
    {
        if (!PlayerHasInteractedWithCurrentAttack || currentPlayerParryQuality == ParryQuality.Miss)
        {
            playerHealth.TakeDamage(10);
            return;
        }

        enemyHealth.TakeDamage(CalculateParryAttackDamage());
    }

    private int CalculateParryAttackDamage()
    {
        float multiplier = MultiplierByParryQuality(currentPlayerParryQuality);

        return Mathf.RoundToInt(multiplier * baseParryDamage);
    }

    private float MultiplierByParryQuality(ParryQuality quality)
    {
        return quality switch
        {
            ParryQuality.Perfect => 2f,
            ParryQuality.Great => 1.5f,
            ParryQuality.Okay => 1f,
            ParryQuality.Bad => 0.5f,
            _ => 0f
        };
    }
}
