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
    public SpellCard(string name, int dmg, SpellType type) 
        : base(name, dmg, CardType.Spell) 
    {
        this.SpellType = type;
    }

        public SpellType SpellType { get; private set; }

}