using DomainModeling.Web.Endpoints.Anemic;
using DomainModeling.Web.Endpoints.AnemicV2;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DomainModeling.Web.Data;

// Used only by the dotnet-ef CLI to create migrations. It never connects to this database.
internal static class DesignTime
{
  public const string ConnectionString = "Host=localhost;Database=domainmodeling";

  public static DbContextOptions<TContext> Options<TContext>(string schema) where TContext : DbContext
  {
    var builder = new DbContextOptionsBuilder<TContext>();
    DomainModelingData.Configure(builder, ConnectionString, schema);
    return builder.Options;
  }
}

internal sealed class AnemicDbContextFactory : IDesignTimeDbContextFactory<AnemicDbContext>
{
  public AnemicDbContext CreateDbContext(string[] args) =>
    new(DesignTime.Options<AnemicDbContext>(AnemicDbContext.Schema));
}

internal sealed class AnemicV2DbContextFactory : IDesignTimeDbContextFactory<AnemicV2DbContext>
{
  public AnemicV2DbContext CreateDbContext(string[] args) =>
    new(DesignTime.Options<AnemicV2DbContext>(AnemicV2DbContext.Schema));
}

internal sealed class EncapsulatedDbContextFactory : IDesignTimeDbContextFactory<EncapsulatedDbContext>
{
  public EncapsulatedDbContext CreateDbContext(string[] args) =>
    new(DesignTime.Options<EncapsulatedDbContext>(EncapsulatedDbContext.Schema));
}

internal sealed class EncapsulatedV2DbContextFactory : IDesignTimeDbContextFactory<EncapsulatedV2DbContext>
{
  public EncapsulatedV2DbContext CreateDbContext(string[] args) =>
    new(DesignTime.Options<EncapsulatedV2DbContext>(EncapsulatedV2DbContext.Schema));
}
