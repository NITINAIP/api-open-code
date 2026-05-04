namespace EnterpriseApi.Infrastructure.HttpClients.Clients;

/// <summary>
/// Interface for example external service client.
/// </summary>
public interface IExampleClient
{
    /// <summary>Gets data from the external service.</summary>
    Task<string> GetDataAsync(CancellationToken ct = default);
}
