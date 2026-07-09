using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.Mappings;

public static class TransactionMappings
{
    public static TransactionDto ToDto(this FinancialTransaction transaction)
    {
        return new TransactionDto(
            transaction.Id,
            transaction.Description,
            transaction.Amount,
            transaction.Type,
            transaction.PersonId,
            transaction.Person.Name);
    }
}
