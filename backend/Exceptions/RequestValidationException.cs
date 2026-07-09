namespace HomeExpenseManager.Api.Exceptions;

public sealed class RequestValidationException(
    string message,
    IReadOnlyDictionary<string, string[]> errors)
    : Exception(message)
{
    public int StatusCode => StatusCodes.Status400BadRequest;

    public IReadOnlyDictionary<string, string[]> Errors { get; } = errors;
}
