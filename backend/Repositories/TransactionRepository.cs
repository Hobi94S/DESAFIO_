using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeExpenseManager.Api.Repositories;

public sealed class TransactionRepository(AppDbContext dbContext) : ITransactionRepository
{
    public async Task<IReadOnlyList<FinancialTransaction>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.Transactions
            .AsNoTracking()
            .Include(transaction => transaction.Person)
            .OrderByDescending(transaction => transaction.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task AddAsync(FinancialTransaction transaction, CancellationToken cancellationToken)
    {
        await dbContext.Transactions.AddAsync(transaction, cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
