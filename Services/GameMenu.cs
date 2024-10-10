using System;
using Project.Logic;
using Project.Models;
using Project.Models.Cards;
using Project.Services;

namespace Project.Services;

public class GameMenu
{
    public void ShowMenu(User p1, User p2, List<Card> availableCards)
    {
        // TODO: switch cards
        Console.WriteLine("\n=============================================================\n");
        Console.WriteLine("                      WELCOME TO MCTG!                          ");
        Console.WriteLine("\n=============================================================\n");
        bool exitFlag = true;
        do
        {
            Console.WriteLine("1. Start Game!");
            Console.WriteLine("2. Show Current Deck");
            // TODO: Update View 
            if (p1.Coins >= 5)
                Console.WriteLine("3. Buy Package");

            if (p1.Stack.Any())
            {
                Console.WriteLine("4. Show Stack Cards");
                Console.WriteLine("5. Get Cards from Stack");
            }

            Console.WriteLine("9. Exit");

            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    BattleLogic battle = new BattleLogic();
                    battle.StartBattle(p1, p2);
                    break;
                case 2:
                    p1.ShowDeckCardsInfo();
                    break;
                case 3:
                    BuyCards package = new BuyCards();
                    package.BuyCardsMenu(p1, availableCards);
                    break;
                case 4:
                    p1.ShowStackCards();
                    break;
                case 5:
                // TODO: Switch cards
                    break;
                case 9:
                    Console.WriteLine("Thank you for playing!");
                    System.Environment.Exit(1);
                    break;
                default:
                    Console.WriteLine("Invalid choice, please try again.");
                    break;
            }
        } while (exitFlag);

    }

}
