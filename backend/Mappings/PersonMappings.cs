using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Api.Mappings;

public static class PersonMappings
{
    public static PersonDto ToDto(this Person person)
    {
        return new PersonDto(person.Id, person.Name, person.Age);
    }
}
