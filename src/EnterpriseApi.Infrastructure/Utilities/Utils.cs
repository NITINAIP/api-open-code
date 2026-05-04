namespace EnterpriseApi.Infrastructure.Utilities;

/// <summary>
/// General utility methods.
/// </summary>
public static class Utils
{
    /// <summary>Generates a unique trace ID.</summary>
    public static string GenerateTraceId()
    {
        return Guid.NewGuid().ToString("N");
    }
}
