using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record CategoryUpdateDTO
{
    [Required(ErrorMessage = "The category name is required")]
    [StringLength(200, MinimumLength = 2, ErrorMessage = "The category name must be between 2 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "The description cannot exceed 500 characters")]
    public string? Description { get; set; }

    public bool IsActive { get; set; } = true;
}
