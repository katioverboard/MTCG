using System;

namespace Project.Services;

public class IGameMenu
{
    public void ShowMenu(User player){
        Console.WriteLine("Welcome to the Monster Trading Card Game!");
        Console.WriteLine("1. Show All Cards");
        Console.WriteLine("2. Show Current Deck");
        Console.WriteLine("3. Start Game!");
        Console.WriteLine("4. Exit");

        int choice = int.Parse(Console.ReadLine());

        switch(choice){
            case 1:
            player.ShowStackCards();
            break;
            case 2:
            player.ShowDeckCards();
            break;
            case 3:
            //StartGame();
            break;
            case 4:
            Console.WriteLine("Thank you for playing!");
            System.Environment.Exit(1);
        }
    }

}
