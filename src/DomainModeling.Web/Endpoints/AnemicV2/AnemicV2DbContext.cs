using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Endpoints.AnemicV2;

public class AnemicV2DbContext(DbContextOptions<AnemicV2DbContext> options) : DbContext(options)
{
  public const string Schema = "anemicv2";

  public DbSet<Project> Projects => Set<Project>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.HasDefaultSchema(Schema);
  }

  internal static async Task SeedAsync(AnemicV2DbContext db, CancellationToken cancellationToken)
  {
    if (await db.Projects.AnyAsync(cancellationToken)) return;

    var project = new Project { Name = "First Project!" };
    project.ToDoItems.Add(new ToDoItem { Name = "Write Sample Code" });
    project.ToDoItems.Add(new ToDoItem { Name = "Write Blog Post" });
    project.ToDoItems.Add(new ToDoItem { Name = "Send Newsletter" });

    db.Projects.Add(project);
    await db.SaveChangesAsync(cancellationToken);
  }
}
