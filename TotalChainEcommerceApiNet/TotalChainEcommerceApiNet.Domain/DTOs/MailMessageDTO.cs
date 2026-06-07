namespace TotalChainEcommerceApiNet.Domain.DTOs;

public class MailMessageDTO
{
    public int Id { get; set; }
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string EmailType { get; set; } = string.Empty;
    public DateTime ScheduledSendTime { get; set; }
    public DateTime? SentAt { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? OrderId { get; set; }
    public string? Metadata { get; set; }
}
