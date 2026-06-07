namespace TotalChainEcommerceApiNet.Domain.Models;

public class DatabaseSettings
{
    public string Provider { get; set; } = string.Empty;
    public ConnectionStrings ConnectionStrings { get; set; } = null!;
}

public class ConnectionStrings
{
    public string SqlServer { get; set; } = string.Empty;
    public string MySQL { get; set; } = string.Empty;
    public string PostgreSQL { get; set; } = string.Empty;
    public string SQLite { get; set; } = string.Empty;
    public string MongoDB { get; set; } = string.Empty;
}
