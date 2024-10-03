using System;
using Project.Models;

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
    private int _damage;
    public int Damage { get { return _damage; } }

    public CardType CardType { get; private set; }
    #endregion

    # region Constructors
    public Card(string name, int dmg, CardType cType)
    {
        // debug constructor
        if (string.IsNullOrEmpty(name)){
            Console.WriteLine("Please provide a name for the card!");
        }
        if(dmg < 0){
            Console.WriteLine("Damage can't be null!");
        }
        if(cType != CardType.Monster || cType != CardType.Spell){
            Console.WriteLine("Please provide a valid Card Type! (Monster or Spell)");
        }
        this._name = name;
        this._damage = dmg;
        this.CardType = cType;
    }

    public static implicit operator List<object>(Card v)
    {
        throw new NotImplementedException();
    }
    #endregion
}
