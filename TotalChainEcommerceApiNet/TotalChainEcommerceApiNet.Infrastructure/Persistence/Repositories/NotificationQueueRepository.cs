using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class NotificationQueueRepository : INotificationQueueRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public NotificationQueueRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<NotificationQueue?> GetById(string id) =>
        await _context.NotificationQueues.FindAsync(int.Parse(id));

    public async Task Add(NotificationQueue notification) =>
        await _context.NotificationQueues.AddAsync(notification);

    public void Update(NotificationQueue notification) =>
        _context.NotificationQueues.Update(notification);

    public void Delete(NotificationQueue notification) =>
        _context.NotificationQueues.Remove(notification);

    public async Task Save() =>
        await _context.SaveChangesAsync();

    public async Task AddAsync(NotificationQueue notification) =>
        await _context.NotificationQueues.AddAsync(notification);

    public Task UpdateAsync(NotificationQueue notification)
    {
        _context.NotificationQueues.Update(notification);
        return Task.CompletedTask;
    }

    public async Task<IEnumerable<NotificationQueue>> GetAllAsync() =>
        await _context.NotificationQueues.OrderByDescending(n => n.CreatedAt).ToListAsync();

    public async Task<IEnumerable<NotificationQueue>> GetByUserEmailAsync(string userEmail) =>
        await _context.NotificationQueues
            .Include(n => n.Order)
            .Where(n => n.Order != null && n.Order.UserEmail == userEmail)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<NotificationQueue>> GetScheduledReadyAsync() =>
        await _context.NotificationQueues
            .Where(n => n.Status == QueueStatus.Pending && n.ScheduledAt <= DateTime.UtcNow)
            .OrderBy(n => n.ScheduledAt)
            .ToListAsync();

    public async Task<IEnumerable<NotificationQueue>> GetPendingAsync() =>
        await _context.NotificationQueues
            .Where(n => n.Status == QueueStatus.Pending)
            .OrderBy(n => n.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<NotificationQueue>> GetByOrderIdAsync(int orderId) =>
        await _context.NotificationQueues
            .Where(n => n.OrderId == orderId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();
}
