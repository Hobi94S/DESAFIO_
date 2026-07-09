namespace HomeExpenseManager.Api.DTOs;

public sealed record PersonTotalsDto(
    int PersonId,
    string PersonName,
    decimal TotalIncome,
    decimal TotalExpenses,
    decimal Balance);
