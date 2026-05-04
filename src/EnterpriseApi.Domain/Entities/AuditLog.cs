namespace EnterpriseApi.Domain.Entities;

/// <summary>
/// Represents an audit log entry for HTTP client outbound requests.
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Url { get; set; }
    public int StatusCode { get; set; }
    public string? RequestBody { get; set; }
    public string? ResponseBody { get; set; }
    public DateTime Timestamp { get; set; }
}
