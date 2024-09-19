using System;

namespace Project;

public class User
{
    private string username;
    private string password;

    public string Password{
        get{return password;}
        set{
            // check for changes
            password = value;
        }
    }

    public int Age{get; private set;} = 25;

    # region Constructors
public User(string username, string password){
        this.username = username;
        this.password = password;
    }
    #endregion

    # region Operations
    public void SetNewPassword(string newPassword){
        this.password = newPassword;
    }
    #endregion
}
