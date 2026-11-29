using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithPgAdmin();

// Keep data between runs by default; tests turn this off to start from a fresh database.
if (builder.Configuration.GetValue("DomainModeling:UseDataVolume", defaultValue: true))
{
  postgres.WithDataVolume();
}

var database = postgres.AddDatabase("domainmodeling");

// Applies EF Core migrations and seed data for every sample schema, then exits.
var migrations = builder.AddDotnetProject("migrations", "../DomainModeling.MigrationService/DomainModeling.MigrationService.csproj")
    .WithReference(database)
    .WaitFor(database);

builder.AddDotnetProject("web", "../DomainModeling.Web/DomainModeling.Web.csproj")
    .WithReference(database)
    .WaitForCompletion(migrations)
    .WithHttpHealthCheck("/health")
    .WithUrlForEndpoint("https", url => url.Url = "/swagger");

builder.Build().Run();
