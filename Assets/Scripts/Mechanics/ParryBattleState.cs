public class ParryBattleState
{
    public AttackPattern CurrentAttack { get; private set; }
    public float CurrentTargetHitTime { get; private set; }
    public bool IsEnemyAttacking { get; private set; }
    public bool HasInteractedWithCurrentAttack { get; private set; }

    public void SetAttackStarted(AttackPattern attack, float hitTime)
    {
        CurrentAttack = attack;
        CurrentTargetHitTime = hitTime;
        IsEnemyAttacking = true;
        HasInteractedWithCurrentAttack = false;
    }

    public void SetAttackEnded()
    {
        IsEnemyAttacking = false;
    }

    public void SetInteracted()
    {
        HasInteractedWithCurrentAttack = true;
    }
}
