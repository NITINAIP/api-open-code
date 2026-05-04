using System.Data;

namespace EnterpriseApi.Infrastructure.Data;

/// <summary>
/// Factory for creating SQL connections.
/// </summary>
public interface IDbConnectionFactory
{
    /// <summary>Creates a new open SQL connection.</summary>
    Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);
}
