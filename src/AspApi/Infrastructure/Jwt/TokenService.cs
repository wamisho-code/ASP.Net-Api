using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AspApi.Dto;
using AspApi.Model;
using Microsoft.IdentityModel.Tokens;

namespace AspApi.Services;

public class TokenService:ITokenService
{
    private readonly IConfiguration _configuration;

    public TokenService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    public LoginResponseDto GenerateToken(User user)
    {
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;
        var secretKey = _configuration["Jwt:SecretKey"]!;
        var expirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"]!);
        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.FullName),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role.ToString())

        };
        var expiresAt = DateTime.UtcNow.AddMinutes(
            expirationMinutes
        );
        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiresAt,
            signingCredentials: credentials
        );
        var accessToken = new JwtSecurityTokenHandler()
            .WriteToken(token);
        return new LoginResponseDto
        {
            AccessToken = accessToken,
            TokenType = "Bearer",
            ExpiresAt = expiresAt,
        };
    }
}