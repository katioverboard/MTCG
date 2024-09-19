using System;

namespace Project;

public class Card
{
    public int Damage{get; private set;}
    public string Name{get; private set;}
    public char Element{get; private set;}

#region Constructors
    public Card(string name, int damage, char element){
        name->Name;
    };

#endregion

}
