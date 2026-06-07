using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Infrastructure.Auth;

public class SecurityHelper
{
    private readonly IConfiguration _configuration;
    public SecurityHelper(IConfiguration configuration) => _configuration = configuration;

    public string GenerateJwtToken(dynamic user, List<string> roles)
    {
        var jwtKey = _configuration["JWTKey"] ?? throw new InvalidOperationException("JWT key not configured");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Email ?? string.Empty),
            new(ClaimTypes.Name, user.Email ?? string.Empty),
            new(ClaimTypes.Email, user.Email ?? string.Empty)
        };
        foreach (var role in roles) claims.Add(new Claim(ClaimTypes.Role, role));
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims), Expires = DateTime.UtcNow.AddHours(24),
            SigningCredentials = credentials, Issuer = "TotalChainEcommerceApiNet", Audience = "TotalChainEcommerceApiNet"
        };
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityTokenHandler().CreateToken(tokenDescriptor));
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var jwtKey = _configuration["JWTKey"];
            if (string.IsNullOrEmpty(jwtKey)) return null;
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            return tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true, ValidateAudience = true, ValidateLifetime = true, ValidateIssuerSigningKey = true,
                ValidIssuer = "TotalChainEcommerceApiNet", ValidAudience = "TotalChainEcommerceApiNet", IssuerSigningKey = key, ClockSkew = TimeSpan.Zero
            }, out _);
        }
        catch { return null; }
    }
}
