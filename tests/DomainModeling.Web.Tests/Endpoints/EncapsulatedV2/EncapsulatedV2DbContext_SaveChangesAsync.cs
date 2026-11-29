using DomainModeling.Web.Endpoints.EncapsulatedV2;
using DomainModeling.Web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class EncapsulatedV2DbContext_SaveChangesAsync(PostgresFixture postgres)
{
  [Fact]
  public async Task DispatchesCompletedEvent_WhenItemMarkedComplete()
  {
    // Arrange
    var dispatcher = Substitute.For<IDomainEventDispatcher>();
    await using var services = await MigratedServicesAsync(dispatcher);
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>();
    var item = await db.Set<ToDoItem>().AsTracking().FirstAsync(TestContext.Current.CancellationToken);
    item.MarkComplete();

    // Act
    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    // Assert
    await dispatcher.Received(1).DispatchAsync(
      Arg.Is<DomainEventBase>(e => e is ToDoItemCompletedEvent && ((ToDoItemCompletedEvent)e).ToDoItem == item),
      Arg.Any<CancellationToken>());
  }

  [Fact]
  public async Task ClearsPendingEvents_AfterSaving()
  {
    // Arrange
    await using var services = await MigratedServicesAsync(Substitute.For<IDomainEventDispatcher>());
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>();
    var item = await db.Set<ToDoItem>().AsTracking().FirstAsync(TestContext.Current.CancellationToken);
    item.MarkComplete();

    // Act
    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    // Assert
    item.Events.ShouldBeEmpty();
  }

  [Fact]
  public async Task PersistsCompletion_BeforeDispatchingEvent()
  {
    // Arrange: the handler checks the database to see whether the change is already saved
    var connectionString = await postgres.CreateDatabaseAsync();
    bool? persistedWhenDispatched = null;
    var dispatcher = Substitute.For<IDomainEventDispatcher>();
    await using var services = TestDatabase.CreateServices(connectionString, dispatcherV2: dispatcher);
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);
    dispatcher.DispatchAsync(Arg.Any<DomainEventBase>(), Arg.Any<CancellationToken>())
      .Returns(call => new ValueTask(RecordPersistedStateAsync((ToDoItemCompletedEvent)call.Arg<DomainEventBase>())));

    async Task RecordPersistedStateAsync(ToDoItemCompletedEvent completed)
    {
      using var checkScope = services.CreateScope();
      var checkDb = checkScope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>();
      persistedWhenDispatched = await checkDb.Set<ToDoItem>()
        .Where(i => i.Id == completed.ToDoItem.Id)
        .Select(i => i.IsDone)
        .SingleAsync();
    }

    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>();
    var item = await db.Set<ToDoItem>().AsTracking().FirstAsync(TestContext.Current.CancellationToken);
    item.MarkComplete();

    // Act
    await db.SaveChangesAsync(TestContext.Current.CancellationToken);

    // Assert
    persistedWhenDispatched.ShouldBe(true);
  }

  private async Task<ServiceProvider> MigratedServicesAsync(IDomainEventDispatcher dispatcher)
  {
    var services = TestDatabase.CreateServices(await postgres.CreateDatabaseAsync(), dispatcherV2: dispatcher);
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);
    return services;
  }
}
