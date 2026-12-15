# contracts/

API contracts (OpenAPI 3.1), written **before** implementation (contract-first).

- The .NET API must generate an identical contract (checked in CI from task T05 on).
- The mobile app and the admin panel build their clients from these files, and can develop against a mock server before the API is ready: `npx @stoplight/prism-cli mock contracts/maintenance-reminders.openapi.yaml`.
- Changing a merged contract needs a PR reviewed by the backend owner **and** the mobile owner.
- Example values are fake (plate `34 *** 001`).
