using System;
using Project.Models;
using Project.Models.Cards;

namespace Project.Logic;

public class BuyCards
{
    public void BuyCardsMenu(User player, List<Card> availableCards){
        // check if enough coin
        if(player.Coins < 5){
            Console.WriteLine("Not enough coins! (20 required)");
            return;
        }
        Console.WriteLine("Do you want to buy a Pack of 5 Cards? (20 Coins required)");
        Console.WriteLine("1: Yes\t2: No");
        int choice = int.Parse(Console.ReadLine());
        if(choice == 2)
            return;
        GeneratePack(player, availableCards);
        player.BuyPack();
        Console.WriteLine($"Coins Remaining: {player.Coins}");
        Console.WriteLine(); // break;
    }

    private void GeneratePack(User player, List<Card> cards){
        Random rnd = new Random();
        // assign random cards
          for(int i = 0; i < 5; i++){
            int cardNumber = rnd.Next(0, cards.Count);
            player.AddCardToStack(cards[cardNumber]);
            cards.Remove(cards[cardNumber]);    // removes card from total stack
            Console.WriteLine($"Received: {cards[i].Name}!");
        }
        Console.WriteLine(); // empty line
    }
}