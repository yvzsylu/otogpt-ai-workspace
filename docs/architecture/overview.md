# Architecture overview

```mermaid
flowchart LR
  subgraph Clients
    M[Flutter app<br/>B2C · B2B · Station]
    A[Admin panel<br/>React 19 + TS]
  end
  subgraph Backend
    API[.NET 9 API<br/>Clean Architecture<br/>CQRS / MediatR]
    JOB[Background jobs<br/>in the API host]
  end
  subgraph Supabase
    AUTH[Auth<br/>sessions only]
    DB[(PostgreSQL)]
    ST[Storage]
  end
  OR[OpenRouter<br/>LLMs]
  FCM[Firebase Cloud<br/>Messaging]
  SEN[Sentry]

  M -- JWT --> API
  A -- JWT --> API
  M -. login .-> AUTH
  A -. login .-> AUTH
  API -- EF Core --> DB
  API --> ST
  API --> OR
  JOB --> DB
  JOB --> FCM --> M
  M & A & API --> SEN
```

## Non-negotiable rules
1. **Clients never touch Supabase data.** Mobile and admin use Supabase **Auth only** (sign-in, token refresh). Every read and write of business data goes through the .NET API.
2. **The API is the only writer to PostgreSQL**, through EF Core. Schema = EF Core migrations, reviewed by a human.
3. **Authorization lives in the API.** The API validates the Supabase JWT and resolves the user type (B2C / B2B / station) and tenant (company).
4. **Edge Functions** are not used for business logic. If one is ever needed (e.g. an auth hook), it needs an ADR.
5. **AI calls** (OpenRouter) live behind an `ILlmClient` port in Application, implemented in Infrastructure. Model choice is config; prompts are versioned files; inputs are minimised and PII-masked.
6. **Push** is sent by the API via the FCM HTTP v1 API. Device tokens are registered through the API (the mobile app has a notification-device repository for this).

## Environments
| Env | Purpose | AI agent access |
|---|---|---|
| local | Developer machine, local Postgres or Supabase local | Full |
| dev | Shared dev Supabase project + API | Read-only MCP |
| staging | Pre-release, store test builds (TestFlight / Play internal) | Read-only MCP, no data export |
| production | Real users | **None.** Humans only, via CI/CD |

## Per-layer guides
- [.NET API](backend-dotnet.md)
- [Flutter mobile](mobile-flutter.md)
- [React admin](admin-react.md)
- [Decisions (ADRs)](decisions/)
