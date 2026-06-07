using TotalChainEcommerceApiNet.Domain.DTOs;

namespace TotalChainEcommerceApiNet.Application.Interfaces;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogDTO>> GetAll();
    Task<IEnumerable<AuditLogDTO>> GetByEntity(string entityName, string entityId);
}
