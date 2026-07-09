using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Repositories;

namespace HomeExpenseManager.Api.Services;

public sealed class TotalsService(ITotalsRepository totals) : ITotalsService
{
    public Task<TotalsReportDto> GetReportAsync(CancellationToken cancellationToken)
    {
        return totals.GetReportAsync(cancellationToken);
    }
}
