namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Product
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageProduct { get; set; } = "https://imgur.com/Zemqvh3.png";
    public string ReferenceId { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public int MinStock { get; set; } = 5;
    public bool IsActive { get; set; } = true;
    public Reference Reference { get; set; } = null!;
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<Kardex> Kardexes { get; set; } = new List<Kardex>();
}
