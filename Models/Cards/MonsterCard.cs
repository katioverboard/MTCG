using System;

namespace Project.Models;

public enum MonsterType{
    Goblin,
    Dragon,
    Skeleton,
    Witch,
    Necromancer
}

public class MonsterCard : Card
{
    
    #region Constructor
public MonsterCard(string name, int dmg, MonsterType type, int health, bool attackTwo) 
: base(name, dmg, CardType.Monster, health, attackTwo)
    {
        this.MonsterType = type;
        this.AttackTwo = attackTwo;
    }

    #endregion

    public MonsterType MonsterType { get; private set; }

}


