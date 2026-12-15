# Admin panel: React 19 + TypeScript

> Verify the structure against `repos/otogpt-admin` on first run and update this file.

## Rules
- Data only through the .NET API, with a typed client **generated from the OpenAPI contract** (never hand-written fetch calls for new endpoints). No Supabase data client.
- Feature folders: `src/features/<feature>/` holding components, hooks, api and tests.
- TypeScript `strict`. No `any` in new code.
- Forms validate on the client **and** rely on the API's validation (ProblemDetails errors are shown to the user).
- Admin actions that affect users (e.g. reminder rules, sending pushes) need a confirmation step and are audit-logged by the API.

## Commands
```bash
npm ci
npm run lint
npm run typecheck
npm test
```
