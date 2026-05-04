# CLAUDE.md — Enterprise .NET API Core Framework

> **Purpose:** This file is the single source of truth for Claude Code when generating, modifying, or reviewing any code in this repository. Read this file entirely before producing any output.

---

## 1. Project Identity

| Field | Value |
|---|---|
| **Project Name** | Enterprise .NET API Core Framework |
| **Target Framework** | .NET 8 (LTS) — upgrade path to .NET 10 must not be blocked |
| **Language Version** | C# 12 |
| **Database** | SQL Server (via Dapper — no EF Core) |
| **Architecture** | Clean Architecture (4-layer) |
| **Auth** | JWT Bearer Token |
| **Logging** | Serilog |
| **Docs** | Swagger / OpenAPI |
| **Testing** | xUnit + Moq |

---

## 2. Solution & Project Structure

```
/EnterpriseApi.sln
│
├── src/
│   ├── EnterpriseApi.Domain/            # Layer 1 – Domain
│   │   ├── Entities/
│   │   ├── Enums/
│   │   └── Exceptions/                  # Domain-specific exceptions
│   │
│   ├── EnterpriseApi.Application/       # Layer 2 – Application
│   │   ├── Interfaces/
│   │   │   ├── Repositories/            # IXxxRepository interfaces
│   │   │   ├── Services/                # IXxxService interfaces
│   │   │   └── IUnitOfWork.cs
│   │   ├── Services/                    # Business logic implementations
│   │   ├── DTOs/                        # Request / Response models
│   │   ├── Validators/                  # FluentValidation validators
│   │   └── Common/
│   │       └── ValidationHelper.cs
│   │
│   ├── EnterpriseApi.Infrastructure/    # Layer 3 – Infrastructure
│   │   ├── Data/
│   │   │   ├── DbConnectionFactory.cs   # IDbConnection factory
│   │   │   ├── UnitOfWork.cs            # Transaction coordinator
│   │   │   └── Repositories/            # Dapper implementations
│   │   ├── HttpClients/
│   │   │   ├── Handlers/
│   │   │   │   └── AuditLoggingHandler.cs   # DelegatingHandler
│   │   │   └── Clients/                     # Strongly typed clients
│   │   └── Utilities/
│   │       ├── JwtUtils.cs
│   │       └── Utils.cs
│   │
│   └── EnterpriseApi.API/               # Layer 4 – Presentation
│       ├── Controllers/
│       ├── Middleware/
│       │   └── GlobalExceptionMiddleware.cs
│       ├── Extensions/                  # IServiceCollection extension methods
│       │   ├── SwaggerExtensions.cs
│       │   ├── JwtExtensions.cs
│       │   └── SerilogExtensions.cs
│       ├── Program.cs
│       └── appsettings.json
│
└── tests/
    └── EnterpriseApi.Tests/             # xUnit test project
        ├── Services/
        ├── Validators/
        └── Mocks/
```

### Strict Layer Communication Rules

```
HTTP Request
    ↓
[Controller]          – receives request, calls IXxxService only
    ↓
[Service Layer]       – business logic, calls IUnitOfWork / IRepository
    ↓
[Repository Layer]    – SQL via Dapper, NO business logic
    ↓
[SQL Server]
```

- **Controller → Service**: inject `IXxxService` ONLY. Never inject `IRepository` or `IUnitOfWork` here.
- **Service → Data**: inject `IUnitOfWork`. Access repositories via `unitOfWork.XxxRepository`.
- **No circular references** between layers.

---

## 3. Naming Conventions

| Artifact | Convention | Example |
|---|---|---|
| Interfaces | `I` prefix | `IProductRepository` |
| Services | `Service` suffix | `ProductService` |
| Repositories | `Repository` suffix | `ProductRepository` |
| DTOs — Request | `Request` suffix | `CreateProductRequest` |
| DTOs — Response | `Response` suffix | `ProductResponse` |
| Validators | `Validator` suffix | `CreateProductRequestValidator` |
| Controllers | `Controller` suffix | `ProductController` |
| Database tables | PascalCase | `AuditLogs`, `Products` |
| SQL parameters | `@camelCase` | `@productId` |

---

## 4. C# Coding Standards

### Must Follow

