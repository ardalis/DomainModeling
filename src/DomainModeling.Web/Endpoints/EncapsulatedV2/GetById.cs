using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace DomainModeling.Web.Endpoints.EncapsulatedV2;

public class GetById(EncapsulatedV2DbContext dbContext) : EndpointBaseAsync
    .WithRequest<int>
    .WithActionResult<Project>
{
  /// <summary>
  /// Gets a Project with its ToDoItems
  /// </summary>
  /// <param name="id"></param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  [HttpGet("[namespace]/projects/{id}")]
  [SwaggerOperation(Tags = new[] { "EncapsulatedV2" })]
  public override async Task<ActionResult<Project>> HandleAsync(int id, CancellationToken cancellationToken = default)
  {
    // Rule 8 (Strongly-typed IDs): convert the raw route value at the edge.
    if (!ProjectId.TryFrom(id, out var projectId)) return NotFound();

    var project = await dbContext.Projects
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == projectId, cancellationToken);
    if (project == null) return NotFound();
    return Ok(project);
  }
}
