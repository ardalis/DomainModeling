using System.Net.Http.Json;
using DomainModeling.Web.Tests.Infrastructure;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints;

public class GetByIdEndpoint_ProjectExists(PostgresFixture postgres)
{
  [Theory]
  [InlineData("Anemic")]
  [InlineData("AnemicV2")]
  [InlineData("Encapsulated")]
  [InlineData("EncapsulatedV2")]
  public async Task ReturnsSeededProjectWithItemsInOrder_ForEachSample(string sample)
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var project = await client.GetFromJsonAsync<ProjectResponse>(
      $"/{sample}/projects/1", TestContext.Current.CancellationToken);

    // Assert
    project.ShouldNotBeNull();
    project.Name.ShouldBe("First Project!");
    project.ToDoItems.ShouldBe(
    [
      new ToDoItemResponse(1, "Write Sample Code", "", false),
      new ToDoItemResponse(2, "Write Blog Post", "", false),
      new ToDoItemResponse(3, "Send Newsletter", "", false),
    ]);
  }
}
