using DomainModeling.Web.Tests.Infrastructure;
using Npgsql;
using Testcontainers.PostgreSql;

[assembly: AssemblyFixture(typeof(PostgresFixture))]

namespace DomainModeling.Web.Tests.Infrastructure;

/// <summary>
/// One Postgres container for the whole test run. Each test gets its own empty database
/// from <see cref="CreateDatabaseAsync"/>, so tests stay isolated and can run in parallel.
/// </summary>
public sealed class PostgresFixture : IAsyncLifetime
{
  // Matches the image the Aspire AppHost uses.
  private readonly PostgreSqlContainer _container = new PostgreSqlBuilder("postgres:18.6").Build();

  public async ValueTask InitializeAsync() => await _container.StartAsync();

  public async ValueTask DisposeAsync() => await _container.DisposeAsync();

  public async Task<string> CreateDatabaseAsync()
  {
    var databaseName = $"test_{Guid.NewGuid():N}";

    await using var connection = new NpgsqlConnection(_container.GetConnectionString());
    await connection.OpenAsync();
    await using var command = new NpgsqlCommand($"CREATE DATABASE \"{databaseName}\"", connection);
    await command.ExecuteNonQueryAsync();

    return new NpgsqlConnectionStringBuilder(_container.GetConnectionString()) { Database = databaseName }.ConnectionString;
  }
}
