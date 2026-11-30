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

