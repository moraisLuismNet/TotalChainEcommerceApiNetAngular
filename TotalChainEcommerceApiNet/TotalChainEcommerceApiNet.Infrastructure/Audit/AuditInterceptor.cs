using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Json;
using TotalChainEcommerceApiNet.Domain.Entities;
using TotalChainEcommerceApiNet.Domain.Enums;

namespace TotalChainEcommerceApiNet.Infrastructure.Audit;

public class AuditInterceptor : SaveChangesInterceptor
{
    private readonly string _currentUser;

    public AuditInterceptor(string currentUser = "system")
    {
        _currentUser = currentUser;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        var context = eventData.Context;
        if (context == null) return base.SavingChanges(eventData, result);

        var auditEntries = new List<AuditLog>();
        var now = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged) continue;
            if (entry.Entity is AuditLog) continue;

            var auditLog = new AuditLog
            {
                EntityName = entry.Entity.GetType().Name,
                Action = MapAction(entry.State),
                ChangedBy = _currentUser,
                ChangedAt = now,
            };

            switch (entry.State)
            {
                case EntityState.Added:
                    auditLog.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                case EntityState.Modified:
                    auditLog.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    auditLog.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                case EntityState.Deleted:
                    auditLog.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    break;
            }

            var pk = entry.Metadata.FindPrimaryKey();
            if (pk != null)
                auditLog.EntityId = string.Join(",", pk.Properties.Select(p => entry.CurrentValues[p]));

            auditEntries.Add(auditLog);
        }

        if (auditEntries.Any())
        {
            context.Set<AuditLog>().AddRange(auditEntries);
        }

        return base.SavingChanges(eventData, result);
    }

    public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        if (context == null) return await base.SavingChangesAsync(eventData, result, cancellationToken);

        var auditEntries = new List<AuditLog>();
        var now = DateTime.UtcNow;

        foreach (var entry in context.ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Detached || entry.State == EntityState.Unchanged) continue;
            if (entry.Entity is AuditLog) continue;

            var auditLog = new AuditLog
            {
                EntityName = entry.Entity.GetType().Name,
                Action = MapAction(entry.State),
                ChangedBy = _currentUser,
                ChangedAt = now,
            };

            switch (entry.State)
            {
                case EntityState.Added:
                    auditLog.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                case EntityState.Modified:
                    auditLog.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    auditLog.NewValues = JsonSerializer.Serialize(entry.CurrentValues.ToObject());
                    break;
                case EntityState.Deleted:
                    auditLog.OldValues = JsonSerializer.Serialize(entry.OriginalValues.ToObject());
                    break;
            }

            var pk = entry.Metadata.FindPrimaryKey();
            if (pk != null)
                auditLog.EntityId = string.Join(",", pk.Properties.Select(p => entry.CurrentValues[p]));

            auditEntries.Add(auditLog);
        }

        if (auditEntries.Any())
        {
            await context.Set<AuditLog>().AddRangeAsync(auditEntries, cancellationToken);
        }

        return await base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static AuditAction MapAction(EntityState state) => state switch
    {
        EntityState.Added => AuditAction.Added,
        EntityState.Modified => AuditAction.Modified,
        EntityState.Deleted => AuditAction.Deleted,
        _ => AuditAction.Modified,
    };
}
