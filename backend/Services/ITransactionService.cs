using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Services;

public interface ITransactionService
{
    Task<IReadOnlyList<TransactionDto>> ListAsync(CancellationToken cancellationToken);

    Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken cancellationToken);
}
