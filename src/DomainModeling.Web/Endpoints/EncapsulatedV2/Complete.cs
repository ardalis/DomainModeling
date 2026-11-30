using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

public class Complete(EncapsulatedV2DbContext dbContext) : EndpointBaseAsync
    .WithRequest<int>
    .WithActionResult<Project>
{
  /// <summary>
  /// Completes a project and all of its todo items
  /// </summary>
  /// <param name="projectId"></param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  [HttpPatch("[namespace]/projects/{projectId}")]
  [SwaggerOperation(Description = "Complete a Project", Summary = "Complete a Project", Tags = new[] { "EncapsulatedV2" })]
  public override async Task<ActionResult<Project>> HandleAsync(int projectId,
    CancellationToken cancellationToken = default)
  {
    // Rule 8 (Strongly-typed IDs): convert the raw route value at the edge. A non-positive id can't be a project.
    if (!ProjectId.TryFrom(projectId, out var id)) return NotFound();

    var project = await dbContext.Projects
        .AsTracking()
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    if (project == null) return NotFound();
    // Rule 2 (Intention-revealing behavior methods): ask the project to do the work,
    // instead of reaching into its items (which Rule 5 no longer allows anyway).
    project.CompleteAllItems();

    // Each newly completed item raised a domain event, which is dispatched once the changes are saved.
    await dbContext.SaveChangesAsync(cancellationToken);
    return project;
  }
}
