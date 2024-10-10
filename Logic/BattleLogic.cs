using System;
using Project.Models.Cards;
using Project.Logic;
using Project.Services;
using Project.Models;

namespace Project.Logic;

public class BattleLogic
{
    public void StartBattle(User p1, User p2){
        // set up
        CardData cardData = new CardData(); // to calculate dmg
        BattleScreen battleScreen = new BattleScreen();
        // Console.Clear();
        Console.WriteLine("\n=============================================================\n");
        Console.WriteLine("                           FIGHT!                                ");
        Console.WriteLine("\n=============================================================\n");
        bool gameOver = false;
        while(!gameOver){
            battleScreen.ShowCards(p1, p2);
            PickAttacker(p1, p2);   // p1 turn to attack
        }

        // choose card + choose who to attack
        p1.Deck[0].CalculateDamage(p2.Deck[0], cardData);
    }
    public void PickAttacker(User p1, User p2){
        CardData cardData = new CardData(); // to calculate dmg
        Console.WriteLine($"{p1.Name} Turn:\n Choose a Card to play (1-{p1.Deck.Count})");
        int attacker = int.Parse(Console.ReadLine()) -1;
        Console.WriteLine($"Card chosen: {attacker}");
        Console.WriteLine($"Whom to attack? (1- {p2.Deck.Count})");
        int defender = int.Parse(Console.ReadLine()) - 1;

        // get damage
        p1.Deck[attacker].CalculateDamage(p2.Deck[defender], cardData);
        p2.Deck[defender].TakeDamage(p2, 100);
        
    }

}
