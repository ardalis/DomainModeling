using Ardalis.ApiEndpoints;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Swashbuckle.AspNetCore.Annotations;

namespace DomainModeling.Web.Endpoints.Anemic;

public class GetById(AnemicDbContext dbContext) : EndpointBaseAsync
    .WithRequest<int>
    .WithActionResult<Project>
// https://ardalis.com/your-api-and-view-models-should-not-reference-domain-models/
{
  /// <summary>
  /// Gets a Project with its ToDoItems
  /// </summary>
  /// <param name="id">A Project Id</param>
  /// <param name="cancellationToken"></param>
  /// <returns></returns>
  [HttpGet("[namespace]/projects/{id}")]
  [SwaggerOperation(Tags = new[] { "Anemic" })]
  public override async Task<ActionResult<Project>> HandleAsync(int id,
    CancellationToken cancellationToken = default)
  {
    var project = await dbContext.Projects
        .Include(p => p.ToDoItems.OrderBy(i => i.Id))
        .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    if (project == null) return NotFound();
    return Ok(project);
  }
}
