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
    // Rule 8 (Strongly-typed IDs): convert raw request values at the edge.
    if (!ProjectId.TryFrom(request.ProjectId, out var projectId)) return NotFound();
    if (!ToDoItemId.TryFrom(request.ToDoItemId, out var itemId)) return NotFound();

    // Rule 9 (Value objects over primitives): the value object decides whether the name is valid,
    // so a bad name becomes a 400 here instead of an exception deep in the domain.
    var newName = ToDoItemName.TryFrom(request.UpdatedName);
    if (!newName.IsSuccess) return BadRequest(newName.Error.ErrorMessage);

    var project = await dbContext.Projects
        .AsTracking()
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    if (project == null) return NotFound();
    if (project.ToDoItems.All(i => i.Id != itemId)) return NotFound();

    // Rule 6 (The aggregate root guards its children): every change goes through the project,
    // which can check the rules that involve the other items.
    try
    {
      project.RenameItem(itemId, newName.ValueObject);
    }
    catch (DuplicateToDoItemNameException ex)
    {
      // Rule 7 (Aggregate-wide invariants live in the root): the project refused a duplicate name.
      return Conflict(ex.Message);
    }
    if (request.UpdatedIsDone)
    {
      project.CompleteItem(itemId);
    }

    await dbContext.SaveChangesAsync(cancellationToken);
    return project;
  }
}
