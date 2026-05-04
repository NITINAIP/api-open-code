using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace EnterpriseApi.Infrastructure.Data;

/// <summary>
/// SQL Server connection factory implementation.
/// </summary>
public class SqlDbConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    /// <summary>Creates a new open SQL connection.</summary>
    public async Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("DefaultConnection connection string not found");

        var connection = new SqlConnection(connectionString);
        await connection.OpenAsync(ct);
        return connection;
    }
}
