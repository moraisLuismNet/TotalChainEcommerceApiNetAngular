namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record OrderDetailDTO
{
    public int IdOrderDetail { get; set; }
    public int OrderId { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal Total { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public ProductDTO? Product { get; set; }
}
