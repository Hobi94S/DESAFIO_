using HomeExpenseManager.Api.DTOs;

namespace HomeExpenseManager.Api.Services;

public interface IPersonService
{
    Task<IReadOnlyList<PersonDto>> ListAsync(CancellationToken cancellationToken);

    Task<PersonDto> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken);

    Task DeleteAsync(int id, CancellationToken cancellationToken);
}
