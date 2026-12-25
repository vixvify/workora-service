# Workora Service

Workora is a coworking platform serving the Workora Portal. The service owns
accounts, sessions, availability, bookings, and mock payments. It runs on
.NET 10 with EF Core and PostgreSQL.

## Structure

Use the feature ownership pattern from Bangmod Guesser and Workora Portal
within the existing .NET project boundaries. Apply it to Auth, Bookings,
Catalog, and Content.

| Project | Responsibilities |
| --- | --- |
| `Workora.Api` | HTTP controllers and composition in `Program.cs` |
| `Workora.Web` | Request binding, request schemas, middleware, and HTTP responses |
| `Workora.Application` | Feature services, use-case validation, contracts, repository interfaces, module errors, and response factories |
| `Workora.Domain` | Entities, enums, and domain behavior |
| `Workora.Infrastructure` | EF Core repositories, PostgreSQL mappings and migrations, and external integrations |

Keep controllers focused on binding requests, invoking a service, and
returning a response. Services depend on repository interfaces and coordinate
use cases. The Application and Domain projects stay independent of ASP.NET
Core, EF Core, and Npgsql.

## Validation, errors, and responses

- Put reusable rules in the owning feature’s `Validation/` folder. Place
  cross-feature rules in `Application/Common/`. Web request schemas reuse
  those rules for binding and field errors. Services enforce use-case rules
  through the same schemas when called directly.
- Repositories propagate their original exceptions. Services use `try/catch`
  to translate known failures through the feature’s error definitions. Keep
  PostgreSQL exception inspection in Infrastructure. The Web exception
  handler maps application errors to HTTP responses.
- Factories select and format response fields. Entity creation and state
  changes belong to the use case or domain. Keep HTTP envelopes in
  `Workora.Web/Responses/`.
- Reuse the shared pagination, Bangkok time, and price helpers. Store booking
  timestamps in UTC and interpret booking dates and hours in Bangkok time.

## Persistence and verification

- Use the configured PostgreSQL database. Run EF Core migrations at API
  startup. Put persistence changes in migrations under
  `Workora.Infrastructure/Data/Migrations/`.
- Preserve account uniqueness, booking ownership, and the PostgreSQL
  constraint against overlapping bookings. Reservation creation and mock
  payment persistence run within the same transaction.
- Run `dotnet build Workora.sln` and `dotnet test Workora.sln` for service
  changes. For persistence or API changes, also exercise the affected
  flows with an isolated PostgreSQL database. Use
  `docker/postgres/mockdata.sql` for catalog fixtures as needed.
- Check requests and responses against the Portal when changing its API
  contract. The Portal integration test
  `tests/integration/booking-api.test.mjs` covers registration, booking
  conflicts, ownership, and cancellation.
