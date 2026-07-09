using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.DTOs;

public sealed record TransactionDto(
    int Id,
    string Description,
    decimal Amount,
    TransactionType Type,
    int PersonId,
    string PersonName);
