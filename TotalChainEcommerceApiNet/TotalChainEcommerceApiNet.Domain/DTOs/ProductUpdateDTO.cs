using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ProductUpdateDTO
{
    [Required(ErrorMessage = "The product code is required")]
    [StringLength(100, MinimumLength = 1)]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "The product name is required")]
    [StringLength(200, MinimumLength = 2)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public string? ImageProduct { get; set; }

    [Required(ErrorMessage = "The reference ID is required")]
    public string ReferenceId { get; set; } = string.Empty;

    [Range(0, 999999.99)]
    public decimal UnitPrice { get; set; }

    [Range(0, 999999.99)]
    public decimal CostPrice { get; set; }

    [Range(0, 999999)]
    public int MinStock { get; set; } = 5;

    [Range(0, 999999)]
    public int Stock { get; set; }

    public bool IsActive { get; set; } = true;
}
