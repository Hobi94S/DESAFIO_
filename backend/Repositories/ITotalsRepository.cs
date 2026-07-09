using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Repositories;

public interface ITotalsRepository
{
    Task<TotalsReportDto> GetReportAsync(CancellationToken cancellationToken);
}
