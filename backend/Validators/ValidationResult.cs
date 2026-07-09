namespace HomeExpenseManager.Api.Validators;

public sealed class ValidationResult
{
    private readonly List<ValidationFailure> _errors = [];

    public IReadOnlyList<ValidationFailure> Errors => _errors;

    public bool IsValid => _errors.Count == 0;

    public void Add(string field, string message)
    {
        _errors.Add(new ValidationFailure(field, message));
    }

    public IReadOnlyDictionary<string, string[]> ToDictionary()
    {
        return _errors
            .GroupBy(error => error.Field)
            .ToDictionary(group => group.Key, group => group.Select(error => error.Message).ToArray());
    }
}
