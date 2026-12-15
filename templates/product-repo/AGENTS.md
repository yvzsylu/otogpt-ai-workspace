# AGENTS.md (product repo pointer)

Copy this file to the root of `otogpt-api`, `otogpt-mobile` and `otogpt-admin`.

This repo follows the OtoGPT AI handbook in the **otogpt-ai-workspace** repo (`AGENTS.md` there). Read it before any task:
product context, architecture hard rules, the task loop, guardrails and the glossary.

Repo-specific rules: see `docs/architecture/<backend-dotnet|mobile-flutter|admin-react>.md` in the workspace.

Never: query Supabase data from mobile/admin, apply migrations to shared databases, commit secrets, use real personal data in tests.
