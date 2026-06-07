using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record SubCategoryUpdateDTO
{
    [Required(ErrorMessage = "The subcategory name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "The subcategory name must be between 2 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "The category ID is required")]
    public string CategoryId { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
