using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record CartItemUpdateDTO
{
    [Required(ErrorMessage = "Product ID is required")]
    public string ProductId { get; set; } = string.Empty;

    [Range(1, 999, ErrorMessage = "Amount must be between 1 and 999")]
    public int Amount { get; set; }
}
