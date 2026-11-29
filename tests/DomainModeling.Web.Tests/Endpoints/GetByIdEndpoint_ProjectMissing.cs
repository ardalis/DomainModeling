using System.Net;
using DomainModeling.Web.Tests.Infrastructure;
using Shouldly;

namespace DomainModeling.Web.Tests.Endpoints;

public class GetByIdEndpoint_ProjectMissing(PostgresFixture postgres)
{
  [Theory]
  [InlineData("Anemic")]
  [InlineData("AnemicV2")]
  [InlineData("Encapsulated")]
  [InlineData("EncapsulatedV2")]
  public async Task Returns404_ForEachSample(string sample)
  {
    // Arrange
    await using var factory = await DomainModelingApiFactory.CreateMigratedAsync(postgres);
    var client = factory.CreateClient();

    // Act
    var response = await client.GetAsync($"/{sample}/projects/999", TestContext.Current.CancellationToken);

    // Assert
    response.StatusCode.ShouldBe(HttpStatusCode.NotFound);
  }
}
