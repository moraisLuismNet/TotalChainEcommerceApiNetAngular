namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record KardexMovementDTO
{
    public string ProductId { get; set; } = string.Empty;
    public int Quantity { get; set; }
}
