using System.Text.Json.Serialization;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class QrResponse
{
    [JsonPropertyName("qrCode")]
    public string? QrCode { get; set; }

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}
