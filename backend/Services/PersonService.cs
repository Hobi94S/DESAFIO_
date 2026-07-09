using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;
using HomeExpenseManager.Api.Exceptions;
using HomeExpenseManager.Api.Mappings;
using HomeExpenseManager.Api.Repositories;
using HomeExpenseManager.Api.Validators;

namespace HomeExpenseManager.Api.Services;

public sealed class PersonService(
    IPersonRepository people,
    IPersonValidator validator) : IPersonService
{
    public async Task<IReadOnlyList<PersonDto>> ListAsync(CancellationToken cancellationToken)
    {
        var result = await people.ListAsync(cancellationToken);
        return result.Select(person => person.ToDto()).ToList();
    }

    public async Task<PersonDto> CreateAsync(CreatePersonRequest request, CancellationToken cancellationToken)
    {
        var validation = validator.Validate(request);
        if (!validation.IsValid)
        {
            throw new RequestValidationException("Não foi possível criar a pessoa.", validation.ToDictionary());
        }

        var person = new Person
        {
            Name = request.Name!.Trim(),
            Age = request.Age!.Value
        };

        await people.AddAsync(person, cancellationToken);
        await people.SaveChangesAsync(cancellationToken);

        return person.ToDto();
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var person = await people.GetByIdAsync(id, cancellationToken);
        if (person is null)
        {
            throw new NotFoundException($"Pessoa com ID {id} não encontrada.");
        }

        people.Delete(person);
        await people.SaveChangesAsync(cancellationToken);
    }
}
