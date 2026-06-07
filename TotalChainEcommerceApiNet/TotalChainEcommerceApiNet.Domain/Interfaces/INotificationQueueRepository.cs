using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface INotificationQueueRepository : IRepository<NotificationQueue>
{
    Task<IEnumerable<NotificationQueue>> GetAllAsync();
    Task<IEnumerable<NotificationQueue>> GetByUserEmailAsync(string userEmail);
    Task<IEnumerable<NotificationQueue>> GetPendingAsync();
    Task<IEnumerable<NotificationQueue>> GetScheduledReadyAsync();
    Task<IEnumerable<NotificationQueue>> GetByOrderIdAsync(int orderId);
}
