using System;
using Project.Models;

namespace Project;

public class User
{
    #region Get - Set
    private string _name;
    public string Name { get { return _name; } }
    private string _pwd;
    private int _elo;
    public int Elo { get { return _elo; } }
    public void SetElo(int elo) { this._elo += elo; }

    private int _coins;
    public int Coins { get { return _coins; } }
    public void BuyPack() { this._coins -= 5; }
    public void SetCoins(int coins) { this._coins += coins; }

    public string Password
    {
        get { return _pwd; }
        set
        {
            // check for changes
            _pwd = value;
        }
    }
    // card logic
    public List<Card> Stack { get; private set; } // all cards
    public List<Card> Deck { get; private set; } // cards on hand
    #endregion

    #region Constructors
    public User(string username, string password)
    {
        this._name = username;
        this._pwd = password;
        this._coins = 20;
        this._elo = 100;
        this.Stack = new List<Card>();
        this.Deck = new List<Card>();
    }
    #endregion

    # region Operations

    #region User Mgmt
    public void SetNewPassword(string newPassword)
    {
        this._pwd = newPassword;
    }
    #endregion

    #region Card Mgmt

    // list of all cards - return 5 of them
    public void InitialiseDeck(List<Card> cards)
    {
        List<Card> userDeck = new List<Card>();
        Random rnd = new Random();
        // assign random cards
        for (int i = 0; i < 5; i++)
        {
            int cardNumber = rnd.Next(0, cards.Count);
            userDeck.Add(cards[cardNumber]);
            cards.Remove(cards[cardNumber]);    // removes card from total stack
            Console.WriteLine($"Added: {cards[i].Name} to Deck");
        }
        this.Deck = userDeck;  // assign to users stack
    }

    // use only for Deck cards
    public void AddCardToStack(Card card)
    {
        if (Stack.Contains(card) && Deck.Contains(card))
        {
            Console.WriteLine("Card cannot be multiplied!");
        } // move from deck to stack
        else if (Deck.Contains(card) && !Stack.Contains(card))
        {
            Deck.Remove(card);
            Stack.Add(card);
        }  // new card
        else
        {
            Stack.Add(card);
        }
    }
    public void AddCardToDeck(Card card)
    {
        if (Deck.Count < 5)
        {
            // add if card is available
            if (Stack.Contains(card))
            {
                Deck.Add(card);
            }
            else
            {
                Console.WriteLine("Card not in CardStack!");
            }
        }
        else
        {
            Console.WriteLine("Deck is Full!");
        }
    }
    public void RemoveCardFromStack(Card card)
    {
        if (Stack.Contains(card))
        {
            Stack.Remove(card);
        }
        else
        {
            Console.WriteLine("Card is not in Stack!");
        }
    }
    public void RemoveCardFromDeck(Card card)
    {
        if (Deck.Contains(card))
        {
            Deck.Remove(card);
        }
        else
        {
            Console.WriteLine("Card is not in Deck!");
        }
    }

