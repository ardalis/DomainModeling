using System.Net;
using System.Net.Http.Json;
using DomainModeling.Web.Tests.Infrastructure;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints.EncapsulatedV2;

public class UpdateToDoItemEndpoint_DuplicateName(PostgresFixture postgres)
{
  [Fact]
  public async Task Returns409_WhenAnotherItemInProjectHasThatName()
  {
    // Arrange: item 1 is the seeded "Write Sample Code"
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var response = await client.PutAsJsonAsync("/EncapsulatedV2/projects",
      new { ProjectId = 1, ToDoItemId = 2, UpdatedName = "write sample code", UpdatedIsDone = false },
      TestContext.Current.CancellationToken);

    // Assert
    response.StatusCode.ShouldBe(HttpStatusCode.Conflict);
  }
}
