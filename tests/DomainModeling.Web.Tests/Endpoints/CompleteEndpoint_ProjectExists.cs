using System.Net.Http.Json;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Tests.Infrastructure;
using NSubstitute;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints;

public class CompleteEndpoint_ProjectExists(PostgresFixture postgres)
{
  [Theory]
  [InlineData("Anemic")]
  [InlineData("AnemicV2")]
  [InlineData("Encapsulated")]
  public async Task PersistsAllItemsAsDone_ForEachSample(string sample)
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();
    var ct = TestContext.Current.CancellationToken;

    // Act
    var response = await client.PatchAsync($"/{sample}/projects/1", content: null, ct);
    response.EnsureSuccessStatusCode();

    // Assert: a fresh request reads the change back from the database
    var project = await client.GetFromJsonAsync<ProjectResponse>($"/{sample}/projects/1", ct);
    project!.ToDoItems.Count.ShouldBe(3);
    project.ToDoItems.ShouldAllBe(item => item.IsDone);
  }

  [Fact]
  public async Task DispatchesCompletedEventPerItem_ForEncapsulatedSample()
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var response = await client.PatchAsync("/Encapsulated/projects/1", content: null, TestContext.Current.CancellationToken);
    response.EnsureSuccessStatusCode();

    // Assert
    await factory.Dispatcher.Received(3).DispatchAsync(
      Arg.Is<DomainEventBase>(e => e is ToDoItemCompletedEvent),
      Arg.Any<CancellationToken>());
  }
}
