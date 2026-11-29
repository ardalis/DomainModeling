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
/// Hosts the real web app against a dedicated, migrated test database. Domain events go to
/// <see cref="Dispatcher"/>, a substitute that tests can inspect.
/// </summary>
public sealed class DomainModelingApiFactory(string connectionString) : WebApplicationFactory<Program>
{
  public IDomainEventDispatcher Dispatcher { get; } = Substitute.For<IDomainEventDispatcher>();

  public static async Task<DomainModelingApiFactory> CreateMigratedAsync(PostgresFixture postgres)
  {
    var factory = new DomainModelingApiFactory(await postgres.CreateDatabaseAsync());
    await TestDatabase.MigrateAllAsync(factory.Services, TestContext.Current.CancellationToken);
    return factory;
  }

  protected override void ConfigureWebHost(IWebHostBuilder builder)
  {
    builder.UseEnvironment("Development");
    // UseSetting is visible to Program.cs before builder.Build(), unlike ConfigureAppConfiguration.
    builder.UseSetting($"ConnectionStrings:{DomainModelingData.ConnectionStringName}", connectionString);
    builder.ConfigureTestServices(services =>
      services.Replace(ServiceDescriptor.Singleton(Dispatcher)));
  }
}
