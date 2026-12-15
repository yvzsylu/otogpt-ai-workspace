---
name: dotnet-cqrs-use-case
description: Use when adding a command, query or endpoint to the OtoGPT .NET API (MediatR, FluentValidation, EF Core).
---
# Adding a use case to the .NET API

Follow the existing feature folders in repos/otogpt-api first; this is the default shape.

```text
Application/Features/<Feature>/
  Commands/<Verb><Noun>/<Verb><Noun>Command.cs          record : IRequest<Result<TResponse>>
                        <Verb><Noun>CommandHandler.cs   IRequestHandler; uses IAppDbContext, IClock, ICurrentUser
                        <Verb><Noun>CommandValidator.cs AbstractValidator<...>
  Queries/Get<Noun>/...                                 AsNoTracking, project to DTOs
  Dtos/
Api/Endpoints/<Feature>Endpoints.cs                     maps routes exactly as contracts/*.yaml
```

Steps:
1. Check the contract in contracts/ for the route, request and response.
2. Write handler tests first (Application.Tests) with fakes, including **ownership** (other user's id → NotFound).
3. Handler: load only what you need; filter by the current user/company; use `IClock` for time.
4. Validator: every request field; Turkish plate via the shared validator if present.
5. Endpoint: `[Authorize]`, map `Result` errors to ProblemDetails (400/404/409).
6. Integration test via WebApplicationFactory + Testcontainers (happy path + 404 cross-user).
7. `dotnet test`, then run the reviewer.
