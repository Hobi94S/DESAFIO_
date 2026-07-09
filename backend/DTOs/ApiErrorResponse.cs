namespace HomeExpenseManager.Api.DTOs;

public sealed record ApiErrorResponse(
    int Status,
    string Title,
    string Message,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public static ApiErrorResponse Create(
        int status,
        string title,
        string message,
        IReadOnlyDictionary<string, string[]>? errors = null)
    {
        return new ApiErrorResponse(status, title, message, errors ?? new Dictionary<string, string[]>());
    }
}
