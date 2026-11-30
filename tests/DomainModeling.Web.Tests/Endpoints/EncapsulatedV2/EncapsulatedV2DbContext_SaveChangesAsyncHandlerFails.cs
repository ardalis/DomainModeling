using DomainModeling.Web.Endpoints.EncapsulatedV2;
using DomainModeling.Web.Tests.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NSubstitute;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class EncapsulatedV2DbContext_SaveChangesAsyncHandlerFails(PostgresFixture postgres)
{
  [Fact]
  public async Task DispatchesRemainingEventsThenThrows_WhenFirstHandlerThrows()
  {
    // Arrange: two items complete; the first dispatch fails
    var dispatcher = Substitute.For<IDomainEventDispatcher>();
    dispatcher.DispatchAsync(Arg.Any<DomainEventBase>(), Arg.Any<CancellationToken>())
      .Returns(_ => ValueTask.FromException(new InvalidOperationException("handler failed")), _ => ValueTask.CompletedTask);
    await using var services = TestDatabase.CreateServices(await postgres.CreateDatabaseAsync(), dispatcherV2: dispatcher);
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);
    using var scope = services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<EncapsulatedV2DbContext>();
    var items = await db.Set<ToDoItem>().AsTracking().OrderBy(i => i.Id).Take(2).ToListAsync(TestContext.Current.CancellationToken);
    items.ForEach(item => item.MarkComplete());

    // Act
    var exception = await Should.ThrowAsync<AggregateException>(() => db.SaveChangesAsync(TestContext.Current.CancellationToken));

    // Assert
    exception.InnerExceptions.ShouldHaveSingleItem().Message.ShouldBe("handler failed");
    await dispatcher.Received(2).DispatchAsync(Arg.Any<DomainEventBase>(), Arg.Any<CancellationToken>());
  }
}
