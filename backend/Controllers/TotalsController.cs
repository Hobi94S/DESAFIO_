using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeExpenseManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TotalsController(ITotalsService totals) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(TotalsReportDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TotalsReportDto>> Get(CancellationToken cancellationToken)
    {
        var report = await totals.GetReportAsync(cancellationToken);
        return Ok(report);
    }
}
