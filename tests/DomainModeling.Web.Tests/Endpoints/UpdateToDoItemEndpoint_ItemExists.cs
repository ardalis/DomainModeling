using System.Net.Http.Json;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Tests.Infrastructure;
using NSubstitute;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints;

public class UpdateToDoItemEndpoint_ItemExists(PostgresFixture postgres)
{
  [Theory]
  [InlineData("Anemic")]
  [InlineData("AnemicV2")]
  [InlineData("Encapsulated")]
  public async Task PersistsNewNameAndCompletion_ForEachSample(string sample)
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();
    var ct = TestContext.Current.CancellationToken;

    // Act
    var response = await client.PutAsJsonAsync($"/{sample}/projects",
      new { ProjectId = 1, ToDoItemId = 2, UpdatedName = "Publish Blog Post", UpdatedIsDone = true }, ct);
    response.EnsureSuccessStatusCode();

    // Assert: a fresh request reads the change back from the database
    var project = await client.GetFromJsonAsync<ProjectResponse>($"/{sample}/projects/1", ct);
    project!.ToDoItems.Single(i => i.Id == 2).ShouldBe(new ToDoItemResponse(2, "Publish Blog Post", "", true));
  }

  [Fact]
  public async Task DispatchesSingleCompletedEvent_ForEncapsulatedSample()
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var response = await client.PutAsJsonAsync("/Encapsulated/projects",
      new { ProjectId = 1, ToDoItemId = 2, UpdatedName = "Write Blog Post", UpdatedIsDone = true },
      TestContext.Current.CancellationToken);
    response.EnsureSuccessStatusCode();

    // Assert
    await factory.Dispatcher.Received(1).DispatchAsync(
      Arg.Is<DomainEventBase>(e => e is ToDoItemCompletedEvent && ((ToDoItemCompletedEvent)e).ToDoItem.Id == 2),
      Arg.Any<CancellationToken>());
  }
}
