using System;
using Project.Models;
using Project.Models.Cards;

namespace Project;
public enum CardType
{
    Monster,
    Spell
}

public abstract class Card
{
    # region Get - Set
    private string _name;
    public string Name { get { return _name; } }
    private double _damage;
    public double Damage { get { return _damage; } }
    private double _health;
    public double Health { get { return _health; } }
    private double _maxHealth; // reset after game
    public double MaxHealth { get; set; }
    public bool AttackTwo;

    public CardType CardType { get; private set; }
    #endregion

    # region Constructors
    public Card(string name, int dmg, CardType cType, int health, bool attackTwo)
    {
        // debug constructor
        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("Please provide a name for the card!");
        }
        if (dmg < 0)
        {
            Console.WriteLine("Damage can't be null!");
        }
        if (cType != CardType.Monster && cType != CardType.Spell)
        {
            Console.WriteLine("Please provide a valid Card Type! (Monster or Spell)");
        }
        this._name = name;
        this._damage = dmg;
        this.CardType = cType;
        this._health = health;
        this._maxHealth = health;
        this.AttackTwo = attackTwo;
    }

    public static implicit operator List<object>(Card v)
    {
        throw new NotImplementedException();
    }
    #endregion

    # region Card Actions

    // basic multiplier
    public virtual double CalculateDamage(Card defender, CardData cardData)
    {
        Console.WriteLine($"Damage: {Damage}");
        return Damage;  // multiplier: 1
    }
    // player = spieler, dessen Karte angegriffen wird
    public void TakeDamage(User player, double dmg)
    {
        this._health -= dmg;
        if (this._health <= 0)
        {
            Console.WriteLine($"{Name} was defeated! ");
            ResetCard(player);     // reset health + add to stack
        }
    }
    public void ResetCard(User player)
    {
        player.AddCardToStack(this);
        this._health = _maxHealth;
    }

    #endregion
}
