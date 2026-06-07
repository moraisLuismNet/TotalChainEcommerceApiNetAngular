using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.Models;

namespace TotalChainEcommerceApiNet.Application.Services;

public class TokenService : ITokenService
{
    private readonly IUserRepository _userRepository;
    private readonly JwtSettings _jwtSettings;

    public TokenService(IUserRepository userRepository, IOptions<JwtSettings> jwtSettings)
    {
        _userRepository = userRepository;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<LoginResponseDTO> GenerateToken(UserLoginDTO user)
    {
        var userFromDb = await _userRepository.GetUserByEmail(user.Email);
        if (userFromDb == null) return null!;

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userFromDb.Email),
            new(ClaimTypes.Name, userFromDb.Email),
            new(ClaimTypes.Email, userFromDb.Email),
            new(ClaimTypes.Role, userFromDb.Role)
        };

        var expiration = DateTime.UtcNow.AddHours(_jwtSettings.ExpirationHours);
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials
        );

        return new LoginResponseDTO
        {
            Token = new JwtSecurityTokenHandler().WriteToken(token),
            User = new UserDTO { Email = userFromDb.Email, Role = userFromDb.Role, CartId = userFromDb.CartId, Address = userFromDb.Address, PhoneNumber = userFromDb.PhoneNumber },
            Expiration = expiration
        };
    }

    public bool ValidateToken(string token)
    {
        try
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
            new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = _jwtSettings.Issuer,
                ValidAudience = _jwtSettings.Audience,
                IssuerSigningKey = key,
                ClockSkew = TimeSpan.Zero
            }, out _);
            return true;
        }
        catch { return false; }
    }

    public string? GetUserEmailFromToken(string token)
    {
        try
        {
            var principal = ValidateToken(token) ? new JwtSecurityTokenHandler().ReadJwtToken(token) : null;
            return principal?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
        }
        catch { return null; }
    }
}
