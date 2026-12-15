# Mobile release process (Flutter app)

The AI Product Owner owns the mobile app and its releases. This is the process. Agents **prepare** a release (`/release-notes`); **humans decide and press the buttons**.

## 1. Versioning
- `pubspec.yaml`: `version: MAJOR.MINOR.PATCH+BUILD` (live today: **10.3.1+17**).
  - MAJOR: breaking flows or a redesign · MINOR: new features (e.g. maintenance reminders → 10.4.0) · PATCH: fixes only.
  - BUILD increases on **every** store upload (both stores share the same number).
- Git tag `mobile-vX.Y.Z` on the merge commit that was built. Release notes are generated from the PR titles since the last tag.

## 2. Branching
- `main` is always releasable. Features ship **dark behind remote feature flags**, so merging is not releasing.
- Hotfix: branch from the release tag → PATCH bump → the same pipeline, with a shorter soak time.

## 3. Pipeline (GitHub Actions)
| Trigger | Job |
|---|---|
| Every PR | `flutter analyze`, `flutter test`, `dart format` check, architecture guard (no direct Supabase data), SonarQube quality gate |
| Merge to `main` | Build Android AAB + iOS IPA (signing secrets come from the CI secret store, never the repo) → upload to **Play internal testing** + **TestFlight internal** |
| Tag `mobile-v*` | Promote the same build. No rebuild between test and production |

## 4. Rollout
| Step | Audience | Gate to the next step (🧑 release owner decides) |
|---|---|---|
| 1. Internal | Team (TestFlight / Play internal) | Smoke test of the critical flows below; no new Sentry issues |
| 2. Beta | Play closed track + TestFlight external (friendly fleets, stations) | 48 h: crash-free sessions ≥ 99.5%, no P1 bugs |
| 3. Staged production | Play staged rollout **10% → 50% → 100%** · App Store phased release (7 days) | Each step after ≥ 24 h: crash-free sessions not lower than the previous version; no spike in support tickets |
| 4. Feature flags | Turn new features on gradually (e.g. `maintenance_reminders` internal → 10% → 50% → 100%, with a holdout) | Feature guardrail metrics (spec §7) |

**Critical-flow smoke test** (on real devices, iOS and Android): login (B2C + B2B plate/password + station PIN), home service switcher, create a maintenance request, QR code shown and scanned by station mode, push received → correct screen, insurance quote.

## 5. Stop, rollback and kill switches
- **Halt** the staged rollout (Play) or **pause** the phased release (App Store) as soon as a gate fails.
- **Feature kill switch**: turn the remote flag off. This is the fastest fix, with no store review.
- **Force update** (already in the app: `force_update_page`, `optional_update_banner`, `version_check`): the minimum supported version is raised from the API **only** for security issues or breaking API changes, and never in the same hour as a release.
- The API stays **backward compatible** with the last 2 app versions; contract changes are additive (see `contracts/README.md`).

## 6. Monitoring after release
- **Sentry release health**: crash-free sessions/users per version, new issues, plus a regression alert to the team channel.
- Push delivery and open rates (FCM), API error rates for the new endpoints.
- Store ratings and reviews (the [n8n triage workflow](../../automations/n8n/README.md) can classify these too).

## 7. Store and compliance checklist
- [ ] Release notes in **TR + EN** (`/release-notes` drafts them; a human edits them)
- [ ] Screenshots updated if the UI changed (with fake data only)
- [ ] App Store privacy labels / Play data safety form updated if data collection changed (e.g. km readings for reminders)
- [ ] New permissions explained in the permission texts (Info.plist / Android) in Turkish
- [ ] KVKK notice and İYS consent flows checked for new notifications
- [ ] Minimum OS versions unchanged, or the change announced (today: iOS 18+)

## 8. Who does what
| Step | Agent | Human |
|---|---|---|
| Changelog, TR/EN notes, checklist status | `/release-notes` | Edits and approves |
| Build, upload, promote, % steps | – (CI) | **Release owner** triggers and decides each step |
| Halt / rollback / flags | – | Release owner (on-call) |
