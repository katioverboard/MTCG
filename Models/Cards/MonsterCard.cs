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
public MonsterCard(string name, int dmg, MonsterType type) 
: base(name, dmg, CardType.Monster)
    {
        this.MonsterType = type;

    }

    #endregion

    public MonsterType MonsterType { get; private set; }

}


