using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Endpoints.Encapsulated;

/// <summary>
/// Persists the encapsulated model and dispatches its domain events once changes are saved.
/// The dispatcher is optional, so tools such as the migration service can use the context
/// without a mediator.
/// </summary>
public class EncapsulatedDbContext(
  DbContextOptions<EncapsulatedDbContext> options,
  IDomainEventDispatcher? dispatcher = null) : DbContext(options)
{
  public const string Schema = "encapsulated";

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
    entitiesWithEvents.ForEach(entity => entity.ClearDomainEvents());
    if (dispatcher is not null)
    {
      foreach (var domainEvent in domainEvents)
      {
        await dispatcher.DispatchAsync(domainEvent, cancellationToken);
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

  internal static async Task SeedAsync(EncapsulatedDbContext db, CancellationToken cancellationToken)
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
