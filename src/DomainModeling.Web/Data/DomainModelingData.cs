using DomainModeling.Web.Endpoints.Anemic;
using DomainModeling.Web.Endpoints.AnemicV2;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Data;

/// <summary>
/// Shared EF Core configuration for the sample DbContexts. Each sample lives in its own
/// Postgres schema and keeps its own migrations history table in that schema.
/// The web app, the migration service, and the design-time factories all use this
/// so the contexts are configured identically everywhere.
/// </summary>
public static class DomainModelingData
{
  public const string ConnectionStringName = "domainmodeling";

  public static IServiceCollection AddDomainModelingData(this IServiceCollection services, string connectionString)
  {
    services.AddDbContext<AnemicDbContext>(options =>
      Configure(options, connectionString, AnemicDbContext.Schema)
        .UseAsyncSeeding((db, _, ct) => AnemicDbContext.SeedAsync((AnemicDbContext)db, ct)));

    services.AddDbContext<AnemicV2DbContext>(options =>
      Configure(options, connectionString, AnemicV2DbContext.Schema)
        .UseAsyncSeeding((db, _, ct) => AnemicV2DbContext.SeedAsync((AnemicV2DbContext)db, ct)));

    services.AddDbContext<EncapsulatedDbContext>(options =>
      Configure(options, connectionString, EncapsulatedDbContext.Schema)
        .UseAsyncSeeding((db, _, ct) => EncapsulatedDbContext.SeedAsync((EncapsulatedDbContext)db, ct)));

    services.AddDbContext<EncapsulatedV2DbContext>(options =>
      Configure(options, connectionString, EncapsulatedV2DbContext.Schema)
        .UseAsyncSeeding((db, _, ct) => EncapsulatedV2DbContext.SeedAsync((EncapsulatedV2DbContext)db, ct)));

    return services;
  }

  public static string GetRequiredConnectionString(IConfiguration configuration) =>
    configuration.GetConnectionString(ConnectionStringName)
      ?? throw new InvalidOperationException(
        $"Connection string '{ConnectionStringName}' was not found. Run the app through the AppHost, " +
        $"or set ConnectionStrings__{ConnectionStringName}.");

  internal static DbContextOptionsBuilder Configure(DbContextOptionsBuilder options, string connectionString, string schema) =>
    options
      .UseNpgsql(connectionString, npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", schema))
      .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
}
