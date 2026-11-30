using System.Net.Http.Json;
using DomainModeling.Web.Tests.Infrastructure;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

[Collection(nameof(ConsoleCapture))]
public class UpdateToDoItemEndpoint_RealMediator(PostgresFixture postgres)
{
  [Fact]
  public async Task RunsCompletedItemHandler_WhenItemMarkedDone()
  {
    // Arrange: keep the app's Mediator dispatcher, so the event reaches ToDoItem.CompletedItemHandler,
    // which reports through NotificationService (Console output).
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres, useRealDispatcher: true);
    var client = factory.CreateClient();
    var originalOut = Console.Out;
    using var output = new StringWriter();
    Console.SetOut(output);

    try
    {
      // Act
      var response = await client.PutAsJsonAsync("/EncapsulatedV2/projects",
        new { ProjectId = 1, ToDoItemId = 2, UpdatedName = "Write Blog Post", UpdatedIsDone = true },
        TestContext.Current.CancellationToken);
      response.EnsureSuccessStatusCode();
    }
    finally
    {
      Console.SetOut(originalOut);
    }

    // Assert
    output.ToString().ShouldContain("Item Write Blog Post is complete.");
  }
}
