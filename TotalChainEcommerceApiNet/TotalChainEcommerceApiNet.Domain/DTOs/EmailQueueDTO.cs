using System.ComponentModel.DataAnnotations;

namespace TotalChainEcommerceApiNet.Domain.DTOs;

public record EmailQueueDTO
{
    public int EmailQueueId { get; set; }

    [Required]
    [EmailAddress]
    [StringLength(255)]
    public string ToEmail { get; set; } = string.Empty;

    [Required]
    [StringLength(255)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string EmailType { get; set; } = string.Empty;

    [Required]
    public DateTime ScheduledSendTime { get; set; }

    public DateTime? SentAt { get; set; }

    [StringLength(1000)]
    public string? ErrorMessage { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? OrderId { get; set; }

    public string? Metadata { get; set; }
}
