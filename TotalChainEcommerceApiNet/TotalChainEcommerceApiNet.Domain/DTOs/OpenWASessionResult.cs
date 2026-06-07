namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class OpenWASessionResult
{
    public bool Success { get; set; }
    public string? SessionId { get; set; }
    public string? QrCode { get; set; }
    public string? QrImage { get; set; }
    public string? ErrorMessage { get; set; }
}
