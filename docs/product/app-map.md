# App map: OtoGPT mobile app

Screens and main user flows of the live app (iOS build 10.3.1).
**Sources**: walking through the app with the demo account (column ✔ = seen in the demo), plus the screen and module names in the public build. No source code was available.
Code locations (`lib/...`) tell agents where to work.

## 1. Navigation overview

```mermaid
flowchart TD
  SPL[Splash + version check] -->|force update needed| FU[Force update]
  SPL --> ONB[Onboarding] --> LOGIN[Login]
  SPL -->|session| HOME
  LOGIN -->|B2C / B2B plate + password| HOME
  LOGIN -->|station PIN| ST_DASH
  LOGIN --> GIFT[Gift code registration]

  subgraph Customer["Customer app (B2C + B2B)"]
    HOME[Home] --> MAP[Map / stations]
    HOME --> AI[AI assistant chat]
    HOME --> INS[Insurance]
    HOME --> CAMP[Campaigns]
    HOME --> NOTIF[Notifications]
    MAP --> SD[Station detail] --> APPT[Appointment sheet]
    SD --> GO[Go now / directions]
    HOME --> QR[QR code for service]
    HOME --> RIGHTS[Service rights detail]
    PROFILE[Profile] --> VEH[Vehicles]
    PROFILE --> HIST[Past services + review]
    PROFILE --> NSET[Notification settings]
    PROFILE --> HELP[Help & support]
    PROFILE --> CONTACT[Contact update / change password]
  end

  subgraph Station["Station mode"]
    ST_DASH[Dashboard] --> ST_QR[QR scanner]
    ST_DASH --> ST_PLATE[Plate payment]
    ST_QR --> ST_CONF[Service confirmation] --> ST_RES[Service result]
    ST_DASH --> ST_APPT[Appointments]
    ST_DASH --> ST_HIST[History]
    ST_DASH --> ST_HRS[Working hours]
    ST_DASH --> ST_SVC[Services]
  end
```

## 2. Screens

### Customer (B2C and B2B)
| Screen | What it does | Code | ✔ |
|---|---|---|---|
| Splash / force update | Version check; forces or suggests an update | `pages/splash_screen.dart`, `force_update_page.dart`, `widgets/optional_update_banner.dart` | ☐ |
| Onboarding | First-run intro | `pages/onboarding_page.dart` | ☐ |
| Login | Phone/account (B2C), **plate + password** (B2B), station entry | `pages/login_page.dart`, `pages/login/` | ☐ |
| Gift code signup | Register/activate rights with a gift code | `pages/gift_code_registration_page.dart` | ☐ |
| **Home** | Header, **AI assistant card**, insurance status, **last service card**, **maintenance content**, offers, nearby stations strip, UTTS info | `pages/home_page.dart`, `pages/home/*` | ☐ |
| Map | Stations on a map, with a category filter and search | `pages/map_page.dart`, `pages/map/*` | ☐ |
| Station detail | Header, media, services, working hours, UTTS point, reviews | `pages/station_detail_page.dart`, `pages/station_detail/*` | ☐ |
| Appointment sheet / Appointments | Book a slot; list appointments | `widgets/appointment_sheet.dart`, `pages/appointments_page.dart` | ☐ |
| QR code | QR that the station scans to deliver a service | `pages/qr_code_page.dart`, `pages/qr/*` | ☐ |
| Service rights detail | B2B quotas: remaining rights per service | `pages/service_rights_detail_page.dart` | ☐ |
| Insurance | Policies, quote form, insurance campaigns | `pages/insurance_page.dart`, `pages/insurance/*` | ☐ |
| Campaigns | List + detail | `pages/campaigns_page.dart`, `campaign_detail_page.dart` | ☐ |
| AI assistant | Chat with markdown answers | `pages/ai_chat_page.dart`, `pages/chat/*` | ☐ |
| Notifications / settings | Inbox + per-type preferences | `pages/notifications_page.dart`, `notification_settings_page.dart` | ☐ |
| Past services | History + leave a review | `pages/past_services_page.dart`, `pages/history/review_sheet.dart` | ☐ |
| Vehicles | User's vehicles | `pages/vehicles_page.dart` | ☐ |
| Profile, help, contact update, change password, licences | Account management | `pages/profile_page.dart`, `pages/profile/*` | ☐ |

### Station mode
| Screen | What it does | Code | ✔ |
|---|---|---|---|
| PIN entry | Station staff log in | `pages/station/pin_entry_page.dart` | ☐ |
| Dashboard | Today's panel | `pages/station/dashboard_page.dart` | ☐ |
| QR scanner → confirmation → result | Validate the customer QR and confirm the service | `pages/station/qr_scanner_page.dart`, `service_confirmation_page.dart`, `service_result_page.dart` | ☐ |
| Plate payment | Find a customer by plate and take payment | `pages/station/plate_payment_page.dart` | ☐ |
| Appointments, history, services, working hours, support | Station operations | `pages/station/*` | ☐ |

## 3. Main user flows

**F1: Find a station and get a service (B2C)**
Home → Map (filter by category) → Station detail → *Go now* (directions) or *Book* (appointment sheet) → at the station: QR code → the station scans it → service confirmed → Past services → review.

**F2: Use a company service right (B2B)**
Login with plate + password → Home (remaining rights) → Service rights detail → Map → Station → QR → the station validates the right → the quota decreases.

**F3: Insurance**
Home insurance status → Insurance → see policies / *Get a quote* (form sheet) → offer → (renewal).

**F4: Ask the AI assistant**
Home assistant card → AI chat → answer (markdown) → possibly a link to a service.

**F5: Station delivers a service**
PIN → Dashboard → QR scanner (or plate payment) → Service confirmation → Result → History.

## 4. Where maintenance reminders plug in
| Touchpoint | Existing piece to reuse |
|---|---|
| Home card | `pages/home/home_maintenance_content.dart`, `home_last_service_card.dart` |
| Vehicle setup (km, inspection date) | `pages/vehicles_page.dart` + `widgets/app_sheet.dart` |
| Push → screen | `router/notification_route_mapper.dart`, `config/push_service.dart` |
| Action → service | Map with a category filter (`pages/map/map_filter_bar.dart`), insurance quote sheet |
| Auto-complete from a station service | Station flow F5 creates the service record |
| Notification opt-out | `pages/notification_settings_page.dart` |

## 5. Observations from the demo
_Filled in during the demo walkthrough. See [first-fix.md](../first-fix.md) for the most important issue._
