namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record CartDetailDTO
{
    public int IdCartDetail { get; set; }
    public int CartId { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public int Amount { get; set; }
    public decimal Price { get; set; }
    public decimal Total { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public int Stock { get; set; }
    public ProductDTO? Product { get; set; }
}
