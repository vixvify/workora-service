# Workora Service

ASP.NET Core Web API with an EF Core Code First model for PostgreSQL.

See [Service documentation](docs/README.md) for setup, verification, and the Portal integration runner.

| Project | Responsibility |
| --- | --- |
| `Workora.Api` | Starts the host, wires dependencies, and maps HTTP routes. Controllers are grouped under `Auth`, `Bookings`, `Memberships`, `Admin`, `Catalog`, and `Content`. |
| `Workora.Web` | Validates wire input in feature-specific `Schemas` and handles authentication, authorization, rate limiting, and errors in `Middleware`. |
| `Workora.Application` | Organizes use cases into `Auth`, `Bookings`, `Catalog`, `Memberships`, `Admin`, and `Content`. Each feature owns its services, contracts, repository ports, and any response factories or policies it needs. `Common` holds shared time, price, and email rules. |
| `Workora.Infrastructure` | Implements repository ports under feature folders. `Data` owns EF mapping, migrations, and audit timestamps. `Integrations/Auth` owns password hashing and Google calls. |
| `Workora.Domain` | Owns the persisted entities and their enums. |

A request flows from a controller through a web schema into an application service. The service
uses repository ports and delegates response field selection and representation to feature factories.
Infrastructure implements those ports. Domain types have no dependency on the host or the database provider.

## Database schema

| Table | Purpose |
| --- | --- |
| `users` | Customer and administrator profiles with case-insensitive unique emails |
| `branches` | Locations and opening hours in Thailand local time |
| `spaces` | Hot desks, meeting rooms, and private offices at each branch |
| `bookings` | A user's reservation for one space and time slot |
| `memberships` | Purchased plan terms, branch, validity, mock payment and benefit usage revision |
| `portal_publications` | Versioned public content edited by administrators |
| `payments` | Payment attempts, with at most one successful attempt per booking |

```mermaid
erDiagram
    users ||--o{ bookings : makes
    branches ||--o{ spaces : contains
    spaces ||--o{ bookings : receives
    bookings ||--o{ payments : records
    users ||--o{ memberships : purchases
    memberships o|--o{ bookings : covers
```

Booking and audit timestamps are stored as `timestamptz` and use UTC `DateTime` values in C#. Branch opening hours use `TimeOnly` and must start and end on the same day. `ApplicationDbContext` sets both audit timestamps on insert and advances `UpdatedAt` on updates made through `SaveChanges`.

Availability is derived from bookings. PostgreSQL rejects overlapping `PendingPayment` and `Confirmed` bookings for a space and allows adjacent slots. A pending hold blocks availability until its expiry. The booking write expires overlapping stale holds in the same transaction that creates a booking and its mock payment. `Completed`, `Cancelled`, and `Expired` bookings leave the slot available.

## Workora Portal API

Set `WORKORA_API_URL=http://localhost:5104` on the Portal server. The Service exposes the Portal's camelCase JSON contract.

| Area | Routes |
| --- | --- |
| Branches | `GET /api/branches`, `GET /api/branches/{id}` |
| Spaces | `GET /api/spaces`, `GET /api/spaces/{id}`, `GET /api/spaces/{id}/availability?date=YYYY-MM-DD` |
| Public content | `GET /api/membership/plans`, `GET /api/promotions`, `GET /api/faq`, `GET /api/contact` |
| Bookings | `POST /api/bookings/quote`, `POST /api/bookings`, `GET /api/bookings`, `GET /api/bookings/{id}`, `POST /api/bookings/{id}/cancel` |
| Accounts | `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/session`, `POST /api/auth/logout` |
| Google sign-in | `POST /api/auth/google/start`, `POST /api/auth/google/callback` |

The `PortalApi` migration adds public catalog metadata and PostgreSQL storage for sessions and Google sign-in transactions. The API applies it automatically before accepting requests. Branches appear in the public catalog when active, when their map coordinates are set, and when their opening hours contain at least one complete hour. The Portal displays whole-baht prices, so the API rounds displayed hourly amounts up and uses that same ceiling for price filters.

