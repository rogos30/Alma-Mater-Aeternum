using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton : EnemyCharacter
{
    public Skeleton() : base()
    {
        NominativeName = "Szkielet - ¿o³nierz";
        DativeName = "Szkieletowi - ¿o³nierzowi";
        AccusativeName = "Szkieleta - ¿o³nierza";

        SetStats();
    }

    public Skeleton(string nameN, string nameD, string nameA) : base()
    {
        NominativeName = nameN;
        DativeName = nameD;
        AccusativeName = nameA;

        SetStats();
    }

    void SetStats()
    {
        Health = MaxHealth = DefaultMaxHealth = BaseMaxHealth = 8000;
        DifficultyHealthChange = 4000;
        Attack = DefaultAttack = BaseAttack = 400;
        DifficultyAttackChange = 150;
        Defense = DefaultDefense = BaseDefense = 90;
        Accuracy = DefaultAccuracy = BaseAccuracy = 1f;
        Turns = DefaultTurns = BaseTurns = 1;

        Speed = 350;
        MoneyDropped = 500;
        XPDropped = 4000;
        HeavyPunch heavyPunch = new HeavyPunch();
        skillSet.Add(heavyPunch);
        ToxicGas toxicGas = new ToxicGas();
        skillSet.Add(toxicGas);
        Staredown staredown = new Staredown();
        skillSet.Add(staredown);
        BoneThrow boneThrow = new BoneThrow();
        skillSet.Add(boneThrow);
    }
}
