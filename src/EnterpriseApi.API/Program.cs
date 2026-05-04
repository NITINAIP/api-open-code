using System.Text.Json;
using System.Text.Json.Serialization;
using EnterpriseApi.API.Extensions;
using EnterpriseApi.API.Middleware;
using EnterpriseApi.Application;
using EnterpriseApi.Application.Interfaces;
using EnterpriseApi.Application.Interfaces.Services;
using EnterpriseApi.Application.Services;
using EnterpriseApi.Infrastructure.Data;
using EnterpriseApi.Infrastructure.HttpClients.Clients;
using EnterpriseApi.Infrastructure.HttpClients.Handlers;
using EnterpriseApi.Infrastructure.Utilities;
using FluentValidation;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// 1. Serilog (must be first)
builder.ConfigureSerilog();

// 2. Controllers + JSON options (Enum → String)
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 3. Swagger / OpenAPI with Bearer Token support
builder.Services.AddSwaggerWithBearer();

// 4. JWT Authentication & Authorization
builder.Services.AddJwtAuthentication(builder.Configuration);

// 5. CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 6. Application / Infrastructure DI registrations
builder.Services.AddScoped<IDbConnectionFactory, SqlDbConnectionFactory>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<JwtUtils>();

// 7. FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

// 8. Typed HTTP Clients
builder.Services.AddTransient<AuditLoggingHandler>();
builder.Services.AddHttpClient<IExampleClient, ExampleClient>()
    .AddHttpMessageHandler<AuditLoggingHandler>();

var app = builder.Build();

// Middleware pipeline
app.UseMiddleware<GlobalExceptionMiddleware>();
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();
