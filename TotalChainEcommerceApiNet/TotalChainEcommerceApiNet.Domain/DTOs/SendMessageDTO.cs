using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class SendMessageDTO
{
    [Required]
    public int OrderId { get; set; }

    [Required]
    public string PhoneNumber { get; set; } = string.Empty;

    [Required]
    public string CustomerName { get; set; } = string.Empty;
}
