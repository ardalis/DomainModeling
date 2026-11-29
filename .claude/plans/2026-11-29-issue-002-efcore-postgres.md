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
- [x] Commit the pending (uncommitted) Aspire AppHost and ServiceDefaults work on this branch as its own commit.
- [x] Add a local tool manifest with `dotnet-ef` 11.

### Phase 1: EF Core model and contexts
- [x] Add `Microsoft.EntityFrameworkCore.Design`, `Npgsql.EntityFrameworkCore.PostgreSQL` and `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore` to the web project.
- [x] Add `AnemicDbContext`, `AnemicV2DbContext` and `EncapsulatedDbContext`, each with its own schema and migrations history table.
- [x] Add `IDomainEventDispatcher` and the Mediator-based dispatcher; dispatch from `EncapsulatedDbContext.SaveChangesAsync`.
- [x] Add idempotent seeding per context.
- [x] Add the `AddDomainModelingData` registration extension and a design-time factory for each context.
- [x] Generate an `InitialCreate` migration for each context with `dotnet ef`.

### Phase 2: Endpoints
- [x] Replace the static `Data` classes and `DataService` with injected contexts in every endpoint.
- [x] Mutating endpoints load with `AsTracking()` and `Include(ToDoItems)`, then call `SaveChangesAsync`.
- [x] Remove the startup `Seed` calls from `Program.cs`; register the data services and the health check.

### Phase 3: Migration service and AppHost
- [x] Add the `DomainModeling.MigrationService` worker (ServiceDefaults + `AddDomainModelingData` + migration worker that stops the host when done).
- [x] AppHost: add the `migrations` resource (`WithReference(db)`, `WaitFor(db)`); web uses `WaitForCompletion(migrations)`.
- [x] Add the new project to the `.slnx`.

### Phase 4: Automated tests
New test project `tests/DomainModeling.Web.Tests` (xUnit v3, Shouldly, NSubstitute, Testcontainers.PostgreSql, Mvc.Testing):
- [x] Unit: `ToDoItem.MarkComplete` registers exactly one `ToDoItemCompletedEvent`, and none when the item is already done.
- [x] Integration (Testcontainers Postgres): migrations create the tables in each of the three schemas.
- [x] Integration: seeding is idempotent (migrating twice still leaves one seeded project per schema).
- [x] Integration: `EncapsulatedDbContext.SaveChangesAsync` publishes pending events through the dispatcher and clears them.
- [x] Integration (WebApplicationFactory + Testcontainers): for each sample, `GET /<sample>/projects/1` returns the seeded project.
- [x] Integration: for each sample, `PUT /<sample>/projects` persists the change, as shown by a fresh GET.
- [x] Integration: `PATCH /Encapsulated/projects/1` persists completion and dispatches one event per item.

New test project `tests/DomainModeling.AppHost.Tests` (Aspire.Hosting.Testing):
- [x] End-to-end: start the AppHost, wait for `migrations` to complete and `web` to be healthy, and check that `GET /Encapsulated/projects/1` returns the seeded data.

### Phase 5: Independent review
- [x] A separate review agent (fresh context) reviews the full diff against the issue's acceptance criteria, covering correctness, missed requirements, test gaps, regressions, security, performance and accessibility.
- [x] Address all significant findings, and record any skipped findings with their reasoning below.

### Phase 6: Final verification
- [x] `dotnet build && dotnet test && dotnet format --verify-no-changes` runs cleanly after the last code change.
- [x] Manual check: `dotnet run --project src/DomainModeling.AppHost`; the migrations resource completes, the web app starts, and the endpoints respond.

### Phase 7: Pull request
- [x] Push the branch and open a PR with `Fixes #2`: https://github.com/ardalis/DomainModeling/pull/3

## Review findings

An independent review agent reviewed the full diff. It found no high-severity issues.

### Addressed
1. **Events lost if a handler throws after the save.** `EncapsulatedDbContext.SaveChangesAsync` now dispatches every event even when an earlier handler fails, then throws an `AggregateException`. A code comment documents that dispatch is best-effort with no outbox. Covered by `EncapsulatedDbContext_SaveChangesAsyncHandlerFails`.
2. **No test ran the real Mediator dispatcher and handler.** Added `UpdateToDoItemEndpoint_RealMediator`. It keeps the app's dispatcher and checks that `CompletedItemHandler` actually ran, by capturing `NotificationService`'s console output in a non-parallel collection.
3. **The `.editorconfig` migrations glob didn't match, so the formatter had rewritten migrations.** Fixed by regenerating the migrations with `dotnet ef`. The owner then asked for LF and 2-space indentation everywhere, so the generated-code exclusion was removed and the migrations now follow the repo style too. Future `dotnet ef migrations add` output needs a `dotnet format` run before committing; the verify command catches it if not.
4. **`web` had no HTTP health check in the AppHost.** Added `.WithHttpHealthCheck("/health")`, so Aspire's health status, and the end-to-end test's wait, reflect real readiness, including the Postgres `ready` check.
6. **Demo data persists between runs and there was no way to reset it.** The README now documents removing the volume, or running with `--DomainModeling:UseDataVolume=false`.
7. **A cancelled migration run was reported as a failure, and the execution strategy did nothing.** Cancellation during shutdown now logs a warning instead of exiting with code 1. The no-op `CreateExecutionStrategy` wrapper was removed: retries aren't configured, and the AppHost already waits for the database to be ready.
9. **`ShouldAllBe` passes vacuously on an empty list.** The test now also asserts the item count.
10. **Missing final newlines** in `dotnet-tools.json` and `aspire.config.json`: fixed.

### Not addressed (with reasoning)
5. **The Encapsulated `Complete` endpoint now dispatches its events.** This is intentional; see Design. With persistence, the endpoint must call `SaveChangesAsync`, and saving is what dispatches events in the encapsulated model. The old missing notification was an accident of the in-memory `DataService`, and the AnemicV2 trap is unchanged. **Flagged to the owner for sign-off.**
8. **Seeding is async-only, so `dotnet ef database update` doesn't seed.** The supported path is the AppHost's migration service, which seeds. Duplicating every seed method in sync form isn't worth it for a sample.
10. **The `ToDoItem` table is singular, its FK is nullable, and `DomainModeling.Web.xml` is a tracked build output.** Changing the table name or FK would mean changing the domain models (adding a `DbSet` or a required navigation), which is out of scope. The XML doc file was already tracked on `main` and is left as is.
