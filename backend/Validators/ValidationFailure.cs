namespace HomeExpenseManager.Api.Validators;

public sealed record ValidationFailure(string Field, string Message);
