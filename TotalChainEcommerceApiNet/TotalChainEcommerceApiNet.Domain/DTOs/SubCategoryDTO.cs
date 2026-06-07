namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record SubCategoryDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CategoryId { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public int ReferenceCount { get; set; }
    public bool IsActive { get; set; }
}
