# Inovar Opportunities API

A small REST API for managing a catalogue of investment **Opportunities**, built with
ASP.NET Core (.NET 10) and EF Core / SQLite. It supports listing with filtering,
sorting and pagination, plus create / read / publish / delete operations.

---

## Tech stack

- **.NET 10** / ASP.NET Core (controllers)
- **EF Core 10** with the **SQLite** provider
- **Swagger UI** (Swashbuckle) for interactive exploration
- **xUnit** for the tests

Third-party packages are deliberately kept minimal:

| Package | Why |
|---------|-----|
| `Microsoft.EntityFrameworkCore.Sqlite` | Data access + real database provider |
| `Microsoft.EntityFrameworkCore.Design` | Migrations tooling |
| `Swashbuckle.AspNetCore` | Swagger UI for manual testing |
| `SQLitePCLRaw.bundle_e_sqlite3` (3.0.4) | Pinned to override a transitive dependency flagged by advisory NU1903 |

Validation uses the built-in DataAnnotations, and entity to DTO mapping is done by
hand, so no extra packages (FluentValidation, AutoMapper) are needed.

---

## How to run

Prerequisite: the **.NET 10 SDK**.

```bash
cd "Inovar Assessment"
dotnet run
```

On startup the app **applies migrations and seeds 24 sample records automatically**,
so there are no manual database steps.

- API base URL: `http://localhost:5277` (and `https://localhost:7261`)
- Swagger UI (Development only): `http://localhost:5277/swagger`

### Run the tests

```bash
dotnet test
```

---

## Endpoints

| Method & route | Description | Status codes |
|----------------|-------------|--------------|
| `GET /opportunities` | Paginated list. Filters: `city`, `category`, `status`. Sort: `sortBy` (`CreatedAtUtc`, `Title`, `AnnualPrice`) + `sortDescending`. Paging: `page`, `pageSize` (max 100). | `200`, `400` |
| `GET /opportunities/{id}` | Single opportunity. | `200`, `404` |
| `POST /opportunities` | Create (validated: `Title` required, `AnnualPrice` > 0). | `201`, `400` |
| `PUT /opportunities/{id}/publish` | Publish a Draft. | `200`, `404`, `409` |
| `DELETE /opportunities/{id}` | Delete. | `204`, `404` |

Example:

```
GET /opportunities?city=Damascus&status=Published&sortBy=AnnualPrice&sortDescending=true&page=1&pageSize=10
```

The list response includes the page of items plus `page`, `pageSize`, `totalCount`,
`totalPages`, `hasNextPage`, `hasPreviousPage`.

---

## Project structure

```
Inovar Assessment/            # API project
├── Domain/            # Entity + enums + domain exceptions
├── Dtos/              # Request/response contracts (never expose entities)
├── Validation/        # EnumValue validation attribute
├── Data/              # DbContext, seeder, migrations
├── Services/          # Business logic (filtering, sorting, publish rule)
├── Middleware/        # Global exception handling
├── Controllers/       # HTTP endpoints
└── Program.cs         # DI + pipeline wiring

Inovar Assessment.Tests/      # xUnit test project
```

---

## Key design decisions & trade-offs

- **Layered single project + separate test project.** For a task this size, folder-based
  separation (Domain / Dtos / Services / Data / Controllers) gives clear separation of
  concerns without the ceremony of a multi-project Clean Architecture solution.

- **DTOs, never entities, cross the API boundary.** `OpportunityResponse` /
  `CreateOpportunityRequest` decouple the wire contract from the database shape.

- **Filtering, sorting and pagination run in the database.** The query is kept as
  `IQueryable` end to end, so EF Core translates everything to a single SQL statement
  with `WHERE` / `ORDER BY` / `LIMIT`/`OFFSET`; a separate `COUNT(*)` supplies the total.
  Read queries use `AsNoTracking`. Sorting has a secondary `Id` tie-break for stable paging.

- **Business rule in the service layer.** "Only a Draft can be published" lives in
  `OpportunityService.PublishAsync`. Publishing a Closed/Published opportunity is treated
  as a conflict with the current resource state, so it returns **409 Conflict** (as opposed
  to 400, which would imply malformed input).

- **Validation via DataAnnotations.** With `[ApiController]`, invalid input automatically
  produces a structured **400 `ValidationProblemDetails`**. A small custom `EnumValue`
  attribute rejects out-of-range enum values (e.g. `category=99`) that model binding would
  otherwise accept. Unknown sort fields are rejected as 400 because `sortBy` binds to an enum.

- **Consistent error handling via middleware.** A single middleware maps domain exceptions
  to status codes (`404`, `409`) and turns anything unexpected into a generic **500** whose
  body carries no stack trace; full details are logged server-side. Errors use `ProblemDetails`.

- **Enums stored as strings** in the database (readable, resilient to reordering) and
  serialized as strings in JSON.

- **DI lifetimes.** `DbContext` and `OpportunityService` are both **Scoped**, matching the
  per-request unit-of-work model.

- **Category as an enum.** Keeps the catalogue consistent and filtering exact; extending it
  is a one-line change. The trade-off is less flexibility than a free-text field.

---

## What I would improve with more time

- **FluentValidation** for richer, more testable validation rules.
- **Authentication/authorization** (not required here, as the catalogue is public to browse).
- **Optimistic concurrency** (a `RowVersion` column) so concurrent publishes are safe.
- **Keyset (cursor) pagination** as an option for large datasets, where `OFFSET` degrades.

---

## Notes

- Migrations are generated under `Data/Migrations` (via `--output-dir`) to keep all
  data-access code together. To add a migration:
  `dotnet ef migrations add <Name> --output-dir Data/Migrations`.
- The SQLite `.db` file is created at runtime and is intentionally git-ignored; the schema
  is defined by migrations and the data by the seeder.
