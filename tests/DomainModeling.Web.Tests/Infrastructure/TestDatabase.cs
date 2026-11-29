using DomainModeling.Web.Data;
using DomainModeling.Web.Endpoints.Anemic;
using DomainModeling.Web.Endpoints.AnemicV2;
using DomainModeling.Web.Endpoints.Encapsulated;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DomainModeling.Web.Tests.Infrastructure;

/// <summary>
/// Builds the same data services the app uses, pointed at a test database.
/// </summary>
public static class TestDatabase
{
  public static ServiceProvider CreateServices(string connectionString, IDomainEventDispatcher? dispatcher = null)
  {
    var services = new ServiceCollection();
    services.AddLogging();
    services.AddDomainModelingData(connectionString);
    if (dispatcher is not null)
    {
      services.AddSingleton(dispatcher);
    }
    return services.BuildServiceProvider();
  }

  /// <summary>
  /// Applies migrations (and therefore seed data) for every sample, as the migration service does.
  /// </summary>
  public static async Task MigrateAllAsync(IServiceProvider services, CancellationToken cancellationToken = default)
  {
    using var scope = services.CreateScope();
    await scope.ServiceProvider.GetRequiredService<AnemicDbContext>().Database.MigrateAsync(cancellationToken);
    await scope.ServiceProvider.GetRequiredService<AnemicV2DbContext>().Database.MigrateAsync(cancellationToken);
    await scope.ServiceProvider.GetRequiredService<EncapsulatedDbContext>().Database.MigrateAsync(cancellationToken);
  }
}
