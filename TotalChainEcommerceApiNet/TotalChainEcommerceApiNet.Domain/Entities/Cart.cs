namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Cart
{
    public int IdCart { get; set; }
    public string UserEmail { get; set; } = null!;
    public User User { get; set; } = null!;
    public decimal TotalPrice { get; set; }
    public bool Enabled { get; set; } = true;
    public ICollection<CartDetail> CartDetails { get; set; } = new List<CartDetail>();
}
