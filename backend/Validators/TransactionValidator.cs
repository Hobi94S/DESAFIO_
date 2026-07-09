using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;
using HomeExpenseManager.Api.Utils;

namespace HomeExpenseManager.Api.Validators;

public sealed class TransactionValidator : ITransactionValidator
{
    public ValidationResult Validate(CreateTransactionRequest request)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            result.Add("description", "A descrição é obrigatória.");
        }

        if (request.Amount is null)
        {
            result.Add("amount", "O valor é obrigatório.");
        }
        else if (request.Amount <= 0)
        {
            result.Add("amount", "O valor deve ser maior que zero.");
        }
        else if (Money.HasMoreThanTwoDecimalPlaces(request.Amount.Value))
        {
            result.Add("amount", "O valor deve possuir no máximo duas casas decimais.");
        }

        if (request.Type is null)
        {
            result.Add("type", "O tipo da transação é obrigatório.");
        }
        else if (!Enum.IsDefined(typeof(TransactionType), request.Type.Value))
        {
            result.Add("type", "O tipo da transação deve ser Despesa ou Receita.");
        }

        if (request.PersonId is null)
        {
            result.Add("personId", "A pessoa é obrigatória.");
        }

        return result;
    }
}
