using System;

namespace Project.Notes;

public class Group : User
{
    private List<User> members = new List<User>();

    public Group(string name, string pwd) : base(name, pwd){}

# region Operations
    public void AddMember(User user){
        members.Add(user);
    }
    public User GetMember(int number){
        return members[number];
    }
#endregion

}
