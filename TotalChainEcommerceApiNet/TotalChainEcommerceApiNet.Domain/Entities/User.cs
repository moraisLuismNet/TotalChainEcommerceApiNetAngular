namespace TotalChainEcommerceApiNet.Domain.Entities;

public record User
{
    public string Email { get; set; } = null!;
    public string Name { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string Role { get; set; } = "User";
    public byte[]? Salt { get; set; }
    public string? Address { get; set; }
    public string? PhoneNumber { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
