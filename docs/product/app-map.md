# App map: OtoGPT mobile app

Screens and main user flows of the live app (iOS 10.3.1), **walked through with the B2B demo account** (a fleet driver with one assigned test vehicle) on 15 Dec 2026.
✔ = seen in the demo walkthrough. ○ = known from the public build's screen names, not reached with the demo account (e.g. station mode, or screens behind a service right).
UI labels are quoted in Turkish exactly as on screen (in quotes, italics or `code`), with English glosses. Code locations (`lib/...`) come from the module names in the public build and tell agents where to work. Screenshots are not committed: they contain demo account data.

## 1. Navigation

```mermaid
flowchart TD
  SPL[Splash + version check] --> LOGIN[Login<br/>B2B: plate + password]
  LOGIN --> HOME

  subgraph Tabs["Bottom navigation"]
    HOME[Ana Sayfa · Home]
    VEH[My vehicle]
    QR((QR Kod))
    MAP[Harita · Map]
    PROF[Profil]
  end

  HOME --> SVC{{"Hizmetlerimiz service switcher<br/>Yıkama · Lastik · Bakım · Sigorta · UTTS"}}
  SVC --> WASH[Wash: right + nearby stations]
  SVC --> TIRE[Tire: right + nearby tire shops]
  SVC --> MAINT[Maintenance: right + service types<br/>+ how it works + Create request]
  SVC --> INS[Insurance: policies + Get quote + Add policy + offers]
  SVC --> UTTS[UTTS: nearby installation points]
  HOME --> AI[AI assistant 🤖]
  HOME --> NOTIF[Notifications 🔔]
  HOME --> RIGHTS[All my rights]
  MAINT -->|no right| DEAD[["Sheet: Bakım hakkınız tanımlı değil<br/>Tamam / Haklarımı gör"]]
  MAINT -->|right exists| REQ[Maintenance request]
  TIRE --> SD[Station detail] --> GO[Go now / appointment]
  QR --> STATION_SCAN[Station scans QR → service]
```

## 2. Screens

### Home (Ana Sayfa) ✔
| Area | What it shows | Code |
|---|---|---|
| Header | Initials avatar, "İyi günler, <name>", **plate · make model**, AI assistant button 🤖, notification bell | `pages/home/home_header.dart`, `widgets/initials_avatar.dart`, `widgets/notification_bell.dart` |
| Hero card | Changes with the selected service, and the hero colour changes per service (green = maintenance, red = tire, blue = insurance, orange = UTTS). Shows the **service right status**, e.g. "Lastik hakkınız: **Tanımlı değil**. Filo yöneticinizden talep edebilirsiniz." + "Tüm haklarım ›" | `pages/home_page.dart`, `pages/home/*` |
| Service switcher "Hizmetlerimiz" | `Yıkama` wash · `Lastik` tire · `Bakım` maintenance · `Sigorta` insurance · `UTTS` | `config/service_categories.dart` |
| Below the switcher | Service-specific content (see the tabs below) + "Fırsatlar" (offers, announcements) | `pages/home/home_offers.dart` |

| Service tab | Content | ✔ |
|---|---|---|
| **Lastik** (tire) | Right status; "Yakındaki lastikçiler" with filters *Yakınlık / Puan / Şu an açık*, "Haritada gör ›". Without a right the list is replaced by "Bu kategoride hizmet hakkınız bulunmuyor." | ✔ |
| `Bakım` (maintenance) | Right status; "Bakım hizmetleri": *Periyodik bakım, Yağ ve filtre, Klima bakımı, Arıza tespiti*; "Nasıl çalışır?": 1) leave your request (what and when), 2) **OtoGPT tells you the nearest partner service and time**, 3) drop off the car, and the job is deducted from the maintenance right. CTA **"Bakım talebi oluştur"** | ✔ |
| Maintenance → *Bakım talebi oluştur* without a right | Bottom sheet "Bakım hakkınız tanımlı değil. Bakım hizmetini kullanabilmek için filo yöneticinizin size bakım hakkı tanımlaması gerekiyor…" with **Tamam** / **Haklarımı gör** | ✔ |
| `Sigorta` (insurance) | "Poliçeleriniz" (your policies): motor / traffic insurance (*Kayıtlı değil*, not registered), **Teklif al**; "Poliçelerim" empty state: "Kasko ve trafik poliçenizi ekleyin, **bitişine kaç gün kaldığını** burada görün." + **Poliçe ekle**; "Kampanyalı Teklifler" | ✔ |
| **UTTS** | "UTTS Montajı"; "Yakındaki montaj noktaları" (*Yakınlık / Puan*), cards with distance and **"Montaj için arayın"** (call to install) | ✔ |
| `Yıkama` (wash) | Wash right + nearby wash stations (same pattern as tire) | ○ |

