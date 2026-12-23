using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyGrants : EnemySkill
{
    public EnemyGrants() : base()
    {
        Name = "Grant's";
        InFightDescription = " otruwa Grant'sem wątrobę ";
        TargetIsFriendly = false;
        TargetIsSelf = false;
        MultipleTargets = false;
        AnimationId = 4;
        SkillSoundId = 48;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return target.NominativeName + "odmawia Grant'sa!";
        }
        string finalDesc = source.NominativeName + InFightDescription + target.DativeName + ", nakładając truciznę na ";
        int turns = 3;
        if (Random.Range(0, 1f) < criticalChance)
        {
            finalDesc = "KRYTYCZNE TRAFIENIE! " + finalDesc;
            turns = 5;
        }
        finalDesc = finalDesc + " " + (turns - 1) + " tury!";

        target.ApplyDebuff((int)Character.StatusEffects.HEALTH, turns);
        return finalDesc;
    }
}
