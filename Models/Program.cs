using System.Windows.Forms.VisualStyles;
using Project.Models;
using Project.Models.Cards;

namespace Project;

static class Program
{
    static void Main()
    {
        var cards = CardData.InitialiseCards();

        // user mgmt
        User player1 = new User("player1", "1234");

        player1.InitialiseDeck(cards);
    }    
}