namespace TotalChainEcommerceApiNet.Domain.Entities;

public record Category
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public ICollection<SubCategory> SubCategories { get; set; } = new List<SubCategory>();
}
