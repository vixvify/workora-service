# Workora Service

ASP.NET Core Web API with an EF Core Code First model for PostgreSQL.

| Project | Responsibility |
| --- | --- |
| `Workora.Api` | Application host and HTTP controllers |
| `Workora.Web` | Request schemas, authentication, authorization, and other HTTP middleware |
| `Workora.Application` | Use cases, repository contracts, catalog mapping, and shared Bangkok time conversion |
| `Workora.Infrastructure` | PostgreSQL repositories, EF Core migrations, password hashing, and the Google provider |
| `Workora.Domain` | Entities and enums |

## Database schema

| Table | Purpose |
| --- | --- |
| `users` | Customer and administrator profiles with case-insensitive unique emails |
| `branches` | Locations and opening hours in Thailand local time |
| `spaces` | Hot desks, meeting rooms, and private offices at each branch |
| `bookings` | A user's reservation for one space and time slot |
| `payments` | Payment attempts, with at most one successful attempt per booking |

```mermaid
erDiagram
    users ||--o{ bookings : makes
    branches ||--o{ spaces : contains
    spaces ||--o{ bookings : receives
    bookings ||--o{ payments : records
```

Booking and audit timestamps are stored as `timestamptz` and use UTC `DateTime` values in C#. Branch opening hours use `TimeOnly` and must start and end on the same day. `ApplicationDbContext` sets both audit timestamps on insert and advances `UpdatedAt` on updates made through `SaveChanges`.

Availability is derived from bookings. PostgreSQL rejects overlapping `PendingPayment` and `Confirmed` bookings for a space and allows adjacent slots. The future booking workflow should set `ExpiresAt` 10 minutes after creating a pending hold and transition expired holds to `Expired`. A pending hold continues blocking until its status changes. `Completed`, `Cancelled`, and `Expired` bookings leave the slot available.

## Workora Portal API

Set `WORKORA_API_URL=http://localhost:5104` on the Portal server. The Service exposes the Portal's camelCase JSON contract.

| Area | Routes |
| --- | --- |
| Branches | `GET /api/branches`, `GET /api/branches/{id}` |
| Spaces | `GET /api/spaces`, `GET /api/spaces/{id}`, `GET /api/spaces/{id}/availability?date=YYYY-MM-DD` |
| Public content | `GET /api/membership/plans`, `GET /api/promotions`, `GET /api/faq`, `GET /api/contact` |
| Accounts | `POST /api/auth/register`, `POST /api/auth/login`, `GET /api/auth/session`, `POST /api/auth/logout` |
| Google sign-in | `POST /api/auth/google/start`, `POST /api/auth/google/callback` |

The `PortalApi` migration adds public catalog metadata and PostgreSQL storage for sessions and Google sign-in transactions. The API applies it automatically before accepting requests. Branches appear in the public catalog when active, when their map coordinates are set, and when their opening hours contain at least one complete hour. The Portal displays whole-baht prices, so the API rounds displayed hourly amounts up and uses that same ceiling for price filters.

Space search supports `branch`, `type` (`desk`, `meeting`, `office`), `date`, `time`, `people`, and `maxPrice`. Availability uses complete one-hour slots in Bangkok time and blocks confirmed bookings and pending holds until their status changes.

Configure `Portal:MembershipPlans`, `Portal:Promotions`, and `Portal:Faq` as arrays in ASP.NET Core configuration. Properties match the Portal's response contract. For contact, set `Portal:Contact:Name`, `Portal:Contact:Email`, and `Portal:Contact:Address`, plus optional `Portal:Contact:Phone` in E.164 format. Compose reads contact values from `PORTAL_CONTACT_*` in `.env.example`. Unconfigured lists return empty arrays and an unconfigured contact route returns HTTP 503.

For Google sign-in, set `GOOGLE_CLIENT_ID`, `GOOGLE_CLIENT_SECRET`, and `GOOGLE_CALLBACK_URI` in Compose. When running on the host, set `Authentication__Google__ClientId`, `Authentication__Google__ClientSecret`, and `Authentication__Google__AllowedRedirectUris__0`. Set `WORKORA_PORTAL_URL` on the Portal server. The exact Portal callback URL must match Google Cloud and the Service allowlist. Existing password accounts keep their sign-in method when their email matches a Google identity.

### Protect API endpoints

Use `[Authorize]` for endpoints that require a Workora session, and
`[Authorize(Policy = SessionAuthentication.AdminOnly)]` from `Workora.Web.Middleware` for administrator endpoints.
Authorization uses the user's current role in PostgreSQL. Missing, expired, or revoked sessions
return HTTP 401. An authenticated user who does not satisfy the role policy receives HTTP 403.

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

The fixture dates are relative to the Bangkok date on the first run. The sample customer is disabled and has no login credentials.

For a host-run API, point the connection string at the same database.

```powershell
$env:ConnectionStrings__Workora = 'Host=127.0.0.1;Port=5433;Database=workora;Username=workora'
$localPassword = Read-Host -Prompt 'Local PostgreSQL password' -AsSecureString
$env:PGPASSWORD = [System.Net.NetworkCredential]::new('', $localPassword).Password
dotnet run --project src/Workora.Api --launch-profile http
```

Before running the API from the host, run `docker compose stop api` if the Compose API already occupies port 5104.
