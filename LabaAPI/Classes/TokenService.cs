using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;

namespace LabaAPI.Classes;

public class TokenService
{
    private readonly ManagerObject<Config> _configManager;
    private readonly Config _config;
    private readonly Dictionary<string, string> _refreshTokens = new();

    public TokenService(ManagerObject<Config> configManager)
    {
        _configManager = configManager;
        _config = _configManager.Obj ?? new Config();
    }

    public string GenerateAccessToken(string username)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.UTF8.GetBytes(_config.JwtKey);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([new Claim(ClaimTypes.Name, username)]),
            Expires = DateTime.UtcNow.AddMinutes(5),
            Issuer = _config.JwtIssuer,
            Audience = _config.JwtAudience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken(string username)
    {
        var refreshToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        _refreshTokens[refreshToken] = username;
        return refreshToken;
    }

    public string? GetUsernameFromRefreshToken(string refreshToken)
    {
        return _refreshTokens.GetValueOrDefault(refreshToken);
    }
}