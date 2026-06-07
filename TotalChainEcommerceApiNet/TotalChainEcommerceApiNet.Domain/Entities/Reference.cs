namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Reference
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SubCategoryId { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public SubCategory SubCategory { get; set; } = null!;
    public ICollection<Product> Products { get; set; } = new List<Product>();
}
