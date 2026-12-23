using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTankStance : EnemySkill
{
    float healPercent = 0.1f;
    public EnemyTankStance()
    {
        Name = "Postawa tanka";
        InFightDescription = " wchodzi w postawę tanka. Zwiększa sobie obronę na ";
        TargetIsFriendly = false;
        TargetIsSelf = true;
        MultipleTargets = false;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return source.NominativeName + " nie zostaje tankiem.";
        }
        string finalDesc = source.NominativeName + InFightDescription;
        int turns = 3;
        if (Random.Range(0, 1f) < criticalChance)
        {
            finalDesc = "KRYTYCZNE TRAFIENIE! " + finalDesc;
            turns = 5;
        }
        finalDesc = finalDesc + (turns - 1) + " tury i odnawia " + (healPercent * 100) + "% HP.";
        target.Heal(healPercent);
        target.ApplyBuff((int)Character.StatusEffects.DEFENSE, turns);
        return finalDesc;
    }
}
