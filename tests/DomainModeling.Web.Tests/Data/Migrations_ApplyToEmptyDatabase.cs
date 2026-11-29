using DomainModeling.Web.Tests.Infrastructure;
using Npgsql;
using Shouldly;

namespace DomainModeling.Web.Tests.Data;

public class Migrations_ApplyToEmptyDatabase(PostgresFixture postgres)
{
  [Theory]
  [InlineData("anemic")]
  [InlineData("anemicv2")]
  [InlineData("encapsulated")]
  [InlineData("encapsulatedv2")]
  public async Task CreatesTablesAndHistoryInOwnSchema_ForEachSample(string schema)
  {
    // Arrange
    var connectionString = await postgres.CreateDatabaseAsync();
    await using var services = TestDatabase.CreateServices(connectionString);

    // Act
    await TestDatabase.MigrateAllAsync(services, TestContext.Current.CancellationToken);

    // Assert
    var tables = await GetTablesAsync(connectionString, schema);
    tables.ShouldBe(["Projects", "ToDoItem", "__EFMigrationsHistory"], ignoreOrder: true);
  }

  private static async Task<List<string>> GetTablesAsync(string connectionString, string schema)
  {
    await using var connection = new NpgsqlConnection(connectionString);
    await connection.OpenAsync(TestContext.Current.CancellationToken);
    await using var command = new NpgsqlCommand(
      "select table_name from information_schema.tables where table_schema = @schema", connection);
    command.Parameters.AddWithValue("schema", schema);

    var tables = new List<string>();
    await using var reader = await command.ExecuteReaderAsync(TestContext.Current.CancellationToken);
    while (await reader.ReadAsync(TestContext.Current.CancellationToken))
    {
      tables.Add(reader.GetString(0));
    }
    return tables;
  }
}
