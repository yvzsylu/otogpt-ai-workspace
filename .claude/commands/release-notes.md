---
description: Prepare release notes and a rollout checklist for the mobile app
argument-hint: <version>
---
Prepare release $ARGUMENTS of the mobile app, following docs/release/mobile-release.md.

1. List merged PRs since the last tag (GitHub MCP) and group them: features, fixes, internal.
2. Draft store release notes in **Turkish and English** (user language, max 500 characters each, no internal jargon).
3. Produce the rollout checklist: version/build bump, feature flags and holdout, Sentry release + baseline crash-free rate, staged rollout steps (internal → 10% → 50% → 100%), kill switch test, privacy/data-safety form changes, force/optional update setting.
4. Do NOT build, upload or publish anything. The release owner does that.
