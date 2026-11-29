# Issue #2: Add EF Core persistence with PostgreSQL

Issue: https://github.com/ardalis/DomainModeling/issues/2
Branch: `issue-2-efcore-postgres`

## Decisions (from the repo owner)

- Persist **all three** samples (`Anemic`, `AnemicV2`, `Encapsulated`), not just `Encapsulated`.
- Run migrations as a **separate AppHost step** (a dedicated migration service), not at web app startup.
- Use a **separate Postgres schema per sample**: `anemic`, `anemicv2`, `encapsulated`.

## Design

- **One DbContext per sample**: `AnemicDbContext`, `AnemicV2DbContext` and `EncapsulatedDbContext`, each living next to its sample in `Endpoints/<Sample>/`.
  - Each sets `HasDefaultSchema(...)` and keeps its own `__EFMigrationsHistory` table inside its schema, so the samples are fully isolated.
  - Separate contexts are needed anyway because each sample has its own `Project` and `ToDoItem` types.
- **Migrations** live in `src/DomainModeling.Web/Data/Migrations/<Sample>/` and are generated with the `dotnet-ef` CLI (local tool, v11). They are never hand-edited.
- **Shared registration**: an `AddDomainModelingData(connectionString)` extension in `DomainModeling.Web/Data`. The web app and the migration service both use it, so they configure the contexts identically.
- **Connection string** comes from plain configuration (`ConnectionStrings:domainmodeling`), with no Aspire client package. A missing value fails fast with a clear message.
- **Tracking**: contexts default to `NoTracking`. Mutating endpoints opt in with `AsTracking()`.
- **Seeding** uses EF Core `UseAsyncSeeding`/`UseSeeding`, which runs when `MigrateAsync` runs. It is idempotent (it skips seeding if any project exists). IDs come from the database identity columns, so a fresh database gives the same IDs (1, 2, 3) as today.
- **Migration service**: a new `src/DomainModeling.MigrationService` worker.
  - It references `DomainModeling.Web` for the contexts, applies migrations and seeding for all three contexts inside an execution strategy, and then stops.
  - The AppHost runs it with `WaitFor(database)`, and the web app waits on it with `WaitForCompletion(migrations)`.
- **Domain events** (`Encapsulated`):
  - `EncapsulatedDbContext.SaveChangesAsync` collects events from tracked `EntityBase` entries, saves, clears the events, and then publishes them through an `IDomainEventDispatcher`. The web app's implementation uses Mediator.
  - The dispatcher is optional, so the migration service needs no Mediator.
  - This replaces `DataService`, which is deleted.
- **Encapsulated `Complete` endpoint**: it must now call `SaveChangesAsync` to persist, so its domain events are dispatched. That fixes the old "notifications should be sent here but aren't" trap, which only existed because the in-memory version never saved. The comment is updated accordingly.
- **The `AnemicV2` trap stays**: its `Complete` endpoint still skips notifications, because that is the point of that sample.
- **Health check**: `AddDbContextCheck<EncapsulatedDbContext>` tagged `ready`, which shows on `/health`.

## Assumptions

- Domain models change only as far as EF Core needs. `ToDoItem(string name)` in `Encapsulated` binds through EF's constructor binding, and its private setters are mapped by convention. The private `_events` field and the internal `Events` property are not mapped by convention.
- Response shapes stay the same. `ProjectId` is a shadow foreign key, so it is not serialized.

## Phases

### Phase 0: Prerequisites
- [ ] Commit the pending (uncommitted) Aspire AppHost and ServiceDefaults work on this branch as its own commit.
- [ ] Add a local tool manifest with `dotnet-ef` 11.

### Phase 1: EF Core model and contexts
- [ ] Add `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` to the web project.
- [ ] Add `AnemicDbContext`, `AnemicV2DbContext` and `EncapsulatedDbContext`, each with its own schema and migrations history table.
- [ ] Add `IDomainEventDispatcher` and the Mediator-based dispatcher; dispatch from `EncapsulatedDbContext.SaveChangesAsync`.
- [ ] Add idempotent seeding per context.
- [ ] Add the `AddDomainModelingData` registration extension and a design-time factory for each context.
- [ ] Generate an `InitialCreate` migration for each context with `dotnet ef`.

### Phase 2: Endpoints
- [ ] Replace the static `Data` classes and `DataService` with injected contexts in every endpoint.
- [ ] Mutating endpoints load with `AsTracking()` and `Include(ToDoItems)`, then call `SaveChangesAsync`.
- [ ] Remove the startup `Seed` calls from `Program.cs`; register the data services and the health check.

### Phase 3: Migration service and AppHost
- [ ] Add the `DomainModeling.MigrationService` worker (ServiceDefaults + `AddDomainModelingData` + migration worker that stops the host when done).
- [ ] AppHost: add the `migrations` resource (`WithReference(db)`, `WaitFor(db)`); web uses `WaitForCompletion(migrations)`.
- [ ] Add the new project to the `.slnx`.

### Phase 4: Automated tests
New test project `tests/DomainModeling.Web.Tests` (xUnit v3, Shouldly, NSubstitute, Testcontainers.PostgreSql, Mvc.Testing):
- [ ] Unit: `ToDoItem.MarkComplete` registers exactly one `ToDoItemCompletedEvent`, and none when the item is already done.
- [ ] Integration (Testcontainers Postgres): migrations create the tables in each of the three schemas.
- [ ] Integration: seeding is idempotent (migrating twice still leaves one seeded project per schema).
- [ ] Integration: `EncapsulatedDbContext.SaveChangesAsync` publishes pending events through the dispatcher and clears them.
- [ ] Integration (WebApplicationFactory + Testcontainers): for each sample, `GET /<sample>/projects/1` returns the seeded project.
- [ ] Integration: for each sample, `PUT /<sample>/projects` persists the change, as shown by a fresh GET.
- [ ] Integration: `PATCH /Encapsulated/projects/1` persists completion and dispatches one event per item.

New test project `tests/DomainModeling.AppHost.Tests` (Aspire.Hosting.Testing):
- [ ] End-to-end: start the AppHost, wait for `migrations` to complete and `web` to be healthy, and check that `GET /Encapsulated/projects/1` returns the seeded data.

### Phase 5: Independent review
- [ ] A separate review agent (fresh context) reviews the full diff against the issue's acceptance criteria, covering correctness, missed requirements, test gaps, regressions, security, performance and accessibility.
- [ ] Address all significant findings, and record any skipped findings with their reasoning below.

### Phase 6: Final verification
- [ ] `dotnet build && dotnet test && dotnet format --verify-no-changes` runs cleanly after the last code change.
- [ ] Manual check: `dotnet run --project src/DomainModeling.AppHost`; the migrations resource completes, the web app starts, and the endpoints respond.

### Phase 7: Pull request
- [ ] Push the branch and open a PR with `Fixes #2`.

## Review findings not addressed

_(filled in after Phase 5)_
