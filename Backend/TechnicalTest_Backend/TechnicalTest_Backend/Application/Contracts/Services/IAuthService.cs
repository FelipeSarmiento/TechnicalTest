namespace TechnicalTest_Backend.Application.Contracts.Services;

public interface IAuthService
{
    public string GenerateJwtToken(string username, string role);
    public string Login(string username, string password);
}