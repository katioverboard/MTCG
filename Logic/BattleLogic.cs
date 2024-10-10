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
        battleScreen.ShowCards(p1, p2);

        // choose card + choose who to attack
        p1.Deck[0].CalculateDamage(p2.Deck[0], cardData);
    }

}
