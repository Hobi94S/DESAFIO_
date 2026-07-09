using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;
using HomeExpenseManager.Api.Exceptions;
using HomeExpenseManager.Api.Mappings;
using HomeExpenseManager.Api.Repositories;
using HomeExpenseManager.Api.Validators;

namespace HomeExpenseManager.Api.Services;

public sealed class TransactionService(
    ITransactionRepository transactions,
    IPersonRepository people,
    ITransactionValidator validator) : ITransactionService
{
    public async Task<IReadOnlyList<TransactionDto>> ListAsync(CancellationToken cancellationToken)
    {
        var result = await transactions.ListAsync(cancellationToken);
        return result.Select(transaction => transaction.ToDto()).ToList();
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken)
    {
        var validation = validator.Validate(request);
        if (!validation.IsValid)
        {
            throw new RequestValidationException("Não foi possível criar a transação.", validation.ToDictionary());
        }

        var person = await people.GetByIdAsync(request.PersonId!.Value, cancellationToken);
        if (person is null)
        {
            throw new NotFoundException($"Pessoa com ID {request.PersonId.Value} não encontrada.");
        }

        if (person.Age < 18 && request.Type == TransactionType.Income)
        {
            throw new BusinessRuleException(
                "Menores de idade só podem ter transações de despesa.",
                new Dictionary<string, string[]>
                {
                    ["type"] = ["Pessoas menores de 18 anos só podem registrar despesas."]
                });
        }

        var transaction = new FinancialTransaction
        {
            Description = request.Description!.Trim(),
            Amount = request.Amount!.Value,
            Type = request.Type!.Value,
            PersonId = person.Id,
            Person = person
        };

        await transactions.AddAsync(transaction, cancellationToken);
        await transactions.SaveChangesAsync(cancellationToken);

        return transaction.ToDto();
    }
}
