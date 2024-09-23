using System;

namespace Project.Models;

public class SpellCard : Card
{
    #region Constructors

    public SpellCard(string name, int dmg, char cType, char element) : base(name, dmg, 'S', element)
{

}

#endregion
}