namespace HomeExpenseManager.Api.DTOs;

public sealed class CreatePersonRequest
{
    public string? Name { get; init; }

    public int? Age { get; init; }
}
