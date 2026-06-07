using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ReferenceUpdateDTO
{
    [Required(ErrorMessage = "The reference name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "The reference name must be between 2 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "The subcategory ID is required")]
    public string SubCategoryId { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;
}
