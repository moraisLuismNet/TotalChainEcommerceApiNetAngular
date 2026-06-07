using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public static class NotificationQueueExtensions
{
    public static WhatsAppMessageDTO ToDTO(this NotificationQueue n) => new()
    {
        Id = n.NotificationQueueId,
        PhoneNumber = n.PhoneNumber,
        Message = n.Message,
        OrderId = n.OrderId,
        Status = n.Status.ToString(),
        RetryCount = n.RetryCount,
        ErrorMessage = n.ErrorMessage,
        CreatedAt = n.CreatedAt,
        SentAt = n.SentAt,
        ScheduledAt = n.ScheduledAt
    };

    public static IEnumerable<WhatsAppMessageDTO> ToDTO(this IEnumerable<NotificationQueue> notifications) =>
        notifications.Select(ToDTO);
}
