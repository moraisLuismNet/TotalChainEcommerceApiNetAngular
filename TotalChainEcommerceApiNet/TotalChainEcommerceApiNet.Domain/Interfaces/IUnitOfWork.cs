using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IUnitOfWork
{
    INotificationQueueRepository NotificationQueues { get; }
    Task CompleteAsync();
}