### Other screens
| Screen | What it does | Code | ✔ |
|---|---|---|---|
| `Araçlarım` (My vehicle) | "Size tanımlı aracın bilgileri": plate card, make/model; **vehicle info: `Kilometre` km (*not registered*), `Şasi No` chassis no. (*not registered*), `Araç sınıfı` class (passenger car)**; note "Bu bilgiler filonuzdan gelir. Eksik ya da yanlışsa filo yöneticinize bildirin."; "Lastik Durumu: lastik durumu ve basınç takibi" (**Yakında**, coming soon) | `pages/vehicles_page.dart` | ✔ |
| Bottom navigation | Home · My vehicle · **QR code** (centre) · Map · Profile | `widgets/bottom_nav_bar.dart` | ✔ |
| QR code | QR that the station scans to deliver a service | `pages/qr_code_page.dart`, `pages/qr/*` | ○ |
| Map | Stations on a map with a category filter | `pages/map_page.dart`, `pages/map/*` | ○ |
| Station detail / appointment | Services, hours, media, reviews, book / go now | `pages/station_detail_page.dart`, `widgets/appointment_sheet.dart` | ○ |
| All my rights | Service rights per category | `pages/service_rights_detail_page.dart` | ○ |
| AI assistant | Chat with markdown answers | `pages/ai_chat_page.dart`, `pages/chat/*` | ○ |
| Notifications / settings | Inbox, per-type preferences | `pages/notifications_page.dart`, `notification_settings_page.dart` | ○ |
| Profile, past services + review, help, change password | Account | `pages/profile_page.dart`, `pages/past_services_page.dart` | ○ |
| Station mode | PIN, dashboard, QR scanner, plate payment, service confirmation, appointments, working hours | `pages/station/*` | ○ |

## 3. Main user flows

**F1: B2B driver uses a service right (wash / tire)**
Login (plate + password) → Home → pick the service → right status shown in the hero → nearby stations (filter by distance, rating, open now) → station detail → go / book → at the station: QR code → the station scans it → the right is deducted.

**F2: B2B maintenance request** ✔
Home → Maintenance → choose the type (periodic, oil and filter, A/C, diagnosis) → *Bakım talebi oluştur* (create request) → leave the request (what + when) → OtoGPT assigns a partner service and time → drop off → deducted from the maintenance right.
*Without a right:* the sheet says the fleet manager must define one → **dead end** (see [first-fix.md](../first-fix.md)).

**F3: Insurance** ✔
Home → Sigorta → *Teklif al* (quote) or *Poliçe ekle* (add policy to track days until expiry) → campaign offers.

**F4: UTTS installation** ✔
Home → UTTS → nearby installation points → **phone call** ("Montaj için arayın").

**F5: Station delivers a service** ○
PIN → dashboard → QR scanner or plate payment → confirmation → result → history.

## 4. Where maintenance reminders plug in
| Touchpoint | Existing piece to reuse |
|---|---|
| Home hero card per service (maintenance / tire / insurance) | `pages/home/home_maintenance_content.dart`: show "Next: periodic maintenance in ~800 km" under the right status |
| Km source | **My vehicle already has a km (`Kilometre`) field** (empty for the demo vehicle). B2B: the value comes from the fleet; B2C: the user enters it |
| Maintenance / oil action | The existing *Bakım talebi oluştur* (create maintenance request) flow, pre-selecting *Periyodik bakım* or *Yağ ve filtre* |
| Tire action | The Lastik tab (nearby tire shops), seasonal |
| Insurance action | Sigorta → *Teklif al*; expiry from *Poliçe ekle* (already promises "days until expiry") |
| B2B without a right | → the **service right request** flow ([spec](../features/service-right-requests/spec.md)) |
| Push → screen | `router/notification_route_mapper.dart` |

## 5. Observations from the demo (ranked)
1. **No-right dead end** in Tire and Maintenance: no way to ask the fleet manager in the app. The hero copy even says "Filo yöneticinizden **talep edebilirsiniz**", but there is no request action. → [first-fix.md](../first-fix.md)
2. **"Bakım talebi oluştur" is active without a right**: the user learns that it won't work only after tapping it. The state should be visible before the tap, with the right next action.
3. **Wrong vehicle data → "filo yöneticinize bildirin"**: again an offline step, with no "report a problem" action.
4. **Tire list hidden without a right** ("Bu kategoride hizmet hakkınız bulunmuyor"): the driver cannot even see nearby shops, so there is no context for a request.
5. **UTTS installation = phone call**: no booking or tracking, and OtoGPT doesn't see whether the installation happened.
6. **Km "Kayıtlı değil"** on the demo vehicle: km-based features (maintenance reminders) need a km source. This is the key data risk for the reminders feature.
7. Large empty space between "Bakım hizmetleri" and the service cards on the Maintenance tab (layout).

Items 1, 3 and 5 share one pattern: **the app ends at "call or tell someone"**. Turning these into tracked requests is the clearest product opportunity.
