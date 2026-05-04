using EnterpriseApi.Application.Interfaces;
using EnterpriseApi.Domain.Entities;

namespace EnterpriseApi.Infrastructure.HttpClients.Handlers;

/// <summary>
/// DelegatingHandler that logs every outbound HTTP call to AuditLogs table.
/// </summary>
public class AuditLoggingHandler(IUnitOfWork uow) : DelegatingHandler
{
    /// <summary>Sends an HTTP request and logs the request/response.</summary>
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        var response = await base.SendAsync(request, ct);

        string? requestBody = null;
        if (request.Content != null)
        {
            requestBody = await request.Content.ReadAsStringAsync(ct);
        }

        var responseBody = await response.Content.ReadAsStringAsync(ct);

        await uow.AuditLogs.InsertAsync(new AuditLog
        {
            Method = request.Method.Method,
            Url = request.RequestUri?.ToString(),
            StatusCode = (int)response.StatusCode,
            RequestBody = requestBody,
            ResponseBody = responseBody,
            Timestamp = DateTime.UtcNow
        }, ct);

        return response;
    }
}
