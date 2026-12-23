using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySwietlik : EnemyCharacter
{

    public EnemySwietlik() : base()
    {
        NominativeName = "Œwietlik";
        DativeName = "Œwietlikowi";
        AccusativeName = "Œwietlika";
        Health = MaxHealth = DefaultMaxHealth = BaseMaxHealth = 6000;
        DifficultyHealthChange = 0;
        Attack = DefaultAttack = BaseAttack = 250;
        DifficultyAttackChange = 50;
        Defense = DefaultDefense = BaseDefense = 250;
        Accuracy = DefaultAccuracy = BaseAccuracy = 0.9f;
        Turns = DefaultTurns = BaseTurns = 1;
        Speed = 550;
        MoneyDropped = 0;
        XPDropped = 0;
        EnemyAttack attack = new EnemyAttack();
        skillSet.Add(attack);
        skillSet.Add(attack);
        skillSet.Add(attack);
        DoublePunch doublePunch = new DoublePunch();
        skillSet.Add(doublePunch);
        skillSet.Add(doublePunch);
        EnemyChangeOfRules changeOfRules = new EnemyChangeOfRules();
        skillSet.Add(changeOfRules);
        EnemyGrants grants = new EnemyGrants();
        skillSet.Add(grants);
    }
}