- **File-scoped namespaces** on every file.
- **Primary Constructors** (C# 12) for classes with constructor injection.
- **XML comments** (`/// <summary>`) on all `public` methods and types.
- **Async/await** on **every** database method — no `.Result` or `.Wait()`.
- **SOLID** principles — especially Single Responsibility and Dependency Inversion.
- **DRY** — extract repeated logic into helpers/extensions.
- Return `Task<T>` (not `void`) for async operations.

### Forbidden

- `async void` (except event handlers).
- `Thread.Sleep` — use `Task.Delay`.
- Direct `new SqlConnection(...)` inside business code — use `IDbConnectionFactory`.
- Injecting `IRepository` into `Controller`.
- Hardcoded connection strings or JWT secrets in source code.

---

## 5. Program.cs Bootstrap Order

Configure services in this exact order inside `Program.cs`:

```csharp
// 1. Serilog (must be first)
builder.Host.UseSerilog(...);

// 2. Controllers + JSON options (Enum → String)
builder.Services.AddControllers()
    .AddJsonOptions(opt =>
        opt.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// 3. Swagger / OpenAPI with Bearer Token support
builder.Services.AddSwaggerWithBearer();   // custom extension

// 4. JWT Authentication & Authorization
builder.Services.AddJwtAuthentication(builder.Configuration);  // custom extension

// 5. CORS
builder.Services.AddCors(...);

// 6. Application / Infrastructure DI registrations
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

// 7. FluentValidation
builder.Services.AddValidatorsFromAssembly(typeof(ApplicationAssemblyMarker).Assembly);

// 8. Typed HTTP Clients
builder.Services.AddHttpClient<IExampleClient, ExampleClient>()
    .AddHttpMessageHandler<AuditLoggingHandler>();

// ── Middleware pipeline ──
app.UseMiddleware<GlobalExceptionMiddleware>();   // must be first in pipeline
app.UseSerilogRequestLogging();
app.UseHttpsRedirection();
app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
```

---

## 6. Data Access Layer (Dapper)

### 6.1 IDbConnectionFactory

```csharp
/// <summary>Creates a new open SQL connection.</summary>
public interface IDbConnectionFactory
{
    Task<IDbConnection> CreateConnectionAsync(CancellationToken ct = default);
}
```

### 6.2 IUnitOfWork — DbContext Equivalent

```csharp
public interface IUnitOfWork : IDisposable
{
    IProductRepository Products { get; }
    // add more repositories here

    Task BeginTransactionAsync();
    Task CommitAsync();
    Task RollbackAsync();
}
```

- `UnitOfWork` creates ONE `IDbConnection` and ONE `IDbTransaction` per instance.
- All repositories receive the **same connection + transaction** from `UnitOfWork`.
- Services call `BeginTransactionAsync()` → business logic → `CommitAsync()` / `RollbackAsync()`.

### 6.3 Repository Template

```csharp
public class ProductRepository(IDbConnection connection, IDbTransaction? transaction)
    : IProductRepository
{
    /// <summary>Gets a product by its primary key.</summary>
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        const string sql = "SELECT * FROM Products WHERE Id = @id AND IsDeleted = 0";
        return await connection.QueryFirstOrDefaultAsync<Product>(sql, new { id }, transaction);
    }
}
```

- Queries are `const string` inside the method — no string interpolation.
- Always pass `transaction` to every Dapper call.
- Use `@paramName` — never string-concatenate SQL.

---

## 7. Service Layer Template

```csharp
public class ProductService(IUnitOfWork uow, ILogger<ProductService> logger)
    : IProductService
{
    /// <summary>Creates a product atomically.</summary>
    public async Task<ProductResponse> CreateAsync(
        CreateProductRequest request, CancellationToken ct = default)
    {
        await uow.BeginTransactionAsync();
        try
        {
            var product = request.ToEntity();   // mapping extension
            var id = await uow.Products.CreateAsync(product, ct);
            await uow.CommitAsync();
            logger.LogInformation("Product {Id} created", id);
            return product.ToResponse();
        }
        catch
        {
            await uow.RollbackAsync();
            throw;   // let GlobalExceptionMiddleware handle it
        }
    }
}
```

---

## 8. Controller Template

```csharp
[ApiController]
[Route("api/v1/[controller]")]
[Authorize]
public class ProductsController(IProductService service) : ControllerBase
{
    /// <summary>Creates a new product.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create(
        [FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var result = await service.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }
}
```

---

## 9. Global Exception Middleware

All unhandled exceptions **must** be caught here. Return a standardized response:

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred.",
  "traceId": "00-abc...xyz-00"
}
```

### Exception → HTTP Status Mapping

| Exception Type | HTTP Status |
|---|---|
| `ValidationException` (FluentValidation) | 400 |
| `KeyNotFoundException` | 404 |
| `UnauthorizedAccessException` | 401 |
| `InvalidOperationException` | 422 |
| Any other `Exception` | 500 |

---

## 10. JWT Utilities (`JwtUtils`)

Must support:

```csharp
// Generate a signed JWT from claims
string GenerateToken(IEnumerable<Claim> claims);

// Validate token signature + expiry, return ClaimsPrincipal or null
ClaimsPrincipal? ValidateToken(string token);

// Extract a specific claim value
string? ExtractClaim(string token, string claimType);
```

Read `Jwt:Secret`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` from `IConfiguration`.

---

## 11. Strongly Typed HTTP Client + Audit Handler

