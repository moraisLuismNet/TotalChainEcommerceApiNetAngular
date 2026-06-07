namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record CartDTO
{
    public int IdCart { get; set; }
    public string UserEmail { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public bool Enabled { get; set; }
    public List<CartDetailDTO> CartDetails { get; set; } = new();
}
