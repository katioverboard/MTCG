using System;

namespace Project.Models;

public class MonsterCard : Card
{
    
    #region Constructor
public MonsterCard(string name, int dmg, char cType, char element) : base(name, dmg, 'M', element)
    {
    }

    #endregion

}


