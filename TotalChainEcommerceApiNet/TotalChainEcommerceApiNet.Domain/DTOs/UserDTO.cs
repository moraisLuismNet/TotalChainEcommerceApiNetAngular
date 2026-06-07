namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record UserDTO
{
    public string Email { get; set; } = null!;
    public string? Name { get; set; }
    public string Role { get; set; } = null!;
    public int CartId { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
}
