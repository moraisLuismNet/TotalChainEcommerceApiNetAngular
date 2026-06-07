namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ConfirmPaymentDTO
{
    public string SessionId { get; set; } = string.Empty;
}
