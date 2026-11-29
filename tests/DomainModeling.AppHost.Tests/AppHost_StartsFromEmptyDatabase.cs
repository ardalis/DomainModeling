using System.Net.Http.Json;
using Aspire.Hosting;
using Aspire.Hosting.ApplicationModel;
using Aspire.Hosting.Testing;
using Shouldly;

namespace DomainModeling.AppHost.Tests;

public class AppHost_StartsFromEmptyDatabase
{
  private static readonly TimeSpan StartupTimeout = TimeSpan.FromMinutes(5);

  [Fact]
  public async Task ServesSeededProjectForEverySample_AfterMigrationsComplete()
  {
    // Arrange: no data volume, so the database starts empty and the migration step must create everything
    var ct = TestContext.Current.CancellationToken;
    var builder = await DistributedApplicationTestingBuilder.CreateAsync<Projects.DomainModeling_AppHost>(
      ["DomainModeling:UseDataVolume=false"], ct);
    await using var app = await builder.BuildAsync(ct);

    using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
    timeout.CancelAfter(StartupTimeout);
    await app.StartAsync(timeout.Token);

    var migrations = await app.ResourceNotifications.WaitForResourceAsync(
      "migrations", e => KnownResourceStates.TerminalStates.Contains(e.Snapshot.State?.Text), timeout.Token);
    migrations.Snapshot.ExitCode.ShouldBe(0);
    await app.ResourceNotifications.WaitForResourceHealthyAsync("web", timeout.Token);

    // Act
    using var client = app.CreateHttpClient("web", "https");
    string[] samples = ["Anemic", "AnemicV2", "Encapsulated", "EncapsulatedV2"];
    var projects = new List<ProjectResponse?>();
    foreach (var sample in samples)
    {
      projects.Add(await client.GetFromJsonAsync<ProjectResponse>($"/{sample}/projects/1", ct));
    }

    // Assert: the migration step created and seeded every sample's schema
    projects.ShouldAllBe(project =>
      project != null &&
      project.Name == "First Project!" &&
      project.ToDoItems.Select(i => i.Name).SequenceEqual(new[] { "Write Sample Code", "Write Blog Post", "Send Newsletter" }));
  }

  private sealed record ProjectResponse(int Id, string Name, List<ToDoItemResponse> ToDoItems);

  private sealed record ToDoItemResponse(int Id, string Name, bool IsDone);
}
