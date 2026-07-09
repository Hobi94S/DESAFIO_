namespace HomeExpenseManager.Api.DTOs;

public sealed record TotalsReportDto(
    IReadOnlyList<PersonTotalsDto> People,
    decimal OverallIncome,
    decimal OverallExpenses,
    decimal OverallBalance);
