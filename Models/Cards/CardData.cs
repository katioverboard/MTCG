using System;

namespace Project.Models.Cards;

public class CardData
{
    // returns List with all Cards
    public static List<Card> InitialiseCards(){
        List<Card> cards = new List<Card>{
            // MONSTER CARDS
            new MonsterCard("Goblin Slash", 20, MonsterType.Goblin, 50, false),
            new MonsterCard("Goblin Rage", 90, MonsterType.Goblin, 80, false),
            new MonsterCard("Dragon Claw", 30, MonsterType.Dragon, 60, false),
            new MonsterCard("Dragon Breath", 40, MonsterType.Dragon, 80, true),   // multiple targets
            new MonsterCard("Skeleton Slash", 30, MonsterType.Skeleton, 50, false),
            new MonsterCard("Skeleton Dance", 50, MonsterType.Skeleton, 70, false),
            new MonsterCard("Curse (low)", 30, MonsterType.Witch, 50, false),
            new MonsterCard("Curse (medium)", 60, MonsterType.Witch, 70, false),
            new MonsterCard("Shadow Slash", 30, MonsterType.Necromancer, 60, false),
            new MonsterCard("Blood Steal", 40, MonsterType.Necromancer, 70, false), // gain 50% as health

            // SPELL CARDS
            new SpellCard("Lighting Bolt", 30, SpellType.Energy, 50, false),
            new SpellCard("Shockwave", 40, SpellType.Energy, 60, true), // multiple targets
            new SpellCard("Ice Slash", 30, SpellType.Ice, 50, false),
            new SpellCard("Blizzard", 40, SpellType.Ice, 60, true),   // multiple targets
            new SpellCard("Bubbles", 30, SpellType.Water, 50, false),
            new SpellCard("Whirlpool", 60, SpellType.Water, 70, false),
            new SpellCard("Tsunami", 60, SpellType.Water, 60, true), // multiple targets
            new SpellCard("Fire ball", 30, SpellType.Fire, 50, false),
            new SpellCard("Fire Whirl", 60, SpellType.Fire, 70, false),
            new SpellCard("Magma Shot", 90, SpellType.Fire, 80, false),

        };
        return cards;
    }

   
}
