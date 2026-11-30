using DomainModeling.Web.Endpoints.Anemic;
using DomainModeling.Web.Endpoints.AnemicV2;
using DomainModeling.Web.Endpoints.Encapsulated;
using DomainModeling.Web.Endpoints.EncapsulatedV2;
using Microsoft.EntityFrameworkCore;

namespace DomainModeling.MigrationService;

public sealed class MigrationWorker(
  IServiceProvider serviceProvider,
  IHostApplicationLifetime lifetime,
  ILogger<MigrationWorker> logger) : BackgroundService
{
  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    try
    {
      using var scope = serviceProvider.CreateScope();
      var services = scope.ServiceProvider;

      await MigrateAsync(services.GetRequiredService<AnemicDbContext>(), stoppingToken);
      await MigrateAsync(services.GetRequiredService<AnemicV2DbContext>(), stoppingToken);
      await MigrateAsync(services.GetRequiredService<EncapsulatedDbContext>(), stoppingToken);
      await MigrateAsync(services.GetRequiredService<EncapsulatedV2DbContext>(), stoppingToken);

      logger.LogInformation("All sample schemas are migrated and seeded.");
    }
    catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
    {
      // The host is shutting down (for example, the AppHost was stopped); not a migration failure.
      logger.LogWarning("Migrations were cancelled before they finished.");
    }
    catch (Exception ex)
    {
      logger.LogError(ex, "Applying migrations failed.");
      // A non-zero exit code makes the AppHost report the migrations resource as failed,
      // so the web app (which waits for it to complete) does not start.
      Environment.ExitCode = 1;
    }
    finally
    {
      lifetime.StopApplication();
    }
  }

  private async Task MigrateAsync(DbContext dbContext, CancellationToken cancellationToken)
  {
    var pending = (await dbContext.Database.GetPendingMigrationsAsync(cancellationToken)).ToList();
    logger.LogInformation("{Context}: applying {Count} pending migration(s).", dbContext.GetType().Name, pending.Count);

    // MigrateAsync also runs the context's UseAsyncSeeding callback.
    await dbContext.Database.MigrateAsync(cancellationToken);
  }
}
