using Domain.Entities;

namespace Tests.Data;

public static class UserData
{
    public static User FirstUser()
    {
        return User.Create(
            $"user{Guid.NewGuid()}@test.com",  
            BCrypt.Net.BCrypt.HashPassword("password123"),
            "John Test");
    }

    public static User SecondUser()
    {
        return User.Create(
            $"user{Guid.NewGuid()}@test.com",  
            BCrypt.Net.BCrypt.HashPassword("password123"),
            "Jane Test");
    }

    public static User ThirdUser()
    {
        return User.Create(
            $"user{Guid.NewGuid()}@test.com", 
            BCrypt.Net.BCrypt.HashPassword("password123"),
            "Bob Test");
    }
}