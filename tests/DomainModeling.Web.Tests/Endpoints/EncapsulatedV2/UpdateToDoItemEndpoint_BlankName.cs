using System.Net;
using System.Net.Http.Json;
using DomainModeling.Web.Tests.Infrastructure;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class UpdateToDoItemEndpoint_BlankName(PostgresFixture postgres)
{
  [Fact]
  public async Task Returns400_WhenNameIsBlank()
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var response = await client.PutAsJsonAsync("/EncapsulatedV2/projects",
      new { ProjectId = 1, ToDoItemId = 2, UpdatedName = "  ", UpdatedIsDone = false },
      TestContext.Current.CancellationToken);

    // Assert
    response.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
  }
}
