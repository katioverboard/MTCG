using System;

namespace Project;

public class User
{
    private string name;
    private string pwd;

    public string Name{get; private set;}

    public string Password{
        get{return pwd;}
        set{
            // check for changes
            pwd = value;
        }
    }

    public int Age{get; private set;} = 25;

    # region Constructors
public User(string username, string password){
        this.name = username;
        this.pwd = password;
    }
    #endregion

    # region Operations
    public void SetNewPassword(string newPassword){
        this.pwd = newPassword;
    }
    #endregion
}
