using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

/// <summary>
/// Persists the encapsulated model and dispatches its domain events once changes are saved.
/// The dispatcher is optional, so tools such as the migration service can use the context
/// without a mediator.
/// </summary>
public class EncapsulatedV2DbContext(
  DbContextOptions<EncapsulatedV2DbContext> options,
  IDomainEventDispatcher? dispatcher = null) : DbContext(options)
{
  public const string Schema = "encapsulatedv2";

  public DbSet<Project> Projects => Set<Project>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.HasDefaultSchema(Schema);
  }

  public override async Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
  {
    var entitiesWithEvents = ChangeTracker.Entries<EntityBase>()
      .Select(entry => entry.Entity)
      .Where(entity => entity.Events.Any())
      .ToList();
    var domainEvents = entitiesWithEvents.SelectMany(entity => entity.Events).ToList();

    var result = await base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);

    // Publish only once the changes are persisted, so handlers never see unsaved state.
    // This is best-effort, in-process dispatch (no outbox): if a handler fails, the data is
    // already saved. Every event is still dispatched, and any failures are rethrown afterwards.
    entitiesWithEvents.ForEach(entity => entity.ClearDomainEvents());
    if (dispatcher is not null)
    {
      List<Exception> failures = [];
      foreach (var domainEvent in domainEvents)
      {
        try
        {
          await dispatcher.DispatchAsync(domainEvent, cancellationToken);
        }
        catch (Exception ex)
        {
          failures.Add(ex);
        }
      }

      if (failures.Count > 0)
      {
        throw new AggregateException("One or more domain event handlers failed after changes were saved.", failures);
      }
    }

    return result;
  }

  public override int SaveChanges(bool acceptAllChangesOnSuccess)
  {
    if (ChangeTracker.Entries<EntityBase>().Any(entry => entry.Entity.Events.Any()))
    {
      throw new NotSupportedException(
        "Entities have pending domain events. Use SaveChangesAsync so the events are dispatched.");
    }

    return base.SaveChanges(acceptAllChangesOnSuccess);
  }

  internal static async Task SeedAsync(EncapsulatedV2DbContext db, CancellationToken cancellationToken)
  {
    if (await db.Projects.AnyAsync(cancellationToken)) return;

    var project = new Project { Name = "First Project!" };
    project.ToDoItems.Add(new ToDoItem("Write Sample Code"));
    project.ToDoItems.Add(new ToDoItem("Write Blog Post"));
    project.ToDoItems.Add(new ToDoItem("Send Newsletter"));

    db.Projects.Add(project);
    await db.SaveChangesAsync(cancellationToken);
  }
}
