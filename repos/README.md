# repos/

`make setup` clones the OtoGPT product repositories here. They are git-ignored, so this workspace never contains product source code.

| Folder | Repo | Stack |
|---|---|---|
| `otogpt-api` | `$OTOGPT_API_REPO` | .NET 9, Clean Architecture, CQRS/MediatR, EF Core |
| `otogpt-mobile` | `$OTOGPT_MOBILE_REPO` | Flutter, Riverpod, go_router, FCM |
| `otogpt-admin` | `$OTOGPT_ADMIN_REPO` | React 19 + TypeScript |

If the repo URLs are not set yet, everything in this workspace still works: specs, contracts and planning tasks need no product code.
