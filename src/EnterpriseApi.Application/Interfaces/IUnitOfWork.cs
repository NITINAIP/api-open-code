using EnterpriseApi.Application.Interfaces.Repositories;

namespace EnterpriseApi.Application.Interfaces;

/// <summary>
/// Unit of work interface for coordinating transactions and repositories.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>Gets the product repository.</summary>
    IProductRepository Products { get; }

    /// <summary>Gets the audit log repository.</summary>
    IAuditLogRepository AuditLogs { get; }

    /// <summary>Begins a database transaction.</summary>
    Task BeginTransactionAsync();

    /// <summary>Commits the current transaction.</summary>
    Task CommitAsync();

    /// <summary>Rollbacks the current transaction.</summary>
    Task RollbackAsync();
}
