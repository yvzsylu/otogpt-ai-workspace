# sandbox/

A **minimal, compiling skeleton of the OtoGPT .NET 9 API** in the Clean Architecture shape described in [docs/architecture/backend-dotnet.md](../docs/architecture/backend-dotnet.md).

Why it exists:
- **Agents can run real tasks** (e.g. T02, pure domain logic) and real tests even before they have access to the product repos. The code is then ported to `repos/otogpt-api` by a PR.
- It is the **executable reference** for the conventions (layers, dependency direction, test project layout), so new agents copy a working shape, not a description.
- CI builds and tests it on every push.

```bash
cd sandbox/otogpt-api
dotnet test OtoGPT.slnx
```

| Project | Layer | Depends on |
|---|---|---|
| `src/OtoGPT.Domain` | entities, value objects, pure logic | – |
| `src/OtoGPT.Application` | use cases (CQRS), ports (`ICurrentUser`, …) | Domain |
| `src/OtoGPT.Infrastructure` | EF Core, FCM, OpenRouter, jobs | Application |
| `src/OtoGPT.Api` | endpoints, auth, composition root (`TimeProvider` registered) | Infrastructure |
| `tests/OtoGPT.Domain.Tests` | xUnit unit tests | Domain |

Rules: the sandbox never gets real data, secrets or production config. It is not deployed.
