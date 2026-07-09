using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.DTOs;

public sealed class CreateTransactionRequest
{
    public string? Description { get; init; }

    public decimal? Amount { get; init; }

    public TransactionType? Type { get; init; }

    public int? PersonId { get; init; }
}
