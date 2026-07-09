using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Services;

public interface ITotalsService
{
    Task<TotalsReportDto> GetReportAsync(CancellationToken cancellationToken);
}
