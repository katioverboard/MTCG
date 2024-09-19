using System;

namespace Project.Services;

public interface ILogin
{

    public interface ILogin{
        public string Password {get; set;}
        public bool Login();
        public bool Logout();
    }
    void ParticipateInClass();

}

// betterGroup.GetMember(1)?.SubmitsHandIn() // only submit if not nulls