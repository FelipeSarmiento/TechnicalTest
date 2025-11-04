using TechnicalTest_Backend.Domain.Models;
using TechnicalTest_Backend.Domain.Models.Auth;

namespace TechnicalTest_Backend.Application.Contracts.Persistence;

public interface IAuthDao
{
    public User? GetUserByUsername(string username);
}