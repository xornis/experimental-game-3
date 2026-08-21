using UnityEngine;

public class ParryService
{
    private readonly ParrySpamSettings settings;
    private readonly ParryBattleState battleState;
    private readonly ParrySpamHandler spamHandler;

    public ParryService(ParrySpamSettings settings)
    {
        this.settings = settings;

        battleState = new ParryBattleState();
        spamHandler = new ParrySpamHandler(
            this.settings.baseParryDifficulty,
            this.settings.spamPenalty,
            this.settings.maxDifficulty,
            this.settings.safeClickInterval,
            this.settings.coolingSpeed
        );
    }

    public void UpdateTick(float deltaTime)
    {
        spamHandler.RecoverDifficulty(deltaTime);
    }

    public void StartAttack(AttackPattern attack, float hitTime)
    {
        battleState.SetAttackStarted(attack, hitTime);
    }

    public bool EndAttack()
    {
        bool wasMissedPassive = !battleState.HasInteractedWithCurrentAttack;

        if (wasMissedPassive)
            battleState.SetInteracted();

        battleState.SetAttackEnded();
        return wasMissedPassive;
    }

    public ParryQuality ExecuteParry()
    {
        spamHandler.ProcessClickPenalty();

        if (!battleState.IsEnemyAttacking) return ParryQuality.Miss;
        if (battleState.HasInteractedWithCurrentAttack) return ParryQuality.Miss;

        ParryQuality quality = ParryTimingEvaluator.Evaluate(battleState.CurrentTargetHitTime, Time.time, battleState.CurrentAttack.totalParryWindow, spamHandler.CurrentDifficulty);

        if (quality != ParryQuality.Miss)
            battleState.SetInteracted();

        return quality;
    }
}
