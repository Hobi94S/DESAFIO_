namespace HomeExpenseManager.Api.Exceptions;

public sealed class BusinessRuleException(
    string message,
    IReadOnlyDictionary<string, string[]>? errors = null)
    : Exception(message)
{
    public int StatusCode => StatusCodes.Status409Conflict;

    public IReadOnlyDictionary<string, string[]> Errors { get; } =
        errors ?? new Dictionary<string, string[]>();
}
