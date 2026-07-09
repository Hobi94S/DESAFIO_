using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.Repositories;

public interface IPersonRepository
{
    Task<IReadOnlyList<Person>> ListAsync(CancellationToken cancellationToken);

    Task<Person?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task AddAsync(Person person, CancellationToken cancellationToken);

    void Delete(Person person);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
