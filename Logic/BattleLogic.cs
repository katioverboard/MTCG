using System;
using Project.Models.Cards;
using Project.Logic;
using Project.Services;
using Project.Models;

namespace Project.Logic;

public class BattleLogic
{
    public void StartBattle(User p1, User p2)
    {
        // set up
        CardData cardData = new CardData(); // to calculate dmg
        BattleScreen battleScreen = new BattleScreen();
        // Console.Clear();
        Console.WriteLine(new string('=', 65)); // break
        Console.WriteLine("                           FIGHT!                                ");
        Console.WriteLine(new string('=', 65)); // break
        bool gameOver = false;
        while (!gameOver)
        {
            battleScreen.ShowCards(p1, p2);
            PickAttacker(p1, p2);   // p1 turn to attack
            gameOver = GameOverCheck(p1, p2);

            //battleScreen.ShowCards(p1, p2);
            //PickAttacker(p2, p1);   // p2 turn to attack
            //gameOver = GameOverCheck(p1, p2);

        }
        return;
    }
    public void PickAttacker(User p1, User p2)
    {
        CardData cardData = new CardData(); // to calculate dmg
        Console.WriteLine($"{p1.Name} Turn:\n Choose a Card to play (1-{p1.Deck.Count})");
        int attacker = int.Parse(Console.ReadLine()) - 1;
        Console.WriteLine($"Whom to attack? (1- {p2.Deck.Count})");
        int defender = int.Parse(Console.ReadLine()) - 1;

        // get damage
        //p1.Deck[attacker].CalculateDamage(p2.Deck[defender], cardData);
        p2.Deck[defender].TakeDamage(p2, p1.Deck[attacker].CalculateDamage(p2.Deck[defender], cardData));
    }
    private bool GameOverCheck(User p1, User p2)
    {
        // TODO: get random card from opponent
        if (p1.Deck.Count == 0)
        {
            Console.WriteLine($"{p2.Name} has won the duel!\n");
            p2.SetElo(20);
            p1.SetElo(-10);
            WinCard(p2, p1);    // winner - loser
            WinCoins(p2);
            Console.WriteLine(new string('-', 65)); // break

            return true;
        }
        else if (p2.Deck.Count == 0)
        {
            Console.WriteLine($"{p1.Name} has won the duel!\n");
            p1.SetElo(20);
            p2.SetElo(-10);
            WinCard(p1, p2);    // winner - loser
            WinCoins(p1);
            Console.WriteLine(new string('-', 65)); // break

            return true;
        }
        return false;
    }

    private void WinCoins(User player)
    {
        Random rnd = new Random();
        int winCoins = rnd.Next(1, 10);
        player.SetCoins(winCoins);
        Console.WriteLine($"{player.Name} has won {winCoins} coins!\n");
    }

    private void WinCard(User winner, User loser)
    {
        Random rnd = new Random();
        int winCard = rnd.Next(0, loser.Stack.Count);

        Console.WriteLine($"{winner.Name} has won: {loser.Stack[winCard].Name}!\n");
        winner.AddCardToStack(loser.Stack[winCard]);
        loser.RemoveCardFromStack(loser.Stack[winCard]);
    }
}