Space search supports `branch`, `type` (`desk`, `meeting`, `office`), `date`, `time`, `durationHours` (1–24), `people`, and `maxPrice` per hour. A time or duration without a date uses today in Bangkok. Dated results include `matchingStartHour`, the requested hour or the earliest start with enough consecutive free hours. The default duration is one hour. Availability excludes confirmed bookings and unexpired pending holds. Quotes check the full interval and return `409 SLOT_UNAVAILABLE` on conflict. A quote does not reserve a slot.

The administrator can publish plans, FAQ entries, promotions and contact information
from `/admin/content`. The initial values come from configuration. The first publication
saves all four sections together in PostgreSQL. Empty sections stay empty and concurrent
updates return `409 STALE_UPDATE`. Use `GET /api/admin/content` to load the current
revision and `POST /api/admin/content` with the edited document to publish it.

For initial configuration, set `Portal:MembershipPlans`, `Portal:Promotions`, and `Portal:Faq` as arrays in ASP.NET Core configuration. Properties match the Portal's response contract. For contact, set `Portal:Contact:Name`, `Portal:Contact:Email`, and `Portal:Contact:Address`, plus optional `Portal:Contact:Phone` in E.164 format. Compose reads contact values from `PORTAL_CONTACT_*` in `.env.example`. Unconfigured lists return empty arrays and an unconfigured contact route returns HTTP 503.

For Google sign-in, set `GOOGLE_CLIENT_ID`, `GOOGLE_CLIENT_SECRET`, and `GOOGLE_CALLBACK_URI` in Compose. When running on the host, set `Authentication__Google__ClientId`, `Authentication__Google__ClientSecret`, and `Authentication__Google__AllowedRedirectUris__0`. Set `WORKORA_PORTAL_URL` on the Portal server. The exact Portal callback URL must match Google Cloud and the Service allowlist. Existing password accounts keep their sign-in method when their email matches a Google identity.

New password accounts require an 8–128 character password that differs from the account name and email.
Existing accounts continue to sign in with their original password.

### Membership and pricing

- `GET /api/membership/me` returns the signed-in user's current usage and expired terms.
- `POST /api/membership/enroll` accepts the displayed `plan` from `GET /api/membership/plans`
  and a `branchId` (null for all branches). The Service verifies the offer and stores the
  mock payment with the term. A PostgreSQL exclusion constraint prevents overlapping terms.
- A term runs from today's Bangkok date until the same date next month (exclusive,
  clamped to the last day for shorter months). There is no automatic renewal.
- `POST /api/bookings/quote` accepts the booking fields and computes the gross price,
  covered hours, discount and total. Send the quoted total as `expectedTotal` on create.
  A stale total returns `409 QUOTE_CHANGED`. A quote does not hold a slot.
- Eligible hot desks count once per distinct Bangkok date, with one covered desk at a time.
  Meeting rooms use the remaining included hours first. Private offices and ineligible
  reservations use the regular price. Usage counts confirmed and completed bookings,
  so cancellation restores the corresponding allowance.
- Both booking lists accept `filter=Upcoming|Completed|Cancelled|Expired`. Upcoming includes
  bookings in progress. Admin search matches the booking reference, space or customer email.
- `GET /api/admin/overview` summarizes activity for the Bangkok day. The daily booking
  amount excludes cancellations. `GET /api/admin/memberships` lists active terms, supports
  `search`, `page` and `pageSize`, and accepts `expired=true` for expired terms.

### Booking and availability

The authenticated booking owner can download a calendar file with `GET /api/bookings/{id}/calendar`. The service returns a UTF-8 iCalendar attachment for confirmed reservations that have not ended. Ineligible and unowned bookings return 404. Downloaded calendar entries do not sync later cancellations.

