# Domain Modeling

Some examples showing domain modeling tips and traps

## Running

Requires the .NET 11 SDK and Docker (or another container runtime).

```bash
dotnet run --project src/DomainModeling.AppHost
```

This starts the Aspire dashboard, a PostgreSQL container (with pgAdmin), a `migrations` step, and the web API. Open the `web` resource from the dashboard to reach Swagger.

Each sample (`Anemic`, `AnemicV2`, `Encapsulated`, `EncapsulatedV2`) is persisted with EF Core in its own Postgres schema. The `migrations` resource (`src/DomainModeling.MigrationService`) applies the EF Core migrations and seed data, then exits; the web API starts only after it completes successfully.

Data is kept in a Docker volume between runs. To start over with fresh sample data, stop the AppHost and delete the Postgres data volume (`docker volume ls`, then `docker volume rm <name>`), or run with `--DomainModeling:UseDataVolume=false` to use a throwaway database:

```bash
dotnet run --project src/DomainModeling.AppHost -- --DomainModeling:UseDataVolume=false
```

## EncapsulatedV2: 10 techniques for locking down a domain model

The `EncapsulatedV2` sample encapsulates the aggregate root (`Project`) as well as its child (`ToDoItem`). Comments in the code cite the rule each line relies on:

1. **Private setters**: no direct writes to state through properties.
2. **Intention-revealing behavior methods**: `project.CompleteItem(id)`, not `item.IsDone = true`.
3. **Always-valid construction**: no public parameterless constructors; EF Core gets a private one.
4. **Factory methods**: `Project.Create` and `Project.AddItem` for new objects, kept apart from rehydration.
5. **Encapsulated collections**: expose `IReadOnlyCollection<T>`, keep the `List<T>` private.
6. **The aggregate root guards its children**: child mutators are `internal`; all changes go through `Project`.
7. **Aggregate-wide invariants live in the root**: item names are unique within a project.
8. **Strongly-typed IDs**: `ProjectId` and `ToDoItemId` ([Vogen](https://github.com/SteveDunn/Vogen)).
9. **Value objects over primitives**: `ProjectName` and `ToDoItemName` hold the validation, so entities need no guard clauses.
10. **Domain events**: side effects such as notifications are raised by the entity and handled elsewhere.

**Bonus: architecture tests.** `tests/DomainModeling.Web.ArchitectureTests` uses [NetArchTest](https://github.com/BenMorris/NetArchTest) to check these rules on every build.

## Tests

```bash
dotnet test
```

The tests need Docker: integration tests use Testcontainers for PostgreSQL, and `DomainModeling.AppHost.Tests` starts the whole AppHost.

To add a migration for one of the samples (the `dotnet-ef` tool is in the local tool manifest; run `dotnet tool restore` first):

```bash
dotnet ef migrations add <Name> --project src/DomainModeling.Web --context EncapsulatedDbContext --output-dir Data/Migrations/Encapsulated
```

## Related Articles

- [Domain Modeling - Anemic Models](https://ardalis.com/domain-modeling-anemic-models/)
- [Domain Modeling - Encapsulation](https://ardalis.com/domain-modeling-encapsulation/)

