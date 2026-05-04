# AGENTS.md — Enterprise .NET API Core Framework

## Quick Commands

```bash
dotnet build                          # Build all projects
dotnet test                           # Run all tests (xUnit)
dotnet test --filter "FullyQualifiedName~ProductServiceTests"  # Run single test class
dotnet run --project src/EnterpriseApi.API  # Run the API
```

## Architecture

Clean Architecture, 4 layers. Strict dependency direction (no circular refs):

```
Domain ← Application ← Infrastructure ← API
                ↑
             Tests (references Application only)
```

### Layer Rules

- **Controller → Service only**. Never inject `IRepository` or `IUnitOfWork` into controllers.
- **Service → IUnitOfWork**. Access repos via `unitOfWork.XxxRepository`.
- **Repository → Dapper only**. No business logic, no EF Core.
- All Dapper calls must be **async** (`QueryAsync`, `ExecuteAsync`). Never use sync versions.

### Project References

| Project | References |
|---|---|
| Domain | (none) |
| Application | Domain |
| Infrastructure | Application, Domain |
| API | Application, Infrastructure |
| Tests | Application |

## Key Conventions

- **C# 12**: file-scoped namespaces, primary constructors
- **Naming**: `I` prefix for interfaces, `Service`/`Repository`/`Request`/`Response`/`Validator` suffixes
- **XML comments** required on all public members
- **No `var`** when type is not obvious from RHS
- **No `async void`** (except event handlers)
- **No `.Result` or `.Wait()`** — always `await`
- SQL params use `@camelCase`, never string interpolation

## Configuration

- `appsettings.json` in `src/EnterpriseApi.API/`
- Secrets (`Jwt:Secret`, `ConnectionStrings`) must come from env vars in production
- Swagger only enabled in Development environment

## Data Access

- `IDbConnectionFactory` creates connections — never `new SqlConnection(...)` in business code
- `UnitOfWork` owns one connection + transaction; all repos share them
- Call `BeginTransactionAsync()` → business logic → `CommitAsync()` / `RollbackAsync()`

## Testing

- xUnit + Moq + FluentAssertions
- Test naming: `MethodName_StateUnderTest_ExpectedBehavior`
- Mock `IUnitOfWork` and set up child repos: `mockUow.Setup(u => u.Products).Returns(mockRepo.Object)`
- Tests target Service and Validator layers primarily
