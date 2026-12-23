using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Satan : EnemyCharacter
{
    public Satan() : base()
    {
        NominativeName = "Szatan";
        DativeName = "Szatanowi";
        AccusativeName = "Szatana";
        Health = MaxHealth = DefaultMaxHealth = BaseMaxHealth = 5000;
        DifficultyHealthChange = 2500;
        Attack = DefaultAttack = BaseAttack = 250;
        DifficultyAttackChange = 120;
        Defense = DefaultDefense = BaseDefense = 80;
        Accuracy = DefaultAccuracy = BaseAccuracy = 0.8f;
        Turns = DefaultTurns = BaseTurns = 1;
        Speed = 450;
        MoneyDropped = 100;
        XPDropped = 3000;
        SatanStrongAttack attack = new SatanStrongAttack();
        skillSet.Add(attack);
        skillSet.Add(attack);
        skillSet.Add(attack);
        SatanLaugh laugh = new SatanLaugh();
        skillSet.Add(laugh);
        DevilDeal deal = new DevilDeal();
        skillSet.Add(deal);
        skillSet.Add(deal);
    }
}
