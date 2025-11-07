using TechnicalTest_Backend.Application.Contracts.Persistence;
using TechnicalTest_Backend.Domain.Models.Auth;

namespace TechnicalTest_Backend.Domain.Persistence;

public class AuthDao : IAuthDao
{
    private List<User> users = new List<User>
    {
        new User
        {
            Username = "userTest",
            Password = "userPassword"
        },
        new User
        {
            Username = "JhonDoe",
            Password = "JhonDoePassword"
        },
    };
    
    public User? GetUserByUsername(string username)
    {
        return users.Find(u => u.Username.Equals(username));
    }
}