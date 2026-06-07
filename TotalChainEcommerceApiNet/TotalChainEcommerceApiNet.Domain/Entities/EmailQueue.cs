namespace TotalChainEcommerceApiNet.Domain.Entities;

public record EmailQueue
{
    public int EmailQueueId { get; set; }
    public string ToEmail { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string EmailType { get; set; } = string.Empty;
    public DateTime ScheduledSendTime { get; set; }
    public DateTime? SentAt { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? OrderId { get; set; }
    public Order? Order { get; set; }
    public string? Metadata { get; set; }
}
