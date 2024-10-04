using System;

namespace Project.Logic;

public class BattleLogic
{
    public void StartBattle(User p1, User p2){
        // set up
        Console.WriteLine($"{p1.Name} starting game with: ");
        p1.ShowDeckCards();
        Console.WriteLine($"{p2.Name} starting game with: ");
        p2.ShowDeckCards();
        Console.WriteLine("Fight!");

        
    }

}
