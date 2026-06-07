using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record OrderCreateDTO
{
    [Required(ErrorMessage = "Payment method is required")]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = null!;
}
