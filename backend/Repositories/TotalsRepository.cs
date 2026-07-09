using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;
using HomeExpenseManager.Api.Utils;
using Microsoft.EntityFrameworkCore;

namespace HomeExpenseManager.Api.Repositories;

public sealed class TotalsRepository(AppDbContext dbContext) : ITotalsRepository
{
    public async Task<TotalsReportDto> GetReportAsync(CancellationToken cancellationToken)
    {
        // O dinheiro é armazenado em centavos inteiros para o SQLite agregar valores monetários exatos.
        var rows = await dbContext.People
            .AsNoTracking()
            .OrderBy(person => person.Name)
            .Select(person => new
            {
                PersonId = person.Id,
                PersonName = person.Name,
                TotalIncome = person.Transactions
                    .Where(transaction => transaction.Type == TransactionType.Income)
                    .Sum(transaction => (long?)transaction.AmountInCents) ?? 0L,
                TotalExpenses = person.Transactions
                    .Where(transaction => transaction.Type == TransactionType.Expense)
                    .Sum(transaction => (long?)transaction.AmountInCents) ?? 0L
            })
            .ToListAsync(cancellationToken);

        var people = rows
            .Select(row => new
            {
                row.PersonId,
                row.PersonName,
                TotalIncome = Money.FromCents(row.TotalIncome),
                TotalExpenses = Money.FromCents(row.TotalExpenses)
            })
            .Select(row => new PersonTotalsDto(
                row.PersonId,
                row.PersonName,
                row.TotalIncome,
                row.TotalExpenses,
                row.TotalIncome - row.TotalExpenses))
            .ToList();

        var overallIncome = people.Sum(person => person.TotalIncome);
        var overallExpenses = people.Sum(person => person.TotalExpenses);

        return new TotalsReportDto(
            people,
            overallIncome,
            overallExpenses,
            overallIncome - overallExpenses);
    }

}
