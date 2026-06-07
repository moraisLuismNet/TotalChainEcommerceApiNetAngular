namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ReferenceDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SubCategoryId { get; set; } = string.Empty;
    public string? SubCategoryName { get; set; }
    public string? CategoryName { get; set; }
    public int ProductCount { get; set; }
    public bool IsActive { get; set; }
}
