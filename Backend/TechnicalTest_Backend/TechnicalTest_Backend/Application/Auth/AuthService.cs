using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TechnicalTest_Backend.Application.Contracts.Persistence;
using TechnicalTest_Backend.Application.Contracts.Services;
using TechnicalTest_Backend.Domain.Models.Auth;

namespace TechnicalTest_Backend.Application.Auth;

public class AuthService : IAuthService
{
    private readonly IConfiguration _configuration;
    private readonly IAuthDao _authDao;

    public AuthService(IConfiguration configuration, IAuthDao authDao)
    {
        _configuration = configuration;
        _authDao = authDao;
    }

    public string Login(string username, string password)
    {
        User? user = _authDao.GetUserByUsername(username);
        if (username.Equals(user?.Username) && password.Equals(user?.Password))
        {
            return GenerateJwtToken(username, "user");
        }
        throw new Exception("User not found");
    }
    
    public string GenerateJwtToken(string username, string role)
    {
        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, username),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim(ClaimTypes.Role, role) 
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(Int32.Parse(_configuration["Jwt:TokenExpirationMinutes"])),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    
}