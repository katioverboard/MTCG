using System;

namespace Project.Models;

public enum SpellType {
    Fire,
    Water,
    Energy,
    Air,
    Ice
}

public class SpellCard : Card
{
    public SpellCard(string name, int dmg, SpellType type, int health, bool attackTwo) 
        : base(name, dmg, CardType.Spell, health, attackTwo) 
    {
        this.SpellType = type;
        this.AttackTwo = attackTwo;
    }

        public SpellType SpellType { get; private set; }

}