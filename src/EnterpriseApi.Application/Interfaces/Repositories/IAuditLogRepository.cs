using EnterpriseApi.Domain.Entities;

namespace EnterpriseApi.Application.Interfaces.Repositories;

/// <summary>
/// Repository interface for AuditLog entity operations.
/// </summary>
public interface IAuditLogRepository
{
    /// <summary>Inserts a new audit log entry.</summary>
    Task InsertAsync(AuditLog auditLog, CancellationToken ct = default);
}
