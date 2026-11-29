using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

public class UpdateToDoItem(EncapsulatedV2DbContext dbContext) : EndpointBaseAsync
    .WithRequest<UpdateToDoItemRequest>
    .WithActionResult<Project>
{
  /// <summary>
  /// Updates a ToDoItem
  /// </summary>
  /// <param name="request"></param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  [HttpPut("[namespace]/projects")]
  public override async Task<ActionResult<Project>> HandleAsync(UpdateToDoItemRequest request,
    CancellationToken cancellationToken = default)
  {
    var project = await dbContext.Projects
        .AsTracking()
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == request.ProjectId, cancellationToken);
    if (project == null) return NotFound();
    var item = project.ToDoItems
        .FirstOrDefault(i => i.Id == request.ToDoItemId);
    if (item == null) return NotFound();
    if (request.UpdatedIsDone)
    {
      item.MarkComplete();
    }
    item.Name = request.UpdatedName;

    await dbContext.SaveChangesAsync(cancellationToken);
    return project;
  }
}