```csharp
// DelegatingHandler — logs every outbound HTTP call to AuditLogs table
public class AuditLoggingHandler(IUnitOfWork uow) : DelegatingHandler
{
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken ct)
    {
        var response = await base.SendAsync(request, ct);
        await uow.AuditLogs.InsertAsync(new AuditLog
        {
            Method      = request.Method.Method,
            Url         = request.RequestUri?.ToString(),
            StatusCode  = (int)response.StatusCode,
            RequestBody = await request.Content?.ReadAsStringAsync(ct)!,
            ResponseBody= await response.Content.ReadAsStringAsync(ct),
            Timestamp   = DateTime.UtcNow
        }, ct);
        return response;
    }
}
```

---

## 12. Validation Pattern

Use **FluentValidation**. Validators live in `Application/Validators/`.

```csharp
public class CreateProductRequestValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Price).GreaterThan(0);
    }
}
```

`ValidationHelper` wraps the validator and throws `ValidationException` on failure — controllers call `ValidationHelper.ValidateAsync(request)` before invoking the service.

---

## 13. appsettings.json Schema

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;TrustServerCertificate=True"
  },
  "Jwt": {
    "Secret": "CHANGE_ME_USE_ENV_OR_KEYVAULT",
    "Issuer": "EnterpriseApi",
    "Audience": "EnterpriseApiClients",
    "ExpiryMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": ["https://app.example.com"]
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    },
    "WriteTo": [
      { "Name": "Console" },
      { "Name": "File", "Args": { "path": "logs/log-.txt", "rollingInterval": "Day" } }
    ]
  }
}
```

> **Security rule:** `ConnectionStrings` and `Jwt:Secret` must be overridden via **Environment Variables** or **Azure Key Vault** in production. Never commit real secrets.

---

## 14. Unit Testing Standards

- **Framework:** xUnit
- **Mocking:** Moq
- **Test targets:** Service Layer and Validator logic (primary); Middleware (secondary).
- Each test class maps 1-to-1 to the class under test: `ProductServiceTests`, `CreateProductRequestValidatorTests`.

### Test Method Naming

```
MethodName_StateUnderTest_ExpectedBehavior
// e.g.
CreateAsync_WhenProductNameIsEmpty_ThrowsValidationException
GetByIdAsync_WhenProductExists_ReturnsProductResponse
```

### Moq Setup Pattern

```csharp
// Mock IUnitOfWork + child repository
var mockUow     = new Mock<IUnitOfWork>();
var mockRepo    = new Mock<IProductRepository>();
mockUow.Setup(u => u.Products).Returns(mockRepo.Object);
mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>(), default))
        .ReturnsAsync(new Product { Id = 1, Name = "Test" });

var sut = new ProductService(mockUow.Object, Mock.Of<ILogger<ProductService>>());
```

---

## 15. Database Tables Reference

| Table | Purpose |
|---|---|
| `Products` | Main domain entity (example) |
| `AuditLogs` | HTTP client outbound request/response log |
| `RefreshTokens` | JWT refresh token store (if implemented) |

All tables use `Id INT IDENTITY(1,1) PRIMARY KEY` and include `CreatedAt DATETIME2` / `UpdatedAt DATETIME2` audit columns.

---

## 16. What Claude Code Must NOT Do

- ❌ Add EF Core — Dapper only.
- ❌ Inject `IRepository` into `Controller`.
- ❌ Use synchronous Dapper methods (`Query`, `Execute`) — async versions only.
- ❌ Write SQL via string interpolation — use parameterized `@param`.
- ❌ Place business logic in `Controller` or `Repository`.
- ❌ Skip XML comments on public members.
- ❌ Use `var` when the type is not obvious from the right-hand side.
- ❌ Commit secrets or connection strings in source files.
- ❌ Use `async void`.

---

## 17. Quick-Start Commands

```bash
# Create solution
dotnet new sln -n EnterpriseApi

# Create projects
dotnet new classlib -n EnterpriseApi.Domain        -o src/EnterpriseApi.Domain
dotnet new classlib -n EnterpriseApi.Application   -o src/EnterpriseApi.Application
dotnet new classlib -n EnterpriseApi.Infrastructure -o src/EnterpriseApi.Infrastructure
dotnet new webapi   -n EnterpriseApi.API           -o src/EnterpriseApi.API
dotnet new xunit    -n EnterpriseApi.Tests         -o tests/EnterpriseApi.Tests

# Add to ß
dotnet sln add src/**/*.csproj tests/**/*.csproj

# Key NuGet packages
dotnet add src/EnterpriseApi.Infrastructure package Dapper
dotnet add src/EnterpriseApi.Infrastructure package Microsoft.Data.SqlClient
dotnet add src/EnterpriseApi.Application    package FluentValidation.DependencyInjectionExtensions
dotnet add src/ß.API            package Serilog.AspNetCore
dotnet add src/EnterpriseApi.API            package Serilog.Sinks.File
dotnet add src/EnterpriseApi.API            package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src/EnterpriseApi.API            package Swashbuckle.AspNetCore
dotnet add tests/EnterpriseApi.Tests        package Moq
dotnet add tests/EnterpriseApi.Tests        package FluentAssertions
```

---

*Last updated: 2026-05 | Maintainer: Senior .NET Architect Team*