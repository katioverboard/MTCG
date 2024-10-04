using System;
using Project.Models.Cards;

namespace Project.Logic;

public class BattleLogic
{
    public void StartBattle(User p1, User p2){
        CardData cardData = new CardData();
        // set up
        Console.WriteLine($"{p1.Name} starting game with: ");
        p1.ShowDeckCards();
        Console.WriteLine($"{p2.Name} starting game with: ");
        p2.ShowDeckCards();
        Console.WriteLine("Fight!");

        // choose card + choose who to attack
        p1.Deck[0].CalculateDamage(p2.Deck[0], cardData);

        
    }

}