Create a booking with `{ "spaceId": "...", "date": "YYYY-MM-DD", "startHour": 10, "durationHours": 1 }`.
The Service interprets the date and hour in Bangkok, checks branch hours, calculates the amount,
and saves the confirmed booking and successful mock payment together. History is scoped to the
current user and accepts one-based `page` and `pageSize`. The response includes `items` and
`pagination`. Requests beyond the last page return the last available page. An empty history
uses page 1 with zero total pages. Cancelling an upcoming booking releases the slot,
preserves the payment record, and can be safely retried. PostgreSQL rejects overlapping requests
with HTTP 409.

Availability retains the boolean `available` and adds `status` with values `available`, `booked`,
or `elapsed`. The Portal shows the next day if the current day's slots have all elapsed.
When contact details are unconfigured, the Portal offers a link to branch details.

### Module errors

Auth, Bookings, Catalog, Memberships, Admin, and Content define their own error codes and messages. The Web middleware
maps their error kinds to HTTP status codes and returns the standard error envelope.

### Protect API endpoints

Use `[Authorize]` for endpoints that require a Workora session, and
`[Authorize(Policy = SessionAuthentication.AdminOnly)]` from `Workora.Web.Middleware.Authentication` for administrator endpoints.
Authorization uses the user's current role in PostgreSQL. Missing, expired, or revoked sessions
return HTTP 401. An authenticated user who does not satisfy the role policy receives HTTP 403.

## Admin area

Register the initial administrator as an ordinary account, then promote that
existing account with the API container. This command works only for initial
setup and revokes the promoted account's existing sessions.

```powershell
docker compose exec api dotnet Workora.Api.dll --bootstrap-admin admin@example.com
```

Sign in again and open `/admin` on the Portal. Administrators can create and
edit branches and spaces, change availability and pricing, and view bookings
by branch and Bangkok date. Closing a branch or space keeps its booking
history. Admin endpoints live under `/api/admin` and require the Admin role.

Set the `R2_*` settings from `.env.example` on the Service to upload images.
Use a bucket-scoped R2 read/write token and an HTTPS public bucket domain.
The Service accepts JPEG, PNG, and WebP files up to 5 MB, stores them under
`workora/images/`, and keeps credentials on the Service. Branch and space
updates can keep, replace, or remove their current cover image.

## Start with PostgreSQL

Set `POSTGRES_PASSWORD` in your local `.env` file using `.env.example` as a template, then run:

```powershell
docker compose up -d --build --wait
```

Compose uses the `workora` database for the API. Every API startup runs EF Core migrations against the configured database and applies pending migrations before the API accepts traffic. The database role needs schema migration permissions. PostgreSQL must support ICU collations and the `btree_gist` extension.

Load the optional Portal fixtures after the API has applied the migrations. Re-running the script leaves existing fixtures in place.

```powershell
$OutputEncoding = [System.Text.UTF8Encoding]::new($false)
Get-Content -Raw -Encoding UTF8 docker/postgres/mockdata.sql |
    docker compose exec -T db psql -X -v ON_ERROR_STOP=1 -U workora -d workora
```

For a local demo with no existing portal content or contact configuration, run the
same command with `docker/postgres/mockcontent.sql`. It inserts sample plans, FAQ and
a member offer only when there is no saved publication. The demo does not supply a
contact address. Set it at `/admin/content`. A saved publication takes precedence
over configuration.

The fixture dates are relative to the Bangkok date on the first run. The sample customer is disabled and has no login credentials.

For a host-run API, point the connection string at the same database.

```powershell
$env:ConnectionStrings__Workora = 'Host=127.0.0.1;Port=5433;Database=workora;Username=workora'
$localPassword = Read-Host -Prompt 'Local PostgreSQL password' -AsSecureString
$env:PGPASSWORD = [System.Net.NetworkCredential]::new('', $localPassword).Password
dotnet run --project src/Workora.Api --launch-profile http
```

Before running the API from the host, run `docker compose stop api` if the Compose API already occupies port 5104.
