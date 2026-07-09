using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Validators;

public interface IPersonValidator
{
    ValidationResult Validate(CreatePersonRequest request);
}
