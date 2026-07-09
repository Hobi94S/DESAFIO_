using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace HomeExpenseManager.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class TransactionsController(ITransactionService transactions) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<TransactionDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> Get(CancellationToken cancellationToken)
    {
        var result = await transactions.ListAsync(cancellationToken);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TransactionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TransactionDto>> Post(
        [FromBody] CreateTransactionRequest request,
        CancellationToken cancellationToken)
    {
        var created = await transactions.CreateAsync(request, cancellationToken);
        return Created($"/api/transactions/{created.Id}", created);
    }
}
