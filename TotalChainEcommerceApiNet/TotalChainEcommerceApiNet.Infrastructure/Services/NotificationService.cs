using Microsoft.Extensions.Logging;
using TotalChainEcommerceApiNet.Application.Interfaces;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.Infrastructure.Services;

public class NotificationService : INotificationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IWhatsAppProvider _whatsAppProvider;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(IUnitOfWork unitOfWork, IWhatsAppProvider whatsAppProvider, ILogger<NotificationService> logger)
    {
        _unitOfWork = unitOfWork;
        _whatsAppProvider = whatsAppProvider;
        _logger = logger;
    }

    public async Task ScheduleDeliveryNotificationAsync(int orderId, string phoneNumber, string customerName)
    {
        var messages = new (string message, int delayMinutes)[]
        {
            ($"Hello {customerName}, your order #{orderId} has left for its destination.", 0),
            ($"Hello {customerName}, your order #{orderId} It will be at your address soon.", 1),
            ($"Hello {customerName}, your order #{orderId} has arrived.", 2)
        };

        foreach (var (msg, delay) in messages)
        {
            var notification = new NotificationQueue
            {
                OrderId = orderId,
                PhoneNumber = phoneNumber,
                Message = msg,
                ScheduledAt = DateTime.UtcNow.AddMinutes(delay),
                Status = QueueStatus.Pending
            };

            await _unitOfWork.NotificationQueues.Add(notification);
        }

        await _unitOfWork.CompleteAsync();

        _logger.LogInformation("3 delivery notifications scheduled for order {OrderId} (0, 1, 2 min)", orderId);
    }

    public async Task ProcessPendingAsync()
    {
        var ready = await _unitOfWork.NotificationQueues.GetScheduledReadyAsync();

        foreach (var notification in ready)
        {
            try
            {
                await _whatsAppProvider.SendTextAsync(notification.PhoneNumber, notification.Message);
                notification.Status = QueueStatus.Sent;
                notification.SentAt = DateTime.UtcNow;
                _logger.LogInformation("WhatsApp notification sent to {Phone} for order {OrderId}",
                    notification.PhoneNumber, notification.OrderId);
            }
            catch (Exception ex)
            {
                notification.RetryCount++;
                notification.ErrorMessage = ex.Message;
                if (notification.RetryCount >= 3)
                    notification.Status = QueueStatus.Failed;
                _logger.LogError(ex, "Failed to send WhatsApp notification to {Phone}", notification.PhoneNumber);
            }

            _unitOfWork.NotificationQueues.Update(notification);
        }

        await _unitOfWork.CompleteAsync();
    }
}
