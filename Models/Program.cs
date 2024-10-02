using System.Windows.Forms.VisualStyles;
using Project.Models;

namespace Project;

static class Program
{
    static void Main()
    {
        MonsterCard card1 = new MonsterCard("test", 20, MonsterType.Goblin);
        Console.WriteLine($"New card {card1.Name} created");

        SpellCard card2 = new SpellCard("Fireball", 50, SpellType.Fire);
        Console.WriteLine($"New spell card {card2.Name} created");
    }    
}