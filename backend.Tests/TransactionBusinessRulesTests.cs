using System.Globalization;
using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;
using HomeExpenseManager.Api.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace HomeExpenseManager.Tests;

public sealed class TransactionBusinessRulesTests
{
    [Fact]
    public async Task CreateAsync_AllowsAdultIncomeTransaction()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Ana",
            Age = 34
        }, CancellationToken.None);

        var transaction = await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Salary",
            Amount = 4000m,
            Type = TransactionType.Income,
            PersonId = adult.Id
        }, CancellationToken.None);

        Assert.Equal(TransactionType.Income, transaction.Type);
        Assert.Equal(4000m, transaction.Amount);
        Assert.Equal(adult.Id, transaction.PersonId);
    }

    [Fact]
    public async Task CreateAsync_AllowsMinorExpenseTransaction()
    {
        await using var fixture = new ServiceTestFixture();
        var minor = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Bruno",
            Age = 15
        }, CancellationToken.None);

        var transaction = await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "School supplies",
            Amount = 120m,
            Type = TransactionType.Expense,
            PersonId = minor.Id
        }, CancellationToken.None);

        Assert.Equal(TransactionType.Expense, transaction.Type);
    }

    [Fact]
    public async Task CreateAsync_AllowsAdultExpenseTransaction()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Carla",
            Age = 44
        }, CancellationToken.None);

        var transaction = await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Utilities",
            Amount = 320.75m,
            Type = TransactionType.Expense,
            PersonId = adult.Id
        }, CancellationToken.None);

        Assert.Equal(TransactionType.Expense, transaction.Type);
        Assert.Equal(320.75m, transaction.Amount);
    }

    [Fact]
    public async Task CreateAsync_RejectsIncomeTransactionForMinor()
    {
        await using var fixture = new ServiceTestFixture();
        var minor = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Clara",
            Age = 12
        }, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<BusinessRuleException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = "Allowance",
                Amount = 50m,
                Type = TransactionType.Income,
                PersonId = minor.Id
            }, CancellationToken.None));

        Assert.Equal(409, exception.StatusCode);
        Assert.Contains("type", exception.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RejectsTransactionForNonexistentPerson()
    {
        await using var fixture = new ServiceTestFixture();

        var exception = await Assert.ThrowsAsync<NotFoundException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = "Unknown owner",
                Amount = 25m,
                Type = TransactionType.Expense,
                PersonId = 999
            }, CancellationToken.None));

        Assert.Equal(404, exception.StatusCode);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-10.25")]
    public async Task CreateAsync_RejectsAmountEqualToOrLowerThanZero(string amount)
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Diego",
            Age = 27
        }, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = "Invalid amount",
                Amount = decimal.Parse(amount, CultureInfo.InvariantCulture),
                Type = TransactionType.Expense,
                PersonId = adult.Id
            }, CancellationToken.None));

        Assert.Contains("amount", exception.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RejectsAmountWithMoreThanTwoDecimalPlaces()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Eduardo",
            Age = 27
        }, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = "Too precise",
                Amount = 10.999m,
                Type = TransactionType.Expense,
                PersonId = adult.Id
            }, CancellationToken.None));

        Assert.Equal("O valor deve possuir no máximo duas casas decimais.", exception.Errors["amount"][0]);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CreateAsync_RejectsBlankOrWhitespaceDescription(string description)
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Fabio",
            Age = 27
        }, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = description,
                Amount = 10m,
                Type = TransactionType.Expense,
                PersonId = adult.Id
            }, CancellationToken.None));

        Assert.Contains("description", exception.Errors.Keys);
    }

    [Fact]
    public async Task CreateAsync_RejectsInvalidInternalEnumValue()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Gabriela",
            Age = 27
        }, CancellationToken.None);

        var exception = await Assert.ThrowsAsync<RequestValidationException>(() =>
            fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = "Invalid enum",
                Amount = 10m,
                Type = (TransactionType)999,
                PersonId = adult.Id
            }, CancellationToken.None));

        Assert.Contains("type", exception.Errors.Keys);
    }

    [Fact]
    public async Task DeleteAsync_RemovesPersonTransactionsByCascade()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Elisa",
            Age = 29
        }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Rent",
            Amount = 1500m,
            Type = TransactionType.Expense,
            PersonId = adult.Id
        }, CancellationToken.None);

        await fixture.PeopleService.DeleteAsync(adult.Id, CancellationToken.None);

        Assert.False(await fixture.DbContext.People.AnyAsync(person => person.Id == adult.Id));
        Assert.False(await fixture.DbContext.Transactions.AnyAsync(transaction => transaction.PersonId == adult.Id));
    }
}
