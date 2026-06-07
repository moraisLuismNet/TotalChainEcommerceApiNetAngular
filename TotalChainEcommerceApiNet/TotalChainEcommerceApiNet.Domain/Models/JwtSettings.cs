namespace TotalChainEcommerceApiNet.Domain.Models;

public class JwtSettings
{
    public string Key { get; set; } = string.Empty;
    public string Issuer { get; set; } = "TotalChainEcommerceApiNet";
    public string Audience { get; set; } = "TotalChainEcommerceApiNet";
    public int ExpirationHours { get; set; } = 24;
}
