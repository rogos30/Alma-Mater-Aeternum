using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SatanLaugh : EnemySkill
{
    public SatanLaugh() : base()
    {
        Name = "Szatański śmiech";
        InFightDescription = " śmieje się z ";
        TargetIsFriendly = false;
        TargetIsSelf = false;
        MultipleTargets = false;
        AnimationId = 4;
        SkillSoundId = 45;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return target.NominativeName + " nic sobie nie robi ze śmiechu " + source.AccusativeName;
        }
        string finalDesc = source.NominativeName + InFightDescription + target.AccusativeName + ", anulując wszystkie aktywne wzmocnienia";

        for (int i = 0; i < target.StatusTimers.Length; i++)
        {
            if (target.StatusTimers[i] > 0)
            {
                target.ApplyDebuff(i, 1);
            }
        }

        return finalDesc;
    }
}
