using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Validators;

public sealed class PersonValidator : IPersonValidator
{
    public ValidationResult Validate(CreatePersonRequest request)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            result.Add("name", "O nome é obrigatório.");
        }

        if (request.Age is null)
        {
            result.Add("age", "A idade é obrigatória.");
        }
        else if (request.Age < 0)
        {
            result.Add("age", "A idade não pode ser negativa.");
        }

        return result;
    }
}
