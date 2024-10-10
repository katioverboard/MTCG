using System;
using Project.Models.Cards;

namespace Project.Models;

public enum SpellType
{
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

    #region card actions
    public override double CalculateDamage(Card defender, CardData cardData)
    {
        if (defender is SpellCard defenderSpell)
        {
            if (cardData.effectiveSpells.TryGetValue((this.SpellType, defenderSpell.SpellType), out double multiplier))
            {
                Console.WriteLine($"Damage Spell Multi: {Damage * multiplier}");
                return Damage * multiplier;
            }
        }
        Console.WriteLine($"Damage: {Damage}");

        return Damage;
    }

    #endregion

}