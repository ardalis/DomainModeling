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

  // Rule 8 (Strongly-typed IDs) + Rule 9 (Value objects over primitives): the database still stores
  // plain ints and strings. Vogen generates the EF Core converters, so the domain never sees the primitives.
  protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
  {
    configurationBuilder.Properties<ProjectId>().HaveConversion<ProjectId.EfCoreValueConverter>();
    configurationBuilder.Properties<ToDoItemId>().HaveConversion<ToDoItemId.EfCoreValueConverter>();
    configurationBuilder.Properties<ProjectName>().HaveConversion<ProjectName.EfCoreValueConverter>();
    configurationBuilder.Properties<ToDoItemName>().HaveConversion<ToDoItemName.EfCoreValueConverter>();
  }

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.HasDefaultSchema(Schema);

    modelBuilder.Entity<Project>(project =>
    {
      // Rule 8 (Strongly-typed IDs): "Unassigned" marks a new project, so the database generates its id.
      project.Property(p => p.Id).ValueGeneratedOnAdd().HasSentinel(ProjectId.Unassigned);
      // Rule 5 (Encapsulated collections): EF Core reads and writes the private _toDoItems field,
      // because the public ToDoItems property is read-only.
      project.Navigation(p => p.ToDoItems).UsePropertyAccessMode(PropertyAccessMode.Field);
    });

    modelBuilder.Entity<ToDoItem>(item =>
    {
      // Rule 8 (Strongly-typed IDs): see Project above.
      item.Property(i => i.Id).ValueGeneratedOnAdd().HasSentinel(ToDoItemId.Unassigned);
    });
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

    // Rule 4 (Factory methods) + Rule 6 (The aggregate root guards its children): even seed data
    // goes through the same front door as application code.
    var project = Project.Create(ProjectName.From("First Project!"));
    project.AddItem(ToDoItemName.From("Write Sample Code"));
    project.AddItem(ToDoItemName.From("Write Blog Post"));
    project.AddItem(ToDoItemName.From("Send Newsletter"));

    db.Projects.Add(project);
    await db.SaveChangesAsync(cancellationToken);
  }
}
