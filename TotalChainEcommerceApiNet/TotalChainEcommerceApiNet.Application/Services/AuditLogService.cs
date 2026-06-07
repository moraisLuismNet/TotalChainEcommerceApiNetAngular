using TotalChainEcommerceApiNet.Domain.DTOs;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Interfaces;
using TotalChainEcommerceApiNet.Application.Interfaces;

namespace TotalChainEcommerceApiNet.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _repository;

    public AuditLogService(IAuditLogRepository repository) => _repository = repository;

    public async Task<IEnumerable<AuditLogDTO>> GetAll()
    {
        var logs = await _repository.GetAll();
        return logs.Select(ToDTO);
    }

    public async Task<IEnumerable<AuditLogDTO>> GetByEntity(string entityName, string entityId)
    {
        var logs = await _repository.GetByEntity(entityName, entityId);
        return logs.Select(ToDTO);
    }

    private static AuditLogDTO ToDTO(AuditLog a) => new()
    {
        Id = a.Id,
        EntityName = a.EntityName,
        EntityId = a.EntityId,
        Action = a.Action.ToString(),
        OldValues = a.OldValues,
        NewValues = a.NewValues,
        ChangedBy = a.ChangedBy,
        ChangedAt = a.ChangedAt,
    };
}
