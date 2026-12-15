---
name: flutter-feature-slice
description: Use when adding a screen or data flow to the OtoGPT Flutter app (model, repository, Riverpod provider, page, route, push mapping).
---
# Adding a feature slice to the Flutter app

Mirror an existing slice first: e.g. `models/service_record.dart` → `repositories/service_rights_repository.dart` → `providers/service_rights_provider.dart` → `pages/service_rights_detail_page.dart`.

1. **Model** `lib/models/<name>.dart`: immutable, `fromJson`/`toJson` matching contracts/*.yaml field names. Unit-test the round trip with fake data.
2. **Repository** `lib/repositories/<name>_repository.dart`: calls `ApiService` only (the .NET API). Never Supabase for data.
3. **Provider** `lib/providers/<name>_provider.dart`: a Riverpod `AsyncNotifier`/`FutureProvider`; expose actions (complete, snooze) that refresh the state.
4. **Page/widgets** in `lib/pages/<area>/`: use `widgets/state_views.dart` for loading/error/empty, `widgets/app_sheet.dart` for bottom sheets, and the `tr_date`/`tr_numbers` formatters. Turkish strings in l10n.
5. **Route** in `lib/router/app_router.dart`; for push types also `router/notification_route_mapper.dart` + a unit test.
6. Widget tests for each state. `flutter analyze && flutter test && dart format`.
