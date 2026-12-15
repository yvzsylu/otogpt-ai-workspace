# Backend: .NET 9 API

> Folder names below follow standard Clean Architecture. **Verify them against `repos/otogpt-api` on first run** and fix this file if they differ. The structure, not the exact names, is the rule.

## Layers and dependency rule
```text
src/
  OtoGPT.Domain/          entities, value objects, domain events, enums. No dependencies.
  OtoGPT.Application/     use cases: Features/<Feature>/{Commands,Queries,Dtos,Validators}
                          ports (interfaces): IAppDbContext, IPushSender, ILlmClient, IClock
  OtoGPT.Infrastructure/  EF Core DbContext + configurations + migrations, FCM, OpenRouter, jobs
  OtoGPT.Api/             endpoints/controllers, auth (Supabase JWT), DI, OpenAPI
tests/
  OtoGPT.Domain.Tests/          pure unit tests (xUnit)
  OtoGPT.Application.Tests/     handler tests with fakes
  OtoGPT.Api.IntegrationTests/  WebApplicationFactory + Testcontainers PostgreSQL
```
Dependencies point inward: Api → Infrastructure → Application → Domain. Domain references nothing.

## Conventions
- **One use case = one MediatR request + handler + validator** in `Application/Features/<Feature>/`.
  - Commands change state and return an id or `Result`. Queries never change state.
  - Validation with **FluentValidation** through a MediatR pipeline behaviour.
- **Time** comes from `IClock` (or `TimeProvider`), never `DateTime.Now`, so date logic is testable.
- **EF Core**: configuration classes per entity (`IEntityTypeConfiguration<T>`), no data annotations in Domain. One migration per PR, with a descriptive name (`AddMaintenanceReminders`). No destructive migration without an explicit human gate.
- **Tenancy and authorization**: every query filters by the current user (B2C) or company (B2B). Write an integration test proving user A cannot read user B's data.
- **Errors**: ProblemDetails (RFC 7807). Never leak stack traces or SQL.
- **Logging**: structured; never log plate, phone, name, token or location in plain text (mask: `34 *** 123`).
- **Background jobs**: idempotent, safe to re-run, with a unique key per side effect (e.g. one push per reminder per day).
- **OpenAPI** is the contract. Endpoint changes must match `contracts/*.yaml` in the workspace.

## Licensing note
MediatR (v13+) and FluentAssertions (v8+) are now commercially licensed. Keep the versions the API already uses, or confirm the licence before upgrading. Agents must not add or upgrade these packages without a human decision.

## Sandbox
`sandbox/otogpt-api` is a compiling copy of this layout. Pure Domain tasks (e.g. T02) can be built and tested there first, then ported to the product repo.

## Commands
```bash
dotnet build
dotnet test                       # all tests; integration tests need Docker
dotnet ef migrations add <Name> -p src/OtoGPT.Infrastructure -s src/OtoGPT.Api
# Applying migrations to shared environments is done by CI/CD, never by an agent.
```
