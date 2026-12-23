using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DevilDeal : EnemySkill
{
    public DevilDeal() : base()
    {
        Name = "Pakt z diabłem";
        InFightDescription = " wymusza pakt ze sobą, odnawiając ";
        TargetIsFriendly = false;
        TargetIsSelf = false;
        MultipleTargets = false;
        AnimationId = 4;
        SkillSoundId = 47;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return target.NominativeName + " odrzuca pakt z diabłem";
        }
        string finalDesc = source.NominativeName + InFightDescription + target.DativeName;
        float trade = 0.3f * Random.Range(0.8f, 1.2f);
        if (Random.Range(0, 1f) < criticalChance)
        {
            finalDesc = "KRYTYCZNE TRAFIENIE! " + finalDesc;
            trade = 0.5f;
        }
        ((FriendlyCharacter)target).RestoreSkill(trade);
        target.TakeDamage(2*trade);
        finalDesc = finalDesc + " " + (int)(trade * ((FriendlyCharacter)target).MaxSkill) + " SP, ale zabierając " + (int)(trade * target.MaxHealth) + " HP";
        return finalDesc;
    }
}
