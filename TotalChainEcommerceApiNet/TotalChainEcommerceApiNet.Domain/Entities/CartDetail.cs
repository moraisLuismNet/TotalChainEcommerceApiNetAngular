namespace TotalChainEcommerceApiNet.Domain.Entities;

public record CartDetail
{
    public int IdCartDetail { get; set; }
    public int CartId { get; set; }
    public Cart Cart { get; set; } = null!;
    public string ProductId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal Total => Amount * Price;
}
