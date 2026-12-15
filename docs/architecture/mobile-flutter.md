# Mobile: Flutter app

The structure below was **observed in the current production build** (module names), so new code must follow it.

```text
lib/
  config/        services and helpers: api_service, auth_service, token_service, push_service,
                 validators (plate_validator), TR formatting (tr_date, money_format, phone_format)
  models/        plain data classes + fromJson/toJson (service_record, station, appointment, ...)
  repositories/  one per API area: calls ApiService, returns models (station_repository, ...)
  providers/     Riverpod providers / notifiers: UI state (service_rights_provider, ...)
  pages/         screens; big screens split into pages/<screen>/ part files
  pages/station/ station-operator mode (PIN, QR scanner, plate payment, dashboard)
  widgets/       shared widgets (primary_button, state_views, shimmer_loading, app_sheet)
  router/        go_router config, auth redirect, push → route mapping (notification_route_mapper)
  theme/         app_theme, station_theme
  l10n/          strings
```

## Rules
- **Data flow**: page → provider → repository → `ApiService` (.NET API). **Never** use `supabase_flutter` for data; Supabase is only for the auth session.
- **State**: Riverpod. Async data is shown with the shared loading/error/empty states (`widgets/state_views.dart`), never ad-hoc spinners.
- **Navigation**: add routes in `router/app_router.dart`. Every push-notification type must map to a route in `router/notification_route_mapper.dart`, with a test.
- **Strings**: Turkish UI text in l10n, no hard-coded strings in new widgets.
- **Formatting**: use the existing TR helpers (`tr_date`, `tr_numbers`, `money_format`). Do not re-implement them.
- **Plates**: validate and format with `config/plate_validator.dart`.
- **Secrets**: the bundled `.env` holds **public client config only** (API base URL, Firebase client ids, Sentry DSN). Nothing secret goes in the app.
- **Errors**: report to Sentry with no PII. Scrub plate, phone and location in `beforeSend`.

## Commands
```bash
flutter pub get
flutter analyze
flutter test
dart format --set-exit-if-changed lib test
```

## Tests
- Unit-test pure logic (formatters, mappers, route mapping).
- Widget-test new screens: loading / error / empty / data states.
- Golden tests are optional; do not add golden files with real data.
