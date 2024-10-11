using System;
using Project.Server;
public class Router
{
    public HttpResponse Route(HttpRequest request)
    {
        // WELCOME
        if (request.Path == "/")
        {
            return new HttpResponse(200, "Welcome to the server!");
        } // REGISTER
        else if (request.Path == "/register")
        {
            if(request.Method == "POST"){
                //return Register();
                Console.Write("Here!");
            }
            return new HttpResponse(200, "User Registration page.");
        } // LOGIN
        else if(request.Path == "/login"){
            if(request.Method == "POST"){
                //return Login(request);
            }
            return new HttpResponse(200, "User Login Page");
        }
        else
        {
            // Gib den Statuscode als Ganzzahl an
            return new HttpResponse(404, "Page not found.");
        }
    }
}
