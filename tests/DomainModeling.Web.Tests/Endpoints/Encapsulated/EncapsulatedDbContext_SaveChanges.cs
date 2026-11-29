using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.Encapsulated;

public class EncapsulatedDbContext_SaveChanges(PostgresFixture postgres)
{
  [Fact]
  public async Task ThrowsNotSupported_WhenEntitiesHavePendingEvents()
  {
    // Arrange
    await using var services = TestDatabase.CreateServices(await postgres.CreateDatabaseAsync());
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EncapsulatedDbContext>();
    var item = await db.Set<ToDoItem>().AsTracking().FirstAsync(TestContext.Current.CancellationToken);
    item.MarkComplete();

    // Act / Assert: the synchronous path cannot dispatch events, so it must not silently drop them
    Should.Throw<NotSupportedException>(() => db.SaveChanges());
  }
}
