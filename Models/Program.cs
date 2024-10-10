using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using Project.Models;
using Project.Models.Cards;
using Project.Services;

namespace Project;

static class Program
{
    static List<User> registeredUsers = new List<User>();
    static void Main()
    {
        // start server seperately
        Task.Run(() => StartHttpServer());
        // start game
        var cards = CardData.InitialiseCards();
        GameMenu gameMenu = new GameMenu();

        // user mgmt
        User player1 = new User("player1", "1234");
        User player2 = new User("player2", "1234");

        player1.InitialiseDeck(cards);
        player2.InitialiseDeck(cards);

        // print menu
        gameMenu.ShowMenu(player1, player2);
    }
    static void StartHttpServer()
    {
        // server set up
        Console.WriteLine("HttpServer Demo: use http://localhost:8000/");
        var server = new TcpListener(IPAddress.Any, 8000);
        server.Start();

        while (true)
        {
            var client = server.AcceptTcpClient();
            using var writer = new StreamWriter(client.GetStream()) { AutoFlush = true };
            using var reader = new StreamReader(client.GetStream());

            // REQUEST INFO
            string? line = reader.ReadLine();
            var httpParts = line.Split(' ');
            var method = httpParts[0];
            var path = httpParts[1];
            var version = httpParts[2];
            Console.WriteLine($"Method: {method}, Path: {path}, Version: {version}");

            // SPLIT HEADERS, PARSE CONTENT
            int contentLength = 0;
            while ((line = reader.ReadLine()) != null)
            {
                if (line.Length == 0)
                    break;  // end of headers

                // parse headers
                var headerParts = line.Split(':');
                var headerName = headerParts[0];
                var headerValue = headerParts[1].Trim();
                Console.WriteLine($"Header: {headerName}={headerValue}");
                if (headerName == "Content-Length")
                {
                    contentLength = int.Parse(headerValue);
                }
            }

            // register
            if (method == "POST" && path == "/register")
            {
                Console.WriteLine($"Received request for path: {path}");

                string requestBody = ReadRequestBody(reader, contentLength);
                var userData = ParseUserData(requestBody);

                if (RegisterUser(userData))
                {
                    writer.WriteLine("HTTP/1.1 200 OK");
                    writer.WriteLine("Content-Type: text/plain");
                    writer.WriteLine();
                    writer.WriteLine("Registration Successfull");
                }
                else
                {
                    writer.WriteLine("HTTP/1.1 400 Bad Request");
                    writer.WriteLine("Content-Type: text/plain");
                    writer.WriteLine();
                    writer.WriteLine("User already exists!");
                }
            }
            // login request
            else if (method == "POST" && path == "/login")
            {
                Console.WriteLine($"Received request for path: {path}");

                string requestBody = ReadRequestBody(reader, contentLength);
                var userData = ParseUserData(requestBody);

                if (LoginUser(userData))
                {
                    writer.WriteLine("HTTP/1.1 200 OK");
                    writer.WriteLine("Content-Type: text/plain");
                    writer.WriteLine();
                    writer.WriteLine("Login successful!");
                }
                else
                {
                    writer.WriteLine("HTTP/1.1 401 Unauthorised");
                    writer.WriteLine("Content-Type: text/plain");
                    writer.WriteLine();
                    writer.WriteLine("Invalid username or password");
                }
            }
            else
            {
                Console.WriteLine($"Received request for path: {path}");
                writer.WriteLine("HTTP/1.1 404 Not Found");
                writer.WriteLine("Content-Type: text/plain");
                writer.WriteLine();
                writer.WriteLine("Unkown path");
            }
        }
    }

    // helpers to read HTTP
    static string ReadRequestBody(StreamReader reader, int contentLength)
    {
        StringBuilder requestBody = new StringBuilder();
        if (contentLength > 0)
        {
            char[] chars = new char[1024];
            int bytesReadTotal = 0;
            while (bytesReadTotal < contentLength)
            {
                var bytesRead = reader.Read(chars, 0, chars.Length);
                bytesReadTotal += bytesRead;
                if (bytesRead == 0)
                {
                    break;  // no more data available
                }
                requestBody.Append(chars, 0, bytesRead);
            }
        }
        Console.WriteLine($"Body: {requestBody.ToString()}");
        return requestBody.ToString();
    }

    // parse request body
    static (string Username, string Password) ParseUserData(string requestBody)
    {
        var parameters = requestBody.Split('&');
        var username = parameters[0].Split('=')[1];
        var password = parameters[0].Split('=')[1];
        return (username, password);
    }

    // registration logic
    static bool RegisterUser((string Username, string Password) userData)
    {
        if (registeredUsers.Any(u => u.Name == userData.Username))
        {
            return false;
        }
        else
        {
            registeredUsers.Add(new User(userData.Username, userData.Password));
            return true;
        }
    }

    // Login Logic
    static bool LoginUser((string Username, string Password) userData)
    {
        var user = registeredUsers.FirstOrDefault(u => u.Name == userData.Username && u.Password == userData.Password);
        return user != null;
    }
};