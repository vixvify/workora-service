# Workora Service

ASP.NET Core Web API with an EF Core Code First model for PostgreSQL.

| Project | Responsibility |
| --- | --- |
| `Workora.Domain` | Entities and enums |
| `Workora.Infrastructure` | DbContext, Fluent API mappings, and migrations |
| `Workora.Api` | Application host and PostgreSQL configuration |
| `Workora.Application` | Application layer for future use cases |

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

## Apply the migration to a dedicated development database

Set `POSTGRES_PASSWORD` in your local `.env` file using `.env.example` as a template. Start PostgreSQL with `docker compose up -d --wait db`. New Compose volumes initialize the empty `workora_dev` database. With an existing volume, use `workora_dev` as a separate development database. The configured role must be able to create it if it does not exist.

Set the password for the current PowerShell session using a masked prompt, then restore the matching local EF tool.

```powershell
$env:ConnectionStrings__Workora = 'Host=127.0.0.1;Port=5433;Database=workora_dev;Username=workora'
$localPassword = Read-Host -Prompt 'Local PostgreSQL password' -AsSecureString
$env:PGPASSWORD = [System.Net.NetworkCredential]::new('', $localPassword).Password
dotnet tool restore
dotnet build Workora.sln -m:1 --disable-build-servers
```

Generate SQL for review or apply the initial migration to the configured development database.

```powershell
dotnet ef migrations script --project src/Workora.Infrastructure --startup-project src/Workora.Api --no-build
dotnet ef database update --project src/Workora.Infrastructure --startup-project src/Workora.Api --no-build
```

The migration creates five application tables plus EF Core's migration history. The target must support ICU collations and allow creation of the `btree_gist` extension. The initial migration targets an empty database. The earlier prototype's database needs a separately planned transition if its data is to be carried forward. EF migrations are run explicitly from the CLI.

To inspect the rollback without applying it, run the following command. A rollback drops the five application tables and the email collation. PostgreSQL keeps the shared `btree_gist` extension.

```powershell
dotnet ef migrations script InitialCreate 0 --project src/Workora.Infrastructure --startup-project src/Workora.Api --no-build
```
