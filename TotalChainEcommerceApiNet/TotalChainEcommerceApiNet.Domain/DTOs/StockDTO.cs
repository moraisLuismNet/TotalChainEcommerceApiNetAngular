namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record StockDTO
{
    public string Id { get; set; } = string.Empty;
    public string ProductId { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? ProductCode { get; set; }
    public int Quantity { get; set; }
    public string Warehouse { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime? UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
