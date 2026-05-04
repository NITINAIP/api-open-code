using System.Data;
using EnterpriseApi.Application.Interfaces;
using EnterpriseApi.Application.Interfaces.Repositories;
using EnterpriseApi.Infrastructure.Data.Repositories;

namespace EnterpriseApi.Infrastructure.Data;

/// <summary>
/// Unit of work implementation for coordinating transactions and repositories.
/// </summary>
public class UnitOfWork(IDbConnectionFactory connectionFactory) : IUnitOfWork
{
    private IDbConnection? _connection;
    private IDbTransaction? _transaction;
    private IProductRepository? _products;
    private IAuditLogRepository? _auditLogs;
    private bool _disposed;

    /// <summary>Gets the product repository.</summary>
    public IProductRepository Products => _products ??= new ProductRepository(GetConnection(), GetTransaction());

    /// <summary>Gets the audit log repository.</summary>
    public IAuditLogRepository AuditLogs => _auditLogs ??= new AuditLogRepository(GetConnection(), GetTransaction());

    /// <summary>Begins a database transaction.</summary>
    public async Task BeginTransactionAsync()
    {
        var connection = await connectionFactory.CreateConnectionAsync();
        _connection = connection;
        _transaction = connection.BeginTransaction();
    }

    /// <summary>Commits the current transaction.</summary>
    public Task CommitAsync()
    {
        _transaction?.Commit();
        return Task.CompletedTask;
    }

    /// <summary>Rollbacks the current transaction.</summary>
    public Task RollbackAsync()
    {
        _transaction?.Rollback();
        return Task.CompletedTask;
    }

    /// <summary>Gets the current connection.</summary>
    private IDbConnection GetConnection()
    {
        return _connection ?? throw new InvalidOperationException("Transaction not started. Call BeginTransactionAsync first.");
    }

    /// <summary>Gets the current transaction.</summary>
    private IDbTransaction? GetTransaction()
    {
        return _transaction;
    }

    /// <summary>Disposes the unit of work.</summary>
    public void Dispose()
    {
        if (_disposed) return;
        _transaction?.Dispose();
        _connection?.Dispose();
        _disposed = true;
    }
}
