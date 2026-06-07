namespace TotalChainEcommerceApiNet.Domain.Models;

public class AppSettings
{
    public string ApplicationName { get; set; } = "TotalChainEcommerceApiNet";
    public string Version { get; set; } = "1.0.0";
    public bool EnableDetailedErrors { get; set; }
    public int DefaultPageSize { get; set; } = 20;
    public int MaxPageSize { get; set; } = 100;
}
