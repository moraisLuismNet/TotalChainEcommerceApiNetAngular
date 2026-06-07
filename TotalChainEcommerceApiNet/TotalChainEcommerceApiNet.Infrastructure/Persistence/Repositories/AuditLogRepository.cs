using Microsoft.EntityFrameworkCore;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Infrastructure.Persistence.DbContext;

namespace TotalChainEcommerceApiNet.Infrastructure.Persistence.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly TotalChainEcommerceApiNetContext _context;
    public AuditLogRepository(TotalChainEcommerceApiNetContext context) => _context = context;

    public async Task<IEnumerable<AuditLog>> GetAll() =>
        await _context.AuditLogs.OrderByDescending(a => a.ChangedAt).AsNoTracking().ToListAsync();

    public async Task<IEnumerable<AuditLog>> GetByEntity(string entityName, string entityId) =>
        await _context.AuditLogs.Where(a => a.EntityName == entityName && a.EntityId == entityId).OrderByDescending(a => a.ChangedAt).AsNoTracking().ToListAsync();

    public async Task Add(AuditLog auditLog) => await _context.AuditLogs.AddAsync(auditLog);
    public async Task Save() => await _context.SaveChangesAsync();
}
