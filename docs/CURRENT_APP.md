# Current OtoGPT mobile app (observed)

Source: the public iOS build (v10.3.1, build 17), inspected on macOS from the bundle's metadata and asset/module names only. No source code, credentials or user data were used.

## Stack
- **Flutter** (iOS target name `Runner`), min iOS 18.0
- State management: **Riverpod**. Routing: **go_router**. HTTP: `http` against a REST API (`API_BASE_URL`)
- **Firebase Messaging** (push), **Sentry** (crash/error monitoring)
- Google Maps, geolocator, `mobile_scanner` (QR + plate scanning), `flutter_secure_storage` (tokens), sqflite (cache), Lottie
- Config through a bundled `.env` (`flutter_dotenv` style)

## Code structure (`lib/`)
`config/` (api, auth, token, validators, TR formatting) · `models/` · `repositories/` (one per API area) · `providers/` (Riverpod) · `pages/` · `widgets/` · `router/` · `theme/` · `l10n/`

## Two app modes
1. **Driver/customer**: home, map of stations, station detail, appointments, service rights (quotas), QR code for service, past services + reviews, campaigns, insurance (policies, quotes), gift-code signup, notifications, profile.
2. **Station operator**: PIN login, dashboard, QR scanner, plate payment, service confirmation/result, appointments, working hours, history.

## AI already in the product
- `ai_chat_page.dart` + `ai_chat_repository.dart` + `home_assistant_card.dart`: an AI assistant from the home screen (markdown answers via `simple_markdown`).
- The LLM runs server-side behind the API (no LLM SDK in the client). Good, because keys stay off the device.

## Integrations
- **UTTS** (Ulusal Taşıt Tanıma Sistemi, the national fuel/vehicle recognition system): home info card + UTTS points on station detail.

## Release-relevant observations
- Force update + optional update banner (`version_check`, `force_update_page`): a version-gating mechanism exists.
- Sentry + Firebase in place for crash monitoring and push.
- Hygiene: the client-side Firebase/Maps API keys are public by design; they should be restricted by bundle ID / app signature in Google Cloud. Bundling `.env` as an asset is fine only for non-secret values.
