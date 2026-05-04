using EnterpriseApi.Infrastructure.HttpClients.Clients;

namespace EnterpriseApi.Infrastructure.HttpClients.Clients;

/// <summary>
/// Strongly typed HTTP client for example external service.
/// </summary>
public class ExampleClient(HttpClient httpClient) : IExampleClient
{
    /// <summary>Gets data from the external service.</summary>
    public async Task<string> GetDataAsync(CancellationToken ct = default)
    {
        var response = await httpClient.GetAsync("/api/data", ct);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync(ct);
    }
}
