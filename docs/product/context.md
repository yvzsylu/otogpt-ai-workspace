# Product context

## What OtoGPT is
An automotive super app: one place for everything a car needs. Live on the App Store and Google Play with real users.

| Service | Turkish | In app today (observed) |
|---|---|---|
| Car wash | Yıkama | Yes: stations, map, QR, appointments |
| Tires | Lastik | Yes: service category |
| Service / maintenance | Servis / bakım | Yes: service category, last-service card on home |
| Insurance | Sigorta (trafik, kasko) | Yes: policies, quote form, campaigns |
| Roadside assistance | Asistans | Listed in the brief |
| Appraisal | Ekspertiz | Listed in the brief |
| Vehicle inspection | Araç muayenesi | Listed in the brief |
| Car rental | Araç kiralama | Listed in the brief |
| AI assistant | AI asistan | Yes: home card + chat page |

## Users
| Segment | Who | How they log in | What they care about |
|---|---|---|---|
| B2C | Individual car owners | Phone / account (Supabase Auth session) | Price, convenience, not forgetting things |
| B2B | Corporate fleet drivers | **Plate + password** | Using company service rights without paperwork |
| B2B admin | Fleet manager (company) | Admin panel | Vehicles kept compliant, costs under control |
| Station | Partner service point | Station mode in the app (PIN) | Receiving customers, validating QR/plate, getting paid |
| OtoGPT ops | Internal team | Admin panel (React) | Stations, campaigns, content, support |

## Business model signals (for prioritisation)
- Revenue comes when a user **books or uses a service** at a station, or **buys/renews insurance**.
- B2B value means **compliance** (inspection, insurance, maintenance on time) plus **cost visibility**.
- Retention problem: car services are infrequent (weeks or months apart). Reasons to open the app in between are valuable. This is why **maintenance reminders** are the first feature.

## Principles
1. **Useful before clever.** Deterministic logic first; add AI where it clearly helps the user.
2. **Never spam.** Every push must be relevant, timely and easy to turn off.
3. **Trust and compliance.** KVKK for personal data, İYS for commercial messages, no dark patterns.
4. **One flow to the service.** Every reminder links to the matching OtoGPT service in one tap.
