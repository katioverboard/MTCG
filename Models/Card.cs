using System;

namespace Project;

public abstract class Card
{
    # region Get - Set
    private string _name;
    public string Name {get {return _name;}}
    private int _damage;
    public int Damage {get {return _damage;}}

   // public string Name{get; private set;}
   // public int Damage{get; private set;}
    public char CardType{get; private set;}
    public char ElementType{get; private set;}
 
 #endregion
    # region Constructors
public Card(string name, int dmg, char cType, char element){
    this._name = name;
    this._damage = dmg;
    this.CardType = cType;
    this.ElementType = element;

}
    #endregion

   
}
