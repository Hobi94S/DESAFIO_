using HomeExpenseManager.Api.Data;
using HomeExpenseManager.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace HomeExpenseManager.Api.Repositories;

public sealed class PersonRepository(AppDbContext dbContext) : IPersonRepository
{
    public async Task<IReadOnlyList<Person>> ListAsync(CancellationToken cancellationToken)
    {
        return await dbContext.People
            .AsNoTracking()
            .OrderBy(person => person.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Person?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        return dbContext.People.FirstOrDefaultAsync(person => person.Id == id, cancellationToken);
    }

    public async Task AddAsync(Person person, CancellationToken cancellationToken)
    {
        await dbContext.People.AddAsync(person, cancellationToken);
    }

    public void Delete(Person person)
    {
        dbContext.People.Remove(person);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        return dbContext.SaveChangesAsync(cancellationToken);
    }
}