    public void TradeCards(User trader)
    {
        Console.WriteLine("Choose a card you'd like to trade:\n");
        this.ShowStackCards();
        int choice = int.Parse(Console.ReadLine()) - 1;
        Console.WriteLine("Would you like to trade this card?\n");
        Card currentCard = Stack[choice];
        // display card
        if (currentCard is MonsterCard monsterCard)
        {
            if (monsterCard.AttackTwo)
            {
                Console.WriteLine($" {monsterCard.Name,-20} {monsterCard.Damage,-10}{monsterCard.MonsterType,-15} Attack Two");
            }
            else
            {
                Console.WriteLine($" {monsterCard.Name,-20} {monsterCard.Damage,-10}{monsterCard.MonsterType,-15} Single Attack");
            }
        }
        else if (currentCard is SpellCard spellCard)
        {
            if (spellCard.AttackTwo)
            {
                Console.WriteLine($"{spellCard.Name,-20} {spellCard.Damage,-10}{spellCard.SpellType,-15} Attack Two");
            }
            else
            {
                Console.WriteLine($"{spellCard.Name,-20} {spellCard.Damage,-10}{spellCard.SpellType,-15} Single Attack");

            }
        }
        // display card
        Console.WriteLine("Yes (1)\t No (2)\n");
        int tradeChoice = int.Parse(Console.ReadLine());
        if (tradeChoice == 2)
        {
            return;
        }
        List<Card> tradeCards = [];
        for (int i = 0; i < trader.Stack.Count; i++)
        {
            if (trader.Stack[i].Damage >= currentCard.Damage)
                tradeCards.Append(trader.Stack[i]);
        }
        if (!tradeCards.Any())
        {
            Console.WriteLine("No cards to trade!\n");
        }
        else
        {
            Console.WriteLine("Which card would you like to trade?\n");
            for (int j = 0; j < tradeCards.Count; j++)
            {
                if (tradeCards[j] is MonsterCard monsterCardTrade)
                {
                    if (monsterCardTrade.AttackTwo)
                    {
                        Console.WriteLine($" {monsterCardTrade.Name,-20} {monsterCardTrade.Damage,-10}{monsterCardTrade.MonsterType,-15} Attack Two");
                    }
                    else
                    {
                        Console.WriteLine($" {monsterCardTrade.Name,-20} {monsterCardTrade.Damage,-10}{monsterCardTrade.MonsterType,-15} Single Attack");
                    }
                }
                else if (tradeCards[j] is SpellCard spellCardTrade)
                {
                    if (spellCardTrade.AttackTwo)
                    {
                        Console.WriteLine($"{spellCardTrade.Name,-20} {spellCardTrade.Damage,-10}{spellCardTrade.SpellType,-15} Attack Two");
                    }
                    else
                    {
                        Console.WriteLine($"{spellCardTrade.Name,-20} {spellCardTrade.Damage,-10}{spellCardTrade.SpellType,-15} Single Attack");
                    }
                }
            }
        }
    }
    #endregion

    # region Card Pres

    // TODO: Rewrite so cards info can be used for stack

    public void ShowStackCards()
    {
        if (!this.Stack.Any())
        {
            Console.WriteLine("Opponent has no valid cards!");
            return;
        }
        Console.WriteLine("Cards in Stack: ");
        for (int i = 0; i < this.Stack.Count; i++)
        {
            Console.WriteLine($"{i + 1}: {Stack[i].Name}");
        }
        Console.WriteLine(); // break;
    }
    public void ShowDeckCardsInfo()
    {
        Console.WriteLine("Cards in Deck: ");
        Console.WriteLine($"{"Index",-6} {"Name",-20} {"Damage",-10} {"Type",-15} {"Attack 2"}");    // header
        Console.WriteLine(new string('-', 65)); // break

        for (int i = 0; i < this.Deck.Count; i++)
        {
            Card currentCard = Deck[i];
            // show monster types
            if (currentCard is MonsterCard monsterCard)
            {
                if (currentCard.AttackTwo)
                {
                    Console.WriteLine($"{i + 1,-6} {monsterCard.Name,-20} {monsterCard.Damage,-10}{monsterCard.MonsterType,-15} Yes");
                }
                else
                {
                    Console.WriteLine($"{i + 1,-6} {monsterCard.Name,-20} {monsterCard.Damage,-10}{monsterCard.MonsterType,-15} No");
                }
            }
            else if (currentCard is SpellCard spellCard)
            {
                if (currentCard.AttackTwo)
                {
                    Console.WriteLine($"{i + 1,-6} {spellCard.Name,-20} {spellCard.Damage,-10}{spellCard.SpellType,-15} Yes");
                }
                else
                {
                    Console.WriteLine($"{i + 1,-6} {spellCard.Name,-20} {spellCard.Damage,-10}{spellCard.SpellType,-15} No");
                }
            }
        }
        Console.WriteLine(); // break
    }
    // for game start:
    public void ShowDeckCards()
    {
        Console.WriteLine($"{this._name} is playing with:");
        for (int i = 0; i < this.Deck.Count; i++)
        {
            Console.WriteLine($"{i + 1}: {Deck[i].Name}");
        }
        Console.WriteLine(); // break
    }
    #endregion
    #endregion
}
