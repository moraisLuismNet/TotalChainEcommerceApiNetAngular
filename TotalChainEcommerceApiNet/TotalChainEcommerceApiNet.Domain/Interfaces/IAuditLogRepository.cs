using TotalChainEcommerceApiNet.Domain.Entities;

namespace TotalChainEcommerceApiNet.Domain.Interfaces;

public interface IAuditLogRepository
{
    Task<IEnumerable<AuditLog>> GetAll();
    Task<IEnumerable<AuditLog>> GetByEntity(string entityName, string entityId);
    Task Add(AuditLog auditLog);
    Task Save();
}
