namespace TotalChainEcommerceApiNet.Domain.Entities;

public record OrderDetail
{
    public int IdOrderDetail { get; set; }
    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
    public string ProductId { get; set; } = string.Empty;
    public Product Product { get; set; } = null!;
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal Total => Amount * Price;
}
