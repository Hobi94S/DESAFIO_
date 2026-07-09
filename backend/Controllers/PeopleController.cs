using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeExpenseManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PeopleController(IPersonService people) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonDto>>> Get(CancellationToken cancellationToken)
    {
        var result = await people.ListAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(PersonDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PersonDto>> Post(
        [FromBody] CreatePersonRequest request,
        CancellationToken cancellationToken)
    {
        var created = await people.CreateAsync(request, cancellationToken);
        return Created($"/api/people/{created.Id}", created);
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await people.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}
