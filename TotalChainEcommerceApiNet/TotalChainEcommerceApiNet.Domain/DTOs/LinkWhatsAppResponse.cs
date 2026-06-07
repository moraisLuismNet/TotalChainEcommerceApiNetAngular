namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class LinkWhatsAppResponse
{
    public string Status { get; set; } = string.Empty;
    public string? QrImage { get; set; }
    public string? Phone { get; set; }
}
