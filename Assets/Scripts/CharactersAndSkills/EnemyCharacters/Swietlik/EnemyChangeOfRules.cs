using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyChangeOfRules : EnemySkill
{
    public EnemyChangeOfRules() : base()
    {
        Name = "Zmiana zasad";
        InFightDescription = " zmienia zasady gry i paraliżuje ";
        TargetIsFriendly = false;
        TargetIsSelf = false;
        MultipleTargets = false;
        AccuracyMultiplier = 0.7f;
    }

    public override string execute(EnemyCharacter source, Character target)
    {
        if (Random.Range(0, 1f) > source.Accuracy * AccuracyMultiplier)
        {
            return source.NominativeName + " jednak gra według reguł";
        }
        string finalDesc = source.NominativeName + InFightDescription + target.AccusativeName;
        int turns = 1;
        if (Random.Range(0, 1f) < criticalChance)
        {
            finalDesc = "KRYTYCZNE TRAFIENIE! " + finalDesc;
            turns = 2;
            finalDesc = finalDesc + "  na " + turns + " tury!";
        }
        else
        {
            finalDesc = finalDesc + " na " + turns + " turę!";
        }
        target.ApplyDebuff((int)Character.StatusEffects.TURNS, turns);
        return finalDesc;
    }
}
