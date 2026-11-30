using DomainModeling.Web.Data;
using DomainModeling.Web.Endpoints.Encapsulated;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using NSubstitute;

namespace DomainModeling.Web.Tests.Infrastructure;

/// <summary>
/// Hosts the real web app against a dedicated, migrated test database. By default domain events
/// go to <see cref="Dispatcher"/> (Encapsulated) and <see cref="DispatcherV2"/> (EncapsulatedV2),
/// substitutes that tests can inspect; pass <c>useRealDispatcher: true</c> to keep the app's
/// Mediator-based dispatchers and handlers.
/// </summary>
public sealed class DomainModelingApiFactory(string connectionString, bool useRealDispatcher = false)
  : WebApplicationFactory<Program>
{
  public IDomainEventDispatcher Dispatcher { get; } = Substitute.For<IDomainEventDispatcher>();

  public Web.Endpoints.EncapsulatedV2.IDomainEventDispatcher DispatcherV2 { get; } =
    Substitute.For<Web.Endpoints.EncapsulatedV2.IDomainEventDispatcher>();

  public static async Task<DomainModelingApiFactory> CreateMigratedAsync(PostgresFixture postgres, bool useRealDispatcher = false)
  {
    var factory = new DomainModelingApiFactory(await postgres.CreateDatabaseAsync(), useRealDispatcher);
    await TestDatabase.MigrateAllAsync(factory.Services, TestContext.Current.CancellationToken);
    return factory;
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Development");
    // UseSetting is visible to Program.cs before builder.Build(), unlike ConfigureAppConfiguration.
    builder.UseSetting($"ConnectionStrings:{DomainModelingData.ConnectionStringName}", connectionString);
    if (!useRealDispatcher)
    {
      builder.ConfigureTestServices(services =>
      {
        services.Replace(ServiceDescriptor.Singleton(Dispatcher));
        services.Replace(ServiceDescriptor.Singleton(DispatcherV2));
      });
    }
  }
}
