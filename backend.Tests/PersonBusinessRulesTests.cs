using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Exceptions;

namespace HomeExpenseManager.Tests;

public sealed class PersonBusinessRulesTests
{
    [Fact]
    public async Task CreateAsync_AllowsAdultPerson()
    {
        await using var fixture = new ServiceTestFixture();

        var person = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Ana",
            Age = 31
        }, CancellationToken.None);

        Assert.Equal("Ana", person.Name);
        Assert.Equal(31, person.Age);
    }

    [Fact]
    public async Task CreateAsync_AllowsMinorPerson()
    {
        await using var fixture = new ServiceTestFixture();

        var person = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Lia",
            Age = 12
        }, CancellationToken.None);

        Assert.Equal(12, person.Age);
    }

    [Fact]
    public async Task CreateAsync_AllowsAgeZero()
    {
        await using var fixture = new ServiceTestFixture();

        var person = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Newborn",
            Age = 0
        }, CancellationToken.None);

        Assert.Equal(0, person.Age);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_RejectsBlankOrWhitespaceName(string name)
    {
        await using var fixture = new ServiceTestFixture();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.PeopleService.CreateAsync(new CreatePersonRequest
            {
                Name = name,
                Age = 20
            }, CancellationToken.None));

        Assert.Contains("name", exception.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RejectsMissingName()
    {
        await using var fixture = new ServiceTestFixture();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.PeopleService.CreateAsync(new CreatePersonRequest
            {
                Age = 20
            }, CancellationToken.None));

        Assert.Contains("name", exception.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RejectsNegativeAge()
    {
        await using var fixture = new ServiceTestFixture();

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.PeopleService.CreateAsync(new CreatePersonRequest
            {
                Name = "Invalid",
                Age = -1
            }, CancellationToken.None));

        Assert.Contains("age", exception.Errors.Keys);
    }

    [Fact]
    public async Task DeleteAsync_RejectsNonexistentPerson()
    {
        await using var fixture = new ServiceTestFixture();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.PeopleService.DeleteAsync(999, CancellationToken.None));

        Assert.Equal(404, exception.StatusCode);
    }
}
