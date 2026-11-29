using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace DomainModeling.Web.Endpoints.AnemicV2;

public class Complete(AnemicV2DbContext dbContext) : EndpointBaseAsync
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
  [SwaggerOperation(Description = "Complete a Project", Summary = "Complete a Project", Tags = new[] { "Anemic" })]
  public override async Task<ActionResult<Project>> HandleAsync(int projectId,
    CancellationToken cancellationToken = default)
  {
    var project = await dbContext.Projects
        .AsTracking()
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    if (project == null) return NotFound();
    project.ToDoItems.ForEach(item => item.IsDone = true); // Notifications should be sent here but aren't

    await dbContext.SaveChangesAsync(cancellationToken);
    return project;
  }
}
