using System;
using Project.Models.Cards;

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

    # region card moves
    public override double CalculateDamage(Card defender, CardData cardData)
    {
        if(defender is MonsterCard defenderMonster){
            if(cardData.effectiveMonsters.TryGetValue((this.MonsterType, defenderMonster.MonsterType), out double multiplier)){
                        Console.WriteLine($"Damage Monster-Multi: {Damage*multiplier}");

                return Damage * multiplier;
            }
        }
                Console.WriteLine($"Damage: {Damage}");

        return Damage;  
    }
    #endregion

}


