using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Validators;

public interface ITransactionValidator
{
    ValidationResult Validate(CreateTransactionRequest request);
}
