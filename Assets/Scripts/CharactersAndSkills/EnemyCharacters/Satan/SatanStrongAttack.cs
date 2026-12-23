using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SatanStrongAttack : EnemySkill
{
    public SatanStrongAttack() : base()
    {
        Name = "Bomba";
        InFightDescription = " wyprowadza potężny cios i zadaje ";
        TargetIsFriendly = false;
        TargetIsSelf = false;
        MultipleTargets = false;
        SkillSoundId = 46;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return source.NominativeName + " nie trafia potężnym ciosem w " + target.AccusativeName;
        }
        string finalDesc = source.NominativeName + InFightDescription + target.DativeName;
        int damage = 666;
        if (Random.Range(0, 1f) < criticalChance)
        {
            finalDesc = "KRYTYCZNE TRAFIENIE! " + finalDesc;
            damage = 999;
        }
        target.TakeDamage(damage);
        finalDesc = finalDesc + " " + damage + " obrażeń!";
        return finalDesc;
    }
}
