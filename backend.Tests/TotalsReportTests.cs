using HomeExpenseManager.Api.DTOs;
using HomeExpenseManager.Api.Entities;

namespace HomeExpenseManager.Tests;

public sealed class TotalsReportTests
{
    [Fact]
    public async Task GetReportAsync_CalculatesIndividualTotals()
    {
        await using var fixture = new ServiceTestFixture();
        var person = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Fernanda",
            Age = 41
        }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Salary",
            Amount = 5000m,
            Type = TransactionType.Income,
            PersonId = person.Id
        }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Groceries",
            Amount = 800m,
            Type = TransactionType.Expense,
            PersonId = person.Id
        }, CancellationToken.None);

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);
        var row = Assert.Single(report.People);

        Assert.Equal(5000m, row.TotalIncome);
        Assert.Equal(800m, row.TotalExpenses);
        Assert.Equal(4200m, row.Balance);
    }

    [Fact]
    public async Task GetReportAsync_CalculatesOverallTotals()
    {
        await using var fixture = new ServiceTestFixture();
        var first = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Gabriel",
            Age = 31
        }, CancellationToken.None);
        var second = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Helena",
            Age = 24
        }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Salary",
            Amount = 3000m,
            Type = TransactionType.Income,
            PersonId = first.Id
        }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Freelance",
            Amount = 1000m,
            Type = TransactionType.Income,
            PersonId = second.Id
        }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
        {
            Description = "Utilities",
            Amount = 600m,
            Type = TransactionType.Expense,
            PersonId = first.Id
        }, CancellationToken.None);

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);

        Assert.Equal(4000m, report.OverallIncome);
        Assert.Equal(600m, report.OverallExpenses);
        Assert.Equal(3400m, report.OverallBalance);
    }

    [Fact]
    public async Task GetReportAsync_CalculatesDeterministicHouseholdScenario()
    {
        await using var fixture = new ServiceTestFixture();
        var adultA = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "Adult A", Age = 40 }, CancellationToken.None);
        var adultB = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "Adult B", Age = 35 }, CancellationToken.None);
        var minorC = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "Minor C", Age = 12 }, CancellationToken.None);
        var personD = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "Person D", Age = 22 }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Salary A", Amount = 1500.50m, Type = TransactionType.Income, PersonId = adultA.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Expense A", Amount = 300.25m, Type = TransactionType.Expense, PersonId = adultA.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Salary B", Amount = 800.00m, Type = TransactionType.Income, PersonId = adultB.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Expense B", Amount = 950.00m, Type = TransactionType.Expense, PersonId = adultB.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Minor expense", Amount = 100.00m, Type = TransactionType.Expense, PersonId = minorC.Id }, CancellationToken.None);

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);

        var adultARow = Assert.Single(report.People, row => row.PersonId == adultA.Id);
        Assert.Equal(1500.50m, adultARow.TotalIncome);
        Assert.Equal(300.25m, adultARow.TotalExpenses);
        Assert.Equal(1200.25m, adultARow.Balance);

        var adultBRow = Assert.Single(report.People, row => row.PersonId == adultB.Id);
        Assert.Equal(800.00m, adultBRow.TotalIncome);
        Assert.Equal(950.00m, adultBRow.TotalExpenses);
        Assert.Equal(-150.00m, adultBRow.Balance);

        var minorCRow = Assert.Single(report.People, row => row.PersonId == minorC.Id);
        Assert.Equal(0.00m, minorCRow.TotalIncome);
        Assert.Equal(100.00m, minorCRow.TotalExpenses);
        Assert.Equal(-100.00m, minorCRow.Balance);

        var personDRow = Assert.Single(report.People, row => row.PersonId == personD.Id);
        Assert.Equal(0.00m, personDRow.TotalIncome);
        Assert.Equal(0.00m, personDRow.TotalExpenses);
        Assert.Equal(0.00m, personDRow.Balance);

        Assert.Equal(2300.50m, report.OverallIncome);
        Assert.Equal(1350.25m, report.OverallExpenses);
        Assert.Equal(950.25m, report.OverallBalance);
    }

    [Fact]
    public async Task GetReportAsync_AggregatesFractionalValuesExactly()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "Precision", Age = 30 }, CancellationToken.None);

        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Ten cents 1", Amount = 0.10m, Type = TransactionType.Income, PersonId = adult.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Ten cents 2", Amount = 0.10m, Type = TransactionType.Income, PersonId = adult.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Ten cents 3", Amount = 0.10m, Type = TransactionType.Income, PersonId = adult.Id }, CancellationToken.None);
        await fixture.TransactionService.CreateAsync(new CreateTransactionRequest { Description = "Thirty cents", Amount = 0.30m, Type = TransactionType.Expense, PersonId = adult.Id }, CancellationToken.None);

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);
        var row = Assert.Single(report.People);

        Assert.Equal(0.30m, row.TotalIncome);
        Assert.Equal(0.30m, row.TotalExpenses);
        Assert.Equal(0.00m, row.Balance);
    }

    [Fact]
    public async Task GetReportAsync_AggregatesOneThousandOneCentTransactionsExactly()
    {
        await using var fixture = new ServiceTestFixture();
        var adult = await fixture.PeopleService.CreateAsync(new CreatePersonRequest { Name = "One Cent", Age = 30 }, CancellationToken.None);

        for (var i = 0; i < 1000; i++)
        {
            await fixture.TransactionService.CreateAsync(new CreateTransactionRequest
            {
                Description = $"Cent {i}",
                Amount = 0.01m,
                Type = TransactionType.Income,
                PersonId = adult.Id
            }, CancellationToken.None);
        }

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);
        var row = Assert.Single(report.People);

        Assert.Equal(10.00m, row.TotalIncome);
        Assert.Equal(0.00m, row.TotalExpenses);
        Assert.Equal(10.00m, row.Balance);
        Assert.Equal(10.00m, report.OverallIncome);
        Assert.Equal(0.00m, report.OverallExpenses);
        Assert.Equal(10.00m, report.OverallBalance);
    }

    [Fact]
    public async Task GetReportAsync_IncludesPeopleWithoutTransactions()
    {
        await using var fixture = new ServiceTestFixture();
        var person = await fixture.PeopleService.CreateAsync(new CreatePersonRequest
        {
            Name = "Igor",
            Age = 19
        }, CancellationToken.None);

        var report = await fixture.TotalsService.GetReportAsync(CancellationToken.None);
        var row = Assert.Single(report.People);

        Assert.Equal(person.Id, row.PersonId);
        Assert.Equal(0m, row.TotalIncome);
        Assert.Equal(0m, row.TotalExpenses);
        Assert.Equal(0m, row.Balance);
    }
}
