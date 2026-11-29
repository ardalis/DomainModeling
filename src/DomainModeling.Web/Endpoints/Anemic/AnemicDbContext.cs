using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Endpoints.Anemic;

public class AnemicDbContext(DbContextOptions<AnemicDbContext> options) : DbContext(options)
{
  public const string Schema = "anemic";

  public DbSet<Project> Projects => Set<Project>();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.HasDefaultSchema(Schema);
  }

  internal static async Task SeedAsync(AnemicDbContext db, CancellationToken cancellationToken)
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
