namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ProductDTO
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageProduct { get; set; }
    public string ReferenceId { get; set; } = string.Empty;
    public string? ReferenceName { get; set; }
    public string? SubCategoryName { get; set; }
    public string? CategoryName { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal CostPrice { get; set; }
    public int MinStock { get; set; }
    public int TotalStock { get; set; }
    public bool IsActive { get; set; }
}
