using TotalChainEcommerceApiNet.Domain.Enums;

namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Kardex
{
    public int Id { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public MovementType MovementType { get; set; }
    public int Quantity { get; set; }
    public int StockBefore { get; set; }
    public int StockAfter { get; set; }
    public Product Product { get; set; } = null!;
}
