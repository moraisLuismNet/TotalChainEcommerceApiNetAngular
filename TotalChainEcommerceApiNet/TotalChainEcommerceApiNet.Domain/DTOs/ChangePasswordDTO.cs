using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record ChangePasswordDTO
{
    [Required(ErrorMessage = "Current password is required")]
    public string CurrentPassword { get; set; } = null!;

    [Required(ErrorMessage = "New password is required")]
    [StringLength(100, MinimumLength = 8)]
    public string NewPassword { get; set; } = null!;

    [Compare("NewPassword", ErrorMessage = "Passwords do not match")]
    public string ConfirmNewPassword { get; set; } = null!;
}
