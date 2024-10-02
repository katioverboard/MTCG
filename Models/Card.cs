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
  //   public string ElementType { get; private set; }

    #endregion

    # region Constructors
    public Card(string name, int dmg, CardType cType)
    {
        this._name = name;
        this._damage = dmg;
        this.CardType = cType;
       // this.ElementType = element;
    }
    #endregion
}
