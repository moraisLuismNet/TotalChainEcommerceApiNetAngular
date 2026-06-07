namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record KardexDTO
{
    public int Id { get; set; }
    public string ProductId { get; set; } = string.Empty;
    public string? ProductName { get; set; }
    public string? ProductCode { get; set; }
    public DateTime Date { get; set; }
    public string MovementType { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public int StockBefore { get; set; }
    public int StockAfter { get; set; }
}
