using System;

namespace Project;

public class Student : User
{
    public int Semester{get; private set;}
    public int Group{get; private set;}

    public Student(string username, string password, int sem, int grp) : base(username, password){
        Semester = sem;
        Group = grp;
    }

}
