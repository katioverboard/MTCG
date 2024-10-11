using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using Project.Server;
using Project.Models.Cards;
using Project.Services;

namespace Project;

static class Program
{
    static List<User> registeredUsers = new List<User>();
    static void Main()
    {
        // start server seperately
        Task.Run(() => new HttpServer().Start());
        // start game
        var cards = CardData.InitialiseCards();
        GameMenu gameMenu = new GameMenu();

        // user mgmt
        User player1 = new User("player1", "1234");
        User player2 = new User("player2", "1234");

        player1.InitialiseDeck(cards);
        player2.InitialiseDeck(cards);

        // print menu
        gameMenu.ShowMenu(player1, player2, cards);
    }

};