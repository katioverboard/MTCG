using System;

namespace Project;

public abstract class Card
{

    
    public string Name{get; private set;}
    public int Damage{get; private set;}
    public char CardType{get; private set;}
    public char ElementType{get; private set;}
 
    # region Constructors
public Card(string name, int dmg, char cType, char element){
    Name = name;
    Damage = dmg;
    CardType = cType;
    ElementType = element;

}
    #endregion

   
}
