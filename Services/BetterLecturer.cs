using System;

namespace Project.Services;

public class BetterLecturer : ILogin
{
    public string Username{get;}
    private string Password{get;}

    public BetterLecturer(string username, string pwd){
        Username = username;
        Password = pwd;

    }

    public bool Login(){
        Console.WriteLine($"Lecturer {Username} logs in");
        return true;
    }

/// implements interface:
    public void ParticipateInClass()
    {
        throw new NotImplementedException();
    }
}
