using System;

namespace Project;

public abstract class Card
{
 
    # region Constructors
public Card(string name, int dmg, char type){
    Name = name;
    Damage = dmg;
    CardType = type;

}
    #endregion

   //public string Name;
   // public int Damage;
    public char CardType;
}
