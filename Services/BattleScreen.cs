using System;
using Project.Logic;
using Project.Models;

namespace Project.Services;

public class BattleScreen
{
    public void ShowCards(User p1, User p2)
    {
        // player 1
        Console.WriteLine($"{p1.Name} Deck:\n");
        DisplayPlayerDeck(p1);
        Console.WriteLine("\n=============================================================\n");

        // p2
        Console.WriteLine($"{p2.Name} Deck:\n");
        DisplayPlayerDeck(p2);
        Console.WriteLine("\n=============================================================\n");
    }
    private void DisplayPlayerDeck(User player)
    {
        for(int i = 0; i < player.Deck.Count; i++){
            Card currentCard = player.Deck[i];
        {
            if (currentCard is MonsterCard monsterCard)
            {
                Console.WriteLine($"[{i+1}]: {currentCard.Name, -20} | HP: {currentCard.Health, -6} | Type: {monsterCard.MonsterType, -20}");
            }
            else if (currentCard is SpellCard spellCard)
            {
                Console.WriteLine($"[{i+1}]: {currentCard.Name, -20} | HP: {currentCard.Health, -6} | Type: {spellCard.SpellType, -20}");

            }
        }
        }
    }

}