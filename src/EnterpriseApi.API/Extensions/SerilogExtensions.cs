using Serilog;

namespace EnterpriseApi.API.Extensions;

/// <summary>
/// Extension methods for configuring Serilog.
/// </summary>
public static class SerilogExtensions
{
    /// <summary>Configures Serilog with settings from configuration.</summary>
    public static void ConfigureSerilog(this WebApplicationBuilder builder)
    {
        builder.Host.UseSerilog((context, loggerConfig) =>
        {
            loggerConfig
                .ReadFrom.Configuration(context.Configuration)
                .Enrich.FromLogContext()
                .WriteTo.Console()
                .WriteTo.File(
                    path: "logs/log-.txt",
                    rollingInterval: RollingInterval.Day);
        });
    }
}
