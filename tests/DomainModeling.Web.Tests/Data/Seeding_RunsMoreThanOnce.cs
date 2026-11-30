using DomainModeling.Web.Endpoints.Anemic;
using DomainModeling.Web.Endpoints.AnemicV2;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Endpoints.EncapsulatedV2;
using DomainModeling.Web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace DomainModeling.Web.Tests.Data;

public class Seeding_RunsMoreThanOnce(PostgresFixture postgres)
{
  [Fact]
  public async Task LeavesSingleSeededProject_InEachSchema()
  {
    // Arrange
    await using var services = TestDatabase.CreateServices(await postgres.CreateDatabaseAsync());
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);

    // Act: migrating again re-runs the seeding callbacks
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);

    // Assert
    using var scope = services.CreateScope();
    var ct = TestContext.Current.CancellationToken;
    var counts = new[]
    {
      await scope.ServiceProvider.GetRequiredService<AnemicDbContext>().Projects.CountAsync(ct),
      await scope.ServiceProvider.GetRequiredService<AnemicV2DbContext>().Projects.CountAsync(ct),
      await scope.ServiceProvider.GetRequiredService<EncapsulatedDbContext>().Projects.CountAsync(ct),
      await scope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>().Projects.CountAsync(ct),
    };
    counts.ShouldAllBe(count => count == 1);
  }
}
