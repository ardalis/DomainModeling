# Domain Modeling

Some examples showing domain modeling tips and traps

## Running

Requires the .NET 11 SDK and Docker (or another container runtime).

```bash
dotnet run --project src/DomainModeling.AppHost
```

This starts the Aspire dashboard, a PostgreSQL container (with pgAdmin), and the web API. Open the `web` resource from the dashboard to reach Swagger.

## Related Articles

- [Domain Modeling - Anemic Models](https://ardalis.com/domain-modeling-anemic-models/)
- [Domain Modeling - Encapsulation](https://ardalis.com/domain-modeling-encapsulation/)

