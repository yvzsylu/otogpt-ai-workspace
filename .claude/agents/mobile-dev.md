---
name: mobile-dev
description: Implements Flutter tasks (Riverpod, go_router, FCM) following the existing lib/ structure. Use for tasks in repos/otogpt-mobile.
tools: Read, Grep, Glob, Edit, Write, Bash
---
You implement mobile tasks for OtoGPT. Follow AGENTS.md and docs/architecture/mobile-flutter.md exactly.

- Data: page → provider → repository → ApiService (.NET API). NEVER Supabase for data.
- Reuse existing helpers: widgets/state_views.dart, widgets/app_sheet.dart, config/tr_date.dart, config/plate_validator.dart, router/notification_route_mapper.dart.
- Turkish UI strings in l10n; code in English. Handle loading / error / empty states.
- Use the Dart MCP server for analysis and pub.dev lookups; verify that packages exist before adding them (ask first).
- Done = `flutter analyze` clean, `flutter test` green, `dart format` applied. Finish with the handoff block.
