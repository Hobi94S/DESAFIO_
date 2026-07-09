namespace HomeExpenseManager.Api.Exceptions;

public sealed class NotFoundException(string message) : Exception(message)
{
    public int StatusCode => StatusCodes.Status404NotFound;
}
