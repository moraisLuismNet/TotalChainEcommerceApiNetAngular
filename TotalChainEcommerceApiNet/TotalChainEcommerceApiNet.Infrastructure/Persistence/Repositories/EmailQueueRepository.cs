using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class EmailQueueRepository : IEmailQueueRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public EmailQueueRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<EmailQueue>> GetAll() =>
        await _context.EmailQueues.OrderBy(e => e.CreatedAt).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<EmailQueue>> GetByRecipientEmailAsync(string email) =>
        await _context.EmailQueues.Where(e => e.ToEmail == email).OrderByDescending(e => e.CreatedAt).AsNoTracking().ToListAsync();

    public async Task<EmailQueue?> GetById(int id) =>
        await _context.EmailQueues.FindAsync(id);

    public async Task Add(EmailQueue entity) => await _context.EmailQueues.AddAsync(entity);
    public void Update(EmailQueue entity) => _context.EmailQueues.Update(entity);
    public void Delete(EmailQueue entity) => _context.EmailQueues.Remove(entity);
    public async Task Save() => await _context.SaveChangesAsync();
}
