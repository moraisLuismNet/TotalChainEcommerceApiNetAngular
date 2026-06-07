namespace TotalChainEcommerceApiNet.Domain.Entities;

public record SubCategory
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public Category? Category { get; set; }
    public ICollection<Reference>? References { get; set; }
    public bool IsActive { get; set; }
}
