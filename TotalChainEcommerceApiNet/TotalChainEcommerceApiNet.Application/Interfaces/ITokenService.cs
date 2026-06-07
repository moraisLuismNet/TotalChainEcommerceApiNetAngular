using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface ITokenService
{
    Task<LoginResponseDTO> GenerateToken(UserLoginDTO user);
    bool ValidateToken(string token);
    string? GetUserEmailFromToken(string token);
}
