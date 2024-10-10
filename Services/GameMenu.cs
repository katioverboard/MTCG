using System;
using Project.Logic;

namespace Project.Services;

public class GameMenu
{
    public void ShowMenu(User p1, User p2){
                    Console.WriteLine("Welcome to the Monster Trading Card Game!");
        bool exitFlag = true;

do{

        Console.WriteLine("1. Show All Cards");
        Console.WriteLine("2. Show Current Deck");
        Console.WriteLine("3. Start Game!");
        Console.WriteLine("4. Exit");

        int choice = int.Parse(Console.ReadLine());

    switch(choice){
    case 1:
        p1.ShowStackCards();
        break;
    case 2:
        p2.ShowDeckCardsInfo();
        break;
    case 3:
    // TODO: battle logic
        BattleLogic battle = new BattleLogic();
        battle.StartBattle(p1, p2);
        break;
    case 4:
        Console.WriteLine("Thank you for playing!");
        System.Environment.Exit(1);
        break;
    default:
        Console.WriteLine("Invalid choice, please try again.");
        break;
}
} while(exitFlag);
        
    }

}
