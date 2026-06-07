namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record CategoryDTO
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
    public int SubCategoryCount { get; set; }
}
