using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.Repositories;

public interface ITransactionRepository
{
    Task<IReadOnlyList<FinancialTransaction>> ListAsync(CancellationToken cancellationToken);

    Task AddAsync(FinancialTransaction transaction, CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
