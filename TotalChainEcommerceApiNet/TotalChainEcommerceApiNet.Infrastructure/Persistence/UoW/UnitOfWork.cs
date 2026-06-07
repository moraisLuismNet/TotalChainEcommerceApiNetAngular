using TotalChainEcommerceApiNet.Domain.Interfaces;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.UoW;

public class UnitOfWork : IUnitOfWork
{
    public INotificationQueueRepository NotificationQueues { get; }
    private readonly DbContext.TotalChainEcommerceApiNetContext _context;

    public UnitOfWork(DbContext.TotalChainEcommerceApiNetContext context, INotificationQueueRepository notificationQueueRepository)
    {
        _context = context;
        NotificationQueues = notificationQueueRepository;
    }

    public async Task CompleteAsync() => await _context.SaveChangesAsync();
}
