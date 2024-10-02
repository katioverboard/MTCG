using System;

namespace Project.Models.Cards;

public static class CardData
{
    // returns List with all Cards
    public static List<Card> InitialiseCards(){
        List<Card> cards = new List<Card>{
            // MONSTER CARDS
            new MonsterCard("Goblin Slash", 20, MonsterType.Goblin),
            new MonsterCard("Goblin Rage", 90, MonsterType.Goblin),
            new MonsterCard("Dragon Claw", 30, MonsterType.Dragon),
            new MonsterCard("Dragon Breath", 40, MonsterType.Dragon),   // multiple targets
            new MonsterCard("Skeleton Slash", 30, MonsterType.Skeleton),
            new MonsterCard("Skeleton Dance", 50, MonsterType.Skeleton),
            new MonsterCard("Curse (low)", 30, MonsterType.Witch),
            new MonsterCard("Curse (medium)", 60, MonsterType.Witch),
            new MonsterCard("Shadow Slash", 30, MonsterType.Necromancer),
            new MonsterCard("Blood Steal", 40, MonsterType.Necromancer), // gain 50% as health

            // SPELL CARDS
            new SpellCard("Lighting Bolt", 30, SpellType.Energy),
            new SpellCard("Shockwave", 40, SpellType.Energy), // multiple targets
            new SpellCard("Ice Slash", 30, SpellType.Ice),
            new SpellCard("Blizzard", 40, SpellType.Ice),   // multiple targets
            new SpellCard("Bubbles", 30, SpellType.Water),
            new SpellCard("Whirlpool", 60, SpellType.Water),
            new SpellCard("Tsunami", 120, SpellType.Water),
            new SpellCard("Fire ball", 30, SpellType.Fire),
            new SpellCard("Fire Whirl", 60, SpellType.Fire),
            new SpellCard("Magma Shot", 90, SpellType.Fire),

        };
        return cards;
    }

}
