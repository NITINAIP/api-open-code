using System.Data;
using Dapper;
using EnterpriseApi.Application.Interfaces.Repositories;
using EnterpriseApi.Domain.Entities;

namespace EnterpriseApi.Infrastructure.Data.Repositories;

/// <summary>
/// Dapper-based repository for AuditLog entity operations.
/// </summary>
public class AuditLogRepository(IDbConnection connection, IDbTransaction? transaction) : IAuditLogRepository
{
    /// <summary>Inserts a new audit log entry.</summary>
    public async Task InsertAsync(AuditLog auditLog, CancellationToken ct = default)
    {
        const string sql = @"
            INSERT INTO AuditLogs (Method, Url, StatusCode, RequestBody, ResponseBody, Timestamp)
            VALUES (@Method, @Url, @StatusCode, @RequestBody, @ResponseBody, @Timestamp)";

        await connection.ExecuteAsync(sql, auditLog, transaction);
    }
}
