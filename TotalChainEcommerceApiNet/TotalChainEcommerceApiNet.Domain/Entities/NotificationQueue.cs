using TotalChainEcommerceApiNet.Domain.Enums;

namespace TotalChainEcommerceApiNet.Domain.Entities;

public record NotificationQueue
{
    public int NotificationQueueId { get; set; }
    public string PhoneNumber { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public QueueStatus Status { get; set; } = QueueStatus.Pending;
    public int RetryCount { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? SentAt { get; set; }
    public DateTime ScheduledAt { get; set; }
}
